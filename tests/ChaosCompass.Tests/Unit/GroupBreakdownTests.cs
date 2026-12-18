using ChaosCompass.Application.Services;
using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests der Gruppen-Aufschlüsselung mit Drop-Chance und Erwartungswert (REQ-03, REQ-04).</summary>
public class GroupBreakdownTests
{
    private static ItemGroup Oils(params (string Name, decimal Weight)[] weights) => new()
    {
        Name = "Oils",
        Category = "Oil",
        Rule = AggregationRule.WeightedMean,
        Weights = weights.Select(w => new GroupWeight { ItemName = w.Name, Weight = w.Weight }).ToList(),
    };

    [Fact]
    [Trait("TC", "TC-31")]
    public void Mittelwert_GleicheDropChance_SummeIstGruppenwert()
    {
        var group = TestData.CorruptedEssences();
        var prices = TestData.Snapshot().Prices;

        var shares = GroupBreakdown.Calculate(group, prices);

        Assert.Equal(2, shares.Count);
        Assert.All(shares, s => Assert.Equal(50m, s.DropChancePercent));
        Assert.Equal("Essence of Delirium", shares[0].ItemName);
        Assert.Equal(GroupValueAggregator.Calculate(group, prices), shares.Sum(s => s.ContributionChaos));
    }

    [Fact]
    [Trait("TC", "TC-32")]
    public void GewichteterDurchschnitt_DropChanceNachGewicht_SummeIstGruppenwert()
    {
        // Silver Oil (2 c) dropt 3-mal so oft wie Golden Oil (10 c): (3*2 + 1*10) / 4 = 4 c
        var group = Oils(("Silver Oil", 3), ("Golden Oil", 1));
        var prices = TestData.Snapshot().Prices;

        var shares = GroupBreakdown.Calculate(group, prices);

        var silver = shares.Single(s => s.ItemName == "Silver Oil");
        Assert.Equal(75m, silver.DropChancePercent);
        Assert.Equal(3m, silver.Weight);
        Assert.Equal(4m, shares.Sum(s => s.ContributionChaos));
        Assert.Equal(GroupValueAggregator.Calculate(group, prices), shares.Sum(s => s.ContributionChaos));
    }

    [Fact]
    [Trait("TC", "TC-33")]
    public void GewichteterDurchschnitt_ItemOhneGewicht_HatNullProzent_OhneGewichteGleichverteilt()
    {
        var prices = TestData.Snapshot().Prices;

        var partial = GroupBreakdown.Calculate(Oils(("Golden Oil", 5)), prices);
        Assert.Equal(0m, partial.Single(s => s.ItemName == "Silver Oil").DropChancePercent);
        Assert.Null(partial.Single(s => s.ItemName == "Silver Oil").Weight);
        Assert.Equal(100m, partial.Single(s => s.ItemName == "Golden Oil").DropChancePercent);

        var none = GroupBreakdown.Calculate(Oils(), prices);
        Assert.All(none, s => Assert.Equal(50m, s.DropChancePercent));

        Assert.Empty(GroupBreakdown.Calculate(Oils(), Array.Empty<MarketPrice>()));
    }

    [Fact]
    [Trait("TC", "TC-34")]
    public void GewichtText_ParseUndFormat()
    {
        var errors = new List<string>();

        var weights = GroupWeightText.Parse("Golden Oil=1\n Silver Oil = 2,5 \n\nkaputt\n=3", errors);

        Assert.Equal(2, weights.Count);
        Assert.Equal(2.5m, weights[1].Weight);
        Assert.Equal(2, errors.Count);
        Assert.Equal("Golden Oil=1\nSilver Oil=2.5", GroupWeightText.Format(weights));
    }
}
