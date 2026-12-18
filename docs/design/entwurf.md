# Detailentwurf: Chaos Compass

> Ordner: `docs/design/` · Bezug: `docs/architecture/architektur.md`, LZ3

## 1. Klassendiagramm der zentralen Klassen

### 1.1 Domänenschicht (`ChaosCompass.Domain`)

```mermaid
classDiagram
    direction LR

    class Strategy {
        +int Id
        +string Title
        +string League
        +string? Source
        +List~StrategyPosition~ Positions
        +IEnumerable~StrategyPosition~ Costs
        +IEnumerable~StrategyPosition~ Yields
        +Validate() IReadOnlyList~string~
    }

    class StrategyPosition {
        +int Id
        +PositionKind Kind
        +ReferenceType ReferenceType
        +string ReferenceName
        +decimal QuantityPerHour
        +string DisplayKey
    }

    class PositionKind {
        <<enumeration>>
        Cost
        Yield
    }

    class ReferenceType {
        <<enumeration>>
        Item
        Group
    }

    class ItemGroup {
        +int Id
        +string Name
        +string Category
        +string NamePattern
        +AggregationRule Rule
        +List~GroupWeight~ Weights
        +Matches(MarketPrice price) bool
    }

    class GroupWeight {
        +string ItemName
        +decimal Weight
    }

    class AggregationRule {
        <<enumeration>>
        Mean
        WeightedMean
    }

    class MarketSnapshot {
        +int Id
        +string League
        +DateTime TimestampUtc
        +decimal DivineChaosRate
        +List~MarketPrice~ Prices
    }

    class MarketPrice {
        +string ItemName
        +string Category
        +decimal ChaosValue
    }

    class IAggregationStrategy {
        <<interface>>
        +Aggregate(IReadOnlyList~MarketPrice~ items, IReadOnlyList~GroupWeight~ weights) decimal?
    }
    class MeanAggregation {
        +Aggregate(...) decimal?
    }
    class WeightedMeanAggregation {
        +Aggregate(...) decimal?
    }
    class AggregationStrategyFactory {
        +Create(AggregationRule rule)$ IAggregationStrategy
    }

    class GroupBreakdown {
        +Calculate(ItemGroup g, IEnumerable~MarketPrice~ prices)$ IReadOnlyList~GroupMemberShare~
    }
    class GroupValueAggregator {
        +Calculate(ItemGroup group, IEnumerable~MarketPrice~ prices)$ decimal?
    }

    class PriceTable {
        -Dictionary~string,decimal~ itemPrices
        -Dictionary~string,decimal~ groupValues
        +decimal DivineChaosRate
        +Build(MarketSnapshot s, IEnumerable~ItemGroup~ g)$ PriceTable
        +TryGetValue(StrategyPosition p, out decimal v) bool
    }

    class ProfitCalculator {
        +Calculate(Strategy s, PriceTable prices)$ StrategyProfit
    }

    class StrategyProfit {
        +int StrategyId
        +string Title
        +decimal GrossChaos
        +decimal CostChaos
        +decimal NetChaos
        +decimal NetDivine
        +IReadOnlyDictionary~string,decimal~ YieldShareByReference
        +IReadOnlyList~string~ MissingPrices
    }

    Strategy "1" *-- "0..*" StrategyPosition : Positions
    StrategyPosition --> PositionKind
    StrategyPosition --> ReferenceType
    ItemGroup "1" *-- "0..*" GroupWeight
    ItemGroup --> AggregationRule
    MarketSnapshot "1" *-- "1..*" MarketPrice
    IAggregationStrategy <|.. MeanAggregation
    IAggregationStrategy <|.. WeightedMeanAggregation
    AggregationStrategyFactory ..> IAggregationStrategy : erzeugt
    GroupValueAggregator ..> AggregationStrategyFactory
    GroupValueAggregator ..> ItemGroup
    GroupBreakdown ..> ItemGroup
    PriceTable ..> GroupValueAggregator
    PriceTable ..> MarketSnapshot
    ProfitCalculator ..> PriceTable
    ProfitCalculator ..> Strategy
    ProfitCalculator ..> StrategyProfit : erzeugt
```

### 1.2 Anwendungs- und Infrastrukturschicht

```mermaid
classDiagram
    direction LR

    class IMarketDataSource {
        <<interface>>
        +FetchAsync(string league, CancellationToken ct) Task~MarketSnapshot~
        +GetLeaguesAsync(CancellationToken ct) Task~IReadOnlyList~string~~
    }
    class IStrategyRepository {
        <<interface>>
        +GetAll() IReadOnlyList~Strategy~
        +GetById(int id) Strategy?
        +Add(Strategy s)
        +Update(Strategy s)
        +Delete(int id)
    }
    class IItemGroupRepository {
        <<interface>>
        +GetAll() IReadOnlyList~ItemGroup~
        +GetById(int id) ItemGroup?
        +Update(ItemGroup g)
        +Add(ItemGroup g)
        +Delete(int id)
    }
    class IMarketSnapshotRepository {
        <<interface>>
        +GetLatest() MarketSnapshot?
        +AddWithHistory(MarketSnapshot s, IEnumerable~ProfitHistoryEntry~ p, IEnumerable~GroupValueHistoryEntry~ g)
        +GetProfitHistory(int strategyId) IReadOnlyList~ProfitHistoryEntry~
        +GetGroupHistory(int groupId) IReadOnlyList~GroupValueHistoryEntry~
    }

    class MarketDataService {
        +RefreshAsync(string league) Task~RefreshResult~
        +GetLeaguesAsync() Task~IReadOnlyList~string~~
        +ChooseLeague(IReadOnlyList~string~ leagues, string defaultLeague) string
    }
    class RefreshResult {
        +bool Success
        +string Message
        +DateTime? SnapshotTimeUtc
    }
    class StrategyService {
        +Create(Strategy s) int
        +Update(Strategy s)
        +Delete(int id)
        +GetAll() IReadOnlyList~Strategy~
    }
    class RankingService {
        +GetRanking() IReadOnlyList~StrategyProfit~
        +GetProfit(int strategyId) StrategyProfit?
    }
    class HistoryService {
        +GetProfitHistory(int strategyId)
        +GetGroupHistory(int groupId)
    }
    class ItemGroupService {
        +Create(ItemGroup g) int
        +Update(ItemGroup g)
        +GetDetail(int id) GroupDetailView?
        +GetAllWithCurrentValue() IReadOnlyList~GroupValueView~
    }

    class PoeNinjaClient {
        -HttpClient http
        -PoeNinjaOptions options
        +FetchAsync(string league, CancellationToken ct) Task~MarketSnapshot~
    }
    class PoeNinjaParser {
        +ParseCurrency(string json, string category)$ List~MarketPrice~
        +ParseExchange(string json, string category)$ List~MarketPrice~
        +ParseStashItems(string json, string category)$ List~MarketPrice~
        +ParseLeagues(string json)$ List~string~
        +ExtractDivineRate(IEnumerable~MarketPrice~ prices)$ decimal
    }
    class AppDbContext
    class EfStrategyRepository
    class EfItemGroupRepository
    class EfMarketSnapshotRepository
    class IManualPriceRepository {
        <<interface>>
        +GetAll() IReadOnlyList~ManualPrice~
        +Upsert(ManualPrice p)
        +Delete(int id)
    }
    class ManualPriceService {
        +Save(ManualPrice p)
        +Delete(int id)
        +GetAll() IReadOnlyList~ManualPrice~
    }
    ManualPriceService --> IManualPriceRepository
    RankingService --> IManualPriceRepository

    MarketDataService --> IMarketDataSource
    MarketDataService --> IMarketSnapshotRepository
    MarketDataService --> IStrategyRepository
    MarketDataService --> IItemGroupRepository
    MarketDataService ..> RefreshResult
    StrategyService --> IStrategyRepository
    RankingService --> IStrategyRepository
    RankingService --> IMarketSnapshotRepository
    RankingService --> IItemGroupRepository
    HistoryService --> IMarketSnapshotRepository
    ItemGroupService --> IItemGroupRepository
    ItemGroupService --> IMarketSnapshotRepository

    IMarketDataSource <|.. PoeNinjaClient
    PoeNinjaClient ..> PoeNinjaParser
    IStrategyRepository <|.. EfStrategyRepository
    IItemGroupRepository <|.. EfItemGroupRepository
    IMarketSnapshotRepository <|.. EfMarketSnapshotRepository
    EfStrategyRepository --> AppDbContext
    EfItemGroupRepository --> AppDbContext
    EfMarketSnapshotRepository --> AppDbContext
```

### 1.3 Verantwortlichkeiten (Auszug)

| Klasse | Verantwortung | Anforderung |
|---|---|---|
| `PoeNinjaClient` / `PoeNinjaParser` | Ruft die konfigurierten poe.ninja-Endpunkte ab und übersetzt JSON in `MarketPrice` und Divine-Kurs (Adapter) | REQ-01, REQ-02 |
| `GroupValueAggregator` + `IAggregationStrategy` | Ermittelt die Items einer Gruppe (`ItemGroup.Matches`) und berechnet den Gruppenwert per Mittelwert oder gewichtetem Mittel | REQ-03, REQ-04 |
| `GroupBreakdown` | Schlüsselt eine Gruppe in ihre Items auf: Drop-Chance (Gewicht / Summe der Gewichte bzw. gleich verteilt) und Beitrag zum Erwartungswert (Drop-Chance × Preis). Die Summe der Beiträge ist genau der Gruppenwert. | REQ-03, REQ-04 |
| `Strategy.Validate` | Pflichtfeld Titel und League, keine negativen Mengen | REQ-05, AC-03.2 |
| `PriceTable` | Liefert den Chaos-Wert einer Position, egal ob Einzel-Item oder Gruppe | REQ-06 |
| `ProfitCalculator` | Profit/h = Σ Ertrag × Wert − Σ Kosten × Wert, Umrechnung in Divine, Anteil je Ertragsposition | REQ-06, AC-05.1, AC-05.2 |
| `RankingService` | Berechnet alle Strategien und sortiert absteigend nach Netto-Profit | REQ-07, NFR-01 |
| `MarketDataService` | Steuert Abruf, Fehlerbehandlung und Speichern von Snapshot und Historie | REQ-08, NFR-03, AC-01, AC-06.1 |
| `HistoryService` | Liefert Zeitreihen für die Liniendiagramme | REQ-09 |

## 2. Sequenzdiagramme

### 2.1 SD-01: Marktdaten aktualisieren (US-01, inkl. Fehlerfall)

```mermaid
sequenceDiagram
    actor S as Spieler
    participant UI as MarketPage (Web)
    participant MDS as MarketDataService
    participant SRC as IMarketDataSource<br/>(PoeNinjaClient)
    participant REPO as IMarketSnapshotRepository
    participant CALC as PriceTable / ProfitCalculator

    S->>UI: League wählen, "Marktdaten aktualisieren"
    UI->>UI: Ladeindikator anzeigen (NFR-02)
    UI->>MDS: RefreshAsync(league)
    MDS->>SRC: FetchAsync(league, timeout 10 s)
    alt Abruf erfolgreich
        SRC-->>MDS: MarketSnapshot (Preise, Divine-Kurs)
        MDS->>CALC: PriceTable.Build(snapshot, groups)
        loop für jede Strategie
            MDS->>CALC: Calculate(strategy, priceTable)
            CALC-->>MDS: StrategyProfit
        end
        MDS->>REPO: AddWithHistory(snapshot, profitEntries, groupEntries)<br/>(eine Transaktion)
        MDS-->>UI: RefreshResult(Success, Zeitstempel)
        UI-->>S: "Marktdaten vom <Zeit> geladen"
    else Netzwerkfehler / HTTP 429, 503 / Timeout / ungültiges JSON
        SRC-->>MDS: MarketDataUnavailableException
        MDS->>REPO: GetLatest()
        REPO-->>MDS: letzter Snapshot (oder keiner)
        MDS-->>UI: RefreshResult(Fehler, Meldung, Zeit des letzten Snapshots)
        UI-->>S: Verständliche Fehlermeldung,<br/>Weiterarbeit mit letztem Snapshot (NFR-03)
    end
```

### 2.2 SD-02: Profit-Ranking anzeigen (US-05)

```mermaid
sequenceDiagram
    actor S as Spieler
    participant UI as RankingPage (Web)
    participant RS as RankingService
    participant SR as IStrategyRepository
    participant GR as IItemGroupRepository
    participant MR as IMarketSnapshotRepository
    participant PT as PriceTable
    participant PC as ProfitCalculator

    S->>UI: Übersicht öffnen
    UI->>RS: GetRanking()
    RS->>MR: GetLatest()
    MR-->>RS: MarketSnapshot
    RS->>GR: GetAll()
    GR-->>RS: ItemGroups
    RS->>PT: Build(snapshot, groups)
    PT-->>RS: priceTable
    RS->>SR: GetAll()
    SR-->>RS: Strategien
    loop für jede Strategie
        RS->>PC: Calculate(strategy, priceTable)
        PC-->>RS: StrategyProfit
    end
    RS->>RS: absteigend nach NetChaos sortieren (REQ-07)
    RS-->>UI: Liste StrategyProfit
    UI-->>S: Tabelle: Name, Brutto/h, Kosten/h,<br/>Netto Chaos/h, Netto Divine/h (1 Nachkommastelle)
```

### 2.3 AD-01: Strategie speichern (US-03 / US-04), Aktivitätsdiagramm

```mermaid
flowchart TD
    A([Start]) --> B[Nutzer füllt Formular aus:<br/>Titel, League, Quelle, Kosten- und Ertragspositionen]
    B --> C[Speichern klicken]
    C --> D{"Strategy.Validate():<br/>Titel und League gesetzt?<br/>Alle Mengen ≥ 0?"}
    D -- nein --> E[Fehlermeldungen am Formular anzeigen]
    E --> B
    D -- ja --> F{Neue Strategie?}
    F -- ja --> G[StrategyService.Create]
    F -- nein --> H[StrategyService.Update]
    G --> I[(In SQLite speichern)]
    H --> I
    I --> J[Ranking mit aktuellem Snapshot neu berechnen<br/>AC-04.1]
    J --> K([Übersicht anzeigen])
```

## 3. Datenmodell (ER-Diagramm)

```mermaid
erDiagram
    STRATEGY ||--o{ STRATEGY_POSITION : "hat"
    ITEM_GROUP ||--o{ GROUP_WEIGHT : "hat"
    MARKET_SNAPSHOT ||--|{ MARKET_PRICE : "enthält"
    MARKET_SNAPSHOT ||--o{ PROFIT_HISTORY : "erzeugt"
    MARKET_SNAPSHOT ||--o{ GROUP_VALUE_HISTORY : "erzeugt"
    STRATEGY ||--o{ PROFIT_HISTORY : "hat Verlauf"
    ITEM_GROUP ||--o{ GROUP_VALUE_HISTORY : "hat Verlauf"

    STRATEGY {
        int Id PK
        string Title "NOT NULL"
        string League "NOT NULL"
        string Source "NULL"
    }
    STRATEGY_POSITION {
        int Id PK
        int StrategyId FK
        int Kind "0=Cost, 1=Yield"
        int ReferenceType "0=Item, 1=Group"
        string ReferenceName
        decimal QuantityPerHour "CHECK >= 0"
    }
    ITEM_GROUP {
        int Id PK
        string Name "UNIQUE"
        string Category
        string NamePattern
        int Rule "0=Mean, 1=WeightedMean"
    }
    GROUP_WEIGHT {
        int Id PK
        int ItemGroupId FK
        string ItemName
        decimal Weight
    }
    MARKET_SNAPSHOT {
        int Id PK
        string League
        datetime TimestampUtc
        decimal DivineChaosRate
    }
    MARKET_PRICE {
        int Id PK
        int SnapshotId FK
        string ItemName
        string Category
        decimal ChaosValue
    }
    PROFIT_HISTORY {
        int Id PK
        int SnapshotId FK
        int StrategyId FK
        datetime TimestampUtc
        decimal NetChaos
        decimal NetDivine
    }
    GROUP_VALUE_HISTORY {
        int Id PK
        int SnapshotId FK
        int ItemGroupId FK
        datetime TimestampUtc
        decimal ValueChaos
    }
    MANUAL_PRICE {
        int Id PK
        string ItemName "UNIQUE"
        string Category "Standard: Manuell"
        decimal ChaosValue
        string Note "NULL"
        datetime UpdatedUtc
    }
    SEED_MARKER {
        string Name PK
        datetime AppliedUtc
    }
```

Hinweise:
- `STRATEGY_POSITION.ReferenceName` verweist je nach `ReferenceType` auf `MARKET_PRICE.ItemName` oder `ITEM_GROUP.Name`. Bewusst kein Fremdschlüssel, da Item-Namen aus der API stammen und sich je Snapshot ändern können; fehlende Preise werden im `StrategyProfit.MissingPrices` gemeldet.
- Beim Löschen einer Strategie werden Positionen und Profit-Historie per `ON DELETE CASCADE` entfernt.
- `MANUAL_PRICE` enthält selbst recherchierte Preise (z. B. unidentifizierte Uniques). Sie werden beim Aufbau der `PriceTable` mit dem Snapshot kombiniert und ersetzen Marktpreise mit gleichem Namen (`PriceTable.Merge`).
- `SEED_MARKER` merkt sich einmalig eingespielte Beispieldaten (z. B. „The Feared"), damit gelöschte Beispiele nicht wiederkommen. Neue Tabellen werden in bestehenden Datenbanken beim Start durch `SchemaUpdater` ergänzt.
- Geldwerte werden als `decimal` gespeichert und erst in der Anzeige auf 1 Nachkommastelle gerundet (NFR-04).

## 4. Angewandte Entwurfsprinzipien

| Prinzip | Umsetzung im Entwurf |
|---|---|
| **Modularität** | Vier Projekte (Schichten); innerhalb der Domäne kleine Klassen mit einer Aufgabe (`PriceTable`, `ProfitCalculator`, `GroupValueAggregator`). |
| **Abstraktion** | `StrategyPosition` abstrahiert, ob ein Einzel-Item oder eine Gruppe bewertet wird; die Berechnung fragt nur `PriceTable.TryGetValue`. |
| **Separation of Concerns** | UI zeigt nur an, Services steuern Abläufe, Domäne rechnet, Infrastruktur speichert/lädt. |
| **Information Hiding** | `PriceTable` kapselt ihre Dictionaries; `PoeNinjaClient` verbirgt URLs, JSON-Format und Kategorien hinter `IMarketDataSource`. Ändert poe.ninja sein Format, ist nur der Parser betroffen. |
| **Hohe Kohäsion / lose Kopplung** | SRP: jede Service-Klasse bündelt einen Anwendungsfall. DIP: Services hängen nur von Interfaces ab (Ports), konkrete Klassen werden per Dependency Injection in `Program.cs` verbunden. ISP: getrennte Repository-Interfaces statt eines großen Datenzugriffs-Interfaces. |
| **DRY** | Die Profitformel existiert genau einmal (`ProfitCalculator`), sowohl für Ranking als auch für Historie. Rundung auf 1 Nachkommastelle zentral in einer Formatierungs-Hilfsfunktion. |
| **OCP** | Neue Aggregationsregeln (z. B. Median) werden als neue `IAggregationStrategy`-Klasse ergänzt, ohne bestehenden Code zu ändern. |

## 5. Eingesetzte Entwurfsmuster

| Muster (Kategorie) | Wo | Zweck |
|---|---|---|
| **Strategy** (Verhalten) | `IAggregationStrategy` mit `MeanAggregation`, `WeightedMeanAggregation` | Berechnungsregel einer Item-Gruppe austauschbar (REQ-04) |
| **Factory Method** (Erzeugung) | `AggregationStrategyFactory.Create(rule)` | Erzeugt aus dem gespeicherten Enum die passende Strategie; Aufrufer kennen keine konkreten Klassen |
| **Adapter** (Struktur) | `PoeNinjaClient` / `PoeNinjaParser` | Übersetzt das externe JSON-Format in das Domänenmodell (`MarketPrice`) |
| **Repository** (Architektur-/Unternehmensmuster) | `IStrategyRepository` usw. mit EF-Core-Implementierung | Persistenz hinter einer sammlungsartigen Schnittstelle verbergen, Test-Doubles ermöglichen |
| **Dependency Injection** | ASP.NET-Core-Container in `Program.cs` | Lose Kopplung, Austausch von Implementierungen in Tests |
