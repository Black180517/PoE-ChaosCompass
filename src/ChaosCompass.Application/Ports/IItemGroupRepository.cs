using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Ports;

/// <summary>
/// Persistenz für Item-Gruppen (REQ-03).
/// </summary>
public interface IItemGroupRepository
{
    /// <summary>Liefert alle Gruppen inkl. Gewichten.</summary>
    /// <returns>Alle Gruppen.</returns>
    IReadOnlyList<ItemGroup> GetAll();

    /// <summary>Liefert eine Gruppe inkl. Gewichten.</summary>
    /// <param name="id">Id der Gruppe.</param>
    /// <returns>Die Gruppe oder <c>null</c>.</returns>
    ItemGroup? GetById(int id);

    /// <summary>Überschreibt eine bestehende Gruppe inkl. aller Gewichte.</summary>
    /// <param name="group">Geänderte Gruppe.</param>
    void Update(ItemGroup group);

    /// <summary>Speichert eine neue Gruppe und setzt deren Id.</summary>
    /// <param name="group">Neue Gruppe.</param>
    void Add(ItemGroup group);

    /// <summary>Löscht eine Gruppe.</summary>
    /// <param name="id">Id der Gruppe.</param>
    void Delete(int id);
}
