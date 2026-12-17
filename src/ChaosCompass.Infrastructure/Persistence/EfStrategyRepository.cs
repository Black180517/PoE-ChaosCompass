using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// SQLite-Implementierung von <see cref="IStrategyRepository"/>.
/// </summary>
public class EfStrategyRepository : IStrategyRepository
{
    private readonly AppDbContext _db;

    /// <summary>Erzeugt das Repository.</summary>
    /// <param name="db">Datenbankkontext.</param>
    public EfStrategyRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public IReadOnlyList<Strategy> GetAll() =>
        _db.Strategies.AsNoTracking().Include(s => s.Positions).OrderBy(s => s.Id).ToList();

    /// <inheritdoc />
    public Strategy? GetById(int id) =>
        _db.Strategies.AsNoTracking().Include(s => s.Positions).FirstOrDefault(s => s.Id == id);

    /// <inheritdoc />
    public void Add(Strategy strategy)
    {
        _db.Strategies.Add(strategy);
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public void Update(Strategy strategy)
    {
        var existing = _db.Strategies.Include(s => s.Positions).First(s => s.Id == strategy.Id);
        existing.Title = strategy.Title;
        existing.League = strategy.League;
        existing.Source = strategy.Source;

        // Positionen vollständig ersetzen: einfacher und robuster als ein Abgleich einzelner Zeilen.
        existing.Positions.Clear();
        foreach (var p in strategy.Positions)
        {
            existing.Positions.Add(new StrategyPosition
            {
                Kind = p.Kind,
                ReferenceType = p.ReferenceType,
                ReferenceName = p.ReferenceName,
                QuantityPerHour = p.QuantityPerHour,
            });
        }

        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        var existing = _db.Strategies.Find(id);
        if (existing is not null)
        {
            _db.Strategies.Remove(existing);
            _db.SaveChanges();
        }

        _db.ChangeTracker.Clear();
    }
}
