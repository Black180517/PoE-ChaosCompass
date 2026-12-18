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

    private const string ExchangeJson = """
        {
          "core": { "primary": "chaos", "secondary": "divine", "rates": { "divine": 0.004 } },
          "items": [
            { "id": "deafening-essence-of-greed", "name": "Deafening Essence of Greed" },
            { "id": "ohne-preis", "name": "Ohne Preis" }
          ],
          "lines": [
            { "id": "deafening-essence-of-greed", "primaryValue": 7.5 },
            { "id": "unbekannte-id", "primaryValue": 3 },
            { "id": "ohne-preis" }
          ]
        }
        """;

    private const string DivinePrimaryJson = """
        { "core": { "primary": "divine", "rates": { "chaos": 250 } },
          "items": [ { "id": "x", "name": "Teures Item" } ],
          "lines": [ { "id": "x", "primaryValue": 2 } ] }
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
    public void ParseExchange_VerbindetNamenUndPreise_UeberspringtUnvollstaendigeZeilen()
    {
        var prices = PoeNinjaParser.ParseExchange(ExchangeJson, "Essence");

        var price = Assert.Single(prices);
        Assert.Equal("Deafening Essence of Greed", price.ItemName);
        Assert.Equal(7.5m, price.ChaosValue);
        Assert.Equal("Essence", price.Category);
    }

    [Fact]
    [Trait("TC", "TC-14")]
    public void ParseExchange_PrimaerwaehrungDivine_WirdInChaosUmgerechnet()
    {
        var price = Assert.Single(PoeNinjaParser.ParseExchange(DivinePrimaryJson, "Currency"));

        Assert.Equal(500m, price.ChaosValue);
    }

    [Fact]
    [Trait("TC", "TC-16")]
    public void ParseExchange_PrimaerwaehrungOhneKurs_WirftJsonException()
    {
        const string json = """{ "core": { "primary": "exalted", "rates": {} }, "items": [], "lines": [] }""";

        Assert.ThrowsAny<JsonException>(() => PoeNinjaParser.ParseExchange(json, "Currency"));
    }

    [Fact]
    [Trait("TC", "TC-39")]
    public void ParseLeagues_LiestNamen_EntferntDuplikate()
    {
        var leagues = PoeNinjaParser.ParseLeagues(
            """[ { "id": "Covens", "name": "Covens" }, { "id": "Standard" }, { "name": "covens" }, { "x": 1 } ]""");

        Assert.Equal(new[] { "Covens", "Standard" }, leagues);
        Assert.Throws<System.Text.Json.JsonException>(() => PoeNinjaParser.ParseLeagues("""{ "leagues": [] }"""));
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
    [InlineData("{ \"lines\": [] }")]
    public void Parse_UngueltigesFormat_WirftJsonException(string json)
    {
        Assert.ThrowsAny<JsonException>(() => PoeNinjaParser.ParseExchange(json, "Essence"));
    }
}
