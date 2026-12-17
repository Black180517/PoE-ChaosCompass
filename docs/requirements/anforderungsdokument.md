# Anforderungsdokument: Chaos Compass (docs/requirements/)

> Inhalt der abgenommenen Version 1.0 unverändert aus dem Word-Dokument übernommen. Einzige Änderung: Der Produktname lautet jetzt **Chaos Compass** (Arbeitstitel bei der Abnahme: „PoE Strategy Profit Analyzer").

## 1. Produktvision & Abgrenzung

#### Produktvision

Das System **Chaos Compass** ist eine lokale Desktop- bzw. Web-Anwendung für ambitionierte *Path of Exile*-Spieler (Einzelnutzer-Fokus), die datenbasierte Entscheidungen über ihre Farming-Strategien treffen möchten. In *Path of Exile* unterliegen Ingame-Ressourcen starken Marktschwankungen, wodurch statische Guides aus Reddit oder YouTube schnell veralten. Die Software verknüpft kuratierte Strategie-Ertragsdaten (Kosten und erwartete Mengen pro Stunde) mit aktuellen sowie historischen Marktpreisen von **poe.ninja**, um dynamisch den **Profit pro Stunde** in Chaos Orbs und Divine Orbs zu berechnen und Markttrends sichtbar zu machen.

#### Scope & Bewusste Abgrenzung (Out-of-Scope)

- **In-Scope:** Manuelle Erfassung und Verwaltung von Farming-Strategien, automatischer Abruf von Marktpreisen über die poe.ninja-API, Aggregation mechanik-spezifischer Item-Gruppen (z. B. Essences, Harvest, Blight), Berechnung und Ranking nach Profit/Stunde, Historisierung von Preis- und Profitdaten sowie Trend-Charts.

- **Out-of-Scope:** Automatisches Scraping von YouTube/Reddit-Inhalten, Auslesen von Ingame-Logfiles oder Stash-Tabs (keine OAuth-Anbindung an offizielle PoE-Accounts), Mehrbenutzerverwaltung/Login sowie Abbildung sämtlicher hochvariabler Einzel-Uniques.

## 2. Stakeholder & Nutzerrollen

| **ID**     | **Rolle / Stakeholder**                         | **Beschreibung & Interesse**                                                                                                                                                                                  |
|------------|-------------------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **STK-01** | **Primärer Endnutzer (Spieler & Data Curator)** | Nutzt die Anwendung lokal vor und während einer *Path of Exile*-League. Möchte kuratierte Strategien schnell erfassen, aktuelle Marktdaten abrufen und die profitabelste Strategie pro Stunde identifizieren. |
| **STK-02** | **Entwickler & Prüfling (Studierender)**        | Entwickelt das System im Rahmen des Moduls *Software Engineering* in C#. Benötigt klare, testbare und verfolgbare Anforderungen für Architektur, Code und Tests.                                              |
| **STK-03** | **Externe Datenquelle (poe.ninja API)**         | Technischer Stakeholder (Schnittstelle). Stellt strukturierte Marktdaten (Item-Preise, Währungskurse) im JSON-Format bereit.                                                                                  |

## 3. Epics & User Stories (mit Akzeptanzkriterien)

### EPIC-01: Marktdaten-Integration & Item-Gruppierung

*Ziel: Aktuelle Marktpreise von poe.ninja abrufen, Währungskurse normalisieren und relevante Items zu mechanik-spezifischen Gruppen (z. B. Essences, Harvest, Blight) zusammenfassen.*

- **US-01 (Marktpreis-Update):** Als Spieler möchte ich per Knopfdruck die aktuellen Marktpreise einer ausgewählten League von poe.ninja abrufen, damit meine Strategie-Berechnungen auf der aktuellen Marktlage basieren.

  - **Akzeptanzkriterien (AC-01):**

    1.  Der Nutzer kann eine aktive League (z. B. aktuell laufende Challenge League) auswählen oder eingeben.

    2.  Nach Klick auf „Marktdaten aktualisieren“ ruft das System die relevanten Endpunkte von poe.ninja ab und speichert die Preise mit einem Zeitstempel in der lokalen Datenbank.

    3.  Bei fehlender Internetverbindung oder einem API-Fehler erscheint eine verständliche Fehlermeldung, und das System arbeitet mit den zuletzt gespeicherten Daten weiter.

- **US-02 (Item-Gruppen definieren):** Als Data Curator möchte ich mechanik-spezifische Item-Gruppen (z. B. „Reguläre Essenzen“, „Korrupte Essenzen“, „Harvest Lifeforce“, „Blight Oils“) definieren und einem Berechnungstyp (z. B. arithmetisches Mittel der Gruppen-Items oder gewichteter Durchschnitt) zuweisen, damit ich nicht jedes Einzel-Item manuell pflegen muss.

  - **Akzeptanzkriterien (AC-02):**

    1.  Der Nutzer kann eine neue Item-Gruppe mit Namen, zugehöriger API-Kategorie und Aggregationsregel (z. B. Durchschnittspreis aller enthaltenen Items) anlegen.

    2.  Das System zeigt den aktuell berechneten Durchschnittswert der Gruppe in Chaos Orbs an.


### EPIC-02: Strategie-Verwaltung (Input & Output pro Stunde)

*Ziel: Kuratierte Farming-Strategien aus Community-Quellen strukturiert erfassen, bearbeiten und verwalten.*

- **US-03 (Strategie anlegen):** Als Spieler möchte ich eine neue Farming-Strategie mit Namen, Beschreibung/Quelle, Investitionskosten pro Stunde und erwarteten Item-/Gruppen-Erträgen pro Stunde anlegen, um verschiedene Farming-Methoden vergleichbar zu machen.

  - **Akzeptanzkriterien (AC-03):**

    1.  Eine Strategie enthält mindestens: Titel, League, optionale Quellenangabe (z. B. YouTube-Link/Notiz), eine Liste von **Kosten-Positionen** (Item/Gruppe + Menge pro Stunde) und eine Liste von **Ertrags-Positionen** (Item/Gruppe + erwartete Menge pro Stunde).

    2.  Alle Eingaben werden validiert (keine negativen Mengen, Pflichtfeld Titel).

    3.  Die gespeicherte Strategie bleibt nach einem Neustart der Anwendung erhalten.

- **US-04 (Strategie bearbeiten & löschen):** Als Spieler möchte ich bestehende Strategien anpassen (z. B. wenn ich meine eigene Clear-Speed-Menge pro Stunde korrigieren möchte) oder löschen, um meine Datenbasis aktuell zu halten.

  - **Akzeptanzkriterien (AC-04):**

    1.  Änderungen an Mengen, Kosten oder Erträgen einer Strategie werden gespeichert und lösen sofort eine Neuberechnung des Profits aus.

    2.  Vor dem Löschen einer Strategie erscheint eine Sicherheitsabfrage.

### EPIC-03: Dynamische Profit-Berechnung & Strategie-Ranking

*Ziel: Automatische Berechnung des Profits pro Stunde und übersichtlicher Vergleich aller Strategien.*

- **US-05 (Profit-pro-Stunde-Ranking):** Als Spieler möchte ich alle erfassten Strategien in einer übersichtlichen Tabelle absteigend nach ihrem aktuellen **Netto-Profit pro Stunde** sortiert sehen, um sofort die effizienteste Strategie für meine nächste Session auszuwählen.

  - **Akzeptanzkriterien (AC-05):**

    1.  Die Tabelle zeigt je Strategie: Name, Brutto-Ertrag/Std., Kosten/Std., **Netto-Profit/Std. in Chaos Orbs** sowie **Netto-Profit/Std. in Divine Orbs** (umgerechnet über den aktuellen Divine-Chaos-Kurs).

    2.  Eine Detailansicht schlüsselt auf, wie viel Prozent des Ertrags aus welcher Item-Gruppe stammt.

### EPIC-04: Historisierung & Trend-Analyse

*Ziel: Preis- und Profitentwicklungen über die Zeit speichern und grafisch darstellen.*

- **US-06 (Historischer Profit- und Preisverlauf):** Als Spieler möchte ich mir für eine Strategie oder eine Item-Gruppe den historischen Verlauf der berechneten Profite bzw. Durchschnittspreise über die Zeit als Liniendiagramm ansehen, um Markttrends (z. B. fallende Essenz-Preise im Late-League-Verlauf) zu erkennen.

  - **Akzeptanzkriterien (AC-06):**

    1.  Bei jedem erfolgreichen API-Abruf wird ein neuer Datenpunkt (Snapshot) mit Zeitstempel für Item-Gruppen und Strategie-Profite historisiert.

    2.  Der Nutzer kann eine Strategie auswählen und ein Diagramm einsehen, das den Profit pro Stunde auf der Y-Achse und das Datum/Uhrzeit auf der X-Achse darstellt.

## 4. Funktionale Anforderungen (Detailed Requirements)

| **ID**     | **Zugehörige US** | **Anforderung (Beschreibung)**                                                                                                                                                                                                                    | **Priorität (MoSCoW)** | **Begründung (Rationale)**                                                                                                |
|------------|-------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|------------------------|---------------------------------------------------------------------------------------------------------------------------|
| **REQ-01** | US-01             | Das System **muss** Marktpreisdaten (Item-Name, Kategorie, Chaos-Äquivalent) über die öffentliche REST-API von poe.ninja für eine konfigurierbare League abrufen können.                                                                          | **Must-Have**          | Ohne aktuelle Marktpreise ist keine dynamische Bewertung der Strategien möglich.                                          |
| **REQ-02** | US-01             | Das System **muss** den aktuellen Wechselkurs zwischen *Chaos Orb* und *Divine Orb* aus den API-Daten extrahieren und speichern.                                                                                                                  | **Must-Have**          | In PoE werden höhere Profite standardmäßig in Divine Orbs pro Stunde bewertet.                                            |
| **REQ-03** | US-02             | Das System **muss** Item-Gruppen (z. B. *Reguläre Essenzen*, *Korrupte Essenzen*, *Harvest Lifeforce*, *Blight Oils*) verwalten können, indem Items anhand von Filterregeln (Kategorie, Namensmuster) gruppiert werden.                           | **Must-Have**          | Kernmechanismus zur Reduktion der PoE-Item-Komplexität bei gleichverteilten Drops.                                        |
| **REQ-04** | US-02             | Das System **muss** den Gruppenwert wahlweise als **arithmetisches Mittel** aller Items der Gruppe oder als **gewichteten Durchschnitt** (bei hinterlegten Drop-Gewichten) berechnen.                                                             | **Must-Have**          | Ermöglicht exakte Abbildung sowohl gleichverteilter Drops (Essenzen) als auch gewichteter Mechaniken (z. B. Blight Oils). |
| **REQ-05** | US-03, US-04      | Das System **muss** CRUD-Operationen (Erstellen, Lesen, Aktualisieren, Löschen) für Farming-Strategien inkl. Kosten- und Ertragspositionen (Menge pro Stunde) bieten.                                                                             | **Must-Have**          | Ermöglicht dem Nutzer das Einpflegen kuratierter Strategien aus Community-Quellen.                                        |
| **REQ-06** | US-05             | Das System **muss** den Netto-Profit pro Stunde nach der Formel \\\text{Profit/h} = \sum (\text{Ertragsmenge}\_i \times \text{Wert}\_i) - \sum (\text{Kostenmenge}\_j \times \text{Wert}\_j)\\ berechnen und in Chaos sowie Divine Orbs ausgeben. | **Must-Have**          | Zentrale fachliche Berechnungslogik und Haupt-KPI des Systems.                                                            |
| **REQ-07** | US-05             | Das System **muss** eine Vergleichsübersicht aller gespeicherten Strategien darstellen, die standardmäßig absteigend nach Netto-Profit pro Stunde sortiert ist.                                                                                   | **Must-Have**          | Ermöglicht die schnelle Entscheidungsfindung vor einer Spielsession.                                                      |
| **REQ-08** | US-01, US-06      | Das System **muss** abgerufene Marktpreise, Gruppenwerte und berechnete Strategie-Profite dauerhaft mit Zeitstempel in einer lokalen Datenbank (z. B. SQLite) speichern.                                                                          | **Must-Have**          | Voraussetzung für Offline-Nutzung mit Altdaten sowie für die historische Trendanalyse.                                    |
| **REQ-09** | US-06             | Das System **soll** den zeitlichen Verlauf des Netto-Profits pro Stunde einer ausgewählten Strategie sowie der zugrunde liegenden Item-Gruppenwerte als Liniendiagramm visualisieren.                                                             | **Should-Have**        | Unterstützt das Erkennen langfristiger Marktverschiebungen (z. B. Early- vs. Late-League).                                |
| **REQ-10** | US-03             | Das System **soll** beim Hinzufügen von Einzel-Items zu Kosten oder Erträgen eine Such-/Auto-Vervollständigungsfunktion auf Basis der geladenen API-Items bereitstellen.                                                                          | **Should-Have**        | Verhindert Tippfehler bei Item-Namen und erhöht die Bedienbarkeit erheblich.                                              |
| **REQ-11** | US-03             | Das System **kann** einen Export/Import von Strategien als JSON-Datei anbieten, um Strategien zu sichern oder mit anderen Spielern zu teilen.                                                                                                     | **Could-Have**         | Sinnvolle Erweiterung für Backups, aber für den reinen Eigengebrauch nicht zwingend nötig.                                |
| **REQ-12** | –                 | Das System **wird nicht** automatisch Videos, Webseiten oder Ingame-Stash-Tabs auslesen (*Won't-Have*).                                                                                                                                           | **Won't-Have**         | Bewusste Scope-Begrenzung zur Sicherstellung der Machbarkeit bis zum Abgabetermin (18.12.2026).                           |

## 5. Nichtfunktionale Anforderungen (NFR)

Alle nichtfunktionalen Anforderungen sind gemäß Aufgabenstellung (LZ1) messbar formuliert:

| **ID**     | **Kategorie**                        | **Messbare Anforderung**                                                                                                                                                                                                                                                                                | **Priorität**   | **Begründung (Rationale)**                                                                            |
|------------|--------------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------|-------------------------------------------------------------------------------------------------------|
| **NFR-01** | **Performance (Antwortzeit)**        | Die lokale Neuberechnung aller Strategie-Profite sowie das Sortieren der Übersichtstabelle müssen bei bis zu 50 gespeicherten Strategien in **unter 500 Millisekunden** abgeschlossen sein.                                                                                                             | **Must-Have**   | Sorgt für ein flüssiges Nutzererlebnis bei Anpassungen an Strategien.                                 |
| **NFR-02** | **Performance (API-Abruf)**          | Ein vollständiger Abruf und die Speicherung der relevanten Marktdaten von poe.ninja (inkl. Essences, Currency, Fragments, Oils) müssen bei stabiler Internetverbindung in **maximal 10 Sekunden** abgeschlossen sein und einen Ladeindikator anzeigen.                                                  | **Should-Have** | Transparentes Feedback verhindert, dass der Nutzer denkt, die Anwendung sei abgestürzt.               |
| **NFR-03** | **Zuverlässigkeit & Fehlertoleranz** | Bei Nichterreichbarkeit der poe.ninja-API oder HTTP-Fehlern (z. B. 429 Too Many Requests, 503) darf die Anwendung **nicht abstürzen** (0 unbehandelte Exceptions), sondern muss eine verständliche Meldung ausgeben und alle Funktionen auf Basis des letzten Datenbank-Snapshots weiter bereitstellen. | **Must-Have**   | Externe Gaming-APIs sind während League-Starts oft überlastet; das Tool muss dennoch nutzbar bleiben. |
| **NFR-04** | **Bedienbarkeit (Usability)**        | Ein Nutzer mit PoE-Grundkenntnissen muss eine neue Strategie (inkl. 2 Kosten- und 2 Ertragspositionen) ohne Handbuch in **weniger als 3 Minuten** anlegen können. Alle Währungswerte werden konsistent auf maximal **1 Nachkommastelle** gerundet angezeigt.                                            | **Should-Have** | Einfache, selbsterklärende UI für schnellen Einsatz vor dem Spielen.                                  |
| **NFR-05** | **Wartbarkeit & Testbarkeit**        | Die Fachlogik (Profitberechnung, Gruppenaggregation, API-Parsing) muss strikt von der Benutzeroberfläche getrennt sein, sodass eine **Code Coverage der Kernlogik durch automatisierte Unit-Tests von mindestens 80 %** erreicht wird.                                                                  | **Must-Have**   | Direktes Prüfungsziel (LZ3, LZ4, LZ5) für saubere Architektur und Testbarkeit.                        |
| **NFR-06** | **Datenschutz & Datensicherheit**    | Alle Nutzer- und Marktdaten werden ausschließlich lokal auf dem Rechner des Nutzers gespeichert. Es werden **keine Telemetriedaten, Account-Tokens oder personenbezogenen Daten** an Dritte übermittelt.                                                                                                | **Must-Have**   | Vollständige Datenhoheit und DSGVO-Unbedenklichkeit durch reine Offline-Datenhaltung.                 |
| **NFR-07** | **Portabilität & Installation**      | Die Anwendung muss in C# (.NET 8) entwickelt werden und sich über die in der README.md dokumentierten Schritte in **weniger als 5 Minuten** lokal kompilieren und starten lassen.                                                                                                                       | **Must-Have**   | Pflichtanforderung aus der Abgabe-Checkliste für die Bewertung durch die Lehrenden.                   |
