using ChaosCompass.Domain.Model;

namespace ChaosCompass.Tests.TestDoubles;

/// <summary>Testdaten-Fabrik für wiederkehrende Objekte.</summary>
public static class TestData
{
    public static MarketPrice Price(string name, decimal chaos, string category = "Essence") =>
        new() { ItemName = name, Category = category, ChaosValue = chaos };

    public static StrategyPosition Item(PositionKind kind, string name, decimal qty) =>
        new() { Kind = kind, ReferenceType = ReferenceType.Item, ReferenceName = name, QuantityPerHour = qty };

    public static StrategyPosition Group(PositionKind kind, string name, decimal qty) =>
        new() { Kind = kind, ReferenceType = ReferenceType.Group, ReferenceName = name, QuantityPerHour = qty };

    /// <summary>Snapshot mit Divine-Kurs 200 und einigen Essenzen und Ölen.</summary>
    public static MarketSnapshot Snapshot(decimal divineRate = 200m) => new()
    {
        League = "Testleague",
        DivineChaosRate = divineRate,
        Prices =
        {
            Price("Chaos Orb", 1, "Currency"),
            Price("Divine Orb", divineRate, "Currency"),
            Price("Deafening Essence of Greed", 2),
            Price("Deafening Essence of Zeal", 4),
            Price("Essence of Horror", 30),
            Price("Essence of Delirium", 50),
            Price("Golden Oil", 10, "Oil"),
            Price("Silver Oil", 2, "Oil"),
        },
    };

    public static ItemGroup RegularEssences() => new()
    {
        Name = "Reguläre Essenzen",
        Category = "Essence",
        NamePattern = "^(?!.*(Horror|Hysteria|Insanity|Delirium)).*Essence of",
        Rule = AggregationRule.Mean,
    };

    public static ItemGroup CorruptedEssences() => new()
    {
        Name = "Korrupte Essenzen",
        Category = "Essence",
        NamePattern = "Essence of (Horror|Hysteria|Insanity|Delirium)",
        Rule = AggregationRule.Mean,
    };

    public static Strategy EssenceStrategy(int id = 1) => new()
    {
        Id = id,
        Title = "Essence Farming",
        League = "Testleague",
        Positions =
        {
            Item(PositionKind.Cost, "Chaos Orb", 50),
            Group(PositionKind.Yield, "Reguläre Essenzen", 40),
            Group(PositionKind.Yield, "Korrupte Essenzen", 2),
        },
    };
}
