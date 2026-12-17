namespace ChaosCompass.Domain.Model;

/// <summary>
/// Drop-Gewicht eines Items innerhalb einer Item-Gruppe (REQ-04).
/// </summary>
public class GroupWeight
{
    /// <summary>Technischer Schlüssel.</summary>
    public int Id { get; set; }

    /// <summary>Name des Items, auf das sich das Gewicht bezieht.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Relatives Gewicht (muss größer als 0 sein).</summary>
    public decimal Weight { get; set; }
}
