# ADR-02: Lokale Blazor-Server-Webanwendung als Oberfläche

## Kontext
- Laut Produktvision ist eine „lokale Desktop- bzw. Web-Anwendung" vorgesehen; Pflichtsprache ist C# / .NET 8 (NFR-07).
- Die Lehrenden müssen die Anwendung in unter 5 Minuten bauen und starten können, ggf. nicht unter Windows (NFR-07).
- US-06 verlangt Liniendiagramme, NFR-04 eine einfache, selbsterklärende Oberfläche.
- Es dürfen keine Daten an Dritte gehen (NFR-06).

## Entscheidung
Die Oberfläche wird mit **ASP.NET Core Blazor (Interactive Server)** umgesetzt. Die Anwendung startet mit `dotnet run` einen Kestrel-Server, der ausschließlich an `localhost` gebunden ist; die Bedienung erfolgt im Browser.

Betrachtete Alternativen: **WPF** (nur Windows, verletzt Portabilität für die Bewertung), **WinForms** (nur Windows, veraltete Diagrammunterstützung), **Avalonia** (plattformübergreifend, aber zusätzliche Einarbeitung und weniger Beispiele), **Konsolenanwendung** (keine Diagramme, schlechte Bedienbarkeit).

## Status
Akzeptiert

## Konsequenzen
+ Läuft auf Windows, Linux und macOS mit dem .NET-8-SDK (NFR-07).
+ Diagramme per SVG direkt in Razor-Komponenten ohne externe JS-Bibliothek oder CDN (NFR-06).
+ Kein separates Frontend-Projekt und keine REST-API nötig.
- Nutzer muss einen Browser öffnen; das wirkt weniger wie eine Desktop-Anwendung.
- UI-Logik in Razor-Komponenten ist schwerer automatisiert zu testen; deshalb bleibt die Logik in der Anwendungsschicht (ADR-01).
