using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Aggregation;

/// <summary>
/// Erzeugt die passende <see cref="IAggregationStrategy"/> zu einer <see cref="AggregationRule"/> (Factory Method).
/// </summary>
public static class AggregationStrategyFactory
{
    private static readonly IAggregationStrategy s_mean = new MeanAggregation();
    private static readonly IAggregationStrategy s_weightedMean = new WeightedMeanAggregation();

    /// <summary>
    /// Liefert die Strategie für die angegebene Regel.
    /// </summary>
    /// <param name="rule">Gespeicherte Berechnungsregel der Gruppe.</param>
    /// <returns>Zustandslose Strategie-Instanz.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Bei unbekannter Regel.</exception>
    public static IAggregationStrategy Create(AggregationRule rule) => rule switch
    {
        AggregationRule.Mean => s_mean,
        AggregationRule.WeightedMean => s_weightedMean,
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Unbekannte Berechnungsregel."),
    };
}
