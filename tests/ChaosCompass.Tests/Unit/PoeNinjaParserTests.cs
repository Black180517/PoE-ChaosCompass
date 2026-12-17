using System.Text.Json;
using ChaosCompass.Infrastructure.PoeNinja;
using ChaosCompass.Tests.TestDoubles;

namespace ChaosCompass.Tests.Unit;

/// <summary>Unit-Tests für das API-Parsing (REQ-01, REQ-02, NFR-05).</summary>
public class PoeNinjaParserTests
{
    private const string CurrencyJson = """
        { "lines": [
            { "currencyTypeName": "Divine Orb", "chaosEquivalent": 180.5 },
            { "currencyTypeName": "Orb of Alchemy", "chaosEquivalent": 0.3 },
            { "currencyTypeName": "Kaputt" },
            { "currencyTypeName": "Negativ", "chaosEquivalent": -1 }
        ] }
        """;

    private const string ItemJson = """
        { "lines": [ { "name": "Deafening Essence of Greed", "chaosValue": 2.5, "divineValue": 0.01 } ] }
        """;

    [Fact]
    [Trait("TC", "TC-14")]
    public void ParseCurrency_LiestNamenUndChaosWert_UeberspringtUngueltigeZeilen()
    {
        var prices = PoeNinjaParser.ParseCurrency(CurrencyJson, "Currency");

        Assert.Equal(2, prices.Count);
        Assert.Equal(180.5m, prices[0].ChaosValue);
        Assert.All(prices, p => Assert.Equal("Currency", p.Category));
    }

    [Fact]
    [Trait("TC", "TC-14")]
    public void ParseItems_LiestNamenUndChaosWert()
    {
        var prices = PoeNinjaParser.ParseItems(ItemJson, "Essence");

        Assert.Single(prices);
        Assert.Equal("Deafening Essence of Greed", prices[0].ItemName);
        Assert.Equal(2.5m, prices[0].ChaosValue);
    }

    [Fact]
    [Trait("TC", "TC-15")]
    public void ExtractDivineRate_FindetDivineOrb()
    {
        Assert.Equal(180.5m, PoeNinjaParser.ExtractDivineRate(PoeNinjaParser.ParseCurrency(CurrencyJson, "Currency")));
        Assert.Equal(0m, PoeNinjaParser.ExtractDivineRate(new[] { TestData.Price("Chaos Orb", 1) }));
    }

    [Theory]
    [Trait("TC", "TC-16")]
    [InlineData("kein json")]
    [InlineData("{ }")]
    [InlineData("[]")]
    [InlineData("{ \"lines\": 5 }")]
    public void Parse_UngueltigesFormat_WirftJsonException(string json)
    {
        Assert.ThrowsAny<JsonException>(() => PoeNinjaParser.ParseItems(json, "Essence"));
    }
}
