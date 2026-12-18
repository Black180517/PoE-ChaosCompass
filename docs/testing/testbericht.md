# Testbericht

> Stand: Release v1.0 · Testumgebung: .NET SDK 8.0, Linux x64 (CI-ähnliche Umgebung), SQLite In-Memory für Integrationstests

## 1. Zusammenfassung

| Kennzahl | Wert |
|---|---|
| Automatisierte Testfälle gesamt | **109** (78 Unit, 20 Integration, 11 System/Akzeptanz) |
| Ergebnis | **109 bestanden, 0 fehlgeschlagen, 0 übersprungen** |
| Zeilenabdeckung Kernlogik (Domain, Application, Infrastructure) | **94,4 %** (1112 von 1178 Zeilen) |
| Zweigabdeckung | **92,9 %** |
| Linter (`dotnet format --verify-no-changes`) | ohne Befund |
| Compiler/Analyzer-Warnungen | 0 (Warnungen werden als Fehler behandelt) |

NFR-05 (≥ 80 % Coverage der Kernlogik) ist damit erfüllt.

## 2. Abdeckung je Projekt

| Projekt | Zeilen | Zweige | Bemerkung |
|---|---|---|---|
| ChaosCompass.Domain | 97,3 % | 100 % | Nicht abgedeckt sind nur ungenutzte Getter/Setter von Entitäten |
| ChaosCompass.Application | 99,2 % | 96,3 % | |
| ChaosCompass.Infrastructure | 91,5 % | 89,5 % | `DependencyInjection` (nur Registrierung beim Start) wird durch den Start der Anwendung geprüft, nicht durch Unit-Tests |
| ChaosCompass.Web | – | – | UI bewusst nicht in der Coverage; Abdeckung durch manuelle Akzeptanztests MT-01 bis MT-15 |

## 3. Ergebnisse nach Teststufe

| Stufe | Testfälle | Ergebnis | Geprüfte Anforderungen |
|---|---|---|---|
| Unit | TC-01 bis TC-22, TC-30 bis TC-36, TC-39, TC-40, TC-42 bis TC-44, TC-47, TC-48 (78 Testfälle) | ✅ | REQ-02 bis REQ-07, REQ-10, NFR-03, NFR-04 |
| Integration | TC-23 bis TC-29, TC-37, TC-38, TC-41, TC-45, TC-46, TC-49 (20 Testfälle) | ✅ | REQ-01, REQ-02, REQ-05, REQ-08, NFR-02, NFR-03 |
| System/Akzeptanz | AT-01 bis AT-11 | ✅ | AC-01 bis AC-06, REQ-03, REQ-04, NFR-01, NFR-03 |
| Manuell (UI) | MT-01 bis MT-15 | siehe `akzeptanztests.md` | AC-04.2, AC-06.2, NFR-02, NFR-04, NFR-07, REQ-10 |

## 4. Gefundene Fehler

| ID | Gefunden durch | Beschreibung | Schwere | Status |
|---|---|---|---|---|
| BUG-01 (GitHub-Issue) | TC-24 (Integrationstest `Strategie_UpdateErsetztPositionen_DeleteEntferntAlles`) | Beim Bearbeiten einer Strategie wurden die alten Positionen nicht gelöscht, sondern blieben als verwaiste Zeilen (`StrategyId = NULL`) in der Datenbank. Ursache: die Beziehung Strategie → Position war in EF Core optional, weil der Fremdschlüssel als Shadow-Property nullable angelegt wurde. Gleiches Problem bei Gruppengewichten und Marktpreisen. | Mittel (Datenmüll wächst mit jeder Änderung, keine falschen Berechnungen) | Behoben: Beziehungen in `AppDbContext` mit `.IsRequired()` konfiguriert, Test grün |
| BUG-02 (GitHub-Issue) | Statische QS (Linter) | Namensregel für private Felder (`_camelCase`) griff auch für Konstanten und statische Felder | Niedrig | Behoben: eigene Regeln für Konstanten (PascalCase) und statische Felder (`s_camelCase`) in `.editorconfig` |
| BUG-03 (GitHub-Issue) | MT-01 (manueller Akzeptanztest mit echter API, 17.12.2026) | „Marktdaten aktualisieren" scheiterte für jede League mit HTTP 404. Ursache: poe.ninja liefert Essenzen, Öle, Fossilien, Scarabs und Divination Cards nicht mehr über die Stash-Item-Übersicht (`/poe1/api/economy/stash/current/item/overview`), sondern über die Exchange-Übersicht (`/poe1/api/economy/exchange/current/overview`) mit anderem JSON-Format (Namen in `items[]`, Preise in `lines[].primaryValue`). Die Währungs-Übersicht funktionierte weiterhin. | Hoch (Kernfunktion US-01 nicht nutzbar) | Behoben: neuer Parser `PoeNinjaParser.ParseExchange`, Endpunkt in `PoeNinjaOptions.ItemPath` angepasst, Unit-/Integrationstests auf das neue Format umgestellt; Format live gegen poe.ninja geprüft |
| BUG-04 (GitHub-Issue) | Fachliches Review durch den Product Owner (18.12.2026) | Die Standardgruppe „Blight Oils" war mit dem arithmetischen Mittel aller Öle angelegt. Da seltene Öle (Golden, Silver) viel seltener droppen als günstige, war der Gruppenwert deutlich zu hoch. | Mittel (falsches Ranking bei Strategien mit Ölen) | Behoben: Gruppe nutzt den gewichteten Durchschnitt. Offizielle Drop-Gewichte gibt es nicht; angenommen wird, dass nur die fünf wertvollsten Öle zählen (Crimson 16, Black 8, Opalescent 4, Silver 2, Golden 1, je Stufe halb so häufig). Bestehende Datenbanken werden beim Start einmalig korrigiert; Werte sind in der Detailansicht der Gruppe änderbar. Tests TC-38, AT-10 |
| BUG-05 (GitHub-Issue) | Live-Prüfung der Fragment-Preise für die Strategie „The Feared" (18.12.2026) | Die Stash-Währungsübersicht von poe.ninja liefert nur noch 11 Währungen und 15 Fragmente. Orb of Dominance, Maven's Chisels, Einfluss-Exalts und die meisten Fragmente hatten deshalb keinen Preis. Dieselbe Ursache wie bei BUG-03: poe.ninja hat die Daten in die Exchange-Übersicht verlagert. | Hoch (viele Strategien mit fehlenden Preisen, zu niedrige Kosten/Erträge) | Behoben: Währung und Fragmente über die Exchange-Übersicht (107 bzw. 64 Einträge); die alte Fragment-Übersicht ergänzt nur noch fehlende Items (z. B. Reliquary Keys), doppelte Namen werden entfernt. AT-01 prüft die verwendeten Endpunkte |

## 5. Bekannte Einschränkungen
- Die echte poe.ninja-API wird in automatisierten Tests nicht aufgerufen (keine stabile Testumgebung, Rate-Limits). Das Format ist über die Parser- und Client-Tests abgesichert; der reale Abruf wird manuell mit MT-01 geprüft. Genau dieser manuelle Test hat BUG-03 aufgedeckt: Simulierte Antworten prüfen nur das Format, das der Entwickler erwartet, nicht das, was die API tatsächlich liefert.
- Die Infrastructure-Abdeckung ist gegenüber v0.9 leicht gesunken (91,5 %), weil `SchemaUpdater` und das Beispiel „The Feared" überwiegend Daten bzw. Startcode sind. Sie liegt weiter deutlich über NFR-05 (80 %).
- Die Startpreise der Uniques aus „The Feared" stammen aus der Tabelle eines Spielers (Reddit) und sind nur Startwerte. Unidentifizierte Uniques bewertet poe.ninja nicht; die Werte müssen auf der Seite „Eigene Preise" aktuell gehalten werden.
- Die Drop-Gewichte der Blight Oils sind eine Annahme (BUG-04), keine offiziellen Daten. Die Detailansicht zeigt die angenommenen Drop-Chancen offen an.
- poe.ninja gibt keine Stabilitätsgarantie für die API. Endpunkte sind deshalb in `appsettings.json` konfigurierbar (ADR-04).
- Die Zeitmessung für NFR-01 (AT-08) ist umgebungsabhängig; gemessen wurden wenige Millisekunden, also weit unter 500 ms.
