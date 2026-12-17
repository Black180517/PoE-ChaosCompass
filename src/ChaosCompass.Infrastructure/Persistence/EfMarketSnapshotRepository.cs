using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// SQLite-Implementierung von <see cref="IMarketSnapshotRepository"/>.
/// </summary>
public class EfMarketSnapshotRepository : IMarketSnapshotRepository
{
    private readonly AppDbContext _db;

    /// <summary>Erzeugt das Repository.</summary>
    /// <param name="db">Datenbankkontext.</param>
    public EfMarketSnapshotRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public MarketSnapshot? GetLatest() =>
        _db.Snapshots.AsNoTracking()
            .Include(s => s.Prices)
            .OrderByDescending(s => s.Id)
            .FirstOrDefault();

    /// <inheritdoc />
    public void AddWithHistory(MarketSnapshot snapshot, IEnumerable<ProfitHistoryEntry> profits, IEnumerable<GroupValueHistoryEntry> groupValues)
    {
        using var transaction = _db.Database.BeginTransaction();
        _db.Snapshots.Add(snapshot);
        _db.SaveChanges();

        foreach (var p in profits)
        {
            p.SnapshotId = snapshot.Id;
            _db.ProfitHistory.Add(p);
        }

        foreach (var g in groupValues)
        {
            g.SnapshotId = snapshot.Id;
            _db.GroupValueHistory.Add(g);
        }

        _db.SaveChanges();
        transaction.Commit();
        _db.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public IReadOnlyList<ProfitHistoryEntry> GetProfitHistory(int strategyId) =>
        _db.ProfitHistory.AsNoTracking().Where(p => p.StrategyId == strategyId).OrderBy(p => p.SnapshotId).ToList();

    /// <inheritdoc />
    public IReadOnlyList<GroupValueHistoryEntry> GetGroupHistory(int groupId) =>
        _db.GroupValueHistory.AsNoTracking().Where(g => g.ItemGroupId == groupId).OrderBy(g => g.SnapshotId).ToList();
}
