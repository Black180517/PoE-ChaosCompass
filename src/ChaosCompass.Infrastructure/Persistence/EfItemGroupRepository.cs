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
    public ItemGroup? GetById(int id) =>
        _db.ItemGroups.AsNoTracking().Include(g => g.Weights).FirstOrDefault(g => g.Id == id);

    /// <inheritdoc />
    public void Update(ItemGroup group)
    {
        var existing = _db.ItemGroups.Include(g => g.Weights).First(g => g.Id == group.Id);
        existing.Name = group.Name;
        existing.Category = group.Category;
        existing.NamePattern = group.NamePattern;
        existing.Rule = group.Rule;

        // Gewichte vollständig ersetzen (wie bei den Strategie-Positionen, vgl. BUG-01).
        existing.Weights.Clear();
        foreach (var w in group.Weights)
        {
            existing.Weights.Add(new GroupWeight { ItemName = w.ItemName, Weight = w.Weight });
        }

        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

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
