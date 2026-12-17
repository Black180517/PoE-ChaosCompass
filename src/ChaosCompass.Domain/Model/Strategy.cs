namespace ChaosCompass.Domain.Model;

/// <summary>
/// Kuratierte Farming-Strategie mit Kosten und Erträgen pro Stunde (US-03, REQ-05).
/// </summary>
public class Strategy
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Titel der Strategie (Pflichtfeld).</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>League, für die die Strategie gilt (Pflichtfeld).</summary>
    public string League { get; set; } = string.Empty;

    /// <summary>Optionale Quellenangabe, z. B. YouTube-Link oder Notiz.</summary>
    public string? Source { get; set; }

    /// <summary>Alle Positionen (Kosten und Erträge).</summary>
    public List<StrategyPosition> Positions { get; set; } = new();

    /// <summary>Kosten-Positionen.</summary>
    public IEnumerable<StrategyPosition> Costs => Positions.Where(p => p.Kind == PositionKind.Cost);

    /// <summary>Ertrags-Positionen.</summary>
    public IEnumerable<StrategyPosition> Yields => Positions.Where(p => p.Kind == PositionKind.Yield);

    /// <summary>
    /// Validiert die Strategie gemäß AC-03.2.
    /// </summary>
    /// <returns>Liste der Fehlermeldungen; leer, wenn die Strategie gültig ist.</returns>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(Title))
        {
            errors.Add("Der Titel ist ein Pflichtfeld.");
        }

        if (string.IsNullOrWhiteSpace(League))
        {
            errors.Add("Die League ist ein Pflichtfeld.");
        }

        foreach (var position in Positions)
        {
            if (string.IsNullOrWhiteSpace(position.ReferenceName))
            {
                errors.Add("Jede Position braucht ein Item oder eine Gruppe.");
            }

            if (position.QuantityPerHour < 0)
            {
                errors.Add($"Die Menge für \"{position.ReferenceName}\" darf nicht negativ sein.");
            }
        }

        return errors;
    }
}
