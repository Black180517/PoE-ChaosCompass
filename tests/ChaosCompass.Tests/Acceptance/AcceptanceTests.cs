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

        // BUG-05: Währung und Fragmente kommen über die Exchange-Übersicht; Gems und Unique-Maps über die Stash-Item-Übersicht
        Assert.Contains(_sys.Handler.Requests, r => r.AbsolutePath.Contains("/exchange/", StringComparison.Ordinal) && r.Query.Contains("type=Currency", StringComparison.Ordinal));
        Assert.Contains(_sys.Handler.Requests, r => r.AbsolutePath.Contains("/exchange/", StringComparison.Ordinal) && r.Query.Contains("type=Fragment", StringComparison.Ordinal));
        Assert.DoesNotContain(_sys.Handler.Requests, r => r.AbsolutePath.Contains("/currency/overview", StringComparison.Ordinal) && r.Query.Contains("type=Currency", StringComparison.Ordinal));
        Assert.Contains(_sys.Handler.Requests, r => r.AbsolutePath.Contains("/item/overview", StringComparison.Ordinal) && r.Query.Contains("type=UniqueMap", StringComparison.Ordinal));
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
    [Trait("AT", "AT-09")]
    public async Task AT09_LeagueAuswahl_AktiveLeaguesUndVorauswahl()
    {
        var leagues = await _sys.MarketData.GetLeaguesAsync();

        Assert.Equal(new[] { "Covens", "Hardcore Covens", "Standard" }, leagues);
        Assert.Equal("Standard", _sys.MarketData.ChooseLeague(leagues, "Standard"));

        // Nach einem Abruf ist die zuletzt genutzte League vorausgewählt
        await _sys.MarketData.RefreshAsync("Covens");
        Assert.Equal("Covens", _sys.MarketData.ChooseLeague(leagues, "Standard"));

        // poe.ninja nicht erreichbar: leere Liste, freie Eingabe mit letzter League (NFR-03)
        _sys.Status = HttpStatusCode.ServiceUnavailable;
        var offline = await _sys.MarketData.GetLeaguesAsync();
        Assert.Empty(offline);
        Assert.Equal("Covens", _sys.MarketData.ChooseLeague(offline, "Standard"));
    }

    [Fact]
    [Trait("AT", "AT-10")]
    public async Task AT10_GruppeBearbeiten_DetailZeigtDropChanceUndErwartungswert()
    {
        var id = _sys.Groups.Create(new ItemGroup { Name = "Blight Oils", Category = "Oil", Rule = AggregationRule.Mean });
        await _sys.MarketData.RefreshAsync("Covens");

        var before = _sys.Groups.GetDetail(id)!;
        Assert.Equal(3, before.Members.Count);
        Assert.Equal(4.03m, Math.Round(before.CurrentValueChaos!.Value, 2));

        // Nur die seltenen Öle zählen; Silver dropt doppelt so oft wie Golden: (2*2 + 1*10) / 3
        var edit = _sys.Groups.Get(id)!;
        edit.Rule = AggregationRule.WeightedMean;
        edit.Weights = new List<GroupWeight>
        {
            new() { ItemName = "Silver Oil", Weight = 2 },
            new() { ItemName = "Golden Oil", Weight = 1 },
        };
        _sys.Groups.Update(edit);

        var after = _sys.Groups.GetDetail(id)!;
        Assert.Equal(4.67m, Math.Round(after.CurrentValueChaos!.Value, 2));
        Assert.Equal(0m, after.Members.Single(m => m.ItemName == "Clear Oil").DropChancePercent);
        Assert.Equal(66.67m, Math.Round(after.Members.Single(m => m.ItemName == "Silver Oil").DropChancePercent, 2));
        Assert.Equal(Math.Round(after.CurrentValueChaos.Value, 10), Math.Round(after.Members.Sum(m => m.ContributionChaos), 10));
    }

    [Fact]
    [Trait("AT", "AT-11")]
    public async Task AT11_EigenePreise_FuerItemsOhnePoeNinjaPreis()
    {
        var strategy = TestData.EssenceStrategy(0);
        strategy.Positions.Clear();
        strategy.Positions.Add(TestData.Item(PositionKind.Cost, "Chaos Orb", 100));
        strategy.Positions.Add(TestData.Item(PositionKind.Yield, "Watcher's Eye", 0.5m));
        strategy.Positions.Add(TestData.Item(PositionKind.Yield, "Golden Oil", 1));
        var id = _sys.Strategies.Create(strategy);
        await _sys.MarketData.RefreshAsync("Covens");

        // Ohne eigenen Preis fehlt das Unique: 10 - 100 = -90
        var before = _sys.Ranking.GetProfit(id)!;
        Assert.Equal(-90m, before.NetChaos);
        Assert.Contains("Watcher's Eye", before.MissingPrices);

        // Eigener Preis für das Unique, Golden Oil wird überschrieben: 0,5 × 1000 + 30 - 100 = 430
        _sys.ManualPrices.Save(new ManualPrice { ItemName = "Watcher's Eye", ChaosValue = 1000, Note = "unidentifiziert" });
        _sys.ManualPrices.Save(new ManualPrice { ItemName = "Golden Oil", Category = "Oil", ChaosValue = 30 });

        var after = _sys.Ranking.GetProfit(id)!;
        Assert.Equal(430m, after.NetChaos);
        Assert.Empty(after.MissingPrices);
        Assert.Contains("Watcher's Eye", _sys.Ranking.GetCurrentPriceTable().ItemNames);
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
