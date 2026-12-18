using ChaosCompass.Domain.Model;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// Beispielstrategie "The Feared" aus den Daten eines Spielers (Reddit): 100 Runs in 22 Stunden.
/// Kosten: je Run ein Satz Fragmente bzw. Maps (Preise von poe.ninja). Der Spieler nutzt die normalen Versionen,
/// nur für Sirus die Uber-Version (4 × Awakening Fragment statt der vier Crests).
/// Erträge: gezählte Drops aus 100 Runs, umgerechnet auf eine Stunde.
/// Für Drops ohne poe.ninja-Preis (v. a. Uniques) werden eigene Preise als Startwerte angelegt
/// (Wert aus der Tabelle des Spielers in Divine × 250, Kurs laut Tabelle). Sie sollten selbst geprüft werden.
/// </summary>
public static class FearedExample
{
    /// <summary>Titel der Beispielstrategie.</summary>
    public const string Title = "The Feared (Spielerdaten, 100 Runs)";

    private const decimal Runs = 100m;
    private const decimal Hours = 22m;
    private const decimal ChaosPerDivine = 250m;
    private const string PriceNote = "Startwert aus der Reddit-Tabelle (The Feared, 100 Runs), bitte selbst prüfen";

    /// <summary>Fragmente und Maps, die je Run verbraucht werden: Name und Anzahl je Run.</summary>
    public static readonly IReadOnlyList<(string Name, decimal PerRun)> CostPerRun = new[]
    {
        ("Fragment of Shape", 1m), ("Fragment of Knowledge", 1m), ("Fragment of Terror", 1m), ("Fragment of Emptiness", 1m),
        ("Cortex", 1m), ("Echo of Reverence", 1m), ("Awakening Fragment", 4m),
    };

    /// <summary>Drops mit poe.ninja-Preis: Name und Anzahl in 100 Runs.</summary>
    public static readonly IReadOnlyList<(string Name, decimal Count)> PricedDrops = new[]
    {
        ("The Maven's Writ", 118m), ("Stacked Deck", 358m), ("Orb of Dominance", 17m), ("Awakener's Orb", 46m),
        ("Maven's Chisel of Avarice", 17m), ("Maven's Chisel of Procurement", 26m), ("Maven's Chisel of Divination", 20m),
        ("Maven's Chisel of Threads", 17m), ("Maven's Chisel of Proliferation", 24m),
        ("Shaper's Exalted Orb", 22m), ("Elder's Exalted Orb", 20m), ("Redeemer's Exalted Orb", 1m),
        ("Hunter's Exalted Orb", 2m), ("Warlord's Exalted Orb", 2m), ("Crusader's Exalted Orb", 1m),
        ("Valdo's Puzzle Box", 10m), ("Fragment of Emptiness", 19m), ("Fragment of Terror", 17m),
        ("Fragment of Shape", 14m), ("Fragment of Knowledge", 11m), ("Orb of Conflict", 19m),
        ("Cooldown Recovery Support", 2m), ("Congregation Support", 4m), ("Greater Multistrike Support", 1m),
        ("Voidborn Reliquary Key", 1m), ("Decaying Reliquary Key", 1m),
    };

    /// <summary>Drops ohne passenden poe.ninja-Preis: Name, Anzahl in 100 Runs, Startwert je Stück in Divine.</summary>
    public static readonly IReadOnlyList<(string Name, decimal Count, decimal Divine)> ManualDrops = new[]
    {
        ("Garb of the Ephemeral", 18m, 2m), ("Zana's Ingenuity", 21m, 8m), ("Sublime Vision", 2m, 195m),
        ("Bound By Destiny", 6m, 0.26m), ("Watcher's Eye (ilvl 87)", 37m, 6m), ("Watcher's Eye (ilvl 85)", 14m, 1.2m),
        ("Unnatural Instinct", 1m, 5m), ("Wine of the Prophet", 3m, 128m), ("Oriath's End", 11m, 2m),
        ("Bottled Faith", 7m, 22m), ("Shaper's Touch", 43m, 0.16m), ("Hand of the High Templar", 15m, 0.08m),
        ("Thread of Hope (-10 % Res)", 2m, 1m), ("Thread of Hope (Large Ring)", 1m, 3m), ("Curio of Decay", 6m, 0.08m),
        ("The Dark Monarch (Golem)", 4m, 3m), ("The Dark Monarch (Spectre)", 3m, 15m),
        ("Soul Ascension (max. Roll)", 2m, 5m), ("Soul Ascension", 7m, 0.52m), ("Dying Sun", 1m, 3m), ("Voidforge", 1m, 4m),
        ("Sonstige Währung (The Feared, 100 Runs)", 1m, 3.6m), ("Zufällige Divination Cards (The Feared, 100 Runs)", 1m, 3m),
        ("Sonstige Gems (The Feared, 100 Runs)", 1m, 1m),
    };

    /// <summary>Erzeugt die Strategie mit Mengen pro Stunde.</summary>
    /// <returns>Neue Strategie.</returns>
    public static Strategy CreateStrategy()
    {
        var strategy = new Strategy
        {
            Title = Title,
            League = "Covens",
            Source = "Reddit: Spielerauswertung von 100 Runs The Feared in 22 Std.",
        };

        foreach (var (name, perRun) in CostPerRun)
        {
            strategy.Positions.Add(Position(PositionKind.Cost, name, perRun * Runs));
        }

        foreach (var (name, count) in PricedDrops)
        {
            strategy.Positions.Add(Position(PositionKind.Yield, name, count));
        }

        foreach (var (name, count, _) in ManualDrops)
        {
            strategy.Positions.Add(Position(PositionKind.Yield, name, count));
        }

        return strategy;
    }

    /// <summary>Erzeugt die eigenen Preise als Startwerte.</summary>
    /// <param name="nowUtc">Zeitpunkt für das Änderungsdatum.</param>
    /// <returns>Eigene Preise in Chaos.</returns>
    public static IEnumerable<ManualPrice> CreateManualPrices(DateTime nowUtc) =>
        ManualDrops.Select(d => new ManualPrice
        {
            ItemName = d.Name,
            ChaosValue = d.Divine * ChaosPerDivine,
            Note = PriceNote,
            UpdatedUtc = nowUtc,
        });

    private static StrategyPosition Position(PositionKind kind, string name, decimal countIn100Runs) => new()
    {
        Kind = kind,
        ReferenceType = ReferenceType.Item,
        ReferenceName = name,
        QuantityPerHour = Math.Round(countIn100Runs / Hours, 4),
    };
}
