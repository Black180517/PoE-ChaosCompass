using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für die Berechnung von Gruppenwerten (REQ-04, AC-02.2).</summary>
public class AggregationTests
{
    private static readonly IReadOnlyList<GroupWeight> s_noWeights = Array.Empty<GroupWeight>();

    [Fact]
    [Trait("TC", "TC-06")]
    public void Mean_BerechnetArithmetischesMittel()
    {
        var items = new[] { TestData.Price("A", 2), TestData.Price("B", 4), TestData.Price("C", 9) };

        Assert.Equal(5m, new MeanAggregation().Aggregate(items, s_noWeights));
    }

    [Fact]
    [Trait("TC", "TC-06")]
    public void Mean_KeineItems_Null()
    {
        Assert.Null(new MeanAggregation().Aggregate(Array.Empty<MarketPrice>(), s_noWeights));
    }

    [Fact]
    [Trait("TC", "TC-07")]
    public void WeightedMean_BerechnetGewichtetenDurchschnitt()
    {
        var items = new[] { TestData.Price("Golden Oil", 10, "Oil"), TestData.Price("Silver Oil", 2, "Oil") };
        var weights = new[]
        {
            new GroupWeight { ItemName = "golden oil", Weight = 1 },
            new GroupWeight { ItemName = "Silver Oil", Weight = 3 },
        };

        // (10*1 + 2*3) / 4 = 4
        Assert.Equal(4m, new WeightedMeanAggregation().Aggregate(items, weights));
    }

    [Fact]
    [Trait("TC", "TC-07")]
    public void WeightedMean_OhneGewichte_FaelltAufMittelwertZurueck()
    {
        var items = new[] { TestData.Price("A", 10), TestData.Price("B", 2) };

        Assert.Equal(6m, new WeightedMeanAggregation().Aggregate(items, s_noWeights));
    }

    [Fact]
    public void WeightedMean_ItemOhneGewicht_WirdIgnoriert()
    {
        var items = new[] { TestData.Price("A", 10), TestData.Price("B", 1000) };
        var weights = new[] { new GroupWeight { ItemName = "A", Weight = 2 } };

        Assert.Equal(10m, new WeightedMeanAggregation().Aggregate(items, weights));
    }

    [Fact]
    public void WeightedMean_KeineItems_Null()
    {
        Assert.Null(new WeightedMeanAggregation().Aggregate(Array.Empty<MarketPrice>(), s_noWeights));
    }

    [Fact]
    public void Factory_LiefertPassendeStrategie()
    {
        Assert.IsType<MeanAggregation>(AggregationStrategyFactory.Create(AggregationRule.Mean));
        Assert.IsType<WeightedMeanAggregation>(AggregationStrategyFactory.Create(AggregationRule.WeightedMean));
        Assert.Throws<ArgumentOutOfRangeException>(() => AggregationStrategyFactory.Create((AggregationRule)99));
    }

    [Fact]
    [Trait("TC", "TC-08")]
    public void GroupValueAggregator_FiltertUndAggregiert()
    {
        var snapshot = TestData.Snapshot();

        Assert.Equal(3m, GroupValueAggregator.Calculate(TestData.RegularEssences(), snapshot.Prices));
        Assert.Equal(40m, GroupValueAggregator.Calculate(TestData.CorruptedEssences(), snapshot.Prices));
    }
}
