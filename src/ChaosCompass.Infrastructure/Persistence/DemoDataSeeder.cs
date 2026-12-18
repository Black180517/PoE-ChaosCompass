using ChaosCompass.Domain.Model;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// Legt beim ersten Start Standard-Item-Gruppen und eine Beispielstrategie an, damit die Anwendung sofort bedienbar ist.
/// </summary>
public static class DemoDataSeeder
{
    /// <summary>Name der Standardgruppe für Blight Oils.</summary>
    public const string BlightOilsGroupName = "Blight Oils";

    /// <summary>
    /// Angenommene Drop-Gewichte der 13 Standard-Öle (BUG-04).
    /// Offizielle Drop-Gewichte veröffentlicht Grinding Gear Games nicht. Laut PoE-Wiki bilden die Öle eine
    /// Stufenfolge nach Seltenheit (Clear Oil ab Monsterlevel 1 bis Golden Oil ab Level 80). Angenommen wird,
    /// dass sich die Häufigkeit je Stufe halbiert. Die Werte lassen sich in der Detailansicht der Gruppe ändern.
    /// Sonder-Öle (Prismatic, Tainted, Reflective) haben kein Gewicht und gehen daher nicht in den Wert ein.
    /// </summary>
    public static readonly IReadOnlyList<(string ItemName, decimal Weight)> BlightOilWeights = new[]
    {
        ("Clear Oil", 4096m),
        ("Sepia Oil", 2048m),
        ("Amber Oil", 1024m),
        ("Verdant Oil", 512m),
        ("Teal Oil", 256m),
        ("Azure Oil", 128m),
        ("Indigo Oil", 64m),
        ("Violet Oil", 32m),
        ("Crimson Oil", 16m),
        ("Black Oil", 8m),
        ("Opalescent Oil", 4m),
        ("Silver Oil", 2m),
        ("Golden Oil", 1m),
    };

    /// <summary>
    /// Füllt eine leere Datenbank mit Startdaten. Bereits vorhandene Daten werden nicht verändert,
    /// mit Ausnahme der einmaligen Korrektur aus <see cref="FixBlightOils"/>.
    /// </summary>
    /// <param name="db">Datenbankkontext.</param>
    public static void Seed(AppDbContext db)
    {
        if (db.ItemGroups.Any() || db.Strategies.Any())
        {
            FixBlightOils(db);
            return;
        }

        db.ItemGroups.AddRange(
            new ItemGroup { Name = "Reguläre Essenzen", Category = "Essence", NamePattern = "^(?!.*(Horror|Hysteria|Insanity|Delirium)).*Essence of", Rule = AggregationRule.Mean },
            new ItemGroup { Name = "Korrupte Essenzen", Category = "Essence", NamePattern = "Essence of (Horror|Hysteria|Insanity|Delirium)", Rule = AggregationRule.Mean },
            CreateBlightOils(),
            new ItemGroup { Name = "Harvest Lifeforce", Category = "Currency", NamePattern = "Lifeforce", Rule = AggregationRule.Mean });

        db.Strategies.Add(new Strategy
        {
            Title = "Beispiel: Essence-Farming",
            League = "Standard",
            Source = "Beispieldaten – Mengen bitte an eigene Werte anpassen",
            Positions =
            {
                new StrategyPosition { Kind = PositionKind.Cost, ReferenceType = ReferenceType.Item, ReferenceName = "Chaos Orb", QuantityPerHour = 60 },
                new StrategyPosition { Kind = PositionKind.Yield, ReferenceType = ReferenceType.Group, ReferenceName = "Reguläre Essenzen", QuantityPerHour = 40 },
                new StrategyPosition { Kind = PositionKind.Yield, ReferenceType = ReferenceType.Group, ReferenceName = "Korrupte Essenzen", QuantityPerHour = 2 },
            },
        });

        db.SaveChanges();
    }

    /// <summary>
    /// Korrigiert die Blight-Oils-Gruppe aus Datenbanken, die vor BUG-04 angelegt wurden
    /// (Regel Mittelwert, keine Gewichte). Eine vom Nutzer bereits angepasste Gruppe bleibt unverändert.
    /// </summary>
    /// <param name="db">Datenbankkontext.</param>
    /// <returns><c>true</c>, wenn die Gruppe korrigiert wurde.</returns>
    public static bool FixBlightOils(AppDbContext db)
    {
        var group = db.ItemGroups
            .Where(g => g.Name == BlightOilsGroupName && g.Rule == AggregationRule.Mean && !g.Weights.Any())
            .FirstOrDefault();
        if (group is null)
        {
            return false;
        }

        group.Rule = AggregationRule.WeightedMean;
        group.Weights = CreateBlightOils().Weights;
        db.SaveChanges();
        return true;
    }

    private static ItemGroup CreateBlightOils() => new()
    {
        Name = BlightOilsGroupName,
        Category = "Oil",
        NamePattern = string.Empty,
        Rule = AggregationRule.WeightedMean,
        Weights = BlightOilWeights.Select(w => new GroupWeight { ItemName = w.ItemName, Weight = w.Weight }).ToList(),
    };
}
