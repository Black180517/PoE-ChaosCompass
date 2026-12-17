namespace ChaosCompass.Domain.Model;

/// <summary>
/// Gibt an, ob eine Position auf ein Einzel-Item oder eine Item-Gruppe verweist.
/// </summary>
public enum ReferenceType
{
    /// <summary>Einzelnes Item aus den Marktdaten.</summary>
    Item = 0,

    /// <summary>Item-Gruppe (siehe <see cref="ItemGroup"/>).</summary>
    Group = 1,
}
