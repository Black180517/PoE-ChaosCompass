using ChaosCompass.Domain.Model;

namespace ChaosCompass.Domain.Calculation;

/// <summary>
/// Berechnet den Netto-Profit pro Stunde einer Strategie (REQ-06):
/// Profit/h = Σ (Ertragsmenge × Wert) − Σ (Kostenmenge × Wert).
/// </summary>
public static class ProfitCalculator
{
    /// <summary>
    /// Berechnet Brutto, Kosten, Netto (Chaos und Divine) sowie die Ertragsanteile.
    /// </summary>
    /// <param name="strategy">Zu bewertende Strategie.</param>
    /// <param name="prices">Preistabelle des aktuellen Snapshots.</param>
    /// <returns>Berechnungsergebnis.</returns>
    public static StrategyProfit Calculate(Strategy strategy, PriceTable prices)
    {
        var missing = new List<string>();
        var yieldValues = new Dictionary<string, decimal>();

        decimal gross = 0;
        foreach (var position in strategy.Yields)
        {
            var value = ValueOf(position, prices, missing);
            gross += value;
            yieldValues[position.DisplayKey] = yieldValues.GetValueOrDefault(position.DisplayKey) + value;
        }

        decimal cost = 0;
        foreach (var position in strategy.Costs)
        {
            cost += ValueOf(position, prices, missing);
        }

        var net = gross - cost;
        var netDivine = prices.DivineChaosRate > 0 ? net / prices.DivineChaosRate : 0;

        var shares = yieldValues.ToDictionary(
            kv => kv.Key,
            kv => gross == 0 ? 0 : kv.Value / gross * 100);

        return new StrategyProfit(strategy.Id, strategy.Title, gross, cost, net, netDivine, shares, missing);
    }

    private static decimal ValueOf(StrategyPosition position, PriceTable prices, List<string> missing)
    {
        if (prices.TryGetValue(position, out var unitValue))
        {
            return position.QuantityPerHour * unitValue;
        }

        missing.Add(position.DisplayKey);
        return 0;
    }
}
