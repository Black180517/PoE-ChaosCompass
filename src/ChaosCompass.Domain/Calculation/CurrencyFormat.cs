using System.Globalization;

namespace ChaosCompass.Domain.Calculation;

/// <summary>
/// Zentrale Formatierung von Währungswerten: immer genau eine Nachkommastelle (NFR-04).
/// </summary>
public static class CurrencyFormat
{
    private static readonly CultureInfo s_german = CultureInfo.GetCultureInfo("de-DE");

    /// <summary>
    /// Rundet kaufmännisch auf eine Nachkommastelle.
    /// </summary>
    /// <param name="value">Ungerundeter Wert.</param>
    /// <returns>Gerundeter Wert.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 1, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Formatiert einen Wert mit einer Nachkommastelle im deutschen Format, z. B. "1.234,5".
    /// </summary>
    /// <param name="value">Ungerundeter Wert.</param>
    /// <returns>Formatierter Text.</returns>
    public static string Format(decimal value) => Round(value).ToString("N1", s_german);
}
