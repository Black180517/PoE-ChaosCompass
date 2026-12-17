namespace ChaosCompass.Domain.Model;

/// <summary>
/// Historisierter Profit einer Strategie zu einem Snapshot (AC-06.1, REQ-08).
/// </summary>
public class ProfitHistoryEntry
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Snapshot, aus dem der Wert berechnet wurde.</summary>
    public int SnapshotId { get; set; }

    /// <summary>Strategie, zu der der Wert gehört.</summary>
    public int StrategyId { get; set; }

    /// <summary>Zeitpunkt des Snapshots in UTC.</summary>
    public DateTime TimestampUtc { get; set; }

    /// <summary>Netto-Profit pro Stunde in Chaos Orbs.</summary>
    public decimal NetChaos { get; set; }

    /// <summary>Netto-Profit pro Stunde in Divine Orbs.</summary>
    public decimal NetDivine { get; set; }
}
