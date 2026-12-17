using System.Text.RegularExpressions;

namespace ChaosCompass.Domain.Model;

/// <summary>
/// Mechanik-spezifische Gruppe von Items, z. B. "Reguläre Essenzen" (REQ-03).
/// Items gehören zur Gruppe, wenn Kategorie und Namensmuster passen.
/// </summary>
public class ItemGroup
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Eindeutiger Anzeigename der Gruppe.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>API-Kategorie, aus der die Items stammen (z. B. "Essence").</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Regulärer Ausdruck für den Item-Namen (ohne Beachtung der Groß-/Kleinschreibung).
    /// Leer bedeutet: alle Items der Kategorie.
    /// </summary>
    public string NamePattern { get; set; } = string.Empty;

    /// <summary>Berechnungsregel für den Gruppenwert.</summary>
    public AggregationRule Rule { get; set; } = AggregationRule.Mean;

    /// <summary>Drop-Gewichte, nur relevant für <see cref="AggregationRule.WeightedMean"/>.</summary>
    public List<GroupWeight> Weights { get; set; } = new();

    /// <summary>
    /// Prüft, ob ein Marktpreis zu dieser Gruppe gehört.
    /// </summary>
    /// <param name="price">Zu prüfender Marktpreis.</param>
    /// <returns><c>true</c>, wenn Kategorie und Namensmuster passen.</returns>
    public bool Matches(MarketPrice price)
    {
        if (!string.Equals(price.Category, Category, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return string.IsNullOrWhiteSpace(NamePattern)
            || Regex.IsMatch(price.ItemName, NamePattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(100));
    }

    /// <summary>
    /// Prüft die Gruppe auf Pflichtfelder und ein gültiges Namensmuster.
    /// </summary>
    /// <returns>Liste der Fehlermeldungen; leer, wenn die Gruppe gültig ist.</returns>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            errors.Add("Der Name der Gruppe ist ein Pflichtfeld.");
        }

        if (string.IsNullOrWhiteSpace(Category))
        {
            errors.Add("Die API-Kategorie ist ein Pflichtfeld.");
        }

        if (!string.IsNullOrWhiteSpace(NamePattern))
        {
            try
            {
                _ = new Regex(NamePattern);
            }
            catch (ArgumentException)
            {
                errors.Add("Das Namensmuster ist kein gültiger regulärer Ausdruck.");
            }
        }

        if (Weights.Any(w => w.Weight <= 0))
        {
            errors.Add("Drop-Gewichte müssen größer als 0 sein.");
        }

        return errors;
    }
}
