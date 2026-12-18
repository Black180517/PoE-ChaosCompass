namespace ChaosCompass.Domain.Model;

/// <summary>
/// Vom Nutzer selbst recherchierter Preis für ein Item, das poe.ninja nicht oder nicht passend bewertet
/// (z. B. unidentifizierte Uniques). Eigene Preise haben Vorrang vor poe.ninja-Preisen.
/// </summary>
public class ManualPrice
{
    /// <summary>Kategorie, die eigene Preise standardmäßig erhalten (für Item-Gruppen nutzbar).</summary>
    public const string DefaultCategory = "Manuell";

    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Name des Items, genau wie in Strategien und Gruppen verwendet.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Kategorie für Item-Gruppen; Standard "Manuell".</summary>
    public string Category { get; set; } = DefaultCategory;

    /// <summary>Wert in Chaos Orbs.</summary>
    public decimal ChaosValue { get; set; }

    /// <summary>Optionale Notiz, z. B. Quelle und Datum der Recherche.</summary>
    public string? Note { get; set; }

    /// <summary>Zeitpunkt der letzten Änderung (UTC).</summary>
    public DateTime UpdatedUtc { get; set; }

    /// <summary>Wandelt den eigenen Preis in einen Marktpreis um.</summary>
    /// <returns>Marktpreis mit Name, Kategorie und Wert.</returns>
    public MarketPrice ToMarketPrice() => new() { ItemName = ItemName, Category = Category, ChaosValue = ChaosValue };

    /// <summary>Prüft Pflichtfelder und Wertebereich.</summary>
    /// <returns>Fehlermeldungen; leer, wenn gültig.</returns>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(ItemName))
        {
            errors.Add("Der Item-Name ist ein Pflichtfeld.");
        }

        if (string.IsNullOrWhiteSpace(Category))
        {
            errors.Add("Die Kategorie ist ein Pflichtfeld.");
        }

        if (ChaosValue < 0)
        {
            errors.Add("Der Preis darf nicht negativ sein.");
        }

        return errors;
    }
}
