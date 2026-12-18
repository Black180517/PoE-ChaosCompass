using ChaosCompass.Application.Ports;
using ChaosCompass.Application.Services;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests der Anwendungsschicht mit Test-Doubles (NFR-05).</summary>
public class ServiceTests
{
    private readonly InMemoryStrategyRepository _strategies = new();
    private readonly InMemoryItemGroupRepository _groups = new();
    private readonly InMemorySnapshotRepository _snapshots = new();
    private readonly InMemoryManualPriceRepository _manual = new();
    private readonly StubMarketDataSource _source = new();
    private readonly FixedTimeProvider _clock = new();

    private MarketDataService MarketData => new(_source, _snapshots, _strategies, _groups, _manual, _clock);

    [Fact]
    [Trait("TC", "TC-17")]
    public void StrategyService_Create_UngueltigeStrategie_WirdNichtGespeichert()
    {
        var service = new StrategyService(_strategies);

        var ex = Assert.Throws<ValidationFailedException>(() => service.Create(new Strategy()));

        Assert.Equal(2, ex.Errors.Count);
        Assert.Empty(_strategies.Items);
    }

    [Fact]
    public void StrategyService_CreateUpdateDelete()
    {
        var service = new StrategyService(_strategies);
        var id = service.Create(TestData.EssenceStrategy(0));

        var changed = TestData.EssenceStrategy(id);
        changed.Title = "Neu";
        service.Update(changed);
        Assert.Equal("Neu", service.Get(id)!.Title);
        Assert.Single(service.GetAll());

        service.Delete(id);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void StrategyService_Update_UnbekannteId_Fehler()
    {
        var service = new StrategyService(_strategies);

        Assert.Throws<ValidationFailedException>(() => service.Update(TestData.EssenceStrategy(42)));
    }

    [Fact]
    [Trait("TC", "TC-18")]
    public void ItemGroupService_Create_DoppelterName_Fehler()
    {
        var service = new ItemGroupService(_groups, _snapshots, _manual);
        service.Create(TestData.RegularEssences());

        var ex = Assert.Throws<ValidationFailedException>(() => service.Create(TestData.RegularEssences()));

        Assert.Contains("existiert bereits", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("TC", "TC-18")]
    public void ItemGroupService_ZeigtAktuellenWert()
    {
        var service = new ItemGroupService(_groups, _snapshots, _manual);
        service.Create(TestData.CorruptedEssences());
        _snapshots.AddWithHistory(TestData.Snapshot(), Array.Empty<ProfitHistoryEntry>(), Array.Empty<GroupValueHistoryEntry>());

        var view = Assert.Single(service.GetAllWithCurrentValue());

        Assert.Equal(40m, view.CurrentValueChaos);
        Assert.Equal(2, view.MatchingItemCount);
        service.Delete(view.Group.Id);
        Assert.Empty(service.GetAllWithCurrentValue());
    }

    [Fact]
    [Trait("TC", "TC-35")]
    public void ItemGroupService_Update_AendertGruppe_UndPrueftNamen()
    {
        var service = new ItemGroupService(_groups, _snapshots, _manual);
        service.Create(TestData.RegularEssences());
        var id = service.Create(TestData.CorruptedEssences());

        var changed = TestData.CorruptedEssences();
        changed.Id = id;
        changed.Rule = AggregationRule.WeightedMean;
        changed.Weights.Add(new GroupWeight { ItemName = "Essence of Horror", Weight = 3 });
        service.Update(changed);

        var loaded = service.Get(id)!;
        Assert.Equal(AggregationRule.WeightedMean, loaded.Rule);
        Assert.Single(loaded.Weights);

        changed.Name = "reguläre essenzen";
        var duplicate = Assert.Throws<ValidationFailedException>(() => service.Update(changed));
        Assert.Contains("existiert bereits", duplicate.Message, StringComparison.Ordinal);

        changed.Id = 99;
        Assert.Throws<ValidationFailedException>(() => service.Update(changed));
    }

    [Fact]
    [Trait("TC", "TC-36")]
    public void ItemGroupService_GetDetail_ErwartungswertUndAufschluesselung()
    {
        var service = new ItemGroupService(_groups, _snapshots, _manual);
        var id = service.Create(TestData.CorruptedEssences());
        _snapshots.AddWithHistory(TestData.Snapshot(), Array.Empty<ProfitHistoryEntry>(), Array.Empty<GroupValueHistoryEntry>());

        var detail = service.GetDetail(id)!;

        Assert.Equal(40m, detail.CurrentValueChaos);
        Assert.Equal(2, detail.Members.Count);
        Assert.Null(service.GetDetail(99));
    }

    [Fact]
    [Trait("TC", "TC-40")]
    public async Task MarketDataService_Leagues_FehlerLiefertLeereListe_VorauswahlMitFallback()
    {
        Assert.Equal(3, (await MarketData.GetLeaguesAsync()).Count);
        Assert.Equal("Standard", MarketData.ChooseLeague(_source.Leagues, "Standard"));
        Assert.Equal("Covens", MarketData.ChooseLeague(_source.Leagues, "Unbekannt"));
        Assert.Equal("Standard", MarketData.ChooseLeague(Array.Empty<string>(), "Standard"));

        _source.Error = new MarketDataUnavailableException("offline");
        Assert.Empty(await MarketData.GetLeaguesAsync());
    }

    [Fact]
    public void ItemGroupService_OhneSnapshot_KeinWert()
    {
        var service = new ItemGroupService(_groups, _snapshots, _manual);
        service.Create(TestData.CorruptedEssences());

        Assert.Null(service.GetAllWithCurrentValue()[0].CurrentValueChaos);
    }

    [Fact]
    [Trait("TC", "TC-19")]
    public void RankingService_SortiertAbsteigendNachNettoProfit()
    {
        _groups.Add(TestData.RegularEssences());
        _groups.Add(TestData.CorruptedEssences());
        _snapshots.AddWithHistory(TestData.Snapshot(), Array.Empty<ProfitHistoryEntry>(), Array.Empty<GroupValueHistoryEntry>());
        _strategies.Add(new Strategy { Title = "Schlecht", League = "L", Positions = { TestData.Item(PositionKind.Yield, "Silver Oil", 1) } });
        _strategies.Add(TestData.EssenceStrategy(0));
        _strategies.Add(new Strategy { Title = "Mittel", League = "L", Positions = { TestData.Item(PositionKind.Yield, "Golden Oil", 5) } });

        var ranking = new RankingService(_strategies, _groups, _snapshots, _manual).GetRanking();

        Assert.Equal(new[] { "Essence Farming", "Mittel", "Schlecht" }, ranking.Select(r => r.Title));
    }

    [Fact]
    public void RankingService_OhneSnapshot_LeerePreistabelle()
    {
        _strategies.Add(TestData.EssenceStrategy(0));
        var service = new RankingService(_strategies, _groups, _snapshots, _manual);

        Assert.Equal(0m, service.GetCurrentPriceTable().DivineChaosRate);
        Assert.Equal(3, service.GetProfit(1)!.MissingPrices.Count);
        Assert.Null(service.GetProfit(99));
    }

    [Fact]
    [Trait("TC", "TC-20")]
    public async Task MarketDataService_Erfolg_SpeichertSnapshotUndHistorie()
    {
        _groups.Add(TestData.RegularEssences());
        _strategies.Add(TestData.EssenceStrategy(0));
        _source.Snapshot = TestData.Snapshot();

        var result = await MarketData.RefreshAsync(" Testleague ");

        Assert.True(result.Success);
        Assert.Equal(_clock.Now.UtcDateTime, result.DataTimestampUtc);
        var snapshot = Assert.Single(_snapshots.Snapshots);
        Assert.Equal("Testleague", snapshot.League);
        var profit = Assert.Single(_snapshots.Profits);
        Assert.Equal(1, profit.SnapshotId);
        var groupValue = Assert.Single(_snapshots.GroupValues);
        Assert.Equal(3m, groupValue.ValueChaos);
    }

    [Fact]
    [Trait("TC", "TC-21")]
    public async Task MarketDataService_ApiFehler_KeinAbsturzUndLetzterSnapshotBleibt()
    {
        _source.Snapshot = TestData.Snapshot();
        await MarketData.RefreshAsync("Testleague");
        _source.Error = new MarketDataUnavailableException("poe.ninja ist momentan überlastet (HTTP 503).");

        var result = await MarketData.RefreshAsync("Testleague");

        Assert.False(result.Success);
        Assert.Contains("HTTP 503", result.Message, StringComparison.Ordinal);
        Assert.Contains("gespeicherten Daten vom", result.Message, StringComparison.Ordinal);
        Assert.Equal(_clock.Now.UtcDateTime, result.DataTimestampUtc);
        Assert.Single(_snapshots.Snapshots);
    }

    [Fact]
    [Trait("TC", "TC-21")]
    public async Task MarketDataService_ApiFehlerOhneAltdaten_HinweisAufFehlendeDaten()
    {
        _source.Error = new MarketDataUnavailableException("poe.ninja ist nicht erreichbar.");

        var result = await MarketData.RefreshAsync("Testleague");

        Assert.False(result.Success);
        Assert.Contains("noch keine gespeicherten Marktdaten", result.Message, StringComparison.Ordinal);
        Assert.Null(result.DataTimestampUtc);
    }

    [Fact]
    [Trait("TC", "TC-22")]
    public async Task MarketDataService_LeereLeague_KeinAbruf()
    {
        var result = await MarketData.RefreshAsync("  ");

        Assert.False(result.Success);
        Assert.Equal(0, _source.Calls);
    }

    [Fact]
    public async Task HistoryService_LiefertZeitreihenAufsteigend()
    {
        _groups.Add(TestData.RegularEssences());
        _strategies.Add(TestData.EssenceStrategy(0));
        _source.Snapshot = TestData.Snapshot();
        await MarketData.RefreshAsync("L");
        _clock.Now = _clock.Now.AddHours(1);
        _source.Snapshot = TestData.Snapshot();
        await MarketData.RefreshAsync("L");

        var history = new HistoryService(_snapshots);

        Assert.Equal(2, history.GetProfitHistory(1).Count);
        Assert.True(history.GetProfitHistory(1)[0].TimestampUtc < history.GetProfitHistory(1)[1].TimestampUtc);
        Assert.Equal(2, history.GetGroupHistory(1).Count);
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, MarketData.GetLatestSnapshotTime());
    }
}
