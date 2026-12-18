using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// SQLite-Implementierung von <see cref="IManualPriceRepository"/>.
/// </summary>
public class EfManualPriceRepository : IManualPriceRepository
{
    private readonly AppDbContext _db;

    /// <summary>Erzeugt das Repository.</summary>
    /// <param name="db">Datenbankkontext.</param>
    public EfManualPriceRepository(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public IReadOnlyList<ManualPrice> GetAll() =>
        _db.ManualPrices.AsNoTracking().AsEnumerable().OrderBy(p => p.ItemName, StringComparer.OrdinalIgnoreCase).ToList();

    /// <inheritdoc />
    public void Upsert(ManualPrice price)
    {
        var existing = _db.ManualPrices.AsEnumerable()
            .FirstOrDefault(p => string.Equals(p.ItemName, price.ItemName, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            price.Id = 0;
            _db.ManualPrices.Add(price);
        }
        else
        {
            existing.ItemName = price.ItemName;
            existing.Category = price.Category;
            existing.ChaosValue = price.ChaosValue;
            existing.Note = price.Note;
            existing.UpdatedUtc = price.UpdatedUtc;
            price.Id = existing.Id;
        }

        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        _db.ManualPrices.Where(p => p.Id == id).ExecuteDelete();
    }
}
