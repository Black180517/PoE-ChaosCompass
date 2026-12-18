using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Aggregation;
using ChaosCompass.Domain.Calculation;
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
/// Detailansicht einer Gruppe: aktueller Wert (= Erwartungswert je Drop) und Aufschlüsselung je Item.
/// </summary>
/// <param name="Group">Die Gruppe.</param>
/// <param name="CurrentValueChaos">Aktueller Gruppenwert oder <c>null</c>, wenn keine Preise vorliegen.</param>
/// <param name="Members">Items der Gruppe mit Drop-Chance und Beitrag.</param>
public sealed record GroupDetailView(ItemGroup Group, decimal? CurrentValueChaos, IReadOnlyList<GroupMemberShare> Members);

/// <summary>
/// Anwendungsfälle zur Verwaltung von Item-Gruppen (US-02, REQ-03, REQ-04).
/// </summary>
public class ItemGroupService
{
    private readonly IItemGroupRepository _groups;
    private readonly IMarketSnapshotRepository _snapshots;
    private readonly IManualPriceRepository _manualPrices;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="groups">Gruppen-Repository.</param>
    /// <param name="snapshots">Snapshot-Repository.</param>
    /// <param name="manualPrices">Eigene Preise.</param>
    public ItemGroupService(IItemGroupRepository groups, IMarketSnapshotRepository snapshots, IManualPriceRepository manualPrices)
    {
        _manualPrices = manualPrices;
        _groups = groups;
        _snapshots = snapshots;
    }

    /// <summary>Validiert und speichert eine neue Gruppe.</summary>
    /// <param name="group">Neue Gruppe.</param>
    /// <returns>Vergebene Id.</returns>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben oder doppeltem Namen.</exception>
    public int Create(ItemGroup group)
    {
        EnsureValid(group);
        _groups.Add(group);
        return group.Id;
    }

    /// <summary>Eine Gruppe nach Id.</summary>
    /// <param name="id">Id.</param>
    /// <returns>Gruppe oder <c>null</c>.</returns>
    public ItemGroup? Get(int id) => _groups.GetById(id);

    /// <summary>Validiert und speichert Änderungen an einer Gruppe (Name, Filter, Regel, Gewichte).</summary>
    /// <param name="group">Geänderte Gruppe.</param>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben, doppeltem Namen oder unbekannter Id.</exception>
    public void Update(ItemGroup group)
    {
        if (_groups.GetById(group.Id) is null)
        {
            throw new ValidationFailedException($"Gruppe {group.Id} existiert nicht.");
        }

        EnsureValid(group);
        _groups.Update(group);
    }

    /// <summary>
    /// Detailansicht einer Gruppe auf Basis des letzten Snapshots.
    /// </summary>
    /// <param name="id">Id der Gruppe.</param>
    /// <returns>Detailansicht oder <c>null</c>, wenn die Gruppe nicht existiert.</returns>
    public GroupDetailView? GetDetail(int id)
    {
        var group = _groups.GetById(id);
        if (group is null)
        {
            return null;
        }

        var prices = CurrentPrices();
        return new GroupDetailView(group, GroupValueAggregator.Calculate(group, prices), GroupBreakdown.Calculate(group, prices));
    }

    private List<MarketPrice> CurrentPrices() =>
        PriceTable.Merge(_snapshots.GetLatest()?.Prices ?? new List<MarketPrice>(), _manualPrices.GetAll());

    private void EnsureValid(ItemGroup group)
    {
        var errors = group.Validate().ToList();
        if (_groups.GetAll().Any(g => g.Id != group.Id && string.Equals(g.Name, group.Name, StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add($"Eine Gruppe mit dem Namen \"{group.Name}\" existiert bereits.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }
    }

    /// <summary>Löscht eine Gruppe.</summary>
    /// <param name="id">Id.</param>
    public void Delete(int id) => _groups.Delete(id);

    /// <summary>Alle Gruppen mit aktuellem Wert aus dem letzten Snapshot.</summary>
    /// <returns>Gruppen mit Werten.</returns>
    public IReadOnlyList<GroupValueView> GetAllWithCurrentValue()
    {
        var prices = CurrentPrices();
        return _groups.GetAll()
            .Select(g => new GroupValueView(g, GroupValueAggregator.Calculate(g, prices), prices.Count(g.Matches)))
            .ToList();
    }
}
