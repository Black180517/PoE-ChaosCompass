namespace ChaosCompass.Infrastructure.Persistence;

/// <summary>
/// Merkt sich, welche einmaligen Startdaten bereits eingespielt wurden. So werden Beispieldaten,
/// die der Nutzer gelöscht hat, beim nächsten Start nicht erneut angelegt.
/// </summary>
public class SeedMarker
{
    /// <summary>Eindeutiger Name des Datenpakets.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Zeitpunkt des Einspielens (UTC).</summary>
    public DateTime AppliedUtc { get; set; }
}
