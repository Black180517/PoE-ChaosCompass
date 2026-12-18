namespace ChaosCompass.Infrastructure.PoeNinja;

/// <summary>
/// Konfiguration des poe.ninja-Zugriffs (Abschnitt "PoeNinja" in appsettings.json).
/// Endpunkte und Kategorien sind konfigurierbar, damit Formatänderungen ohne Codeänderung angepasst werden können.
/// </summary>
public class PoeNinjaOptions
{
    /// <summary>Basis-URL der API.</summary>
    public Uri BaseUrl { get; set; } = new("https://poe.ninja/");

    /// <summary>Pfad für Währungs-Übersichten, Platzhalter {league} und {type}.</summary>
    public string CurrencyPath { get; set; } = "poe1/api/economy/stash/current/currency/overview?league={league}&type={type}";

    /// <summary>
    /// Pfad für Item-Preise über die Exchange-Übersicht, Platzhalter {league} und {type}.
    /// Die frühere Stash-Item-Übersicht liefert für Essenzen, Öle usw. HTTP 404 (BUG-03).
    /// </summary>
    public string ItemPath { get; set; } = "poe1/api/economy/exchange/current/overview?league={league}&type={type}";

    /// <summary>
    /// Pfad der Stash-Item-Übersicht, Platzhalter {league} und {type}.
    /// Gems und Unique-Maps gibt es (anders als Essenzen usw.) nicht in der Exchange-Übersicht.
    /// </summary>
    public string StashItemPath { get; set; } = "poe1/api/economy/stash/current/item/overview?league={league}&type={type}";

    /// <summary>Über die Stash-Item-Übersicht abzurufende Kategorien (mehrere Varianten je Item möglich).</summary>
    public IList<string> StashItemTypes { get; } = new List<string> { "SkillGem", "UniqueMap" };

    /// <summary>Pfad der Liste aktiver Leagues (AC-01.1).</summary>
    public string LeaguesPath { get; set; } = "poe1/api/economy/leagues";

    /// <summary>
    /// Über die alte Stash-Währungsübersicht abzurufende Kategorien. Diese Übersicht liefert seit Dezember 2026 nur noch
    /// wenige Einträge (BUG-05), aber einige, die in der Exchange-Übersicht fehlen (z. B. Reliquary Keys).
    /// Sie ergänzt deshalb nur: Bei gleichem Namen gilt der Exchange-Preis.
    /// </summary>
    public IList<string> CurrencyTypes { get; } = new List<string> { "Fragment" };

    /// <summary>Über die Exchange-Übersicht abzurufende Kategorien.</summary>
    public IList<string> ItemTypes { get; } = new List<string> { "Currency", "Fragment", "Essence", "Oil", "Scarab", "Fossil", "DivinationCard" };

    /// <summary>Gesamt-Timeout eines Abrufs in Sekunden (NFR-02).</summary>
    public int TimeoutSeconds { get; set; } = 10;
}
