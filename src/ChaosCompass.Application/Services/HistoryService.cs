using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Liefert Zeitreihen für die Trend-Diagramme (US-06, REQ-09).
/// </summary>
public class HistoryService
{
    private readonly IMarketSnapshotRepository _snapshots;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="snapshots">Snapshot-Repository.</param>
    public HistoryService(IMarketSnapshotRepository snapshots)
    {
        _snapshots = snapshots;
    }

    /// <summary>Profit-Verlauf einer Strategie.</summary>
    /// <param name="strategyId">Id der Strategie.</param>
    /// <returns>Aufsteigend sortierte Zeitreihe.</returns>
    public IReadOnlyList<ProfitHistoryEntry> GetProfitHistory(int strategyId) =>
        _snapshots.GetProfitHistory(strategyId).OrderBy(e => e.TimestampUtc).ToList();

    /// <summary>Wert-Verlauf einer Item-Gruppe.</summary>
    /// <param name="groupId">Id der Gruppe.</param>
    /// <returns>Aufsteigend sortierte Zeitreihe.</returns>
    public IReadOnlyList<GroupValueHistoryEntry> GetGroupHistory(int groupId) =>
        _snapshots.GetGroupHistory(groupId).OrderBy(e => e.TimestampUtc).ToList();
}
