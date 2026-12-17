using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Gewichteter Durchschnitt anhand von Drop-Gewichten (z. B. Blight Oils).
/// Items ohne hinterlegtes Gewicht werden ignoriert. Sind für keines der Items
/// Gewichte hinterlegt, fällt die Berechnung auf das arithmetische Mittel zurück.
/// </summary>
public sealed class WeightedMeanAggregation : IAggregationStrategy
{
    /// <inheritdoc />
    public decimal? Aggregate(IReadOnlyList<MarketPrice> items, IReadOnlyList<GroupWeight> weights)
    {
        if (items.Count == 0)
        {
            return null;
        }

        var weightByName = weights
            .Where(w => w.Weight > 0)
            .GroupBy(w => w.ItemName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Weight, StringComparer.OrdinalIgnoreCase);

        decimal weightedSum = 0;
        decimal totalWeight = 0;
        foreach (var item in items)
        {
            if (weightByName.TryGetValue(item.ItemName, out var weight))
            {
                weightedSum += item.ChaosValue * weight;
                totalWeight += weight;
            }
        }

        return totalWeight == 0 ? items.Average(i => i.ChaosValue) : weightedSum / totalWeight;
    }
}
