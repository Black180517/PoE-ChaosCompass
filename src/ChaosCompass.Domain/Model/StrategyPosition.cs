namespace ChaosCompass.Domain.Model;

/// <summary>
/// Kosten- oder Ertragsposition einer Strategie mit Menge pro Stunde (REQ-05).
/// </summary>
public class StrategyPosition
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Kosten oder Ertrag.</summary>
    public PositionKind Kind { get; set; }

    /// <summary>Einzel-Item oder Gruppe.</summary>
    public ReferenceType ReferenceType { get; set; }

    /// <summary>Item-Name bzw. Gruppenname, auf den verwiesen wird.</summary>
    public string ReferenceName { get; set; } = string.Empty;

    /// <summary>Menge pro Stunde (darf nicht negativ sein).</summary>
    public decimal QuantityPerHour { get; set; }

    /// <summary>Eindeutiger Schlüssel für Preis-Nachschlagen und Anzeige, z. B. "Gruppe: Essenzen".</summary>
    public string DisplayKey => ReferenceType == ReferenceType.Group ? $"Gruppe: {ReferenceName}" : ReferenceName;
}
