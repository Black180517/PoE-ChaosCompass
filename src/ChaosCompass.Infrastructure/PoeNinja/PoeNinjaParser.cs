using System.Text.Json;
using ChaosCompass.Domain.Model;

namespace ChaosCompass.Infrastructure.PoeNinja;

/// <summary>
/// Übersetzt die JSON-Antworten von poe.ninja in Domänenobjekte (Adapter, REQ-01, REQ-02).
/// </summary>
public static class PoeNinjaParser
{
    /// <summary>Name des Divine Orbs in den Währungsdaten.</summary>
    public const string DivineOrbName = "Divine Orb";

    /// <summary>Name des Chaos Orbs (Referenzwährung, Wert immer 1).</summary>
    public const string ChaosOrbName = "Chaos Orb";

    /// <summary>
    /// Liest eine Währungs-Übersicht (Felder <c>lines[].currencyTypeName</c> und <c>lines[].chaosEquivalent</c>).
    /// </summary>
    /// <param name="json">Antworttext.</param>
    /// <param name="category">Kategorie, unter der die Preise gespeichert werden.</param>
    /// <returns>Liste der Preise.</returns>
    /// <exception cref="JsonException">Bei ungültigem JSON oder fehlendem <c>lines</c>-Array.</exception>
    public static List<MarketPrice> ParseCurrency(string json, string category) =>
        ParseLines(json, category, "currencyTypeName", "chaosEquivalent");

    /// <summary>
    /// Liest eine Item-Übersicht (Felder <c>lines[].name</c> und <c>lines[].chaosValue</c>).
    /// </summary>
    /// <param name="json">Antworttext.</param>
    /// <param name="category">Kategorie, unter der die Preise gespeichert werden.</param>
    /// <returns>Liste der Preise.</returns>
    /// <exception cref="JsonException">Bei ungültigem JSON oder fehlendem <c>lines</c>-Array.</exception>
    public static List<MarketPrice> ParseItems(string json, string category) =>
        ParseLines(json, category, "name", "chaosValue");

    /// <summary>
    /// Ermittelt den Divine-Chaos-Kurs aus geladenen Preisen (REQ-02).
    /// </summary>
    /// <param name="prices">Alle geladenen Preise.</param>
    /// <returns>Kurs oder 0, wenn kein Divine Orb enthalten ist.</returns>
    public static decimal ExtractDivineRate(IEnumerable<MarketPrice> prices) =>
        prices.FirstOrDefault(p => string.Equals(p.ItemName, DivineOrbName, StringComparison.OrdinalIgnoreCase))?.ChaosValue ?? 0;

    private static List<MarketPrice> ParseLines(string json, string category, string nameField, string valueField)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object
            || !doc.RootElement.TryGetProperty("lines", out var lines)
            || lines.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Antwort enthält kein 'lines'-Array.");
        }

        var result = new List<MarketPrice>();
        foreach (var line in lines.EnumerateArray())
        {
            if (line.TryGetProperty(nameField, out var name) && name.ValueKind == JsonValueKind.String
                && line.TryGetProperty(valueField, out var value) && value.ValueKind == JsonValueKind.Number
                && value.TryGetDecimal(out var chaos) && chaos >= 0)
            {
                result.Add(new MarketPrice { ItemName = name.GetString()!, Category = category, ChaosValue = chaos });
            }
        }

        return result;
    }
}
