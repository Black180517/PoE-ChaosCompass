using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Arithmetisches Mittel aller Items einer Gruppe (gleichverteilte Drops, z. B. Essenzen).
/// </summary>
public sealed class MeanAggregation : IAggregationStrategy
{
    /// <inheritdoc />
    public decimal? Aggregate(IReadOnlyList<MarketPrice> items, IReadOnlyList<GroupWeight> weights)
    {
        return items.Count == 0 ? null : items.Average(i => i.ChaosValue);
    }
}
