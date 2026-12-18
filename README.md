# Chaos Compass

Lokale Anwendung für *Path of Exile*-Spieler: Farming-Strategien erfassen, aktuelle Marktpreise von [poe.ninja](https://poe.ninja) abrufen und alle Strategien nach **Netto-Profit pro Stunde** (Chaos und Divine Orbs) vergleichen, inklusive Preis- und Profitverlauf.

Projekt im Modul *Software Engineering*, WS 2026/27, HS Flensburg.

## Voraussetzungen
- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows, Linux oder macOS). Prüfen mit `dotnet --version` (muss mit `8.` beginnen).
- Ein Webbrowser.
- Für den Abruf von Marktdaten: Internetverbindung (alle anderen Funktionen arbeiten offline).

## Installation und Start

```bash
git clone <URL dieses Repositories>
cd <Repository-Ordner>
dotnet run --project src/ChaosCompass.Web
```

Dann im Browser **http://localhost:5080** öffnen. Beim ersten Start wird die Datenbank `chaoscompass.db` im Ordner `src/ChaosCompass.Web` angelegt und mit Beispiel-Item-Gruppen und einer Beispielstrategie gefüllt.

Beenden mit `Strg + C` im Terminal.

## Bedienung
1. **Marktdaten laden:** Auf der Startseite die League aus der Liste wählen (die Liste kommt von poe.ninja; ist poe.ninja nicht erreichbar, erscheint stattdessen ein Textfeld für den League-Namen) und **„Marktdaten aktualisieren"** klicken. Bei Fehlern (kein Internet, poe.ninja überlastet) erscheint eine Meldung und die Anwendung arbeitet mit den zuletzt gespeicherten Daten weiter.
2. **Item-Gruppen** (Menü „Item-Gruppen"): Gruppen wie „Reguläre Essenzen" über API-Kategorie und Namensmuster (regulärer Ausdruck) definieren. Berechnungsregel: Mittelwert oder gewichteter Durchschnitt (Gewichte je Zeile `Item-Name=Gewicht`). Über **„Details"** öffnet sich je Gruppe eine Ansicht mit Preis, Drop-Chance und Beitrag jedes Items zum Erwartungswert; dort lässt sich die Gruppe auch bearbeiten. Hinweis: Die Drop-Gewichte der Gruppe „Blight Oils" sind eine Annahme (nur die fünf wertvollsten Öle, je Stufe halb so häufig), da es keine offiziellen Daten gibt.
3. **Eigene Preise** (Menü „Eigene Preise"): Preise für Items eintragen, die poe.ninja nicht bewertet (z. B. unidentifizierte Uniques). Sie gelten überall und haben Vorrang vor poe.ninja. Die Beispielstrategie „The Feared" bringt Startwerte aus Spielerdaten mit, die selbst geprüft werden sollten.
4. **Strategie anlegen** (Menü „Neue Strategie"): Titel, League, optional Quelle, dann Kosten- und Ertragspositionen pro Stunde. Eine Position ist ein Einzel-Item (mit Autovervollständigung) oder eine Gruppe.
5. **Ranking** (Startseite): Alle Strategien absteigend nach Netto-Profit/Std. Ein Klick auf den Namen zeigt die Zusammensetzung des Ertrags und den Profitverlauf als Diagramm.

## Entwicklung

```bash
dotnet build                                  # Bauen (Warnungen = Fehler)
dotnet test                                   # Alle Tests (Unit, Integration, Akzeptanz)
dotnet test --collect:"XPlat Code Coverage"   # Mit Testabdeckung
dotnet format --verify-no-changes             # Linter / Coding-Standard
```

Konfiguration in `src/ChaosCompass.Web/appsettings.json`: Port (`Urls`), Datenbankdatei, Standard-League und poe.ninja-Endpunkte (`PoeNinja`).

## Projektstruktur

```
src/
  ChaosCompass.Domain/          Entitäten und Berechnungslogik (keine Abhängigkeiten)
  ChaosCompass.Application/     Services (Anwendungsfälle) und Schnittstellen (Ports)
  ChaosCompass.Infrastructure/  SQLite (EF Core) und poe.ninja-Client
  ChaosCompass.Web/             Blazor-Oberfläche, Composition Root
tests/ChaosCompass.Tests/       Unit-, Integrations- und Akzeptanztests
docs/
  requirements/              Anforderungsdokument
  architecture/              Architektur und ADRs
  design/                    Klassen-, Sequenz-, Aktivitäts- und ER-Diagramm
  testing/                   Testkonzept, Akzeptanztests, Testbericht
  traceability.md            Traceability-Matrix
  coding-standard.md         Coding-Standard
  reflexion.md               Reflexion
  ki-nutzung.md              Offenlegung der KI-Nutzung
```

## Datenschutz
Alle Daten bleiben in der lokalen Datei `chaoscompass.db`. Die Anwendung ist nur von diesem Rechner erreichbar (`localhost`) und sendet keine Telemetrie. An poe.ninja werden ausschließlich lesende Anfragen mit League-Namen und Kategorie gesendet.
