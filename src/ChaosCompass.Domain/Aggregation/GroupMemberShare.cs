namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Ein Item einer Gruppe mit seinem Anteil am Gruppenwert (Detailansicht, REQ-03, REQ-04).
/// </summary>
/// <param name="ItemName">Name des Items.</param>
/// <param name="ChaosValue">Aktueller Preis in Chaos Orbs.</param>
/// <param name="Weight">Hinterlegtes Drop-Gewicht oder <c>null</c>, wenn keines hinterlegt ist.</param>
/// <param name="DropChancePercent">Wahrscheinlichkeit (0–100 %), dass ein Drop aus der Gruppe dieses Item ist.</param>
/// <param name="ContributionChaos">Beitrag zum Erwartungswert (Drop-Chance × Preis).</param>
public sealed record GroupMemberShare(
    string ItemName,
    decimal ChaosValue,
    decimal? Weight,
    decimal DropChancePercent,
    decimal ContributionChaos);
