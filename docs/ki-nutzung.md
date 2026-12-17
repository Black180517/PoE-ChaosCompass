# Offenlegung der KI-Nutzung

Gemäß Aufgabenstellung wird hier offengelegt, wofür generative KI eingesetzt wurde, mit welchen Prompts (sinngemäß) und was selbst geprüft oder verändert wurde.

**Eingesetztes Werkzeug:** Claude (Anthropic), Modell Claude Opus 5.5, über Claude Code.

## 1. Ohne KI erstellt
- **Anforderungsdokument** (`docs/requirements/anforderungsdokument.md`): Themenwahl, Produktvision, Stakeholder, User Stories, Akzeptanzkriterien, REQ-01 bis REQ-12 und NFR-01 bis NFR-07 wurden selbst erstellt und vom Lehrenden abgenommen. Die KI hat das Word-Dokument nur ins Markdown-Format übertragen.
- **Reflexion** (`docs/reflexion.md`).

## 2. Mit KI erstellt

| Artefakt | Sinngemäßer Prompt | Was die KI geliefert hat |
|---|---|---|
| Architektur (`docs/architecture/`) | „Erstelle auf Basis meines Anforderungsdokuments und der Vorlesungsfolien zur Architektur die Architekturdokumentation: Stil mit Begründung und Alternativen, Komponentendiagramm, mindestens drei ADRs, Zuordnung zu den NFRs." | Entwurf von `architektur.md` und ADR-01 bis ADR-05 in Mermaid |
| Detailentwurf (`docs/design/`) | „Erstelle Klassendiagramm, zwei Sequenz-/Aktivitätsdiagramme, ER-Modell und Entwurfsprinzipien passend zur Architektur." | Entwurf von `entwurf.md` |
| Implementierung (`src/`) | „Setze den Entwurf in C# .NET 8 mit Blazor, EF Core und SQLite um; Coding-Standard mit Linter." | Quellcode aller vier Projekte, `.editorconfig`, `Directory.Build.props` |
| Tests (`tests/`, `docs/testing/`) | „Schreibe Unit-, Integrations- und Akzeptanztests aus den Akzeptanzkriterien, Ziel ≥ 80 % Coverage; Testkonzept und Testbericht." | Testcode, Testdokumente |
| Traceability, README, CHANGELOG | „Erstelle die Traceability-Matrix von der Anforderung bis zum Testfall sowie README und CHANGELOG." | `traceability.md`, `README.md`, `CHANGELOG.md` |

## 3. Eigene Prüfung und Änderungen

> **Von Moritz auszufüllen.** Hier konkret eintragen, was selbst geprüft, verstanden, nachgerechnet oder geändert wurde. Beispiele für sinnvolle Einträge:

- [ ] Anwendung nach README gestartet und manuelle Akzeptanztests MT-01 bis MT-11 selbst durchgeführt (Ergebnisse in `docs/testing/akzeptanztests.md` eingetragen).
- [ ] Profitformel und Beispielwerte in den Tests von Hand nachgerechnet (40 × 3 + 2 × 40 − 50 = 150 c).
- [ ] Jedes ADR gelesen und die Begründung nachvollzogen; ggf. Formulierungen angepasst.
- [ ] Diagramme mit dem Code verglichen (Klassennamen, Methoden).
- [ ] poe.ninja-Endpunkte mit der echten API geprüft (aktueller League-Name).
- [ ] Eigene Änderungen: …

## 4. Einschätzung
> **Von Moritz auszufüllen:** Wo hat die KI geholfen, wo musste korrigiert werden, was wurde dabei gelernt?
