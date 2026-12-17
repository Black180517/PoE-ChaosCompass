namespace ChaosCompass.Domain.Model;

/// <summary>
/// Historisierter Wert einer Item-Gruppe zu einem Snapshot (AC-06.1, REQ-08).
/// </summary>
public class GroupValueHistoryEntry
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Snapshot, aus dem der Wert berechnet wurde.</summary>
    public int SnapshotId { get; set; }

    /// <summary>Item-Gruppe, zu der der Wert gehört.</summary>
    public int ItemGroupId { get; set; }

    /// <summary>Zeitpunkt des Snapshots in UTC.</summary>
    public DateTime TimestampUtc { get; set; }

    /// <summary>Gruppenwert in Chaos Orbs.</summary>
    public decimal ValueChaos { get; set; }
}
