# Offenlegung der KI-Nutzung

Gemäß Aufgabenstellung wird hier offengelegt, wofür generative KI eingesetzt wurde, mit welchen Prompts und was selbst geprüft oder verändert wurde.

**Eingesetztes Werkzeug:** Claude (Anthropic), Modell Claude Opus 5.5, über Claude Code. Gemini für das Anforderungsdokument.

## 1. Zusammen mit KI erstellt
- **Anforderungsdokument** (`docs/requirements/anforderungsdokument.md`): Themenwahl, Produktvision, Stakeholder, User Stories, Akzeptanzkriterien, REQ-01 bis REQ-12 und NFR-01 bis NFR-07 wurden selbst erstellt und vom Lehrenden abgenommen. 

## 2. Ohne KI erstellt
- **Reflexion** (`docs/reflexion.md`).

## 3. Mit KI erstellt

| Wann | Mein Prompt (sinngemäß) | Was die KI geliefert hat |
|---|---|---|
| 17.12. | „Hier ist meine Aufgabenstellung. Das Anforderungsdokument ist fertig und abgenommen. Hilf mir, die anderen Aufgaben zu erledigen." | Die KI hat die Aufgabe selbst in Schritte zerlegt und Architektur (inkl. ADRs), Detailentwurf, Quellcode, Tests, Testdokumente, Traceability, README, CHANGELOG und die Git-Historie erstellt. |
| 17.12. | „Benenne die App in Chaos Compass um. Laut Professor gibt es dieses Semester keinen Change Request." | Umbenennung in Code und Doku, Change Request entfernt |
| 17.12. | „Ich möchte das .NET 10 SDK verwenden." | Prüfung der Kompatibilität, Projekt bleibt auf .NET 8 (NFR-07) |
| 17.12. | „Marktdaten aktualisieren meldet HTTP 404 für jede League." | Ursache gefunden (poe.ninja-API geändert), BUG-03 behoben |
| 18.12. | „Blight Oils werden mit dem Durchschnitt bewertet, das passt nicht zur Drop-Verteilung. Ich will Item-Gruppen bearbeiten und Drop-Chance und Wert sehen. Die League soll ein Dropdown sein." | #14–#16 umgesetzt; Gewichtung nach meinem Vorschlag (nur die fünf wertvollsten Öle) |
| 18.12. | „Ich habe Reddit-Daten zu The Feared. Uniques soll man selbst bepreisen können, Gem-Preise gibt es auf poe.ninja." | #17, #18, Beispielstrategie; BUG-05 dabei gefunden. Fragment-Sets und Uber-Sirus kamen von mir. |
| 18.12. | Verständnisfragen beim Code-Review (z. B. Variable `missing`, `scope`, AT-02, ADRs, Schichtenarchitektur) | Erklärungen |

## 4. Eigene Prüfung und Änderungen

Anwendung nach den Instruktionen auf GitHub gestartet und getestet.

Aussagekräftige und sinnvolle Spielerdaten aus Reddit für eine Beispielstrategie herausgesucht und getestet.

Anwendung nach den Vorgaben im Requirement Dokument anhand manueller Akzeptanztests MT-01 bis MT-15 getestet.

Ideen geliefert zum beheben von Spielspezifischen Problemen die während der Implementation aufgetreten sind.

Architektur und Designentscheidungen kritisch hinterfragt und überprüft.

## 5. Einschätzung

KI hat quasi die gesamte Implementation, die automatischen Tests und die Traceablity übernommen. Die hätte ich auch schlichtweg nicht selbst machen können. Also jedenfalls nicht ansatzweise so gut. Ich musste mir viel Mühe geben um zu verstehen was meine KI da gemacht hat. Außerdem wurde ich maßgeblich Unterstützt bei dem treffen von Architektur und Designentscheidungen, wobei da mir primär Nachforschungen abgenommen wurden über Themen von denen ich am Anfang der Veranstaltung keine Ahnung hatte. Dort habe ich aber auch viel gelernt.

Meine Prompts waren wahrscheinlich prinzipiell nicht sehr gut. Ich habe sobald ich mit Claude gearbeitet habe meine Aufgabenstellung in den Kontext geladen und Claude hat selbstständig angefangen die Aufgabe zu lösen. Bevor ich überhaupt darüber nachgedacht habe eine großartige Harness zu bauen hat Claude mir bereits gemeldet es sei fertig mit der Arbeit. Der Großteil meiner Arbeit kam dann danach wenn es darum ging das ganze zu testen, zu verstehen und zu erweitern. Da muss ich auf jeden Fall noch besser werden weil ich mich dort mehr als Prompt Monkey und nicht als Human in the Loop gefühlt habe.

Ich war natürlich immer besser als die KI in allen Dingen die mit direkten Spielmechaniken zu tun hatten, z.B. hat Claude 10 minuten nach Daten gesucht die nicht existieren womit es erst aufgehört hat als ich es darauf hingewiesen habe das diese Suche Unsinn ist. 

Abschließend hat die KI für mich viel übernommen, ich habe dennoch ein Erfolgsgefühl wenn es darum geht aus einer Idee eine App zu machen und zu wissen das ich diese App mit etwas mehr Zeit und Arbeit zu einem coolen Produkt machen könnte. Außerdem habe ich durchaus einiges über die Entwicklung von Software gelernt, auch wenn ich selbst kaum eine Zeile Code geschrieben habe.