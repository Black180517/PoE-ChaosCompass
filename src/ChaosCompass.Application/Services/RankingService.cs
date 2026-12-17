using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Calculation;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Erzeugt das Profit-Ranking aller Strategien auf Basis des letzten Snapshots (US-05, REQ-06, REQ-07, ADR-05).
/// </summary>
public class RankingService
{
    private readonly IStrategyRepository _strategies;
    private readonly IItemGroupRepository _groups;
    private readonly IMarketSnapshotRepository _snapshots;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="strategies">Strategie-Repository.</param>
    /// <param name="groups">Gruppen-Repository.</param>
    /// <param name="snapshots">Snapshot-Repository.</param>
    public RankingService(IStrategyRepository strategies, IItemGroupRepository groups, IMarketSnapshotRepository snapshots)
    {
        _strategies = strategies;
        _groups = groups;
        _snapshots = snapshots;
    }

    /// <summary>Baut die Preistabelle aus dem letzten Snapshot.</summary>
    /// <returns>Preistabelle (leer, wenn noch keine Marktdaten vorhanden sind).</returns>
    public PriceTable GetCurrentPriceTable()
    {
        var snapshot = _snapshots.GetLatest();
        return snapshot is null ? PriceTable.Empty : PriceTable.Build(snapshot, _groups.GetAll());
    }

    /// <summary>
    /// Berechnet alle Strategien und sortiert sie absteigend nach Netto-Profit pro Stunde.
    /// </summary>
    /// <returns>Sortierte Ergebnisliste.</returns>
    public IReadOnlyList<StrategyProfit> GetRanking()
    {
        var prices = GetCurrentPriceTable();
        return _strategies.GetAll()
            .Select(s => ProfitCalculator.Calculate(s, prices))
            .OrderByDescending(p => p.NetChaos)
            .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>Profit einer einzelnen Strategie inkl. Aufschlüsselung (AC-05.2).</summary>
    /// <param name="strategyId">Id der Strategie.</param>
    /// <returns>Ergebnis oder <c>null</c>, wenn die Strategie nicht existiert.</returns>
    public StrategyProfit? GetProfit(int strategyId)
    {
        var strategy = _strategies.GetById(strategyId);
        return strategy is null ? null : ProfitCalculator.Calculate(strategy, GetCurrentPriceTable());
    }
}
