using ChaosCompass.Domain.Calculation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für die zentrale Profitformel (REQ-06, AC-05.1, AC-05.2).</summary>
public class ProfitCalculatorTests
{
    private static PriceTable Prices(decimal divineRate = 200m) =>
        PriceTable.Build(TestData.Snapshot(divineRate), new[] { TestData.RegularEssences(), TestData.CorruptedEssences() });

    [Fact]
    [Trait("TC", "TC-09")]
    public void Calculate_BruttoKostenNetto()
    {
        // Ertrag: 40 × 3 + 2 × 40 = 200; Kosten: 50 × 1 = 50
        var result = ProfitCalculator.Calculate(TestData.EssenceStrategy(), Prices());

        Assert.Equal(200m, result.GrossChaos);
        Assert.Equal(50m, result.CostChaos);
        Assert.Equal(150m, result.NetChaos);
        Assert.Empty(result.MissingPrices);
    }

    [Fact]
    [Trait("TC", "TC-10")]
    public void Calculate_UmrechnungInDivine()
    {
        var result = ProfitCalculator.Calculate(TestData.EssenceStrategy(), Prices(divineRate: 300m));

        Assert.Equal(0.5m, result.NetDivine);
    }

    [Fact]
    [Trait("TC", "TC-10")]
    public void Calculate_OhneDivineKurs_DivineIstNull()
    {
        var result = ProfitCalculator.Calculate(TestData.EssenceStrategy(), Prices(divineRate: 0m));

        Assert.Equal(0m, result.NetDivine);
        Assert.Equal(150m, result.NetChaos);
    }

    [Fact]
    [Trait("TC", "TC-11")]
    public void Calculate_AnteileJeErtragsposition()
    {
        var result = ProfitCalculator.Calculate(TestData.EssenceStrategy(), Prices());

        Assert.Equal(60m, result.YieldShareByReference["Gruppe: Reguläre Essenzen"]);
        Assert.Equal(40m, result.YieldShareByReference["Gruppe: Korrupte Essenzen"]);
    }

    [Fact]
    [Trait("TC", "TC-12")]
    public void Calculate_FehlenderPreis_ZaehltAlsNullUndWirdGemeldet()
    {
        var s = TestData.EssenceStrategy();
        s.Positions.Add(TestData.Item(PositionKind.Yield, "Mirror of Kalandra", 1));

        var result = ProfitCalculator.Calculate(s, Prices());

        Assert.Equal(150m, result.NetChaos);
        Assert.Contains("Mirror of Kalandra", result.MissingPrices);
    }

    [Fact]
    public void Calculate_NegativerProfit_WennKostenUeberwiegen()
    {
        var s = new Strategy
        {
            Title = "Verlust",
            League = "L",
            Positions = { TestData.Item(PositionKind.Cost, "Divine Orb", 1), TestData.Item(PositionKind.Yield, "Silver Oil", 10) },
        };

        var result = ProfitCalculator.Calculate(s, Prices());

        Assert.Equal(-180m, result.NetChaos);
    }

    [Fact]
    public void Calculate_KeinErtrag_AnteileSindNull()
    {
        var s = new Strategy { Title = "Nur Kosten", League = "L", Positions = { TestData.Item(PositionKind.Yield, "Unbekannt", 1) } };

        var result = ProfitCalculator.Calculate(s, Prices());

        Assert.Equal(0m, result.YieldShareByReference["Unbekannt"]);
    }

    [Fact]
    public void Calculate_LeerePreistabelle_AllesFehlt()
    {
        var result = ProfitCalculator.Calculate(TestData.EssenceStrategy(), PriceTable.Empty);

        Assert.Equal(3, result.MissingPrices.Count);
        Assert.Equal(0m, result.NetChaos);
    }
}
