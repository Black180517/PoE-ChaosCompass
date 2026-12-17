using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// SQLite-Implementierung von <see cref="IItemGroupRepository"/>.
/// </summary>
public class EfItemGroupRepository : IItemGroupRepository
{
    private readonly AppDbContext _db;

    /// <summary>Erzeugt das Repository.</summary>
    /// <param name="db">Datenbankkontext.</param>
    public EfItemGroupRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public IReadOnlyList<ItemGroup> GetAll() =>
        _db.ItemGroups.AsNoTracking().Include(g => g.Weights).OrderBy(g => g.Name).ToList();

    /// <inheritdoc />
    public void Add(ItemGroup group)
    {
        _db.ItemGroups.Add(group);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        var existing = _db.ItemGroups.Find(id);
        if (existing is not null)
        {
            _db.ItemGroups.Remove(existing);
            _db.SaveChanges();
        }

        _db.ChangeTracker.Clear();
    }
}
