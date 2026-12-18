# Akzeptanztests

Abgeleitet aus den Akzeptanzkriterien AC-01 bis AC-06.
**Automatisiert** = Systemtest in `tests/ChaosCompass.Tests/Acceptance/AcceptanceTests.cs` (alle Schichten, echte SQLite-DB, nur poe.ninja-HTTP simuliert).
**Manuell** = Durchführung in der Oberfläche (`dotnet run`, http://localhost:5080).

## 1. Automatisierte Akzeptanztests

| ID | Kriterium | Vorbedingung / Eingabe | Erwartetes Ergebnis | Status |
|---|---|---|---|---|
| AT-01 | AC-01.1, AC-01.2 | League „Settlers", poe.ninja liefert Divine = 200 c | Erfolgsmeldung mit League-Namen; Snapshot mit Zeitstempel gespeichert; Divine-Kurs 200; alle Anfragen enthalten `league=Settlers` | ✅ bestanden |
| AT-02 | AC-01.3, NFR-03 | Erster Abruf erfolgreich, zweiter Abruf liefert HTTP 503 | Meldung enthält „503" und Hinweis auf gespeicherte Daten; Profit unverändert; kein zweiter Historienpunkt; keine Exception | ✅ bestanden |
| AT-03 | AC-02.1, AC-02.2 | Gruppe „Reguläre Essenzen", Kategorie Essence, Muster „Deafening", Regel Mittelwert; 2 passende Items à 3 c | Gruppe gespeichert, aktueller Wert 3,0 c, 2 Items zugeordnet | ✅ bestanden |
| AT-04 | AC-03.1–AC-03.3 | (a) Titel leer + Menge −1; (b) gültige Strategie mit 1 Kosten- und 2 Ertragspositionen | (a) 2 Validierungsfehler, nichts gespeichert; (b) nach „Neustart" (neuer DB-Kontext) mit 3 Positionen vorhanden | ✅ bestanden |
| AT-05 | AC-04.1 | Menge „Reguläre Essenzen" von 40 auf 80 erhöhen; danach löschen | Netto-Profit steigt sofort um 40 × 3 = 120 c; nach Löschen nicht mehr vorhanden | ✅ bestanden |
| AT-06 | AC-05.1, AC-05.2 | Strategien „Klein" (30 c) und „Essence Farming" (150 c) | Reihenfolge Essence Farming vor Klein; Netto 150 c = 0,8 div (gerundet); Anteil reguläre Essenzen 60 % | ✅ bestanden |
| AT-07 | AC-06.1 | 3 Abrufe an 3 Tagen mit Essenzpreisen 3 / 2 / 1 c | 3 Profit-Datenpunkte, fallend; Gruppenverlauf 3 → 2 → 1 | ✅ bestanden |
| AT-08 | NFR-01 | 50 Strategien mit je 13 Positionen | Ranking-Berechnung inkl. Sortierung < 500 ms (gemessen: wenige ms) | ✅ bestanden |
| AT-09 | AC-01.1, NFR-03 | poe.ninja liefert die Leagues Covens, Hardcore Covens, Standard; danach Abruf für Covens; danach HTTP 503 | Liste mit 3 Leagues; vorausgewählt zuerst „Standard" (DefaultLeague), nach dem Abruf „Covens"; bei 503 leere Liste (freie Eingabe) mit „Covens" vorbelegt | ✅ bestanden |
| AT-11 | REQ-06 (Ergänzung #17) | Strategie mit Kosten 100 × Chaos Orb, Ertrag 0,5 × Watcher's Eye (kein poe.ninja-Preis) und 1 × Golden Oil (10 c); danach eigene Preise Watcher's Eye = 1000 c, Golden Oil = 30 c | Vorher −90 c und Watcher's Eye als „ohne Preis"; nachher 430 c, keine fehlenden Preise; eigener Preis überschreibt poe.ninja | ✅ bestanden |
| AT-10 | AC-02.1, AC-02.2 | Gruppe „Blight Oils" (Mittelwert) mit Golden 10 c, Silver 2 c, Clear 0,1 c; danach Regel gewichtet mit Silver = 2, Golden = 1 | Vorher 4,03 c; nachher (2 × 2 + 1 × 10) / 3 = 4,67 c; Clear Oil 0 %, Silver Oil 66,67 %; Summe der Beiträge = Gruppenwert | ✅ bestanden |

## 2. Manuelle Akzeptanztests (Oberfläche)

> Vor der Abgabe in der eigenen Umgebung durchführen und Spalte „Ergebnis" ausfüllen.

| ID | Kriterium | Schritte / Eingabe | Erwartetes Ergebnis | Ergebnis |
|---|---|---|---|---|
| MT-01 | AC-01.1, NFR-02 | Startseite → League „Covens" (aktuelle League) oder „Standard" → „Marktdaten aktualisieren" | Ladeindikator sichtbar; nach ≤ 10 s grüne Meldung „… Preise für "Standard" geladen"; Datenstand aktualisiert | ✅ bestanden |
| MT-02 | AC-01.3, NFR-03 | WLAN ausschalten → „Marktdaten aktualisieren" | Rote verständliche Meldung („nicht erreichbar … Internetverbindung"), Ranking weiter sichtbar, kein Absturz | ✅ bestanden |
| MT-03 | AC-02.1, AC-02.2 | Item-Gruppen → Name „Alle Fossilien", Kategorie „Fossil", Muster leer, Regel Mittelwert → „Gruppe anlegen" | Gruppe erscheint in Tabelle mit Itemanzahl > 0 und Wert in Chaos (nach Marktdaten-Abruf) | ✅ bestanden |
| MT-04 | AC-03.2 | Neue Strategie → Titel leer lassen, Menge −1 → Speichern | Fehlermeldungen „Titel ist ein Pflichtfeld" und „darf nicht negativ sein"; keine Speicherung | ✅ bestanden |
| MT-05 | AC-03.1, AC-03.3, NFR-04 | Neue Strategie mit 2 Kosten- und 2 Ertragspositionen anlegen (Zeit stoppen) → Anwendung beenden und neu starten | Anlegen < 3 Minuten; Autovervollständigung schlägt Item-Namen vor (REQ-10); Strategie nach Neustart vorhanden | ✅ bestanden |
| MT-06 | AC-04.1 | Strategie bearbeiten, Ertragsmenge ändern → Speichern | Detailseite zeigt sofort neuen Netto-Profit | ✅ bestanden |
| MT-07 | AC-04.2 | Strategie bearbeiten → „Löschen" | Sicherheitsabfrage erscheint; „Abbrechen" behält Strategie; „Ja, endgültig löschen" entfernt sie | ✅ bestanden |
| MT-08 | AC-05.1, NFR-04 | Startseite mit ≥ 2 Strategien | Tabelle absteigend nach Netto-Profit; Spalten Brutto, Kosten, Netto c, Netto div; alle Werte mit genau 1 Nachkommastelle | ✅ bestanden |
| MT-09 | AC-05.2 | Klick auf Strategienamen | Detailseite mit prozentualer Zusammensetzung des Ertrags je Item/Gruppe | ✅ bestanden |
| MT-10 | AC-06.2 | Nach ≥ 2 Abrufen Detailseite einer Strategie öffnen, zwischen Chaos/Divine umschalten | Liniendiagramm, X-Achse Datum/Uhrzeit, Y-Achse Profit/Std. | ✅ bestanden |
| MT-12 | AC-01.1 | Startseite öffnen (mit Internet); danach ohne Internet neu laden | Mit Internet: Auswahlliste mit den aktiven Leagues, zuletzt genutzte League vorausgewählt. Ohne Internet: Textfeld mit Hinweis „League-Liste konnte nicht geladen werden" | ✅ bestanden |
| MT-13 | AC-02.1, AC-02.2 | Item-Gruppen → „Details" bei „Blight Oils" nach einem Abruf; Gewicht von Golden Oil auf 2 ändern, speichern | Tabelle mit Preis, Gewicht, Drop-Chance und Beitrag je Öl; Erwartungswert = Summe der Beiträge; nach dem Speichern neue Drop-Chancen und neuer Wert | ✅ bestanden |
| MT-14 | REQ-06 (Ergänzung #17) | Menü „Eigene Preise" → Item „Watcher's Eye (ilvl 87)" auf 2000 c ändern → Ranking öffnen | Preis gespeichert mit Datum; Netto-Profit von „The Feared" steigt um (37 / 22) × 500 c ≈ 840,9 c | ✅ bestanden |
| MT-15 | REQ-01 (#18, #19) | Startseite → „Covens" → „Marktdaten aktualisieren" → Strategie „The Feared" öffnen | Fragmente, Cortex, Gems, Maven's Chisels und Einfluss-Exalts haben Preise; „ohne Preis" erscheint nicht | ✅ bestanden |
| MT-11 | NFR-07 | Frischer Klon des Repos → Schritte aus README | Anwendung startet in < 5 Minuten | ✅ bestanden |
