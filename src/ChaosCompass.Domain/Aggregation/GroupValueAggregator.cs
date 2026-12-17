using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Berechnet den aktuellen Wert einer Item-Gruppe aus einem Marktsnapshot (REQ-03, REQ-04, AC-02.2).
/// </summary>
public static class GroupValueAggregator
{
    /// <summary>
    /// Ermittelt alle Items der Gruppe im Snapshot und wendet die Berechnungsregel der Gruppe an.
    /// </summary>
    /// <param name="group">Item-Gruppe mit Filterregeln.</param>
    /// <param name="prices">Preise eines Snapshots.</param>
    /// <returns>Gruppenwert in Chaos Orbs oder <c>null</c>, wenn kein Item passt.</returns>
    public static decimal? Calculate(ItemGroup group, IEnumerable<MarketPrice> prices)
    {
        var members = prices.Where(group.Matches).ToList();
        return AggregationStrategyFactory.Create(group.Rule).Aggregate(members, group.Weights);
    }
}
