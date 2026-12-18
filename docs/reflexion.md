# Reflexion


## Ich fange erst mal Chronologisch an:

 Das Projekt begann auf der Prämisse den Umgang mit KI zu lernen, und erste Schritte im Bereich der Software Entwicklug zu tätigen wie zum Beispiel Anforderungsentwicklung und die Arbeit mit GitHub. Ich würde prinzipiell behaupten diese Ziele erreicht zu haben. Ich habe mir ein Projekt ausgesucht wobei mir die Thematik leicht fällt und ich gutes Vorwissen habe. Außerdem habe ich versucht eine Problem zu lösen das ich immer schon mal lösen wollte. Das ist mir zwar nicht gelungen, das war aber sowieso nie das Ziel oder die Erwartung.

Erst mal habe ich versucht mit KI ein Dokument für die Requirements zu erstellen. Das hat nicht sehr gut funktioniert, das Dokument war komplett am Ziel vorbei und eigentlich hätte ich es komplett umschreiben müssen um ein brauchbares Hilfsmittel für mein Projekt zu erhalten.
Dann habe ich auf Hinweis meines Professors eine andere KI mit der grill-me Methode verwendet wobei ich von der KI ausgefragt wurde zu meiner Idee und der Umsetzung wodurch ich nach etwa Zwei Stunden ein brauchbares Dokument hatte womit ich den Rest des Projekts bestreiten konnte.

Dann habe ich mich mit derselben KI zu den anstehenden Architektur- und Designentscheidungen Unterhalten. Daraus habe ich nie ein Dokument erstellt mit dem ich weitergearbeitet habe aber ich habe dadurch Erkenntnisse gesammelt darüber wie mein Projekt aussehen sollte. Diese habe ich auch in den letzten Zügen der Entwicklung meiner App verwendet um mich geschult mit meinen Kollegen und der KI über meine App zu unterhalten.

Wie bei mir üblich wurde dann der Großteil der Arbeit in den letzten Tagen vor der Abgabe durchgeführt. Ich habe mir auf vielerlei Leute Empfehlung hin eine Claude Subscription zugelegt um damit dieses Projekt und zwei Klausuren im Januar in Angriff zu nehmen und ich bin äußerst positiv überrascht.

Bisher empfand ich die Arbeit mit KI als relativ anstrengend. Ich könnte jetzt eine Liste an Schwierigkeiten anführen darüber was mich gestört hat aber ich belasse es mal bei "anstrengend".

Ich habe Claude mit meinem GitHib Account verbunden und eine Git-Bash installiert. Dann habe ich alle Ressourcen die ich hatte in Claudes Context geladen, ein Projekt erstellt und angefangen die verbleibenden Artefakte zu erstellen. Ein softwareentwicklungsaffiner Kollege hat mir einen Crashkurs für GitHub gegeben und Claude hat meine App nach meinen Spezifikationen gebaut. Es hat Blazor vorgeschlagen für die UI was nach kurzer Recherche sinnvoll schien. Um den Umgang mit GitHub zu üben habe ich Issues erstellt die Claude mit dem erstellten Code geschlossen hat.

Die erste Version war also erst mal fertig. Also habe ich begonnen diese zu testen, dabei sind mir und Claude diverse Fehler aufgefallen die kurzerhand behoben wurden. Außerdem haben ein paar meiner Freunde sich ein paar Features gewünscht die ich auch eingebaut habe.
Claude hat teilweise versucht gewisse Dinge über PoE herauszufinden die es nicht finden kann wo ich helfen musste es wieder auf den richtigen Weg zu bringen. Irgendwann hat es angefangen mich um Hilfe zu bitten wenn es sich nicht sicher war wie gewisse Mechaniken funktionieren.

Dann habe ich probeweise eine Strategie hinzugefügt mit Spielerdaten die ich auf Reddit gefunden habe. Dabei bin ich auf weitere Features gestoßen die notwendig sind um diese Strategie implementieren zu können. Diese waren nicht so leicht hinzuzufügen da die Daten die ich dafür bräuchte nicht von der API zur Verfügung gestellt werden wofür ich mir dann eine andere Lösung ausgedacht habe.

Das Problem was ich versuche zu lösen ist aufgrund der Menge an Gegenständen, unbekannter Wahrscheinlichkeiten und der generellen Komplexität nicht so einfach zu lösen. Ich denke wenn ich mehr Zeit investieren würde könnte ich die App zu einem Stadium bringen wo ich für spezifische Strategien aussagen Treffen kann. Aber die Menge an Arbeit die investiert werden müsste um die App manuell mit genug Daten zu füttern dass sinnvolle Erkenntnisse gewonnen werden können wäre enorm.

Ich bräuchte eigentlich für jede Item-Gruppe eine eigene Aggregation, je nach Item-Gruppe ist es aber extrem schwer eine gute Aggregation zu schreiben. Es gibt zu viele Ausnahmen für einzelne Gegenstände wo teilweise der Spieler selbst dafür verantwortlich ist von welchen Gegenständen mehr gefunden werden. Es ist kein reines mathematisches Problem. Es gibt jedoch Strategien die dafür sehr gut von meiner App abgebildet werden könnten. Eine dieser Strategien habe ich deshalb probeweise implementiert. Es könnte sogar sein das es einen Weg gibt an die Daten zu kommen die dafür notwendig wären um das zu automatisieren. Gerade habe ich mich damit zufriedengegeben das diese Daten von dem Benutzer manuell eingegeben werden müssten.

Dann habe ich die mauellen Tests die Claude aus meinen Requirements erstellt hat durchgeührt welche alle direkt bestanden haben und meinen Code zusammen mit Claude und meinem Kollegen reviewt. Ich denke ich verstehe größtenteils was in meinem Code passiert und könnte das auch einem dritten Erklären.

Ich muss zugeben das der Code nicht einfach zu lesen ist. Claude hat teilweise schwer verständliche Namen für Variablen vergeben wie z.B. "Yield" für den erwarteten Ertrag, während in der parallelen Advanced Programming Veranstaltung "yield" immer als Schlüsselwort für eine Funktionalität verwendet wurde.

Ich habe mir den Code den ich nicht auf Anhieb verstanden habe von Claude erklären lassen aber habe keine Änderungen vorgenommen, Claude hat bereits in meinen Augen sinnvolle Kommentare hinterlassen und mein Kollege der sich besser mit Softwareentwicklung auskennt hat den Code recht schnell verstanden.


## Was lief gut?

Das Requirement Engineering mit der grill-me Methode sowie die Implementation mit Claude. Außerdem hat das beheben von Bugs und das implementieren neuer Funktionalitäten Spaß gemacht. Es war gut das ich ein Thema gewählt habe an dem ich Freude habe. Es ist gut das ich mich mit GitHub und KI beschäftigt habe um mir die Berührungsangst zu nehmen. Zu Anfang des Moduls dachte ich die Aufgabe wäre viel zu groß und zu schwer als das ich diese bewältigen könnte. Insbesondere weil ich mich nicht ansatzweise kompetent genug fühle wenn es darum geht selbst Code zu schreiben. Aber wenn es darum geht zu spezifizieren was ich haben möchte, Fehler zu beheben und Stück für Stück die App zu verbessern fühlt sich das ganze sehr viel machbarer an.


## Was würde ich anders machen?

Ich hätte gerne am Ende mehr Zeit gehabt um den Code lesbarer zu gestalten und meine App noch weiter zu verbessern. Ein Problem was mir nicht zum ersten mal unterkommt. Fairerweise hätte ich dann entweder früher Geld für Claude ausgeben müssen und das hätte ich mir nicht leisten können oder mit einer schlechten KI arbeiten müssen.
Aber der Lerneffekt wäre wohl höher ausgefallen wenn ich mich mit meinem Professor über meine App unterhalten hätte können. Außerdem wäre dann der Stress gegen Ende des Semesters nicht so groß gewesen.

## Welches Artefakt hat am meisten geholfen?

Das Requirements Dokument. Dort habe ich die meiste Arbeit Investiert und ich war zuerst frustriert das ich so lange gebraucht habe um ein brauchbares Dokument zu erstellen aber es war sehr wertvoll damit weiterarbeiten zu können. Außerdem hat es mir sehr dabei geholfen selbst zu artikulieren was genau ich von der App haben möchte und wie diese Aussehen soll.

## Umgang mit KI
Wie zu Anfang des Moduls geplant habe ich viel mit KI gemacht. Und ich habe eine gute Strategie gelernt sowie eine sehr positive Erfahrung mit Claude gemacht. Jedoch, wie auch in der Ki-Nutzung beschrieben, habe ich mich teilweise zu wenig in den Prozess einbezogen gefühlt.
