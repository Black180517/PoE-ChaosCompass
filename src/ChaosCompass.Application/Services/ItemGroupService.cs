using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Gruppe mit ihrem aktuell berechneten Wert für die Anzeige (AC-02.2).
/// </summary>
/// <param name="Group">Die Gruppe.</param>
/// <param name="CurrentValueChaos">Aktueller Wert oder <c>null</c>, wenn keine Preise vorliegen.</param>
/// <param name="MatchingItemCount">Anzahl der Items im letzten Snapshot, die zur Gruppe gehören.</param>
public sealed record GroupValueView(ItemGroup Group, decimal? CurrentValueChaos, int MatchingItemCount);

/// <summary>
/// Anwendungsfälle zur Verwaltung von Item-Gruppen (US-02, REQ-03, REQ-04).
/// </summary>
public class ItemGroupService
{
    private readonly IItemGroupRepository _groups;
    private readonly IMarketSnapshotRepository _snapshots;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="groups">Gruppen-Repository.</param>
    /// <param name="snapshots">Snapshot-Repository.</param>
    public ItemGroupService(IItemGroupRepository groups, IMarketSnapshotRepository snapshots)
    {
        _groups = groups;
        _snapshots = snapshots;
    }

    /// <summary>Validiert und speichert eine neue Gruppe.</summary>
    /// <param name="group">Neue Gruppe.</param>
    /// <returns>Vergebene Id.</returns>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben oder doppeltem Namen.</exception>
    public int Create(ItemGroup group)
    {
        var errors = group.Validate().ToList();
        if (_groups.GetAll().Any(g => string.Equals(g.Name, group.Name, StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add($"Eine Gruppe mit dem Namen \"{group.Name}\" existiert bereits.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }

        _groups.Add(group);
        return group.Id;
    }

    /// <summary>Löscht eine Gruppe.</summary>
    /// <param name="id">Id.</param>
    public void Delete(int id) => _groups.Delete(id);

    /// <summary>Alle Gruppen mit aktuellem Wert aus dem letzten Snapshot.</summary>
    /// <returns>Gruppen mit Werten.</returns>
    public IReadOnlyList<GroupValueView> GetAllWithCurrentValue()
    {
        var prices = _snapshots.GetLatest()?.Prices ?? new List<MarketPrice>();
        return _groups.GetAll()
            .Select(g => new GroupValueView(g, GroupValueAggregator.Calculate(g, prices), prices.Count(g.Matches)))
            .ToList();
    }
}
