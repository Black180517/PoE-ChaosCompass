# Testkonzept

> Ordner: `docs/testing/` · Bezug: LZ5, NFR-05

## 1. Ziele
- Die Fachlogik (Profitberechnung, Gruppenaggregation, API-Parsing) ist automatisiert getestet, Ziel ≥ 80 % Zeilenabdeckung (NFR-05).
- Jede Must-Have-Anforderung und jedes Akzeptanzkriterium ist durch mindestens einen Testfall abgedeckt (siehe `docs/traceability.md`).
- Fehlerverhalten bei API-Ausfällen ist nachweisbar (NFR-03).

## 2. Teststufen

| Stufe | Ort | Testobjekt | Technik | Werkzeug |
|---|---|---|---|---|
| Unit-Tests | `tests/ChaosCompass.Tests/Unit` | Domänenklassen, Services (mit Test-Doubles), Parser | Black-Box (Äquivalenzklassen, Grenzwerte) + White-Box (Zweigabdeckung) | xUnit |
| Integrationstests | `tests/ChaosCompass.Tests/Integration` | EF-Core-Repositories mit echter SQLite-Datenbank (In-Memory), poe.ninja-Client mit simuliertem HTTP | Schnittstellentests | xUnit, SQLite, eigener `FakeHttpHandler` |
| System-/Akzeptanztests | `tests/ChaosCompass.Tests/Acceptance` | Komplettes System ohne UI (alle Schichten, echte DB, echter Client, nur HTTP simuliert) | Szenarien aus den Akzeptanzkriterien | xUnit |
| Manuelle Akzeptanztests | `docs/testing/akzeptanztests.md` | Bedienoberfläche (Blazor) | Szenarien mit Eingabe und erwartetem Ergebnis | Browser |
| Statische QS | gesamter Code | Coding-Standard, Analyzer-Regeln | Linter, Compiler-Warnungen als Fehler | `dotnet format`, .NET Analyzers |

## 3. Testentwurfstechniken (Auszug)

| Technik | Anwendung | Testfälle |
|---|---|---|
| Äquivalenzklassen | Strategie gültig / Titel fehlt / League fehlt / Menge negativ | TC-01, TC-02, TC-03 |
| Grenzwertanalyse | Menge = 0 (gültig) vs. −1 (ungültig); Divine-Kurs = 0; leere Item-Liste | TC-03, TC-10, TC-06 |
| Entscheidungstabelle | Fehlerklassen beim API-Abruf: 429 / 503 / 404 / 500 / keine Verbindung / Timeout / ungültiges JSON / leere Antwort | TC-27, TC-28, TC-29 |
| Zweigabdeckung (White-Box) | `WeightedMeanAggregation` (mit/ohne Gewichte, Item ohne Gewicht), `ProfitCalculator` (Preis fehlt, Brutto = 0) | TC-07, TC-12 |
| Zustandsbasiert | Erfolgreicher Abruf → Fehler → Altdaten bleiben erhalten | TC-21, AT-02 |

## 4. Testdaten
Zentrale Testdaten in `TestDoubles/TestData.cs` mit nachrechenbaren Werten:
- Divine-Kurs 200 Chaos, reguläre Essenzen 2 und 4 Chaos (Mittel 3), korrupte Essenzen 30 und 50 Chaos (Mittel 40).
- Beispielstrategie „Essence Farming": Ertrag 40 × 3 + 2 × 40 = 200 c, Kosten 50 × 1 c → **Netto 150 c = 0,75 div**.

## 5. Ausführung

```bash
dotnet test                                   # alle Tests
dotnet test --collect:"XPlat Code Coverage"   # mit Abdeckung (Cobertura-XML unter TestResults/)
dotnet format --verify-no-changes             # Linter (Coding-Standard)
```

## 6. Ende-Kriterien
- Alle automatisierten Tests grün.
- Zeilenabdeckung Domain + Application + Infrastructure ≥ 80 %.
- Alle manuellen Akzeptanztests durchgeführt; gefundene Fehler als GitHub-Issues erfasst.
