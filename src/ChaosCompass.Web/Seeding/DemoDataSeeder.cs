using ChaosCompass.Domain.Model;
using ChaosCompass.Infrastructure.Persistence;

namespace ChaosCompass.Web.Seeding;

/// <summary>
/// Legt beim ersten Start Standard-Item-Gruppen und eine Beispielstrategie an, damit die Anwendung sofort bedienbar ist.
/// </summary>
public static class DemoDataSeeder
{
    /// <summary>
    /// Füllt eine leere Datenbank mit Startdaten. Bereits vorhandene Daten werden nicht verändert.
    /// </summary>
    /// <param name="db">Datenbankkontext.</param>
    public static void Seed(AppDbContext db)
    {
        if (db.ItemGroups.Any() || db.Strategies.Any())
        {
            return;
        }

        db.ItemGroups.AddRange(
            new ItemGroup { Name = "Reguläre Essenzen", Category = "Essence", NamePattern = "^(?!.*(Horror|Hysteria|Insanity|Delirium)).*Essence of", Rule = AggregationRule.Mean },
            new ItemGroup { Name = "Korrupte Essenzen", Category = "Essence", NamePattern = "Essence of (Horror|Hysteria|Insanity|Delirium)", Rule = AggregationRule.Mean },
            new ItemGroup { Name = "Blight Oils", Category = "Oil", NamePattern = string.Empty, Rule = AggregationRule.Mean },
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
}
