using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Verwaltung eigener Preise für Items ohne (passenden) poe.ninja-Preis.
/// </summary>
public class ManualPriceService
{
    private readonly IManualPriceRepository _prices;
    private readonly TimeProvider _clock;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="prices">Repository für eigene Preise.</param>
    /// <param name="clock">Zeitquelle für den Änderungszeitpunkt.</param>
    public ManualPriceService(IManualPriceRepository prices, TimeProvider clock)
    {
        _prices = prices;
        _clock = clock;
    }

    /// <summary>Alle eigenen Preise.</summary>
    /// <returns>Liste der Preise.</returns>
    public IReadOnlyList<ManualPrice> GetAll() => _prices.GetAll();

    /// <summary>Validiert und speichert einen Preis (neu oder Überschreiben per Item-Name).</summary>
    /// <param name="price">Preis.</param>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben.</exception>
    public void Save(ManualPrice price)
    {
        var errors = price.Validate();
        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }

        price.ItemName = price.ItemName.Trim();
        price.Category = price.Category.Trim();
        price.Note = string.IsNullOrWhiteSpace(price.Note) ? null : price.Note.Trim();
        price.UpdatedUtc = _clock.GetUtcNow().UtcDateTime;
        _prices.Upsert(price);
    }

    /// <summary>Löscht einen Preis.</summary>
    /// <param name="id">Id.</param>
    public void Delete(int id) => _prices.Delete(id);
}
