namespace ChaosCompass.Domain.Calculation;

/// <summary>
/// Ergebnis der Profitberechnung einer Strategie (REQ-06, AC-05.1, AC-05.2).
/// </summary>
/// <param name="StrategyId">Id der Strategie.</param>
/// <param name="Title">Titel der Strategie.</param>
/// <param name="GrossChaos">Brutto-Ertrag pro Stunde in Chaos Orbs.</param>
/// <param name="CostChaos">Kosten pro Stunde in Chaos Orbs.</param>
/// <param name="NetChaos">Netto-Profit pro Stunde in Chaos Orbs.</param>
/// <param name="NetDivine">Netto-Profit pro Stunde in Divine Orbs (0, wenn kein Kurs bekannt ist).</param>
/// <param name="YieldShareByReference">Anteil (0–100 %) jeder Ertragsposition am Brutto-Ertrag.</param>
/// <param name="MissingPrices">Positionen, für die kein Preis gefunden wurde (gehen mit 0 ein).</param>
public sealed record StrategyProfit(
    int StrategyId,
    string Title,
    decimal GrossChaos,
    decimal CostChaos,
    decimal NetChaos,
    decimal NetDivine,
    IReadOnlyDictionary<string, decimal> YieldShareByReference,
    IReadOnlyList<string> MissingPrices);
