using System.Diagnostics;
using System.Net;
using ChaosCompass.Application.Services;
using ChaosCompass.Domain.Calculation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Infrastructure.Persistence;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Acceptance;

/// <summary>
/// Automatisierte Akzeptanz- bzw. Systemtests, abgeleitet aus den Akzeptanzkriterien AC-01 bis AC-06.
/// Beschreibung mit Eingaben und erwarteten Ergebnissen: docs/testing/akzeptanztests.md.
/// </summary>
public sealed class AcceptanceTests : IDisposable
{
    private readonly SystemFixture _sys = new();

    public void Dispose() => _sys.Dispose();

    private void CreateDefaultGroups()
    {
        _sys.Groups.Create(TestData.RegularEssences());
        _sys.Groups.Create(TestData.CorruptedEssences());
    }

    [Fact]
    [Trait("AT", "AT-01")]
    public async Task AT01_MarktdatenAbrufen_SpeichertPreiseMitZeitstempel()
    {
        var result = await _sys.MarketData.RefreshAsync("Settlers");

        Assert.True(result.Success);
        Assert.Contains("Settlers", result.Message, StringComparison.Ordinal);
        Assert.Equal(_sys.Clock.Now.UtcDateTime, _sys.MarketData.GetLatestSnapshotTime());
        Assert.Equal(200m, _sys.Ranking.GetCurrentPriceTable().DivineChaosRate);
        Assert.All(_sys.Handler.Requests, r => Assert.Contains("league=Settlers", r.Query, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("AT", "AT-02")]
    public async Task AT02_ApiAusfall_FehlermeldungUndWeiterarbeitMitAltdaten()
    {
        CreateDefaultGroups();
        var id = _sys.Strategies.Create(TestData.EssenceStrategy(0));
        await _sys.MarketData.RefreshAsync("Settlers");
        var before = _sys.Ranking.GetProfit(id)!.NetChaos;

        _sys.Status = HttpStatusCode.ServiceUnavailable;
        _sys.Clock.Now = _sys.Clock.Now.AddHours(1);
        var result = await _sys.MarketData.RefreshAsync("Settlers");

        Assert.False(result.Success);
        Assert.Contains("503", result.Message, StringComparison.Ordinal);
        Assert.Equal(before, _sys.Ranking.GetProfit(id)!.NetChaos);
        Assert.Single(_sys.History.GetProfitHistory(id));
    }

    [Fact]
    [Trait("AT", "AT-03")]
    public async Task AT03_ItemGruppeAnlegen_ZeigtDurchschnittswert()
    {
        await _sys.MarketData.RefreshAsync("Settlers");

        _sys.Groups.Create(new ItemGroup { Name = "Reguläre Essenzen", Category = "Essence", NamePattern = "Deafening", Rule = AggregationRule.Mean });

        var view = Assert.Single(_sys.Groups.GetAllWithCurrentValue());
        Assert.Equal(3m, view.CurrentValueChaos);
        Assert.Equal(2, view.MatchingItemCount);
    }

    [Fact]
    [Trait("AT", "AT-04")]
    public void AT04_StrategieAnlegen_ValidierungUndPersistenzNachNeustart()
    {
        var invalid = new Strategy { Title = "", League = "Settlers", Positions = { TestData.Item(PositionKind.Cost, "Chaos Orb", -1) } };
        var ex = Assert.Throws<ValidationFailedException>(() => _sys.Strategies.Create(invalid));
        Assert.Equal(2, ex.Errors.Count);

        var id = _sys.Strategies.Create(TestData.EssenceStrategy(0));

        // "Neustart": neuer Datenbankkontext auf derselben Datenbank
        using var restarted = _sys.Database.CreateContext();
        var reloaded = new EfStrategyRepository(restarted).GetById(id);
        Assert.NotNull(reloaded);
        Assert.Equal(3, reloaded!.Positions.Count);
    }

    [Fact]
    [Trait("AT", "AT-05")]
    public async Task AT05_StrategieBearbeiten_ProfitSofortNeuBerechnet()
    {
        CreateDefaultGroups();
        var id = _sys.Strategies.Create(TestData.EssenceStrategy(0));
        await _sys.MarketData.RefreshAsync("Settlers");
        var before = _sys.Ranking.GetProfit(id)!.NetChaos;

        var s = _sys.Strategies.Get(id)!;
        s.Positions.Single(p => p.ReferenceName == "Reguläre Essenzen").QuantityPerHour = 80;
        _sys.Strategies.Update(s);

        Assert.Equal(before + (40 * 3m), _sys.Ranking.GetProfit(id)!.NetChaos);

        _sys.Strategies.Delete(id);
        Assert.Null(_sys.Ranking.GetProfit(id));
    }

    [Fact]
    [Trait("AT", "AT-06")]
    public async Task AT06_Ranking_SortiertMitChaosUndDivineUndAufschluesselung()
    {
        CreateDefaultGroups();
        _sys.Strategies.Create(new Strategy { Title = "Klein", League = "Settlers", Positions = { TestData.Group(PositionKind.Yield, "Reguläre Essenzen", 10) } });
        _sys.Strategies.Create(TestData.EssenceStrategy(0));
        await _sys.MarketData.RefreshAsync("Settlers");

        var ranking = _sys.Ranking.GetRanking();

        Assert.Equal("Essence Farming", ranking[0].Title);
        // 40 × 3 + 2 × 40 − 50 × 1 = 150 Chaos = 0,75 Divine
        Assert.Equal(150m, ranking[0].NetChaos);
        Assert.Equal("0,8", CurrencyFormat.Format(ranking[0].NetDivine));
        Assert.Equal(60m, ranking[0].YieldShareByReference["Gruppe: Reguläre Essenzen"]);
    }

    [Fact]
    [Trait("AT", "AT-07")]
    public async Task AT07_Historie_JederAbrufErzeugtDatenpunkt()
    {
        CreateDefaultGroups();
        var id = _sys.Strategies.Create(TestData.EssenceStrategy(0));

        foreach (var price in new[] { 3m, 2m, 1m })
        {
            _sys.EssencePrice = price;
            await _sys.MarketData.RefreshAsync("Settlers");
            _sys.Clock.Now = _sys.Clock.Now.AddDays(1);
        }

        var history = _sys.History.GetProfitHistory(id);
        Assert.Equal(3, history.Count);
        Assert.True(history[0].NetChaos > history[1].NetChaos && history[1].NetChaos > history[2].NetChaos);
        var groupId = _sys.Groups.GetAllWithCurrentValue().Single(g => g.Group.Name == "Reguläre Essenzen").Group.Id;
        Assert.Equal(new[] { 3m, 2m, 1m }, _sys.History.GetGroupHistory(groupId).Select(h => h.ValueChaos));
    }

    [Fact]
    [Trait("AT", "AT-08")]
    [Trait("NFR", "NFR-01")]
    public async Task AT08_Performance_50StrategienUnter500ms()
    {
        CreateDefaultGroups();
        for (var i = 0; i < 50; i++)
        {
            var s = TestData.EssenceStrategy(0);
            s.Title = $"Strategie {i}";
            for (var j = 0; j < 10; j++)
            {
                s.Positions.Add(TestData.Item(PositionKind.Yield, "Deafening Essence of Greed", j));
            }

            _sys.Strategies.Create(s);
        }

        await _sys.MarketData.RefreshAsync("Settlers");
        _sys.Ranking.GetRanking(); // Aufwärmen (JIT)

        var sw = Stopwatch.StartNew();
        var ranking = _sys.Ranking.GetRanking();
        sw.Stop();

        Assert.Equal(50, ranking.Count);
        Assert.True(sw.ElapsedMilliseconds < 500, $"Dauer: {sw.ElapsedMilliseconds} ms");
    }
}
