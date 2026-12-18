# Changelog

Alle wesentlichen Änderungen dieses Projekts. Format nach [Keep a Changelog](https://keepachangelog.com/de/1.1.0/), Versionierung nach [Semantic Versioning](https://semver.org/lang/de/).

## [1.0.0] – 2026-12-18
### Hinzugefügt
- Traceability-Matrix (`docs/traceability.md`), Reflexion (`docs/reflexion.md`), Offenlegung der KI-Nutzung (`docs/ki-nutzung.md`).
- README mit Installation, Start und Bedienung.
- Detailansicht für Item-Gruppen mit Drop-Chance, Beitrag je Item und Erwartungswert; Gruppen sind jetzt bearbeitbar (#15).
- League-Auswahl als Liste der aktiven Leagues von poe.ninja, mit Rückfall auf freie Eingabe (#16).
- Seite „Eigene Preise" für Items ohne poe.ninja-Preis, z. B. unidentifizierte Uniques (#17).
- Preise für Gems und Unique-Maps von poe.ninja (#18).
- Beispielstrategie „The Feared" aus den Daten eines Spielers (100 Runs, 22 Std.) mit Startpreisen für Uniques.
### Geändert
- Entwurfsdokument an den finalen Code angeglichen (Strategie mit einer Positionsliste, Repository-Methode `AddWithHistory`).
### Behoben
- BUG-03: Marktdaten-Abruf scheiterte mit HTTP 404, weil poe.ninja Item-Preise (Essenzen, Öle usw.) jetzt über die Exchange-Übersicht liefert. Neuer Parser für das Exchange-Format.
- BUG-05: Die meisten Währungen und Fragmente fehlten, weil poe.ninja sie nur noch in der Exchange-Übersicht liefert (#19).
- BUG-04: „Blight Oils" wurden mit dem Durchschnitt aller Öle bewertet. Jetzt gewichteter Durchschnitt der fünf wertvollsten Öle mit angenommenen Drop-Gewichten (#14).

## [0.9.0] – 2026-12-18
### Hinzugefügt
- Integrationstests für Repositories (SQLite) und poe.ninja-Client (simuliertes HTTP).
- Automatisierte Akzeptanztests AT-01 bis AT-08, inkl. Performance-Test für NFR-01.
- Testkonzept, Akzeptanztest-Spezifikation und Testbericht (`docs/testing/`).
### Behoben
- BUG-01: Beim Bearbeiten einer Strategie blieben alte Positionen als verwaiste Datensätze in der Datenbank.
- BUG-02: Linter-Namensregel für private Felder griff fälschlich auch für Konstanten und statische Felder.

## [0.3.0] – 2026-12-17
### Hinzugefügt
- Lauffähige Anwendung in vier Schichten (Domain, Application, Infrastructure, Web).
- Domänenlogik: Gruppenaggregation (Mittelwert, gewichteter Durchschnitt), Profitberechnung in Chaos und Divine.
- poe.ninja-Client mit Timeout und verständlichen Fehlermeldungen; SQLite-Persistenz mit Historie.
- Blazor-Oberfläche: Ranking, Strategie-Formular mit Autovervollständigung, Item-Gruppen, Verlaufsdiagramme.
- Coding-Standard mit `.editorconfig`, .NET-Analyzern und `dotnet format`.
- Unit-Tests für die Kernlogik.

## [0.2.0] – 2026-12-17
### Hinzugefügt
- Architekturdokumentation: Schichtenarchitektur, Alternativen, Komponenten- und Verteilungsdiagramm, ADR-01 bis ADR-05, Zuordnung ADR → NFR.
- Detailentwurf: Klassendiagramme, Sequenzdiagramme SD-01/SD-02, Aktivitätsdiagramm AD-01, ER-Diagramm, Entwurfsprinzipien und -muster.

## [0.1.0] – 2026-12-17
### Hinzugefügt
- Anforderungsdokument (Produktvision, Stakeholder, Epics, User Stories mit Akzeptanzkriterien, REQ-01 bis REQ-12, NFR-01 bis NFR-07) als Markdown im Repository.
