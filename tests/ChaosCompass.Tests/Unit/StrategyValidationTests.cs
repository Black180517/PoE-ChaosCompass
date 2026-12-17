using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für die Validierung von Strategien (REQ-05, AC-03.2).</summary>
public class StrategyValidationTests
{
    [Fact]
    [Trait("TC", "TC-01")]
    public void Validate_GueltigeStrategie_KeineFehler()
    {
        Assert.Empty(TestData.EssenceStrategy().Validate());
    }

    [Theory]
    [Trait("TC", "TC-02")]
    [InlineData("", "Testleague", "Titel")]
    [InlineData("   ", "Testleague", "Titel")]
    [InlineData("Titel", "", "League")]
    public void Validate_PflichtfeldFehlt_Fehlermeldung(string title, string league, string expectedWord)
    {
        var s = new Strategy { Title = title, League = league };

        var errors = s.Validate();

        Assert.Contains(errors, e => e.Contains(expectedWord, StringComparison.Ordinal));
    }

    [Fact]
    [Trait("TC", "TC-03")]
    public void Validate_NegativeMenge_Fehlermeldung()
    {
        var s = TestData.EssenceStrategy();
        s.Positions[0].QuantityPerHour = -1;

        Assert.Contains(s.Validate(), e => e.Contains("negativ", StringComparison.Ordinal));
    }

    [Fact]
    [Trait("TC", "TC-03")]
    public void Validate_MengeNull_IstErlaubt()
    {
        var s = TestData.EssenceStrategy();
        s.Positions[0].QuantityPerHour = 0;

        Assert.Empty(s.Validate());
    }

    [Fact]
    public void Validate_PositionOhneName_Fehlermeldung()
    {
        var s = TestData.EssenceStrategy();
        s.Positions.Add(TestData.Item(PositionKind.Yield, "", 1));

        Assert.Single(s.Validate());
    }

    [Fact]
    public void CostsUndYields_TrennenPositionenNachArt()
    {
        var s = TestData.EssenceStrategy();

        Assert.Single(s.Costs);
        Assert.Equal(2, s.Yields.Count());
    }

    [Fact]
    public void DisplayKey_UnterscheidetItemUndGruppe()
    {
        Assert.Equal("Chaos Orb", TestData.Item(PositionKind.Cost, "Chaos Orb", 1).DisplayKey);
        Assert.Equal("Gruppe: Oils", TestData.Group(PositionKind.Cost, "Oils", 1).DisplayKey);
    }
}
