using ChaosCompass.Application.Services;
using ChaosCompass.Domain.Calculation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für eigene Preise (Items ohne poe.ninja-Preis).</summary>
public class ManualPriceTests
{
    private readonly InMemoryManualPriceRepository _repo = new();
    private readonly FixedTimeProvider _clock = new();

    [Theory]
    [Trait("TC", "TC-42")]
    [InlineData("", "Manuell", 1, 1)]
    [InlineData("Watcher's Eye", "", 1, 1)]
    [InlineData("Watcher's Eye", "Manuell", -1, 1)]
    [InlineData("Watcher's Eye", "Manuell", 0, 0)]
    public void Validate_PflichtfelderUndKeineNegativenPreise(string name, string category, decimal value, int expectedErrors)
    {
        var price = new ManualPrice { ItemName = name, Category = category, ChaosValue = value };

        Assert.Equal(expectedErrors, price.Validate().Count);
    }

    [Fact]
    [Trait("TC", "TC-43")]
    public void PriceTable_EigenerPreisErsetztMarktpreis_UndZaehltInGruppen()
    {
        var manual = new[]
        {
            new ManualPrice { ItemName = "golden oil", Category = "Oil", ChaosValue = 20 },
            new ManualPrice { ItemName = "Watcher's Eye", ChaosValue = 5000 },
        };
        var oils = new ItemGroup { Name = "Oils", Category = "Oil" };
        var uniques = new ItemGroup { Name = "Uniques", Category = ManualPrice.DefaultCategory };

        var table = PriceTable.Build(TestData.Snapshot(), new[] { oils, uniques }, manual);

        Assert.True(table.TryGetValue(TestData.Item(PositionKind.Yield, "Golden Oil", 1), out var golden));
        Assert.Equal(20m, golden);
        Assert.True(table.TryGetValue(TestData.Item(PositionKind.Yield, "Watcher's Eye", 1), out var eye));
        Assert.Equal(5000m, eye);
        Assert.Equal(11m, table.GetGroupValue("Oils")); // (20 + 2) / 2, der alte Golden-Oil-Preis zählt nicht mehr
        Assert.Equal(5000m, table.GetGroupValue("Uniques"));
    }

    [Fact]
    [Trait("TC", "TC-44")]
    public void Service_SpeichertUeberschreibtUndLoescht()
    {
        var service = new ManualPriceService(_repo, _clock);

        service.Save(new ManualPrice { ItemName = " Watcher's Eye ", ChaosValue = 4000, Note = "  " });
        service.Save(new ManualPrice { ItemName = "watcher's eye", ChaosValue = 5000, Note = "Trade 18.12." });

        var price = Assert.Single(service.GetAll());
        Assert.Equal(5000m, price.ChaosValue);
        Assert.Equal("Trade 18.12.", price.Note);
        Assert.Equal(_clock.Now.UtcDateTime, price.UpdatedUtc);
        Assert.Throws<ValidationFailedException>(() => service.Save(new ManualPrice { ItemName = "X", ChaosValue = -1 }));

        service.Delete(price.Id);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    [Trait("TC", "TC-47")]
    public void Ranking_FunktioniertAuchNurMitEigenenPreisen()
    {
        var strategies = new InMemoryStrategyRepository();
        var strategy = TestData.EssenceStrategy(0);
        strategy.Positions.Clear();
        strategy.Positions.Add(TestData.Item(PositionKind.Yield, "Watcher's Eye", 0.5m));
        strategies.Add(strategy);
        _repo.Upsert(new ManualPrice { ItemName = "Watcher's Eye", ChaosValue = 1000 });

        var ranking = new RankingService(strategies, new InMemoryItemGroupRepository(), new InMemorySnapshotRepository(), _repo).GetRanking();

        Assert.Equal(500m, Assert.Single(ranking).NetChaos);
    }
}
