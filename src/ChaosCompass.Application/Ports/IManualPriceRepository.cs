using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Ports;

/// <summary>
/// Persistenz eigener Preise.
/// </summary>
public interface IManualPriceRepository
{
    /// <summary>Alle eigenen Preise, nach Item-Name sortiert.</summary>
    /// <returns>Liste der Preise.</returns>
    IReadOnlyList<ManualPrice> GetAll();

    /// <summary>Speichert einen Preis. Existiert bereits einer mit gleichem Item-Namen, wird er überschrieben.</summary>
    /// <param name="price">Zu speichernder Preis.</param>
    void Upsert(ManualPrice price);

    /// <summary>Löscht einen Preis; unbekannte Ids werden ignoriert.</summary>
    /// <param name="id">Id des Preises.</param>
    void Delete(int id);
}
