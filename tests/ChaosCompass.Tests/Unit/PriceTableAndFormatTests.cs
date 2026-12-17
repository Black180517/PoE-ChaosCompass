using ChaosCompass.Domain.Calculation;
using ChaosCompass.Domain.Model;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für Preistabelle und Rundung (REQ-06, NFR-04).</summary>
public class PriceTableAndFormatTests
{
    [Fact]
    [Trait("TC", "TC-30")]
    public void Build_ItemsUndGruppenNachschlagbar_OhneGrossKlein()
    {
        var table = PriceTable.Build(TestData.Snapshot(), new[] { TestData.RegularEssences() });

        Assert.True(table.TryGetValue(TestData.Item(PositionKind.Yield, "golden oil", 1), out var oil));
        Assert.Equal(10m, oil);
        Assert.Equal(3m, table.GetGroupValue("Reguläre Essenzen"));
        Assert.Null(table.GetGroupValue("Unbekannt"));
        Assert.Contains("Silver Oil", table.ItemNames);
        Assert.Equal(200m, table.DivineChaosRate);
    }

    [Fact]
    public void Build_GruppeOhnePassendeItems_HatKeinenWert()
    {
        var group = new ItemGroup { Name = "Leer", Category = "Fossil" };

        var table = PriceTable.Build(TestData.Snapshot(), new[] { group });

        Assert.False(table.TryGetValue(TestData.Group(PositionKind.Yield, "Leer", 1), out _));
    }

    [Fact]
    public void Build_DoppelteItemNamen_ErsterEintragGewinnt()
    {
        var snapshot = new MarketSnapshot { Prices = { TestData.Price("X", 1), TestData.Price("X", 99, "Other") } };

        PriceTable.Build(snapshot, Array.Empty<ItemGroup>()).TryGetValue(TestData.Item(PositionKind.Yield, "X", 1), out var v);

        Assert.Equal(1m, v);
    }

    [Theory]
    [Trait("TC", "TC-13")]
    [InlineData("1234.56", "1.234,6")]
    [InlineData("0.05", "0,1")]
    [InlineData("-2.25", "-2,3")]
    [InlineData("7", "7,0")]
    public void Format_EineNachkommastelle(string input, string expected)
    {
        Assert.Equal(expected, CurrencyFormat.Format(decimal.Parse(input, System.Globalization.CultureInfo.InvariantCulture)));
    }
}
