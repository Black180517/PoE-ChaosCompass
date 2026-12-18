using System.Globalization;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Application.Services;

/// <summary>
/// Wandelt Drop-Gewichte in das Textformat der Oberfläche („Item-Name=Gewicht“ je Zeile) und zurück.
/// </summary>
public static class GroupWeightText
{
    /// <summary>
    /// Liest Gewichte aus dem Textformat. Komma und Punkt sind als Dezimaltrenner erlaubt.
    /// </summary>
    /// <param name="text">Eingabetext, eine Zeile je Item.</param>
    /// <param name="errors">Liste, an die Fehlermeldungen für ungültige Zeilen angehängt werden.</param>
    /// <returns>Die gültigen Gewichte.</returns>
    public static List<GroupWeight> Parse(string text, ICollection<string> errors)
    {
        var result = new List<GroupWeight>();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && parts[0].Length > 0
                && decimal.TryParse(parts[1].Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var weight))
            {
                result.Add(new GroupWeight { ItemName = parts[0], Weight = weight });
            }
            else
            {
                errors.Add($"Ungültige Gewichtszeile: \"{line}\"");
            }
        }

        return result;
    }

    /// <summary>
    /// Schreibt Gewichte in das Textformat der Oberfläche.
    /// </summary>
    /// <param name="weights">Gewichte.</param>
    /// <returns>Eine Zeile „Item-Name=Gewicht“ je Gewicht.</returns>
    public static string Format(IEnumerable<GroupWeight> weights) =>
        string.Join('\n', weights.Select(w => $"{w.ItemName}={w.Weight.ToString(CultureInfo.InvariantCulture)}"));
}
