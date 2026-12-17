# ADR-04: Fehlertoleranter API-Zugriff mit Snapshot-Fallback

## Kontext
- poe.ninja ist zu League-Starts oft überlastet (HTTP 429/503) oder nicht erreichbar.
- Die Anwendung darf dabei nicht abstürzen, muss eine verständliche Meldung zeigen und mit dem letzten Snapshot weiterarbeiten (NFR-03, AC-01.3).
- Ein Abruf soll höchstens 10 Sekunden dauern (NFR-02).

## Entscheidung
- Der Zugriff auf poe.ninja ist im `PoeNinjaClient` hinter `IMarketDataSource` gekapselt.
- Der `HttpClient` hat ein **Timeout von 10 Sekunden**.
- Der `MarketDataService` fängt Netzwerk-, Timeout-, HTTP- und JSON-Fehler ab und liefert ein `RefreshResult` (Erfolg oder Fehlermeldung) statt einer Exception an die UI.
- Ein neuer Snapshot wird nur bei **vollständig erfolgreichem** Abruf gespeichert (alles oder nichts). Alle Berechnungen lesen immer den **letzten gespeicherten Snapshot** aus der Datenbank, nie direkt die API.

## Status
Akzeptiert

## Konsequenzen
+ Ein API-Fehler hat keinen Einfluss auf Ranking, Strategien oder Historie (NFR-03).
+ Fehlerverhalten ist mit einem Test-Double für `IMarketDataSource` automatisiert testbar.
+ Keine halb gespeicherten Snapshots, die das Ranking verfälschen.
- Teilweise erfolgreiche Abrufe (z. B. nur Essenzen geladen) werden verworfen.
- Kein automatisches Retry; der Nutzer muss den Abruf erneut auslösen (bewusst, um poe.ninja nicht zusätzlich zu belasten).
