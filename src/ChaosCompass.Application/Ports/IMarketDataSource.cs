using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Ports;

/// <summary>
/// Externe Quelle für Marktpreise (implementiert durch den poe.ninja-Client, REQ-01).
/// </summary>
public interface IMarketDataSource
{
    /// <summary>
    /// Ruft alle relevanten Preise einer League ab.
    /// </summary>
    /// <param name="league">Name der League, z. B. "Settlers".</param>
    /// <param name="cancellationToken">Abbruch-Token.</param>
    /// <returns>Neuer, noch nicht gespeicherter Snapshot.</returns>
    /// <exception cref="MarketDataUnavailableException">Wenn die Daten nicht abgerufen oder gelesen werden konnten.</exception>
    Task<MarketSnapshot> FetchAsync(string league, CancellationToken cancellationToken);

    /// <summary>
    /// Ruft die Namen der aktuell aktiven Leagues ab (AC-01.1).
    /// </summary>
    /// <param name="cancellationToken">Abbruch-Token.</param>
    /// <returns>League-Namen in der Reihenfolge der Quelle.</returns>
    /// <exception cref="MarketDataUnavailableException">Wenn die Liste nicht abgerufen oder gelesen werden konnte.</exception>
    Task<IReadOnlyList<string>> GetLeaguesAsync(CancellationToken cancellationToken);
}
