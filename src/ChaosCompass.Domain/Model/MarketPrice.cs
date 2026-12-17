namespace ChaosCompass.Domain.Model;

/// <summary>
/// Marktpreis eines einzelnen Items aus einem Snapshot (REQ-01).
/// </summary>
public class MarketPrice
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Name des Items, wie ihn poe.ninja liefert (z. B. "Deafening Essence of Greed").</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>API-Kategorie, z. B. "Essence", "Oil" oder "Currency".</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Wert des Items in Chaos Orbs.</summary>
    public decimal ChaosValue { get; set; }
}
