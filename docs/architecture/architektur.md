# Architektur: Chaos Compass

> Ordner: `docs/architecture/` · Bezug: Anforderungsdokument (`docs/requirements/`), LZ2

## 1. Architekturtreiber

Die Architektur wird vor allem durch die nichtfunktionalen Anforderungen bestimmt. Funktional ist das System klein (Einzelnutzer, lokale Datenhaltung), die Qualitätsziele sind aber klar messbar formuliert.

| Treiber | Quelle | Konsequenz für die Architektur |
|---|---|---|
| Fachlogik strikt von der UI getrennt, ≥ 80 % Coverage | NFR-05 | Eigene Domänenschicht ohne Abhängigkeit zu UI, Datenbank oder HTTP |
| Kein Absturz bei API-Fehlern, Weiterarbeit mit letztem Snapshot | NFR-03, AC-01.3 | API-Zugriff gekapselt hinter Schnittstelle, Fehler werden in ein Ergebnisobjekt übersetzt, Daten kommen immer aus der lokalen DB |
| Neuberechnung von 50 Strategien < 500 ms | NFR-01 | Berechnung rein im Speicher, ohne Netzwerkzugriff |
| Abruf in ≤ 10 s mit Ladeindikator | NFR-02 | Asynchroner Abruf, Timeout am HTTP-Client |
| Daten nur lokal, keine Telemetrie | NFR-06 | Lokale SQLite-Datei, Webserver nur auf `localhost` |
| C# / .NET 8, Start in < 5 Minuten | NFR-07 | Ein einziges Startprojekt (`dotnet run`), keine externe Datenbank oder Installation |

## 2. Gewählter Architekturstil: Schichtenarchitektur (strikt) mit Dependency Inversion

Das System ist ein **modularer Monolith in vier Schichten**. Die Schichten sind als eigene .NET-Projekte umgesetzt, damit der Compiler die erlaubten Abhängigkeiten erzwingt.

| Schicht | Projekt | Verantwortung |
|---|---|---|
| Präsentation | `ChaosCompass.Web` | Blazor-Oberfläche: Eingaben, Tabellen, Diagramme, Fehlermeldungen |
| Anwendung (Service) | `ChaosCompass.Application` | Anwendungsfälle steuern: Marktdaten aktualisieren, Strategien verwalten, Ranking erzeugen, Historie lesen. Definiert die Schnittstellen zu Datenbank und API (Ports) |
| Domäne (Geschäftslogik) | `ChaosCompass.Domain` | Entitäten und reine Berechnungslogik: Gruppenaggregation (REQ-03/04), Profitberechnung (REQ-06), Validierung |
| Infrastruktur (Datenzugriff) | `ChaosCompass.Infrastructure` | SQLite-Persistenz über EF Core (REQ-08), HTTP-Client für poe.ninja (REQ-01/02) |

**Strikte Schichtung:** Die Präsentation spricht nur mit der Anwendungsschicht, nie direkt mit Datenbank oder API. Einzige Ausnahme ist der *Composition Root* `Program.cs` im Web-Projekt: Er referenziert die Infrastruktur nur, um beim Start die Implementierungen im DI-Container zu registrieren und die Datenbank anzulegen. Die Razor-Seiten nutzen ausschließlich Services der Anwendungsschicht.
**Dependency Inversion:** Die Anwendungsschicht definiert Schnittstellen (`IMarketDataSource`, `IStrategyRepository`, `IMarketSnapshotRepository`, `IItemGroupRepository`), die Infrastruktur implementiert sie. Dadurch hängt die Fachlogik nicht von technischen Details ab und lässt sich mit Test-Doubles testen (NFR-05).

```mermaid
flowchart TB
    subgraph P["Präsentationsschicht (ChaosCompass.Web)"]
        UI["Blazor-Seiten<br/>Ranking, Strategien, Gruppen, Verlauf"]
    end
    subgraph A["Anwendungsschicht (ChaosCompass.Application)"]
        SVC["Services<br/>MarketDataService, StrategyService,<br/>RankingService, HistoryService"]
        PORTS["Ports (Interfaces)<br/>IMarketDataSource, IStrategyRepository,<br/>IMarketSnapshotRepository, IItemGroupRepository"]
    end
    subgraph D["Domänenschicht (ChaosCompass.Domain)"]
        DOM["Entitäten + Berechnung<br/>Strategy, ItemGroup, MarketSnapshot,<br/>ProfitCalculator, GroupValueAggregator"]
    end
    subgraph I["Infrastrukturschicht (ChaosCompass.Infrastructure)"]
        DB["EF-Core-Repositories<br/>(SQLite)"]
        API["PoeNinjaClient<br/>(HttpClient)"]
    end
    UI --> SVC
    SVC --> PORTS
    SVC --> DOM
    DB -. implementiert .-> PORTS
    API -. implementiert .-> PORTS
    DB --> DOM
    API --> EXT[("poe.ninja REST-API")]
    DB --> FILE[("chaoscompass.db<br/>lokale SQLite-Datei")]
```

### 2.1 Betrachtete Alternativen

| Alternative | Bewertung | Grund für Ablehnung |
|---|---|---|
| **Einfacher Monolith ohne Schichten** (alles im UI-Projekt) | Schnell zu bauen, ein Deployment | Verletzt NFR-05: Fachlogik wäre mit UI- und DB-Code vermischt und nicht isoliert testbar. Änderungen (z. B. Change Request) wirken überall. |
| **Client-Server mit separater REST-API + SPA** | Saubere Trennung, Frontend austauschbar | Zwei Prozesse und eine zusätzliche Netzwerkschnittstelle für einen Einzelnutzer ohne Mehrwert. Erhöht Installationsaufwand (NFR-07) und Fehlerquellen. |
| **Microservices** (z. B. Preis-Dienst, Strategie-Dienst) | Unabhängige Skalierung und Deployments | Keine Skalierungsanforderung, ein Entwickler, lokale Nutzung. Infrastrukturaufwand (Container, Monitoring) steht in keinem Verhältnis zum Nutzen. |
| **Event-driven** | Lose Kopplung über Ereignisse | Abläufe sind synchron und kurz (Knopfdruck → Abruf → Neuberechnung). Ereignisbus würde Nachvollziehbarkeit und Testbarkeit verschlechtern. |

Die Schichtenarchitektur ist laut Kurs vor allem für kleine bis mittlere Anwendungen geeignet und erfüllt die Haupttreiber Wartbarkeit/Testbarkeit (NFR-05) und Fehlertoleranz (NFR-03) bei minimalem Infrastrukturaufwand. Der bekannte Nachteil (zusätzlicher Code für Weiterreichen zwischen Schichten) wird bewusst in Kauf genommen.

## 3. Komponentendiagramm mit Schnittstellen

Notation: Rechtecke sind Komponenten, `«interface»`-Knoten sind Schnittstellen. Eine durchgezogene Linie mit „bietet an" entspricht der angebotenen Schnittstelle (Lollipop), eine gestrichelte Linie mit „benötigt" der benötigten Schnittstelle (Socket).

```mermaid
flowchart LR
    WEB["«component»<br/>WebUI"]
    MDS["«component»<br/>MarketDataService"]
    STS["«component»<br/>StrategyService"]
    RKS["«component»<br/>RankingService"]
    HIS["«component»<br/>HistoryService"]
    CALC["«component»<br/>ProfitEngine<br/>(Domain)"]
    NINJA["«component»<br/>PoeNinjaClient"]
    REPO["«component»<br/>SqlitePersistence"]

    IMD(["«interface»<br/>IMarketDataService"])
    IST(["«interface»<br/>IStrategyService"])
    IRK(["«interface»<br/>IRankingService"])
    IHI(["«interface»<br/>IHistoryService"])
    ISRC(["«interface»<br/>IMarketDataSource"])
    IREP(["«interface»<br/>IStrategyRepository<br/>IItemGroupRepository<br/>IMarketSnapshotRepository"])

    MDS -- bietet an --- IMD
    STS -- bietet an --- IST
    RKS -- bietet an --- IRK
    HIS -- bietet an --- IHI
    NINJA -- bietet an --- ISRC
    REPO -- bietet an --- IREP

    WEB -. benötigt .-> IMD
    WEB -. benötigt .-> IST
    WEB -. benötigt .-> IRK
    WEB -. benötigt .-> IHI
    MDS -. benötigt .-> ISRC
    MDS -. benötigt .-> IREP
    STS -. benötigt .-> IREP
    RKS -. benötigt .-> IREP
    HIS -. benötigt .-> IREP
    RKS --> CALC
    MDS --> CALC
```

| Schnittstelle | Angeboten von | Wichtige Operationen | Anforderungen |
|---|---|---|---|
| `IMarketDataService` | MarketDataService | `RefreshAsync(league)` → `RefreshResult` (Erfolg/Fehlermeldung) | REQ-01, REQ-02, REQ-08, NFR-02, NFR-03 |
| `IStrategyService` | StrategyService | `Create`, `Update`, `Delete`, `GetAll`, `Get(id)` | REQ-05 |
| `IRankingService` | RankingService | `GetRanking()` → sortierte Liste von `StrategyProfit`, `GetBreakdown(id)` | REQ-06, REQ-07 |
| `IHistoryService` | HistoryService | `GetProfitHistory(strategyId)`, `GetGroupHistory(groupId)` | REQ-09 |
| `IMarketDataSource` | PoeNinjaClient | `FetchAsync(league, ct)` → Liste von `MarketPrice` | REQ-01, REQ-02 |
| `I…Repository` | SqlitePersistence | CRUD, `GetLatestSnapshot()`, `AddSnapshot()` | REQ-05, REQ-08 |

## 4. Verteilungsdiagramm

Die gesamte Anwendung läuft auf dem Rechner des Nutzers. Der einzige externe Knoten ist poe.ninja.

```mermaid
flowchart LR
    subgraph PC["«device» Rechner des Spielers (Windows/Linux/macOS)"]
        subgraph RT["«execution environment» .NET 8 Runtime"]
            APP["«artifact»<br/>ChaosCompass.Web.dll<br/>(Kestrel auf http://localhost:5080)"]
        end
        BR["«execution environment»<br/>Webbrowser"]
        DBF[("«artifact»<br/>chaoscompass.db (SQLite)")]
        BR -- "HTTP/SignalR (localhost)" --> APP
        APP -- "Dateizugriff" --> DBF
    end
    NINJA["«device» poe.ninja-Server"]
    APP -- "HTTPS / JSON (nur lesend)" --> NINJA
```

## 5. Architekturentscheidungen (ADRs)

| ID | Titel | Status |
|---|---|---|
| [ADR-01](adr/ADR-01-schichtenarchitektur.md) | Schichtenarchitektur mit Dependency Inversion | Akzeptiert |
| [ADR-02](adr/ADR-02-blazor-lokal.md) | Lokale Blazor-Server-Webanwendung als Oberfläche | Akzeptiert |
| [ADR-03](adr/ADR-03-sqlite-efcore.md) | SQLite mit EF Core als lokale Persistenz | Akzeptiert |
| [ADR-04](adr/ADR-04-fehlertoleranter-api-zugriff.md) | Fehlertoleranter API-Zugriff mit Snapshot-Fallback | Akzeptiert |
| [ADR-05](adr/ADR-05-berechnung-im-speicher.md) | Profitberechnung im Speicher auf dem letzten Snapshot | Akzeptiert |

## 6. Zuordnung: Architekturentscheidung → nichtfunktionale Anforderung

| NFR | Unterstützt durch | Taktik (nach Bass/Clements/Kazman) |
|---|---|---|
| NFR-01 Performance Neuberechnung | ADR-05, ADR-01 | Ressourcenbedarf steuern: effiziente Berechnung im Speicher, kein I/O im kritischen Pfad |
| NFR-02 Performance API-Abruf | ADR-04, ADR-02 | Timeout, asynchroner Abruf, Ladeindikator in der UI |
| NFR-03 Fehlertoleranz | ADR-04, ADR-03 | Fehler erkennen (Timeout, HTTP-Status), Fehler beheben (Exception Handling, Fallback auf letzten Snapshot) |
| NFR-04 Bedienbarkeit | ADR-02 | Formulare mit Validierung und Autovervollständigung im Browser |
| NFR-05 Wartbarkeit & Testbarkeit | ADR-01, ADR-03 | Kohäsion erhöhen (eine Schicht, ein Zweck), Kopplung senken (Kapselung über Interfaces) |
| NFR-06 Datenschutz | ADR-02, ADR-03 | Zugriff beschränken: Server bindet nur an `localhost`, Daten nur in lokaler Datei |
| NFR-07 Portabilität & Installation | ADR-02, ADR-03 | Ein Startprojekt, eingebettete Datenbank ohne Installation |
