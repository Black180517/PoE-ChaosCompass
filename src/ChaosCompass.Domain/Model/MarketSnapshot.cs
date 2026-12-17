namespace ChaosCompass.Domain.Model;

/// <summary>
/// Vollständiger Marktdaten-Abruf einer League zu einem Zeitpunkt (REQ-01, REQ-02, REQ-08).
/// </summary>
public class MarketSnapshot
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>League, für die die Preise gelten.</summary>
    public string League { get; set; } = string.Empty;

    /// <summary>Zeitpunkt des Abrufs in UTC.</summary>
    public DateTime TimestampUtc { get; set; }

    /// <summary>Wert eines Divine Orbs in Chaos Orbs (REQ-02).</summary>
    public decimal DivineChaosRate { get; set; }

    /// <summary>Alle Item-Preise dieses Snapshots.</summary>
    public List<MarketPrice> Prices { get; set; } = new();
}
