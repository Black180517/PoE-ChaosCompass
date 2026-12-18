using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Schlüsselt eine Item-Gruppe in ihre Items mit Drop-Chance und Beitrag zum Erwartungswert auf.
/// Die Drop-Chancen entsprechen genau der Gewichtung, die die jeweilige Berechnungsregel verwendet:
/// gleich verteilt beim Mittelwert, nach Drop-Gewicht beim gewichteten Durchschnitt.
/// </summary>
public static class GroupBreakdown
{
    /// <summary>
    /// Berechnet die Aufschlüsselung einer Gruppe für einen Snapshot.
    /// </summary>
    /// <param name="group">Item-Gruppe.</param>
    /// <param name="prices">Preise eines Snapshots.</param>
    /// <returns>Items der Gruppe, absteigend nach Beitrag bzw. Preis sortiert.</returns>
    public static IReadOnlyList<GroupMemberShare> Calculate(ItemGroup group, IEnumerable<MarketPrice> prices)
    {
        var members = prices.Where(group.Matches).ToList();
        if (members.Count == 0)
        {
            return Array.Empty<GroupMemberShare>();
        }

        var weights = group.Weights
            .Where(w => w.Weight > 0)
            .GroupBy(w => w.ItemName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Weight, StringComparer.OrdinalIgnoreCase);

        var useWeights = group.Rule == AggregationRule.WeightedMean
            && members.Any(m => weights.ContainsKey(m.ItemName));
        var totalWeight = useWeights ? members.Sum(m => weights.GetValueOrDefault(m.ItemName)) : members.Count;

        return members
            .Select(m =>
            {
                decimal? weight = weights.TryGetValue(m.ItemName, out var w) ? w : null;
                var share = useWeights ? (weight ?? 0) / totalWeight : 1m / totalWeight;
                return new GroupMemberShare(m.ItemName, m.ChaosValue, weight, share * 100, share * m.ChaosValue);
            })
            .OrderByDescending(s => s.ContributionChaos)
            .ThenBy(s => s.ItemName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
