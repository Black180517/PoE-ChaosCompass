namespace ChaosCompass.Domain.Model;

/// <summary>
/// Regel, nach der der Wert einer Item-Gruppe berechnet wird (REQ-04).
/// </summary>
public enum AggregationRule
{
    /// <summary>Arithmetisches Mittel aller Items der Gruppe.</summary>
    Mean = 0,

    /// <summary>Gewichteter Durchschnitt anhand hinterlegter Drop-Gewichte.</summary>
    WeightedMean = 1,
}
