using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Berechnungsregel für den Wert einer Item-Gruppe (Entwurfsmuster Strategy, REQ-04).
/// </summary>
public interface IAggregationStrategy
{
    /// <summary>
    /// Berechnet den Gruppenwert aus den Preisen der zugehörigen Items.
    /// </summary>
    /// <param name="items">Preise aller Items, die zur Gruppe gehören.</param>
    /// <param name="weights">Hinterlegte Drop-Gewichte (kann leer sein).</param>
    /// <returns>Gruppenwert in Chaos Orbs oder <c>null</c>, wenn kein Wert bestimmbar ist.</returns>
    decimal? Aggregate(IReadOnlyList<MarketPrice> items, IReadOnlyList<GroupWeight> weights);
}
