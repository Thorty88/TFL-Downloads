# TFL-Handbuch

[English](Manual.md)

## Lagerplätze anlegen

1. Öffne Lagerplätze und trage im Feld „Name oder Fachnummer“ den gewünschten Platz ein.

2. Beispiel: Gib „Keller / Regal A / Fach 03“ ein. Die Schrägstriche gliedern den Platz in Gruppen.

3. Klicke auf „Neuen Platz anlegen“. Der Platz erscheint in der Liste und kann beim Einlagern ausgewählt werden.

### Beispiel

Ein einzelner Platz heißt Keller / Regal A / Großfach.

![TFL-Programm · Lagerplätze anlegen](screenshots/marked/fachkapazitaet.png)

[1] Namen des Fachs eingeben.

[2] Hier passen fünf Rollen ins Fach.

[3] Den neuen Platz speichern.

### Ergebnis

Der gespeicherte Platz erscheint in der Lagerplatzauswahl.

## Rolle erfassen und finden

1. Öffne Wareneingang und gib Hersteller, Material und Farbe ein. Wähle bei Bedarf einen Lagerplatz.

2. Beispiel: Erfasse eine blaue PLA-Rolle und speichere sie. TFL vergibt die Rollennummer.

3. Öffne Bestand und suche nach der Rollennummer. Die passende Rolle erscheint in der Tabelle. Ziehe am rechten Rand einer Spaltenüberschrift, um die Breite anzupassen.

### Beispiel

Eine blaue PLA-Rolle hat 1.000 g Nettofilament und kostet 19,99 EUR.

![TFL-Programm · Rolle erfassen und finden](screenshots/marked/guide-receipt.png)

[1] Hersteller, Material und Farbe der Rolle eintragen.

[2] Nettogewicht und Kaufpreis ergänzen.

[3] Die Rolle erfassen.

![TFL-Programm · Rolle erfassen und finden](screenshots/marked/guide-stock-columns.png)

[1] Die markierte Spaltengrenze mit der Maus ziehen.

### Ergebnis

Die gespeicherte Rolle hat eine eigene ID und ist über die Suche auffindbar.

## Rolle verwalten

1. Wähle im Bestand die gewünschte Rolle anhand ihrer Nummer aus.

2. Beispiel: Wenn die Rolle umzieht, wähle in den Details den neuen Lagerplatz und buche die Umlagerung.

3. Kontrolliere den Lagerplatz im Bestand. Unter „Historie“ findest du die Buchungen zu dieser Rolle.

4. Für den Verbrauch trägst du unter „Menge in Gramm“ nur die entnommene Menge ein und klickst „Verbrauch buchen“. Bei einer gewogenen Restmenge trägst du stattdessen den tatsächlich verbleibenden Wert ein und wählst „Restmenge setzen“. Prüfe danach die angezeigte Restmenge.

### Beispiel

Buche 200 g Verbrauch auf eine Rolle mit 1.000 g Restmenge.

![TFL-Programm · Rolle verwalten](screenshots/marked/guide-stock.png)

[1] Die Rolle auswählen und die Restmenge ablesen.

[2] Verbrauch in Gramm eingeben und buchen.

### Ergebnis

Im Bestand stehen 800 g. Der Verbrauch ist in der Historie nachvollziehbar.

## Druckkosten berechnen

1. Öffne Druckkosten und wähle das passende Druckerprofil. Prüfe Leistung und Stromtarif.

2. Beispiel: Für einen Druck von 2 Stunden mit 100 g PLA trägst du diese Druckzeit und Filamentmenge sowie den Materialpreis ein.

3. Prüfe die Kostenaufstellung. Bei durchschnittlich 250 W und 0,35 pro kWh beträgt der Stromanteil für diesen Druck rund 0,18 in der gewählten Rechenwährung.

### Beispiel

Ein 20-Stunden-Auftrag läuft mit durchschnittlich 250 W zu 0,35 EUR/kWh.

![TFL-Programm · Druckkosten berechnen](screenshots/marked/kalkulation.png)

[1] Hier stehen die Kostenpositionen und der Endbetrag des Auftrags.

### Ergebnis

5 kWh ergeben 1,75 EUR Stromkosten. Material und Anschaffung stehen in eigenen Zeilen.

## Daten sichern und wiederherstellen

1. Öffne Einstellungen. Unter „Datensicherung“ siehst du den aktiven Sicherungsordner. Über „Sicherungsordner wählen“ kannst du ein anderes Ziel festlegen.

2. Klicke vor einer größeren Bestandsänderung auf „Jetzt sichern“. Kontrolliere die Meldung „Datenbank gesichert.“ und die neue .sqlite-Datei im Zielordner.

3. Wenn du später einen früheren Bestand brauchst, prüfe zuerst das Datum der Sicherung. Aktiviere „Lagerdaten aus Sicherung übernehmen“, wähle „Sicherung wiederherstellen“ und die gewünschte Datei. Die Wiederherstellung ersetzt den aktiven Bestand.

4. Öffne anschließend den Bestand und suche eine Rolle, die zum Sicherungszeitpunkt vorhanden war.

### Beispiel

Sichere deinen Bestand vor dem Umräumen des Regals.

![TFL-Programm · Daten sichern und wiederherstellen](screenshots/marked/guide-backup.png)

[1] Hier lässt sich der Sicherungsordner ändern.

[2] Mit „Jetzt sichern“ eine Sicherung erstellen.

[3] Für eine Wiederherstellung zuerst die Übernahme bestätigen.

### Ergebnis

Nach „Jetzt sichern“ erscheint die Bestätigung. Im ausgewählten Ordner liegt eine neue Sicherungsdatei.

## Lagerplätze als Serie anlegen

1. Öffne „Lagerplätze“. Im ausgeklappten Bereich „Lagerplätze als Serie anlegen“ steht jedes Feld für einen Teil des Namens. Für drei Fächer im Keller gib bei Regal „Keller“, bei Ebene „A“ und bei Fach „Fach“ ein.

2. Trage bei Von „01“ und bei Bis „03“ ein. Die führende Null bleibt erhalten. In der Vorschau müssen genau drei Plätze stehen, vom ersten „Keller / A / Fach 01“ bis zum letzten „Keller / A / Fach 03“.

3. Kontrolliere die Vorschau vor „Serie anlegen“. Meldet TFL „Bereits vorhanden“, wird die gesamte Serie zurückgehalten. Gibt es Fach 01 schon, ändere Von auf 02, um nur die beiden fehlenden Plätze anzulegen.

4. Bestätige die Serie. Die Statuszeile nennt die Anzahl neu angelegter Plätze. Beim Einlagern einer Rolle kannst du jetzt den entsprechenden Platz auswählen.

### Beispiel

Regal Badezimmer, Ebene B, Fach, Von 01, Bis 03.

![TFL-Programm · Lagerplätze als Serie anlegen](screenshots/marked/serie-ebene-b.png)

[1] Nur die Ebene auf B ändern. Die übrigen Werte bleiben erhalten.

[2] Die Vorschau für Fach 01 bis 03 kontrollieren.

### Ergebnis

Die Vorschau enthält genau drei Plätze. Nach dem Anlegen sind alle drei auswählbar.

## Druckerprofil und Stromtarif einrichten

1. Öffne „Druckkosten“, wähle die Währung und klappe „Druckerprofil und Stromtarif bearbeiten“ auf. Verwende für Kaufpreis und Stromtarif Beträge in derselben Währung.

2. Gib einen Profilnamen und die durchschnittliche Leistungsaufnahme während eines Drucks ein. Bei 250 W verbraucht eine Stunde durchschnittlich 0,25 kWh. Trage den Tarif pro kWh ein und wähle „Stromtarif speichern“.

3. Gib den Kaufpreis, deine durchschnittlichen Druckstunden pro Kalendertag und die Abschreibungsdauer ein. Den Tagesdurchschnitt erhältst du aus den gedruckten Stunden geteilt durch die Kalendertage des betrachteten Zeitraums, einschließlich der Tage ohne Druck.

4. Beispiel: Ein Drucker für 1.469 EUR mit 6,74 Stunden täglich über drei Jahre verteilt seinen Kaufpreis auf rund 7.380 Druckstunden. Speichere das Profil. Bei einem 20-Stunden-Auftrag zeigt „Anschaffung“ rund 3,98 EUR; bei 0,35 EUR/kWh kommen 1,75 EUR Strom hinzu.

5. Wenn du Wartung einrechnen möchtest, gib den Prozentsatz im Profil an. TFL wendet ihn auf Material, Strom und Anschaffung dieses Auftrags an. Kontrolliere den Betrag in der Zeile „Wartung“.

### Beispiel

Kaufpreis 1.469 EUR, 6,74 Druckstunden pro Tag, Abschreibung über drei Jahre.

![TFL-Programm · Druckerprofil und Stromtarif einrichten](screenshots/marked/druckerprofil.png)

[1] Leistung, Kaufpreis, tägliche Druckstunden und Abschreibungsdauer eintragen.

[2] Wartung und Stromtarif prüfen.

### Ergebnis

Für 20 Stunden weist TFL rund 3,98 EUR Anschaffung aus.

## Filament und Fehldruckaufschlag kalkulieren

1. Lies im Slicer die Grammzahl für den gesamten Auftrag ab. Bei mehreren Materialien brauchst du den Verbrauch jedes Materials einzeln.

2. Wähle im Rechner die passende Lagerrolle oder gib bei manueller Eingabe den Kaufpreis und das Nettogewicht des gekauften Filaments an. Beispiel: 19,99 EUR für eine 1.000-g-Rolle. Das Gewicht der leeren Spule gehört hier nicht hinein.

3. Trage als Verbrauch 400 g ein. „Material“ ergibt 400 / 1.000 × 19,99 EUR, gerundet 8,00 EUR. Für eine zweite Farbe füge eine weitere Filamentzeile hinzu und trage nur deren Anteil ein.

4. Öffne oben „Arbeitszeitprofil und Verkauf“ und gib 20 beim Fehldruckaufschlag ein. Speichere das Profil, um den Zuschlag wiederzuverwenden. Prüfe die separate Position von 1,60 EUR. Bei gleicher Menge und einem Aufschlag von 0 entfällt dieser Zuschlag.

### Beispiel

400 g aus einer 1.000-g-Rolle für 19,99 EUR, dazu 20 % Fehldruckaufschlag.

![TFL-Programm · Filament und Fehldruckaufschlag kalkulieren](screenshots/marked/guide-filament.png)

[1] Verbrauch für den Auftrag in Gramm eingeben.

[2] Kaufpreis und Nettogewicht der gekauften Rolle eintragen.

![TFL-Programm · Filament und Fehldruckaufschlag kalkulieren](screenshots/marked/profil-verkauf.png)

[1] Den Stundensatz im Arbeitszeitprofil festlegen.

[2] Fehldruckaufschlag als Prozentsatz des Filaments eingeben.

[3] Verkaufsmethode und Wert wählen, dann das Profil speichern.

### Ergebnis

Material rund 8,00 EUR, zusätzlicher Fehldruckaufschlag 1,60 EUR.

## Arbeitszeit, Kopien und Verkaufspreis

1. Trage Tage, Stunden und Minuten für den gesamten Auftrag ein. Werden vier Teile gemeinsam in sechs Stunden gedruckt, sind es 0 Tage, 6 Stunden, 0 Minuten und 4 Kopien.

2. Öffne oben „Arbeitszeitprofil und Verkauf“. Für wiederkehrende Arbeit hinterlege einen Namen und den Stundensatz im Arbeitszeitprofil. Trage oben bei der Druckzeit optional die Minuten für Vorbereitung und Nacharbeit dieses Auftrags ein. Das Profil speichert den Stundensatz. 30 Minuten zu 24 EUR/Stunde ergeben 12 EUR Arbeitskosten für den Auftrag.

3. Ergänze Verpackung und Zukaufteile in ihren eigenen Feldern. Prüfe die Kosten je Kopie, bevor du den Verkaufspreis festlegst.

4. Beispiel bei 10 EUR Kosten je Kopie: 20 % Aufschlag ergeben 12 EUR. Bei 20 % Marge sollen 20 % des Verkaufspreises übrig bleiben; das ergibt 12,50 EUR. Faktor 1,82 ergibt 18,20 EUR. Ein Festbetrag von 1,82 addiert dagegen 1,82 EUR und ergibt 11,82 EUR.

5. Trage am Schluss die Steuer ein. Bei vier Kopien zu je 12 EUR netto und 19 % Steuer beträgt der Gesamtpreis 57,12 EUR.

### Beispiel

Speichere das Profil Werkstatt mit 24 EUR/Stunde, 20 % Fehldruckaufschlag und Faktor 1,85. Gib oben für diesen Auftrag 30 Arbeitsminuten ein.

![TFL-Programm · Arbeitszeit, Kopien und Verkaufspreis](screenshots/marked/profil-verkauf.png)

[1] Den Stundensatz im Arbeitszeitprofil festlegen.

[2] Fehldruckaufschlag als Prozentsatz des Filaments eingeben.

[3] Verkaufsmethode und Wert wählen, dann das Profil speichern.

### Ergebnis

Die Arbeitszeit kostet 12 EUR. Bei 10 EUR Selbstkosten je Kopie ergibt Faktor 1,85 einen Nettopreis von 18,50 EUR.

## AMS mit dem Drucker verbinden

1. Öffne „AMS“ und „AMS verbinden“. Halte die IP-Adresse, die Seriennummer und den LAN-Zugangscode deines Druckers bereit. „Wo finde ich diese Angaben?“ führt zu den modellbezogenen Hinweisen.

2. Gib IP-Adresse und LAN-Code ein. Über „IP-Adresse und LAN-Code speichern“ kannst du beides auch bei ausgeschaltetem Drucker sichern. Beim nächsten Öffnen ist der Code verdeckt vorausgefüllt. Wähle zum Verbinden „Drucker prüfen“. Vergleiche die angezeigte Identität mit deinem Gerät. Ergänze die Seriennummer, wenn das Feld leer ist.

3. Prüfe beim ersten Verbinden den LAN-Code vom Druckerdisplay. Wenn die Identität passt, wähle „Diesem Drucker vertrauen und verbinden“. Nach erfolgreicher Anmeldung werden die Zugangsdaten für diesen Drucker in Windows gespeichert.

4. Prüfe bei der nächsten Verbindung mit demselben Drucker die vorausgefüllten Angaben. Wenn ein anderes Gerät angezeigt wird, kontrolliere zuerst die IP-Adresse. Gib den Zugangscode nur für den passenden Drucker ein.

### Beispiel

Die Abbildung verwendet die Beispieladresse 192.0.2.10. Trage am eigenen Gerät die im Drucker angezeigte Adresse ein.

![TFL-Programm · AMS mit dem Drucker verbinden](screenshots/marked/guide-connection.png)

[1] Hier die IP-Adresse deines Druckers eintragen.

[2] Den Drucker prüfen und seine Identität vergleichen.

![Gespeicherte Testverbindung nach Neustart](screenshots/marked/ams-saved.png)

[1] Gespeicherte Adresse. [2] Verdeckter LAN-Code. [3] Beide Werte auf diesem PC speichern.

5. Zum Entfernen den gespeicherten Drucker wählen und auf „Gespeicherte Verbindung löschen“ klicken. Prüfe die Adresse im Bestätigungsfenster. „Abbrechen“ behält die Verbindung. „Verbindung löschen“ entfernt die Adresse und den gespeicherten LAN-Code für diese Verbindung von diesem PC.

![Gespeicherte Verbindung auswählen](screenshots/marked/ams-loeschen-auswahl.png)

[1] Löschdialog für die angezeigte Adresse öffnen.

![Löschen bestätigen](screenshots/marked/ams-loeschen-bestaetigen.png)

[1] Abbrechen und Verbindung behalten. [2] Ausgewählte Verbindung löschen.

### Ergebnis

Nach erfolgreicher Verbindung erscheinen die vom Drucker gemeldeten AMS-Einheiten und Slots in TFL.

## Fehler mit nachvollziehbaren Schritten melden

1. Öffne „Fehler melden“. Beschreibe im Titel die betroffene Funktion, etwa „Lagerplatz fehlt nach Neustart“. Verwende zum Nachstellen Beispieldaten.

2. Nenne in der Beschreibung das erwartete und das tatsächliche Ergebnis. Liste unter den Schritten die genaue Reihenfolge auf: „Platz anlegen, Namen eingeben, speichern, TFL schließen, erneut öffnen“. Damit kann das Team denselben Ablauf prüfen.

3. Wenn du genannt werden möchtest, trage deinen Namen in das freiwillige Namensfeld ein. Er wird als Fußzeile Teil des Berichts. Bei einer öffentlichen Meldung kann ihn jeder lesen.

4. Wähle Screenshot oder Programmprotokoll nur bei Bedarf aus. Anhänge sind für das TFL-Team bestimmt. Prüfe den öffentlichen Text auf persönliche Daten, bestätige die Veröffentlichung und sende. Möchtest du den Text erst selbst ansehen, speichere ihn als Datei.

### Beispiel

Melde beispielsweise, nach welchen Schritten ein Lagerplatz fehlt. Ergänze freiwillig deinen Namen.

![TFL-Programm · Fehler mit nachvollziehbaren Schritten melden](screenshots/marked/meldedialog.png)

[1] Einen aussagekräftigen Kurztitel eintragen.

[2] Handlung, erwartetes und tatsächliches Ergebnis beschreiben.

[3] Der freiwillige Name erscheint als Fußzeile.

### Ergebnis

Im gespeicherten oder gesendeten Bericht steht ein eingetragener Name als Fußzeile.

## Fachkapazität und belegte Plätze

1. Öffne „Lagerplätze“ und gib unter „Name oder Fachnummer“ den gewünschten Namen ein.

2. Lass „Rollen pro Fach“ für ein Einzelfach leer. Für ein Großfach trage 5 ein und wähle „Neuen Platz anlegen“. Bei einer Serie gilt „Rollen je Serienfach“ für jedes neu angelegte Fach.

3. Bei einem vorhandenen Platz wähle ihn oben aus, ändere die Kapazität und speichere die Änderungen am gewählten Platz. Sind schon mehr Rollen eingelagert, lagere erst die überzähligen Rollen um.

4. Wähle im Wareneingang das Zielfach und klicke „Rolle erfassen“. Ist es voll, bleiben deine Eingaben stehen. Wähle dann ein anderes Fach. Dieselbe Grenze gilt beim Umlagern.

### Beispiel

Ein Großfach mit Kapazität 5 enthält bereits fünf Rollen.

![TFL-Programm · Fachkapazität und belegte Plätze](screenshots/marked/fachkapazitaet.png)

[1] Namen des Fachs eingeben.

[2] Hier passen fünf Rollen ins Fach.

[3] Den neuen Platz speichern.

![TFL-Programm · Fachkapazität und belegte Plätze](screenshots/marked/fach-belegt.png)

[1] Das gewählte Zielfach kontrollieren.

[2] Die Meldung erklärt, warum die Buchung angehalten wurde.

### Ergebnis

Die sechste Rolle wird abgewiesen. Die Meldung „Platz belegt“ erscheint und der Bestand bleibt bei fünf Rollen im Fach.

## Serien wiederholen und Vorschläge nutzen

1. Öffne „Lagerplätze als Serie anlegen“. Gib Badezimmer, A, Fach, 01 und 03 ein. Prüfe die drei Namen und lege die Serie an.

2. Ändere nur Ebene A auf B. Regal, Fach, Von, Bis und die Kapazität bleiben erhalten. Prüfe die neuen Namen und bestätige erneut.

3. „Zurücksetzen“ leert die Eingaben. Tippe anschließend im Feld Regal „Ba“. Übernimm „Badezimmer“ mit Tab oder Enter. Über den Pfeil kannst du Vorschläge ansehen; du kannst auch einen neuen Namen schreiben.

4. Öffne „Optionen für Vorschläge“. Trage bei Ebene A-D und bei Von und Bis jeweils 00-20 ein. Klicke „Vorschläge speichern“. Ein leeres Optionsfeld verwendet bekannte Namen. Die Bereiche bieten Vorschläge und erlauben weiterhin freie Eingaben.

### Beispiel

Lege Badezimmer / A / Fach 01–03 an und wechsle für die nächste Serie auf B.

![TFL-Programm · Serien wiederholen und Vorschläge nutzen](screenshots/marked/serie-ebene-b.png)

[1] Nur die Ebene auf B ändern. Die übrigen Werte bleiben erhalten.

[2] Die Vorschau für Fach 01 bis 03 kontrollieren.

![TFL-Programm · Serien wiederholen und Vorschläge nutzen](screenshots/marked/serie-optionen.png)

[1] Bereiche für Ebene, Von und Bis festlegen.

[2] Die Vorschlagsbereiche speichern.

[3] Hier werden die Eingabefelder der Serie geleert.

### Ergebnis

Sechs Fächer sind angelegt. Nach dem Zurücksetzen kann der bekannte Regalname wieder vorgeschlagen werden.

## Lagerjournal nach Zeitraum durchsuchen

1. Öffne „Lagerjournal“. Von ist mit dem ersten Tag des laufenden Monats belegt, Bis mit dem heutigen Datum.

2. Für eine einzelne Tagesbuchung stelle beide Felder über die Kalendersymbole auf denselben Tag. Für ältere Buchungen verschiebe den Anfang entsprechend zurück.

3. Suche nach Rollen-ID, Person, Lagerplatz oder Aktion. Lies bei Verbrauch zuerst die entnommene Menge und dann die Restmenge vor und nach der Buchung.

4. Wenn die erwartete Zeile fehlt, leere den Suchtext und prüfe beide Datumsgrenzen. Buchungen an beiden Grenztagen zählen mit.

### Beispiel

Am 04.12.2026 steht Von auf 01.12.2026 und Bis auf 04.12.2026. Eine Beispielrolle wurde von 1.000 g auf 800 g gebucht.

![TFL-Programm · Lagerjournal nach Zeitraum durchsuchen](screenshots/marked/journal-monatsanfang.png)

[1] Von zeigt den ersten Tag des Monats.

[2] Bis zeigt den heutigen Tag.

[3] Die zweite Zeile zeigt Verbrauch und Restmenge vor und nach der Buchung.

### Ergebnis

Die Buchung zeigt 200 g Verbrauch und beide Restmengen mit Einheit.

## AMS-Rolle in den Bestand übernehmen

1. Wähle im AMS den belegten Slot oder öffne die unzugeordnete Rolle unter „Offene Aufgaben“. Prüfe Material und Farbe. Ist die Rolle bereits im Bestand, wähle die vorhandene Rolle und „Rolle zuordnen“.

2. Für eine neue Rolle wähle „Ins Lager übernehmen“. Im Wareneingang sind die erkannten Angaben vorausgefüllt. Ergänze bei Bedarf Nettogewicht und Kaufpreis.

3. Kontrolliere direkt über „Rolle erfassen“ den aktuellen Standort, etwa AMS 1 · Slot A3. Speichere die Rolle, wenn Slot und Angaben passen.

4. Nach dem tatsächlichen Entnehmen kannst du über die offene Einlagerungsaufgabe einen Lagerplatz wählen und „Einlagern“ bestätigen. Ist das Fach voll, wähle ein freies Fach.

### Beispiel

Eine neue weiße PLA-Rolle steckt im dritten Slot der ersten AMS-Einheit.

![TFL-Programm · AMS-Rolle in den Bestand übernehmen](screenshots/marked/guide-tasks.png)

[1] Eine neue AMS-Rolle über diesen Eintrag erfassen.

[2] Für eine vorhandene Rolle den Bestandseintrag auswählen und zuordnen.

![TFL-Programm · AMS-Rolle in den Bestand übernehmen](screenshots/marked/ams-standort.png)

[1] Vor dem Erfassen Gerät und Slot prüfen: AMS 1, Slot A3.

[2] Die Rolle mit dieser Zuordnung erfassen.

### Ergebnis

Die Rolle ist im Bestand registriert. Während der Übernahme erscheint AMS 1 · Slot A3 als Standort.

## QR-Etikett speichern

1. Wähle im Bestand die Rolle anhand ihrer Nummer. Für ein Fach öffne Lagerplätze und wähle den vollständigen Platz.

2. Klicke in den Details auf „QR-Etikett“. Prüfe die Beschriftung in der Vorschau, damit Rollen- und Standortetikett nicht verwechselt werden.

3. Klicke „PDF speichern“ und wähle Datei und Zielordner. Öffne die PDF vor dem Druck und drucke sie mit 100 Prozent Skalierung.

### Beispiel

Wähle die blaue PLA-Rolle und öffne ihr Rollenetikett.

![TFL-Programm · QR-Etikett speichern](screenshots/marked/guide-label.png)

[1] QR-Code und Rollenkennung in der Vorschau prüfen.

[2] Die geprüfte Vorlage als PDF speichern.

### Ergebnis

Die gespeicherte PDF enthält den QR-Code und die Beschriftung zur gewählten Rolle.

## Lokales Personenprofil wählen

1. Öffne unten links die Profilauswahl und wähle „Profile erstellen oder ändern …“.

2. Wähle „Neues Profil“, gib einen Anzeigenamen ein und klicke „Speichern“. Zum Umbenennen wählst du zuerst das bestehende Profil aus.

3. Kontrolliere unten links, wer aktiv ist, bevor du eine Buchung machst. Öffne danach das Lagerjournal und prüfe den Namen der buchenden Person.

### Beispiel

Lege den Anzeigenamen Werkstatt an, wenn du Buchungen unter diesem Namen führen möchtest.

![TFL-Programm · Lokales Personenprofil wählen](screenshots/marked/guide-user.png)

[1] Neues oder vorhandenes Profil wählen.

[2] Den Anzeigenamen eintragen.

[3] Das Profil speichern und aktivieren.

### Ergebnis

Der aktive Name steht unten links. Neue Journalbuchungen sind diesem Profil zugeordnet.

## Version und Update prüfen

1. Öffne „Einstellungen“ und dort „Über TFL“. Vergleiche die installierte Versionsnummer mit dem Stand, den du erwartest.

2. Klicke „Nach Updates suchen“. Wenn eine neuere Version verfügbar ist, lies im Updatefenster die Versionshinweise vor dem Download.

3. Wähle „Herunterladen“. Sobald der Download fertig ist, wähle „Installieren und neu starten“. Prüfe nach dem Neustart unten links die angezeigte Versionsnummer.

### Beispiel

Öffne „Über TFL“, um vor einem Update den vorhandenen Stand abzulesen.

![TFL-Programm · Version und Update prüfen](screenshots/marked/guide-about.png)

[1] Hier steht die installierte Versionsnummer.

[2] Hier die Updatesuche starten.

### Ergebnis

Wenn du ein verfügbares Update installiert hast, entspricht die Versionsanzeige der heruntergeladenen Version.

