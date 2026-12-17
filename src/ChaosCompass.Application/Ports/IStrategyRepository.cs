using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Ports;

/// <summary>
/// Persistenz für Farming-Strategien inkl. Positionen (REQ-05).
/// </summary>
public interface IStrategyRepository
{
    /// <summary>Liefert alle Strategien mit Positionen.</summary>
    /// <returns>Alle gespeicherten Strategien.</returns>
    IReadOnlyList<Strategy> GetAll();

    /// <summary>Liefert eine Strategie mit Positionen.</summary>
    /// <param name="id">Id der Strategie.</param>
    /// <returns>Die Strategie oder <c>null</c>.</returns>
    Strategy? GetById(int id);

    /// <summary>Speichert eine neue Strategie und setzt deren Id.</summary>
    /// <param name="strategy">Neue Strategie.</param>
    void Add(Strategy strategy);

    /// <summary>Überschreibt eine bestehende Strategie inkl. aller Positionen.</summary>
    /// <param name="strategy">Geänderte Strategie.</param>
    void Update(Strategy strategy);

    /// <summary>Löscht eine Strategie samt Positionen und Profit-Historie.</summary>
    /// <param name="id">Id der Strategie.</param>
    void Delete(int id);
}
