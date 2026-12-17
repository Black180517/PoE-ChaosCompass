using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Ports;

/// <summary>
/// Persistenz für Marktsnapshots und Historie (REQ-08, REQ-09).
/// </summary>
public interface IMarketSnapshotRepository
{
    /// <summary>Liefert den zuletzt gespeicherten Snapshot inkl. Preisen.</summary>
    /// <returns>Letzter Snapshot oder <c>null</c>, wenn noch keiner existiert.</returns>
    MarketSnapshot? GetLatest();

    /// <summary>
    /// Speichert einen Snapshot zusammen mit den daraus berechneten Historien-Einträgen in einer Transaktion.
    /// Die <c>SnapshotId</c> der Einträge wird dabei gesetzt.
    /// </summary>
    /// <param name="snapshot">Neuer Snapshot.</param>
    /// <param name="profits">Profit je Strategie.</param>
    /// <param name="groupValues">Wert je Item-Gruppe.</param>
    void AddWithHistory(MarketSnapshot snapshot, IEnumerable<ProfitHistoryEntry> profits, IEnumerable<GroupValueHistoryEntry> groupValues);

    /// <summary>Profit-Verlauf einer Strategie, aufsteigend nach Zeit.</summary>
    /// <param name="strategyId">Id der Strategie.</param>
    /// <returns>Zeitreihe.</returns>
    IReadOnlyList<ProfitHistoryEntry> GetProfitHistory(int strategyId);

    /// <summary>Wert-Verlauf einer Item-Gruppe, aufsteigend nach Zeit.</summary>
    /// <param name="groupId">Id der Gruppe.</param>
    /// <returns>Zeitreihe.</returns>
    IReadOnlyList<GroupValueHistoryEntry> GetGroupHistory(int groupId);
}
