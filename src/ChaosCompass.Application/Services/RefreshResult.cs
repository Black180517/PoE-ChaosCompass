namespace ChaosCompass.Application.Services;

/// <summary>
/// Ergebnis eines Marktdaten-Abrufs für die Anzeige in der UI (AC-01.3, NFR-03).
/// </summary>
/// <param name="Success">Ob neue Daten gespeichert wurden.</param>
/// <param name="Message">Nutzerverständliche Meldung.</param>
/// <param name="DataTimestampUtc">Zeitpunkt der Daten, mit denen jetzt gearbeitet wird (neu oder letzter Snapshot).</param>
public sealed record RefreshResult(bool Success, string Message, DateTime? DataTimestampUtc);
