# Coding-Standard

Grundlage sind die offiziellen [C#-Codierungskonventionen von Microsoft](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions) mit den folgenden projektspezifischen Festlegungen. Die Regeln sind in `.editorconfig` und `Directory.Build.props` hinterlegt und werden **automatisch geprüft**.

## 1. Automatische Prüfung

| Werkzeug | Konfiguration | Prüft |
|---|---|---|
| .NET-Analyzer (Roslyn) | `Directory.Build.props`: `AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild=true` | Qualitätsregeln (CAxxxx) und Stilregeln (IDExxxx) bei jedem Build |
| Compiler | `TreatWarningsAsErrors=true`, `Nullable=enable` | Jede Warnung bricht den Build ab; Null-Sicherheit |
| Dokumentationspflicht | `GenerateDocumentationFile=true` (CS1591) | Jede öffentliche Klasse/Methode in Domain, Application und Infrastructure hat einen XML-Kommentar |
| Linter | `dotnet format --verify-no-changes` | Formatierung, Benennung und Stil gemäß `.editorconfig` |

Vor jedem Commit: `dotnet build && dotnet format --verify-no-changes && dotnet test`.

## 2. Regeln

| Bereich | Regel |
|---|---|
| Sprache | Bezeichner im Code auf Englisch; Kommentare, Dokumentation und Texte der Oberfläche auf Deutsch |
| Benennung | Klassen, Methoden, Properties, Konstanten: `PascalCase`; Interfaces mit Präfix `I`; private Felder `_camelCase`; private statische Felder `s_camelCase`; Parameter und lokale Variablen `camelCase` |
| Testnamen | `Methode_Situation_ErwartetesErgebnis` auf Deutsch, Unterstriche erlaubt; jede Testmethode mit `[Trait("TC", "TC-xx")]`, wenn sie in der Traceability-Matrix vorkommt |
| Dateien | Eine öffentliche Klasse pro Datei, Dateiname = Klassenname; file-scoped Namespaces, die der Ordnerstruktur entsprechen |
| Formatierung | 4 Leerzeichen, LF-Zeilenenden, UTF-8, geschweifte Klammern immer setzen (auch bei einzeiligen `if`) |
| Schichten | Domain hat keine Abhängigkeiten; Application nur auf Domain; Infrastructure implementiert Interfaces aus Application; Razor-Seiten nutzen nur Services aus Application (ADR-01) |
| Fehlerbehandlung | Keine leeren `catch`-Blöcke; technische Fehler an der Schichtgrenze in fachliche Ausnahmen übersetzen (`MarketDataUnavailableException`, `ValidationFailedException`) |
| Geldwerte | Immer `decimal`; Rundung nur in der Anzeige über `CurrencyFormat` (NFR-04) |
| Asynchronität | I/O-Methoden `async` mit Suffix `Async` und `CancellationToken`; in Bibliotheken `ConfigureAwait(false)` |

## 3. Bewusste Ausnahmen (in `.editorconfig` dokumentiert)

| Regel | Grund |
|---|---|
| CA1002 / CA2227 (`List<T>` mit Setter) | EF Core benötigt veränderbare Navigations-Collections |
| CA1848 (LoggerMessage-Delegates) | Kein Hochleistungs-Logging nötig |
| CA1305 (Kultur bei Formatierung) | Formatierung ist zentral in `CurrencyFormat` mit `de-DE` geregelt |
| CA1707 (Unterstriche) | Nur in Testnamen erlaubt |
| CA1861 (konstante Arrays) | Nur in Tests, für lesbare Assertions |
