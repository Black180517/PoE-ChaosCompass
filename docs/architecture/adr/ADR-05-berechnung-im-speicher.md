# ADR-05: Profitberechnung im Speicher auf dem letzten Snapshot

## Kontext
- Die Neuberechnung und Sortierung von bis zu 50 Strategien muss in unter 500 ms erfolgen (NFR-01).
- Nach einer Änderung an einer Strategie muss der Profit sofort neu berechnet werden (AC-04.1).

## Entscheidung
Der `RankingService` lädt den letzten Marktsnapshot und alle Strategien **einmal** aus der Datenbank, baut daraus eine Preistabelle (`Dictionary<string, decimal>` für Items, berechnete Gruppenwerte) und berechnet alle Profite rein im Speicher mit dem `ProfitCalculator` der Domänenschicht. Profite werden nicht als Live-Wert gespeichert, sondern bei jedem Aufruf berechnet; nur beim Abruf neuer Marktdaten wird zusätzlich ein Profit-Datenpunkt für die Historie gespeichert (AC-06.1).

Betrachtete Alternative: Profit bei jeder Änderung in der Datenbank speichern und nur lesen. Verworfen, weil dann jede Preis- oder Strategieänderung viele Datensätze aktualisieren müsste und Inkonsistenzen entstehen können.

## Status
Akzeptiert

## Konsequenzen
+ Berechnung mit O(Strategien × Positionen) Dictionary-Zugriffen; 50 Strategien liegen weit unter 500 ms (NFR-01, per Test geprüft).
+ Das Ranking ist nach jeder Änderung automatisch aktuell (AC-04.1).
+ Berechnung ist eine reine Funktion und damit einfach unit-testbar.
- Jeder Aufruf der Übersicht rechnet neu (bei der Datenmenge unkritisch).
