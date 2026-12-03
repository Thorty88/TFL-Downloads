# TFL-Handbuch

[English](Manual.md)

## Installation und Update

Lade die passende Windows-Setup-Datei über die [öffentliche Downloadseite](https://github.com/Thorty88/TFL-Downloads/releases) herunter. Der Installer aktualisiert eine vorhandene Installation. Beim Umstieg von 0.1.3 auf 0.1.4 ist der separate Installer einmalig nötig, da 0.1.3 keine Updatequelle enthält. Ab 0.1.4 findest du die Updateprüfung unter **Einstellungen → Über TFL**.

## Lager organisieren

1. Öffne **Lagerplätze**. Lege zum Beispiel `Keller / Regal A / Fach 03` an. Bei der Auswahl gehst du dann nacheinander durch Keller, Regal A und Fach 03.
2. Für mehrere Plätze öffne **Lagerplätze als Serie anlegen**. Gib als Text vor der Nummer `Keller / Regal A / Fach ` ein, danach beispielsweise `01` und `12`. Prüfe die Vorschau und bestätige mit **Serie anlegen**.
3. Öffne **Wareneingang** und erfasse Hersteller, Material und Farbe. Du kannst einen Lagerplatz direkt zuweisen oder die Rolle später im Bestand einlagern.
4. Im **Bestand** sortierst du per Klick auf einen Spaltenkopf. Ziehe an seiner rechten Kante, um die Breite zu ändern. TFL speichert die Breiten.

![Pfeil und Rahmen markieren den Ziehbereich am Spaltenkopf.](screenshots/guide-stock-columns.png)

Für einen Lagerplatz oder eine Rolle kannst du ein **QR-Etikett** als PDF speichern. Drucke es bei 100 Prozent. Umbenennen ändert die Kennung eines vorhandenen Platzes nicht.

## Bestand, Verbrauch und Verlauf

Wähle die Rolle in der Bestandstabelle. In den Details kannst du den Lagerplatz ändern, Verbrauch buchen, die Restmenge korrigieren oder die Rolle leer buchen. Im Lagerjournal kannst du nachvollziehen, welches lokale Profil eine Buchung vorgenommen hat.

## AMS verbinden

Öffne **AMS → AMS verbinden**, gib die IP-Adresse des Druckers ein und wähle **Drucker prüfen**. Bestätige erst, wenn die Adresse zu deinem Drucker gehört. Fordert TFL eine Seriennummer an, findest du sie in den Geräteinformationen des Druckers. Wenn der Drucker eine Anmeldung verlangt, öffne **Anmeldung bei Bedarf** und gib den LAN-Zugangscode ein. Die verfügbaren Messwerte können je nach Gerät und Firmware abweichen. Die Anbindung für den H2S wird am Gerät geprüft.

## Fehler melden

Öffne **Fehler melden**, beschreibe den Fehler und bestätige, dass dein Text unter [öffentliche Issues](https://github.com/Thorty88/TFL-Downloads/issues) erscheint. Einen Screenshot des TFL-Fensters und das Programmprotokoll kannst du separat anhängen. Diese Dateien sind für das TFL-Team bestimmt. Wenn der Versand fehlschlägt, bleibt das Fenster offen. Den Berichtstext kannst du auch lokal speichern.
