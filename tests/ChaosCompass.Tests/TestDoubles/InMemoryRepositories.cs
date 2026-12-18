using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Tests.TestDoubles;

/// <summary>Fake-Repository für Strategien (ohne Datenbank).</summary>
public sealed class InMemoryStrategyRepository : IStrategyRepository
{
    public List<Strategy> Items { get; } = new();

    public IReadOnlyList<Strategy> GetAll() => Items.ToList();

    public Strategy? GetById(int id) => Items.FirstOrDefault(s => s.Id == id);

    public void Add(Strategy strategy)
    {
        strategy.Id = Items.Count == 0 ? 1 : Items.Max(s => s.Id) + 1;
        Items.Add(strategy);
    }

    public void Update(Strategy strategy)
    {
        Items.RemoveAll(s => s.Id == strategy.Id);
        Items.Add(strategy);
    }

    public void Delete(int id) => Items.RemoveAll(s => s.Id == id);
}

/// <summary>Fake-Repository für Item-Gruppen.</summary>
public sealed class InMemoryItemGroupRepository : IItemGroupRepository
{
    public List<ItemGroup> Items { get; } = new();

    public IReadOnlyList<ItemGroup> GetAll() => Items.ToList();

    public void Add(ItemGroup group)
    {
        group.Id = Items.Count + 1;
        Items.Add(group);
    }

    public ItemGroup? GetById(int id) => Items.FirstOrDefault(g => g.Id == id);

    public void Update(ItemGroup group)
    {
        Items.RemoveAll(g => g.Id == group.Id);
        Items.Add(group);
    }

    public void Delete(int id) => Items.RemoveAll(g => g.Id == id);
}

/// <summary>Fake-Repository für eigene Preise.</summary>
public sealed class InMemoryManualPriceRepository : IManualPriceRepository
{
    public List<ManualPrice> Items { get; } = new();

    public IReadOnlyList<ManualPrice> GetAll() => Items.OrderBy(p => p.ItemName, StringComparer.OrdinalIgnoreCase).ToList();

    public void Upsert(ManualPrice price)
    {
        var existing = Items.FindIndex(p => string.Equals(p.ItemName, price.ItemName, StringComparison.OrdinalIgnoreCase));
        if (existing >= 0)
        {
            price.Id = Items[existing].Id;
            Items[existing] = price;
        }
        else
        {
            price.Id = Items.Count == 0 ? 1 : Items.Max(p => p.Id) + 1;
            Items.Add(price);
        }
    }

    public void Delete(int id) => Items.RemoveAll(p => p.Id == id);
}

/// <summary>Fake-Repository für Snapshots und Historie.</summary>
public sealed class InMemorySnapshotRepository : IMarketSnapshotRepository
{
    public List<MarketSnapshot> Snapshots { get; } = new();
    public List<ProfitHistoryEntry> Profits { get; } = new();
    public List<GroupValueHistoryEntry> GroupValues { get; } = new();

    public MarketSnapshot? GetLatest() => Snapshots.LastOrDefault();

    public void AddWithHistory(MarketSnapshot snapshot, IEnumerable<ProfitHistoryEntry> profits, IEnumerable<GroupValueHistoryEntry> groupValues)
    {
        snapshot.Id = Snapshots.Count + 1;
        Snapshots.Add(snapshot);
        foreach (var p in profits)
        {
            p.SnapshotId = snapshot.Id;
            Profits.Add(p);
        }

        foreach (var g in groupValues)
        {
            g.SnapshotId = snapshot.Id;
            GroupValues.Add(g);
        }
    }

    public IReadOnlyList<ProfitHistoryEntry> GetProfitHistory(int strategyId) => Profits.Where(p => p.StrategyId == strategyId).ToList();

    public IReadOnlyList<GroupValueHistoryEntry> GetGroupHistory(int groupId) => GroupValues.Where(g => g.ItemGroupId == groupId).ToList();
}

/// <summary>Stub für die Marktdatenquelle: liefert einen festen Snapshot oder wirft eine Ausnahme.</summary>
public sealed class StubMarketDataSource : IMarketDataSource
{
    public MarketSnapshot? Snapshot { get; set; }
    public Exception? Error { get; set; }
    public int Calls { get; private set; }

    public Task<MarketSnapshot> FetchAsync(string league, CancellationToken cancellationToken)
    {
        Calls++;
        if (Error is not null)
        {
            throw Error;
        }

        return Task.FromResult(Snapshot ?? new MarketSnapshot());
    }

    public IReadOnlyList<string> Leagues { get; set; } = new[] { "Covens", "Hardcore Covens", "Standard" };

    public Task<IReadOnlyList<string>> GetLeaguesAsync(CancellationToken cancellationToken)
    {
        if (Error is not null)
        {
            throw Error;
        }

        return Task.FromResult(Leagues);
    }
}

/// <summary>Feste Zeitquelle für reproduzierbare Zeitstempel.</summary>
public sealed class FixedTimeProvider : TimeProvider
{
    public DateTimeOffset Now { get; set; } = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => Now;
}
