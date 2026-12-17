using ChaosCompass.Application.Ports;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Anwendungsfälle zur Strategie-Verwaltung (US-03, US-04, REQ-05).
/// </summary>
public class StrategyService
{
    private readonly IStrategyRepository _repository;

    /// <summary>Erzeugt den Service.</summary>
    /// <param name="repository">Strategie-Repository.</param>
    public StrategyService(IStrategyRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Alle Strategien.</summary>
    /// <returns>Liste der Strategien.</returns>
    public IReadOnlyList<Strategy> GetAll() => _repository.GetAll();

    /// <summary>Eine Strategie nach Id.</summary>
    /// <param name="id">Id.</param>
    /// <returns>Strategie oder <c>null</c>.</returns>
    public Strategy? Get(int id) => _repository.GetById(id);

    /// <summary>Validiert und speichert eine neue Strategie.</summary>
    /// <param name="strategy">Neue Strategie.</param>
    /// <returns>Vergebene Id.</returns>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben.</exception>
    public int Create(Strategy strategy)
    {
        EnsureValid(strategy);
        _repository.Add(strategy);
        return strategy.Id;
    }

    /// <summary>Validiert und speichert Änderungen an einer Strategie.</summary>
    /// <param name="strategy">Geänderte Strategie.</param>
    /// <exception cref="ValidationFailedException">Bei ungültigen Eingaben oder unbekannter Id.</exception>
    public void Update(Strategy strategy)
    {
        EnsureValid(strategy);
        if (_repository.GetById(strategy.Id) is null)
        {
            throw new ValidationFailedException($"Strategie {strategy.Id} existiert nicht.");
        }

        _repository.Update(strategy);
    }

    /// <summary>Löscht eine Strategie (die Sicherheitsabfrage erfolgt in der UI, AC-04.2).</summary>
    /// <param name="id">Id.</param>
    public void Delete(int id) => _repository.Delete(id);

    private static void EnsureValid(Strategy strategy)
    {
        var errors = strategy.Validate();
        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }
    }
}
