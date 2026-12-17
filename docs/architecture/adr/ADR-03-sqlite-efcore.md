# ADR-03: SQLite mit EF Core als lokale Persistenz

## Kontext
- Strategien, Item-Gruppen, Marktpreise und Profite müssen dauerhaft mit Zeitstempel gespeichert werden (REQ-08, AC-03.3, AC-06.1).
- Bei API-Ausfall muss mit dem letzten Snapshot weitergearbeitet werden (NFR-03).
- Daten dürfen nur lokal liegen (NFR-06), die Installation muss in unter 5 Minuten möglich sein (NFR-07).

## Entscheidung
Die Daten werden in einer **eingebetteten SQLite-Datei** (`chaoscompass.db`) gespeichert. Der Zugriff erfolgt über **Entity Framework Core** in der Infrastrukturschicht; das Schema wird beim Start automatisch angelegt.

Betrachtete Alternativen: **JSON-Dateien** (einfach, aber keine Abfragen über die Historie und Risiko inkonsistenter Schreibvorgänge), **PostgreSQL/SQL Server** (separate Installation, verletzt NFR-07), **LiteDB** (dokumentenorientiert, weniger verbreitet, kein relationales Datenmodell für die Historie).

## Status
Akzeptiert

## Konsequenzen
+ Keine Installation, eine Datei, die vollständig beim Nutzer bleibt (NFR-06, NFR-07).
+ Historie lässt sich per Abfrage nach Zeitstempel auswerten (REQ-09).
+ Für Integrationstests kann eine SQLite-In-Memory-Datenbank genutzt werden.
- EF Core erhöht Startzeit und Abhängigkeiten leicht.
- Kein gleichzeitiger Mehrbenutzerzugriff (laut Scope auch nicht nötig).
