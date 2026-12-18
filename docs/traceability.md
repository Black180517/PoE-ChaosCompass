# Traceability-Matrix

Verfolgung jeder Anforderung von der User Story über Architektur und Entwurf bis zu Code und Testfall.
Testfall-IDs stehen im Code als `[Trait("TC", "TC-xx")]` bzw. `[Trait("AT", "AT-xx")]` und lassen sich gezielt ausführen, z. B. `dotnet test --filter "TC=TC-09"`.

Hinweis: Laut E-Mail des Lehrenden wurde im WS 2026/27 keine Änderungsanforderung ausgegeben. Eine Impact-Analyse (`docs/change-request.md`) entfällt daher.

Abkürzungen Code: `D` = `src/ChaosCompass.Domain`, `A` = `src/ChaosCompass.Application`, `I` = `src/ChaosCompass.Infrastructure`, `W` = `src/ChaosCompass.Web`.

## 1. Funktionale Anforderungen

| Anforderung | Prio | US / AC | Architektur | Entwurf | Code | Testfälle |
|---|---|---|---|---|---|---|
| REQ-01 Marktpreise abrufen | Must | US-01, AC-01.1, AC-01.2 | Komponente PoeNinjaClient, `IMarketDataSource`, ADR-04 | Klassen `PoeNinjaClient`, `PoeNinjaParser`; SD-01 | `I/PoeNinja/PoeNinjaClient.cs`, `I/PoeNinja/PoeNinjaParser.cs`, `A/Services/MarketDataService.cs` | TC-14, TC-26, TC-39–TC-41, AT-01, AT-09, MT-01, MT-12 |
| REQ-02 Divine-Chaos-Kurs | Must | US-01 | PoeNinjaClient | `MarketSnapshot.DivineChaosRate`, `PoeNinjaParser.ExtractDivineRate` | `I/PoeNinja/PoeNinjaParser.cs`, `D/Model/MarketSnapshot.cs` | TC-15, TC-26, AT-01 |
| REQ-03 Item-Gruppen verwalten | Must | US-02, AC-02.1 | Domänenschicht, `IItemGroupRepository` | `ItemGroup.Matches`, `ItemGroupService` | `D/Model/ItemGroup.cs`, `A/Services/ItemGroupService.cs`, `I/Persistence/EfItemGroupRepository.cs`, `W/.../ItemGroups.razor`, `W/.../ItemGroupDetail.razor` (Bearbeiten, Detailansicht) | TC-04, TC-05, TC-08, TC-18, TC-35–TC-37, AT-03, AT-10, MT-03, MT-13 |
| REQ-04 Mittelwert / gewichteter Durchschnitt | Must | US-02, AC-02.2 | Domänenschicht | Strategy-Muster: `IAggregationStrategy`, `MeanAggregation`, `WeightedMeanAggregation`, `AggregationStrategyFactory`, `GroupBreakdown` (Drop-Chance, Erwartungswert) | `D/Aggregation/*.cs`, `I/Persistence/DemoDataSeeder.cs` (Blight-Oil-Gewichte, BUG-04) | TC-06, TC-07, TC-08, TC-31–TC-34, TC-38, AT-03, AT-10 |
| REQ-05 CRUD Strategien | Must | US-03, US-04, AC-03.1–3, AC-04.1–2 | `IStrategyRepository`, ADR-03 | `Strategy`, `StrategyPosition`, `StrategyService`; AD-01; ER: STRATEGY, STRATEGY_POSITION | `D/Model/Strategy.cs`, `A/Services/StrategyService.cs`, `I/Persistence/EfStrategyRepository.cs`, `W/.../StrategyEdit.razor` | TC-01–TC-03, TC-17, TC-23, TC-24, AT-04, AT-05, MT-04–MT-07 |
| REQ-06 Profitformel (Chaos + Divine) | Must | US-05, AC-05.1, AC-05.2 | Domänenschicht, ADR-05 | `ProfitCalculator`, `PriceTable`, `StrategyProfit`; SD-02 | `D/Calculation/ProfitCalculator.cs`, `D/Calculation/PriceTable.cs` | TC-09–TC-12, TC-30, AT-06 |
| REQ-07 Vergleichsübersicht sortiert | Must | US-05, AC-05.1 | RankingService, ADR-05 | `RankingService.GetRanking`; SD-02 | `A/Services/RankingService.cs`, `W/.../Home.razor` | TC-19, AT-06, MT-08 |
| REQ-08 Lokale Speicherung mit Zeitstempel | Must | US-01, US-06, AC-01.2, AC-06.1 | SqlitePersistence, ADR-03 | `MarketSnapshot`, `ProfitHistoryEntry`, `GroupValueHistoryEntry`; ER-Diagramm | `I/Persistence/AppDbContext.cs`, `I/Persistence/EfMarketSnapshotRepository.cs` | TC-20, TC-25, AT-01, AT-07 |
| REQ-09 Verlauf als Liniendiagramm | Should | US-06, AC-06.2 | HistoryService | `HistoryService` | `A/Services/HistoryService.cs`, `W/Components/Shared/LineChart.razor`, `W/.../StrategyDetail.razor` | AT-07, MT-10 |
| REQ-10 Autovervollständigung | Should | US-03 | WebUI | `PriceTable.ItemNames` | `D/Calculation/PriceTable.cs`, `W/.../StrategyEdit.razor` (`<datalist>`) | TC-30, MT-05 |
| REQ-11 Export/Import JSON | Could | US-03 | – | – | **nicht umgesetzt** (als GitHub-Issue im Backlog) | – |
| REQ-12 Kein Auslesen von Videos/Stash | Won't | – | bewusst keine Komponente | – | – | – |

### Ergänzungen nach der Abnahme der Anforderungen (Product Owner, 18.12.2026)

Die folgenden Punkte hat der Product Owner beim Test der Anwendung als GitHub-Issues angelegt. Sie erweitern bestehende Anforderungen, ohne das abgenommene Anforderungsdokument zu ändern.

| Issue | Bezug | Umsetzung | Code | Nachweis |
|---|---|---|---|---|
| #17 Eigene Preise | REQ-06 (Profitformel braucht für jede Position einen Preis), US-03 | Eigene Preise ersetzen bzw. ergänzen Marktpreise | `D/Model/ManualPrice.cs`, `D/Calculation/PriceTable.cs` (`Merge`), `A/Services/ManualPriceService.cs`, `I/Persistence/EfManualPriceRepository.cs`, `W/.../ManualPrices.razor` | TC-42–TC-47, AT-11, MT-14 |
| #18 Gem-Preise | REQ-01, REQ-02 | Stash-Item-Übersicht für Gems und Unique-Maps | `I/PoeNinja/PoeNinjaParser.cs` (`ParseStashItems`), `PoeNinjaOptions.StashItemTypes` | TC-26, TC-48, MT-15 |
| #19 BUG-05 | REQ-01, REQ-02 | Währung und Fragmente über die Exchange-Übersicht | `PoeNinjaOptions.ItemTypes`, `PoeNinjaClient` | AT-01, MT-15 |
| Beispiel „The Feared" | US-03 (Quelle angeben) | Beispielstrategie aus Spielerdaten, einmalig eingespielt | `I/Persistence/FearedExample.cs`, `DemoDataSeeder.AddFearedExampleOnce` | TC-49, MT-14 |

## 2. Nichtfunktionale Anforderungen

| Anforderung | Architektur / ADR | Umsetzung im Code | Nachweis |
|---|---|---|---|
| NFR-01 Neuberechnung 50 Strategien < 500 ms | ADR-05, ADR-01 | `PriceTable` (Dictionary), `RankingService` rechnet im Speicher | AT-08 |
| NFR-02 Abruf ≤ 10 s mit Ladeindikator | ADR-04, ADR-02 | `HttpClient.Timeout` = 10 s (`PoeNinjaOptions.TimeoutSeconds`), parallele Anfragen, Spinner in `Home.razor` | TC-28, MT-01 |
| NFR-03 Fehlertoleranz | ADR-04, ADR-03 | `MarketDataUnavailableException`, `RefreshResult`, Fallback auf `GetLatest()` | TC-16, TC-21, TC-27–TC-29, AT-02, MT-02 |
| NFR-04 Bedienbarkeit, 1 Nachkommastelle | ADR-02 | `CurrencyFormat`, Validierungsmeldungen, Autovervollständigung | TC-13, MT-05, MT-08 |
| NFR-05 Trennung UI/Fachlogik, ≥ 80 % Coverage | ADR-01 | 4 Projekte, Ports/Interfaces, DI | Testbericht: 94,4 % Zeilen, 92,9 % Zweige |
| NFR-06 Datenschutz, nur lokal | ADR-02, ADR-03 | Kestrel nur auf `localhost`, SQLite-Datei, keine Telemetrie, nur lesende GET-Anfragen ohne Nutzerdaten an poe.ninja | Code-Review `PoeNinjaClient`, `appsettings.json` (`Urls`) |
| NFR-07 C# .NET 8, Start < 5 min | ADR-02, ADR-03 | `dotnet run`, DB wird automatisch angelegt | MT-11, README |
