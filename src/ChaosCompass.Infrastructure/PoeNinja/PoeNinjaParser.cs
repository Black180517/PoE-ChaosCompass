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
    /// Liest eine Stash-Item-Übersicht, z. B. Gems oder Unique-Maps (<c>lines[]</c> mit <c>name</c>, <c>chaosValue</c>,
    /// optional <c>gemLevel</c>, <c>gemQuality</c>, <c>corrupted</c>, <c>count</c>).
    /// poe.ninja führt je Item teils mehrere Varianten (Stufe, Qualität, korrumpiert). Je Name wird die Variante gewählt,
    /// die einem frischen Drop am nächsten kommt: nicht korrumpiert, niedrigste Stufe, niedrigste Qualität;
    /// bei Gleichstand die mit den meisten Angeboten.
    /// </summary>
    /// <param name="json">Antworttext.</param>
    /// <param name="category">Kategorie, unter der die Preise gespeichert werden.</param>
    /// <returns>Ein Preis je Item-Name.</returns>
    /// <exception cref="JsonException">Bei ungültigem JSON oder fehlendem <c>lines</c>-Array.</exception>
    public static List<MarketPrice> ParseStashItems(string json, string category)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object
            || !doc.RootElement.TryGetProperty("lines", out var lines)
            || lines.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Antwort enthält kein 'lines'-Array.");
        }

        var variants = new List<(string Name, decimal Chaos, bool Corrupted, int Level, int Quality, int Count)>();
        foreach (var line in lines.EnumerateArray())
        {
            if (TryGetString(line, "name", out var name)
                && line.TryGetProperty("chaosValue", out var value) && value.ValueKind == JsonValueKind.Number
                && value.TryGetDecimal(out var chaos) && chaos >= 0)
            {
                var corrupted = line.TryGetProperty("corrupted", out var c) && c.ValueKind == JsonValueKind.True;
                variants.Add((name, chaos, corrupted, GetInt(line, "gemLevel"), GetInt(line, "gemQuality"), GetInt(line, "count")));
            }
        }

        return variants
            .GroupBy(v => v.Name, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderBy(v => v.Corrupted).ThenBy(v => v.Level).ThenBy(v => v.Quality).ThenByDescending(v => v.Count).First())
            .Select(v => new MarketPrice { ItemName = v.Name, Category = category, ChaosValue = v.Chaos })
            .ToList();
    }

    /// <summary>
    /// Liest die League-Liste (Array aus Objekten mit <c>name</c>, ersatzweise <c>id</c>). Doppelte Namen werden entfernt.
    /// </summary>
    /// <param name="json">Antworttext.</param>
    /// <returns>League-Namen.</returns>
    /// <exception cref="JsonException">Bei ungültigem JSON oder wenn die Antwort kein Array ist.</exception>
    public static List<string> ParseLeagues(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Die League-Liste ist kein Array.");
        }

        var result = new List<string>();
        foreach (var league in doc.RootElement.EnumerateArray())
        {
            if ((TryGetString(league, "name", out var name) || TryGetString(league, "id", out name))
                && !result.Contains(name, StringComparer.OrdinalIgnoreCase))
            {
                result.Add(name);
            }
        }

        return result;
    }

    /// <summary>
    /// Liest eine Exchange-Übersicht. Namen stehen in <c>items[]</c> (<c>id</c>, <c>name</c>),
    /// Preise in <c>lines[]</c> (<c>id</c>, <c>primaryValue</c>). Die Einheit von <c>primaryValue</c>
    /// steht in <c>core.primary</c>; ist sie nicht "chaos", wird über <c>core.rates.chaos</c> umgerechnet.
    /// </summary>
    /// <param name="json">Antworttext.</param>
    /// <param name="category">Kategorie, unter der die Preise gespeichert werden.</param>
    /// <returns>Liste der Preise.</returns>
    /// <exception cref="JsonException">Bei ungültigem JSON oder fehlenden Feldern.</exception>
    public static List<MarketPrice> ParseExchange(string json, string category)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("lines", out var lines) || lines.ValueKind != JsonValueKind.Array
            || !root.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("Antwort enthält keine 'lines'- und 'items'-Arrays.");
        }

        var factor = ChaosFactor(root);
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var item in items.EnumerateArray())
        {
            if (TryGetString(item, "id", out var id) && TryGetString(item, "name", out var name))
            {
                names.TryAdd(id, name);
            }
        }

        var result = new List<MarketPrice>();
        foreach (var line in lines.EnumerateArray())
        {
            if (TryGetString(line, "id", out var id) && names.TryGetValue(id, out var name)
                && line.TryGetProperty("primaryValue", out var value) && value.ValueKind == JsonValueKind.Number
                && value.TryGetDecimal(out var primary) && primary >= 0)
            {
                result.Add(new MarketPrice { ItemName = name, Category = category, ChaosValue = primary * factor });
            }
        }

        return result;
    }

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

    private static decimal ChaosFactor(JsonElement root)
    {
        if (!root.TryGetProperty("core", out var core) || !TryGetString(core, "primary", out var primary)
            || string.Equals(primary, "chaos", StringComparison.OrdinalIgnoreCase))
        {
            return 1m;
        }

        // core.rates.chaos = Anzahl Chaos Orbs je Einheit der Primärwährung (z. B. je Divine Orb).
        if (core.TryGetProperty("rates", out var rates) && rates.TryGetProperty("chaos", out var rate)
            && rate.ValueKind == JsonValueKind.Number && rate.TryGetDecimal(out var chaosPerPrimary) && chaosPerPrimary > 0)
        {
            return chaosPerPrimary;
        }

        throw new JsonException($"Primärwährung '{primary}' kann nicht in Chaos umgerechnet werden.");
    }

    private static int GetInt(JsonElement element, string property) =>
        element.TryGetProperty(property, out var p) && p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out var value) ? value : 0;

    private static bool TryGetString(JsonElement element, string property, out string value)
    {
        value = string.Empty;
        if (element.TryGetProperty(property, out var p) && p.ValueKind == JsonValueKind.String)
        {
            value = p.GetString() ?? string.Empty;
            return value.Length > 0;
        }

        return false;
    }
}
