# Reflexion

> **Hinweis:** Die Reflexion muss in eigenen Worten verfasst werden (1–2 Seiten). Die folgenden Leitfragen und Stichpunkte sind nur eine Gliederungshilfe mit Fakten aus dem Projekt. Bitte vor der Abgabe ersetzen.

## 1. Was lief gut?
*Leitfragen:* Welche Phase lief am reibungslosesten? Warum?
- Stichpunkte aus dem Projekt: messbare NFRs (z. B. 500 ms, 80 % Coverage) ließen sich direkt in Architekturentscheidungen und Tests übersetzen; Schichtenarchitektur machte die Fachlogik ohne Datenbank testbar; das Strategy-Muster für die Gruppenberechnung hält neue Berechnungsregeln lokal.

## 2. Was würde ich anders machen?
*Leitfragen:* Zeitplanung über das Semester, Commits und Releases, Umfang?
- Stichpunkte: Architektur, Entwurf, Code und Tests sind erst kurz vor der Abgabe entstanden statt verteilt über das Semester; dadurch fehlt eine echte Projekthistorie (Issues, Branches, Releases je Meilenstein). Kontinuierlich zu arbeiten hätte auch frühere Rückmeldungen ermöglicht.
- Ein Integrationstest hat einen echten Fehler (BUG-01, verwaiste Positionen) gefunden, den ein reiner Unit-Test mit Fake-Repository nicht gezeigt hätte.

## 3. Welche Artefakte haben am meisten geholfen und warum?
*Leitfragen:* Welches Artefakt hat Entscheidungen später leichter gemacht?
- Kandidaten: Akzeptanzkriterien (direkte Vorlage für Akzeptanztests), ADRs (Begründungen bei der Impact-Analyse), Traceability-Matrix (Lücken sichtbar, z. B. REQ-11 nicht umgesetzt).

## 4. Umgang mit KI
*Leitfragen:* Wie hat der Einsatz von KI die Arbeit verändert? Was musste selbst geprüft werden? (Details in `ki-nutzung.md`.)
