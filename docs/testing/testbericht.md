# Testbericht

> Stand: Release v1.0 · Testumgebung: .NET SDK 8.0, Linux x64 (CI-ähnliche Umgebung), SQLite In-Memory für Integrationstests

## 1. Zusammenfassung

| Kennzahl | Wert |
|---|---|
| Automatisierte Testfälle gesamt | **84** (62 Unit, 14 Integration, 8 System/Akzeptanz) |
| Ergebnis | **84 bestanden, 0 fehlgeschlagen, 0 übersprungen** |
| Zeilenabdeckung Kernlogik (Domain, Application, Infrastructure) | **96,2 %** (636 von 661 Zeilen) |
| Zweigabdeckung | **94,6 %** |
| Linter (`dotnet format --verify-no-changes`) | ohne Befund |
| Compiler/Analyzer-Warnungen | 0 (Warnungen werden als Fehler behandelt) |

NFR-05 (≥ 80 % Coverage der Kernlogik) ist damit erfüllt.

## 2. Abdeckung je Projekt

| Projekt | Zeilen | Zweige | Bemerkung |
|---|---|---|---|
| ChaosCompass.Domain | 97,1 % | 100 % | Nicht abgedeckt sind nur ungenutzte Getter/Setter von Entitäten |
| ChaosCompass.Application | 100 % | 95,8 % | |
| ChaosCompass.Infrastructure | 93,4 % | 91,3 % | `DependencyInjection` (nur Registrierung beim Start) wird durch den Start der Anwendung geprüft, nicht durch Unit-Tests |
| ChaosCompass.Web | – | – | UI bewusst nicht in der Coverage; Abdeckung durch manuelle Akzeptanztests MT-01 bis MT-11 |

## 3. Ergebnisse nach Teststufe

| Stufe | Testfälle | Ergebnis | Geprüfte Anforderungen |
|---|---|---|---|
| Unit | TC-01 bis TC-22, TC-30 (62 Testmethoden) | ✅ | REQ-02 bis REQ-07, REQ-10, NFR-03, NFR-04 |
| Integration | TC-23 bis TC-29 (14 Testmethoden) | ✅ | REQ-01, REQ-02, REQ-05, REQ-08, NFR-02, NFR-03 |
| System/Akzeptanz | AT-01 bis AT-08 | ✅ | AC-01 bis AC-06, NFR-01 |
| Manuell (UI) | MT-01 bis MT-11 | siehe `akzeptanztests.md` | AC-04.2, AC-06.2, NFR-02, NFR-04, NFR-07, REQ-10 |

## 4. Gefundene Fehler

| ID | Gefunden durch | Beschreibung | Schwere | Status |
|---|---|---|---|---|
| BUG-01 (GitHub-Issue) | TC-24 (Integrationstest `Strategie_UpdateErsetztPositionen_DeleteEntferntAlles`) | Beim Bearbeiten einer Strategie wurden die alten Positionen nicht gelöscht, sondern blieben als verwaiste Zeilen (`StrategyId = NULL`) in der Datenbank. Ursache: die Beziehung Strategie → Position war in EF Core optional, weil der Fremdschlüssel als Shadow-Property nullable angelegt wurde. Gleiches Problem bei Gruppengewichten und Marktpreisen. | Mittel (Datenmüll wächst mit jeder Änderung, keine falschen Berechnungen) | Behoben: Beziehungen in `AppDbContext` mit `.IsRequired()` konfiguriert, Test grün |
| BUG-02 (GitHub-Issue) | Statische QS (Linter) | Namensregel für private Felder (`_camelCase`) griff auch für Konstanten und statische Felder | Niedrig | Behoben: eigene Regeln für Konstanten (PascalCase) und statische Felder (`s_camelCase`) in `.editorconfig` |
| BUG-03 (GitHub-Issue) | MT-01 (manueller Akzeptanztest mit echter API, 17.12.2026) | „Marktdaten aktualisieren" scheiterte für jede League mit HTTP 404. Ursache: poe.ninja liefert Essenzen, Öle, Fossilien, Scarabs und Divination Cards nicht mehr über die Stash-Item-Übersicht (`/poe1/api/economy/stash/current/item/overview`), sondern über die Exchange-Übersicht (`/poe1/api/economy/exchange/current/overview`) mit anderem JSON-Format (Namen in `items[]`, Preise in `lines[].primaryValue`). Die Währungs-Übersicht funktionierte weiterhin. | Hoch (Kernfunktion US-01 nicht nutzbar) | Behoben: neuer Parser `PoeNinjaParser.ParseExchange`, Endpunkt in `PoeNinjaOptions.ItemPath` angepasst, Unit-/Integrationstests auf das neue Format umgestellt; Format live gegen poe.ninja geprüft |

## 5. Bekannte Einschränkungen
- Die echte poe.ninja-API wird in automatisierten Tests nicht aufgerufen (keine stabile Testumgebung, Rate-Limits). Das Format ist über die Parser- und Client-Tests abgesichert; der reale Abruf wird manuell mit MT-01 geprüft. Genau dieser manuelle Test hat BUG-03 aufgedeckt: Simulierte Antworten prüfen nur das Format, das der Entwickler erwartet, nicht das, was die API tatsächlich liefert.
- poe.ninja gibt keine Stabilitätsgarantie für die API. Endpunkte sind deshalb in `appsettings.json` konfigurierbar (ADR-04).
- Die Zeitmessung für NFR-01 (AT-08) ist umgebungsabhängig; gemessen wurden wenige Millisekunden, also weit unter 500 ms.
