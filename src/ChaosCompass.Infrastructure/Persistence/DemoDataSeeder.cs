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
    /// Angenommene Drop-Gewichte der fünf seltensten Standard-Öle (BUG-04).
    /// Offizielle Drop-Gewichte veröffentlicht Grinding Gear Games nicht. Laut PoE-Wiki bilden die Öle eine
    /// Stufenfolge nach Seltenheit (Clear Oil ab Monsterlevel 1 bis Golden Oil ab Level 80).
    /// Annahme: Es zählen nur die fünf wertvollsten Stufen, jede Stufe dropt halb so oft wie die nächsthäufigere.
    /// Günstigere Öle und Sonder-Öle (Prismatic, Tainted, Reflective) haben kein Gewicht und gehen nicht in den Wert ein.
    /// Die Werte lassen sich in der Detailansicht der Gruppe ändern.
    /// </summary>
    public static readonly IReadOnlyList<(string ItemName, decimal Weight)> BlightOilWeights = new[]
    {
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
            AddFearedExampleOnce(db);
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
        AddFearedExampleOnce(db);
    }

    /// <summary>
    /// Legt die Beispielstrategie "The Feared" samt eigener Startpreise genau einmal an.
    /// Wurde sie bereits eingespielt (auch wenn der Nutzer sie danach gelöscht hat), passiert nichts.
    /// Vorhandene eigene Preise mit gleichem Namen werden nicht überschrieben.
    /// </summary>
    /// <param name="db">Datenbankkontext.</param>
    /// <returns><c>true</c>, wenn die Daten eingespielt wurden.</returns>
    public static bool AddFearedExampleOnce(AppDbContext db)
    {
        const string marker = "feared-example-v1";
        if (db.SeedMarkers.Any(m => m.Name == marker))
        {
            return false;
        }

        var now = DateTime.UtcNow;
        if (!db.Strategies.Any(s => s.Title == FearedExample.Title))
        {
            db.Strategies.Add(FearedExample.CreateStrategy());
        }

        var existing = db.ManualPrices.Select(p => p.ItemName).ToList();
        db.ManualPrices.AddRange(FearedExample.CreateManualPrices(now)
            .Where(p => !existing.Contains(p.ItemName, StringComparer.OrdinalIgnoreCase)));
        db.SeedMarkers.Add(new SeedMarker { Name = marker, AppliedUtc = now });
        db.SaveChanges();
        return true;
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
