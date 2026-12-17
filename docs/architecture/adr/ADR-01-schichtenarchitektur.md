# ADR-01: Schichtenarchitektur mit Dependency Inversion

## Kontext
- Die Fachlogik (Profitberechnung, Gruppenaggregation, API-Parsing) muss mit mindestens 80 % Coverage automatisiert testbar sein (NFR-05).
- Das System ist ein Einzelnutzer-Werkzeug mit einem Entwickler; es gibt keine Skalierungsanforderung.
- Anforderungen können sich im Projektverlauf ändern; Änderungen sollen sich möglichst lokal umsetzen lassen.

## Entscheidung
Das System wird als modularer Monolith in vier strikt geschichteten .NET-Projekten umgesetzt: `Web` → `Application` → `Domain`, `Infrastructure` → `Application`/`Domain`.
Die Anwendungsschicht definiert die Schnittstellen zu Datenbank und API, die Infrastruktur implementiert sie (Dependency Inversion).

Begründung: Klare Trennung der Anliegen, Fachlogik ohne technische Abhängigkeiten testbar, geringer Infrastrukturaufwand. Microservices, Client-Server mit eigener REST-API und ein Monolith ohne Schichten wurden betrachtet und verworfen (siehe `architektur.md`, Abschnitt 2.1).

## Status
Akzeptiert

## Konsequenzen
+ Domäne und Services sind ohne Datenbank und Netzwerk unit-testbar (NFR-05).
+ Projektreferenzen erzwingen die Schichtung zur Compile-Zeit.
+ Änderungen an Technik (z. B. anderer API-Endpunkt) bleiben in der Infrastruktur.
- Mehr Projekte und Interfaces als bei einem einfachen Monolithen.
- Daten müssen teilweise zwischen Schichten gemappt werden (DTOs/ViewModels).
