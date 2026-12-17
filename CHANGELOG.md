# Changelog

Alle wesentlichen Änderungen dieses Projekts. Format nach [Keep a Changelog](https://keepachangelog.com/de/1.1.0/), Versionierung nach [Semantic Versioning](https://semver.org/lang/de/).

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
