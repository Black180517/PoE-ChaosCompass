namespace ChaosCompass.Domain.Model;

/// <summary>
/// Art einer Strategie-Position.
/// </summary>
public enum PositionKind
{
    /// <summary>Investition pro Stunde (z. B. Scarabs, Maps).</summary>
    Cost = 0,

    /// <summary>Erwarteter Ertrag pro Stunde.</summary>
    Yield = 1,
}
