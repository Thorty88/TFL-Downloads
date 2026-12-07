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

Ist die Rolle einem AMS-Slot zugeordnet, aktualisiert TFL die Restmenge auch bei geöffnetem Bestand. Meldet der Drucker 83 % für eine 1.000-g-Rolle, steht in der Tabelle „≈ 830“ und in den Rollendetails „≈ 830 g“. Der Suchtext bleibt erhalten.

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

1. Öffne „Lagerplätze“. Wähle „Serie anlegen“. Im Formular steht jedes Feld für einen Teil des Namens. Für drei Fächer im Keller gib bei Regal „Keller“, bei Ebene „A“ und bei Fach „Fach“ ein.

2. Trage bei Von „01“ und bei Bis „03“ ein. Die führende Null bleibt erhalten. In der Vorschau müssen genau drei Plätze stehen, vom ersten „Keller / A / Fach 01“ bis zum letzten „Keller / A / Fach 03“.

3. Kontrolliere die Vorschau vor „Serie speichern“. Meldet TFL „Bereits vorhanden“, wird die gesamte Serie zurückgehalten. Gibt es Fach 01 schon, ändere Von auf 02, um nur die beiden fehlenden Plätze anzulegen.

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

[1] Durchschnittliche Leistungsaufnahme und Stromtarif je kWh eintragen.

[2] Kaufpreis, tägliche Druckstunden, Abschreibungsdauer und Wartung prüfen.

### Ergebnis

Für 20 Stunden weist TFL rund 3,98 EUR Anschaffung aus.

## Filament und Fehldruckaufschlag kalkulieren

1. Lies im Slicer den Verbrauch je Druckplatte ab. Bei mehreren Materialien brauchst du die Grammzahl jeder Farbe. TFL multipliziert den Verbrauch mit der Anzahl der Platten.

2. Gib Kaufpreis und Nettogewicht des Filaments ein, etwa 19,99 EUR und 1.000 g. Fehlt der Preis, lass das Feld leer. Nach „Berechnen“ siehst du die bekannten Kosten und den Hinweis „Endbetrag offen – Rollenpreis fehlt“. Gib 0 ein, wenn du für diese Rolle mit 0 EUR rechnen möchtest.

3. Trage als Verbrauch 400 g ein. „Material“ ergibt 400 / 1.000 × 19,99 EUR, gerundet 8,00 EUR. Für eine zweite Farbe füge eine weitere Filamentzeile hinzu und trage nur deren Anteil ein.

4. Öffne oben „Arbeitszeitprofil und Verkauf“ und gib 20 beim Fehldruckaufschlag ein. Speichere das Profil, um den Zuschlag wiederzuverwenden. Prüfe die separate Position von 1,60 EUR. Bei gleicher Menge und einem Aufschlag von 0 entfällt dieser Zuschlag.

### Beispiel

400 g aus einer 1.000-g-Rolle für 19,99 EUR, dazu 20 % Fehldruckaufschlag.

![TFL-Programm · Filament und Fehldruckaufschlag kalkulieren](screenshots/marked/guide-filament.png)

[1] Verbrauch je Druckplatte in Gramm eingeben.

[2] Kaufpreis und Nettogewicht der gekauften Rolle eintragen.

![TFL-Programm · Filament und Fehldruckaufschlag kalkulieren](screenshots/marked/profil-verkauf.png)

[1] Den Stundensatz im Arbeitszeitprofil festlegen.

[2] Fehldruckaufschlag als Prozentsatz des Filaments eingeben.

[3] Verkaufsmethode und Wert wählen, dann das Profil speichern.

### Ergebnis

Material rund 8,00 EUR, zusätzlicher Fehldruckaufschlag 1,60 EUR.

## Arbeitszeit, Kopien und Verkaufspreis

1. Trage die Druckzeit einer Platte ein. Werden vier gleiche Teile gemeinsam in sechs Stunden gedruckt, gib 6 Stunden und 1 Kopie an. Aktiviere „Preis pro Teil anzeigen“ und trage 4 bei „Gleiche Teile pro Platte“ ein.

2. Speichere unter „Arbeitszeitprofil und Verkauf“ einen Namen und den Stundensatz. Trage bei der Druckzeit die Vorarbeit einmal je Auftrag und die Nacharbeit je Platte ein. Beispiel: Zwei Platten mit je 29 Teilen ergeben 58 Teile. Bei 116 EUR Endbetrag kostet jedes Teil 2 EUR.

3. Trage die Verpackung einmal für den Auftrag ein. Für Zukaufteile mit Einzelpreisen verwende je Artikel eine Materialzeile. „+ Zusätzliches Material“ öffnet die nächste Zeile. Beispiel mit zwei Artikeln: 12 Magnete zu 0,25 EUR ergeben 3,00 EUR. Wähle für LED-Band die Einheit m und „Packungspreis verwenden“. 10 m für 20 EUR kosten bei 0,75 m Verbrauch 1,50 EUR. Zusammen gehen 4,50 EUR in die Selbstkosten ein. Mit „Für später merken“ speicherst du die Preisdaten. Die benötigte Menge gibst du beim nächsten Auftrag neu ein.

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

1. Öffne „AMS“ und klicke neben der Überschrift auf „Drucker hinzufügen“. Gib die IP-Adresse und den LAN-Zugangscode ein. Den Druckernamen kannst du frei vergeben oder leer lassen. Ohne Namen zeigt TFL die Adresse. Die aufklappbare Hilfe erklärt, wo du die Verbindungsdaten findest.

2. Gib IP-Adresse und LAN-Code ein. Über „IP-Adresse und LAN-Code speichern“ kannst du beides auch bei ausgeschaltetem Drucker sichern. Beim nächsten Öffnen ist der Code verdeckt vorausgefüllt. Wähle zum Verbinden „Drucker prüfen“. Vergleiche die angezeigte Identität mit deinem Gerät. Ergänze die Seriennummer, wenn das Feld leer ist.

3. Prüfe beim ersten Verbinden den LAN-Code vom Druckerdisplay. Wenn die Identität passt, wähle „Diesem Drucker vertrauen und verbinden“. Nach erfolgreicher Anmeldung werden die Zugangsdaten für diesen Drucker in Windows gespeichert.

4. Nach dem Neustart verbindet sich TFL wieder mit den bestätigten Druckern. „Drucker offline“ bedeutet, dass der Drucker nicht erreichbar ist. „AMS offline“ bedeutet, dass der Drucker erreichbar ist und keine AMS-Einheit meldet. Bei einem Verbindungsabbruch versucht TFL die Verbindung erneut.

5. Für einen zweiten Drucker klicke erneut auf „Drucker hinzufügen“. Über „Bearbeiten“ öffnest du die Angaben eines einzelnen Druckers. Klicke auf seine Kopfzeile, um nur diesen Block ein- oder auszuklappen. Ziehe ihn am Griff links in der Kopfzeile an die gewünschte Position. Reihenfolge und Klappzustand bleiben beim Neustart erhalten.

### Beispiel

Die Abbildung verwendet die Beispieladresse 192.0.2.10. Trage am eigenen Gerät die im Drucker angezeigte Adresse ein.

![TFL-Programm · Zwei Drucker mit Slot A3](screenshots/marked/guide-ams-drucker.png)

Beide Drucker haben einen Slot A3. Wähle A3 im zweiten Block. Über den Aktionen rechts steht der Druckername oder die Adresse mit „AMS 1 · A3“. Tragen beide Drucker denselben Namen, steht die jeweilige Adresse in Klammern dahinter. Eine Zuordnung gilt für die dort angezeigte Rolle.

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

1. Wähle unter „Lagerplätze“ den Button „Serie anlegen“. Gib Badezimmer, A, Fach, 01 und 03 ein. Prüfe die drei Namen und lege die Serie an.

2. Ändere nur Ebene A auf B. Regal, Fach, Von, Bis und die Kapazität bleiben erhalten. Prüfe die neuen Namen und bestätige erneut.

3. „Zurücksetzen“ leert die Eingaben. Tippe anschließend im Feld Regal „Ba“. Übernimm „Badezimmer“ mit Tab oder Enter. Über den Pfeil kannst du Vorschläge ansehen; du kannst auch einen neuen Namen schreiben.

4. Klicke neben „Lagerplätze“ auf „Optionen“. Ziehe „Ebene“ am Griff über „Regal“, wenn du zuerst die Ebene eingeben möchtest. Mit fokussiertem Griff kannst du auch die Pfeiltasten verwenden.

5. Trage bei Ebene A-C und bei Von und Bis nach Bedarf 00-20 ein. Klicke auf „Optionen speichern“. Ein leeres Feld verwendet bekannte Namen. Die Reihenfolge betrifft die Eingabefelder. In der Vorschau bleibt der Lagerpfad Regal / Ebene / Fach.

### Beispiel

Lege Badezimmer / A / Fach 01–03 an und wechsle für die nächste Serie auf B.

![TFL-Programm · Serien wiederholen und Vorschläge nutzen](screenshots/marked/serie-ebene-b.png)

[1] Nur die Ebene auf B ändern. Die übrigen Werte bleiben erhalten.

[2] Die Vorschau für Fach 01 bis 03 kontrollieren.

![TFL-Programm · Serien wiederholen und Vorschläge nutzen](screenshots/marked/serie-optionen.png)

[1] Verschiebe ein Feld am Griff.

[2] Trage den gewünschten Bereich beim passenden Feld ein.

[3] Speichere Reihenfolge und Vorschlagsbereiche gemeinsam.

### Ergebnis

Sechs Fächer sind angelegt. Nach dem Zurücksetzen kann der bekannte Regalname wieder vorgeschlagen werden.

## Lagerjournal nach Zeitraum durchsuchen

1. Öffne „Lagerjournal“. Von ist mit dem ersten Tag des laufenden Monats belegt, Bis mit dem heutigen Datum.

2. Für eine einzelne Tagesbuchung stelle beide Felder über die Kalendersymbole auf denselben Tag. Für ältere Buchungen verschiebe den Anfang entsprechend zurück.

3. Suche nach Rollennummer, Person, Lagerplatz oder Aktion. Bei einer Verbrauchsbuchung ist die entnommene Menge farbig hervorgehoben. Dahinter steht das Gewicht, das noch auf der Rolle ist.

4. Wenn die erwartete Zeile fehlt, leere den Suchtext und prüfe beide Datumsgrenzen. Buchungen an beiden Grenztagen zählen mit.

### Beispiel

Von einer vollen 1.000-g-Rolle wurden 200 g verbraucht. Öffne den laufenden Monat und suche nach „200 g verbraucht“.

![TFL-Programm · Lagerjournal nach Zeitraum durchsuchen](screenshots/marked/journal-monatsanfang.png)

[1] Von zeigt den ersten Tag des Monats.

[2] Bis zeigt den heutigen Tag.

[3] Lies Verbrauch und verbleibende Restmenge in der zweiten Zeile.

### Ergebnis

Die Buchung zeigt „200 g verbraucht · Restmenge 800 g“.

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

2. Klicke in den Details auf „QR-Etikett“. In der Verbrauchsmaterialübersicht öffnest du die Artikelgruppe und wählst unter ihrem Namen und ihrer Artikelnummer „Etikett drucken“. Über „Etiketten drucken“ mit demselben QR-Symbol kannst du mehrere Einträge auswählen.

3. Klicke „PDF speichern“ und wähle Datei und Zielordner. Öffne die PDF vor dem Druck und drucke sie mit 100 Prozent Skalierung.

4. Beim Schließen fragt TFL „Druckauswahl verwerfen?“, sobald ein Eintrag angehakt ist. „Weiter bearbeiten“ behält auch ausgefilterte Einträge und deren Druckmengen. „Verwerfen“ schließt das Fenster. Mit „Auswahl zurücksetzen“ kannst du im offenen Fenster eine neue Auswahl beginnen.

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
Unter „Versionsverlauf“ kannst du auch eine ältere Version auswählen. Wähle beispielsweise 0.1.7, um ihre Änderungen an der AMS-Verbindung nachzulesen. Zurück bei „0.1.8 · installiert“ erscheinen wieder die Hinweise der aktuellen Version.

![TFL-Programm · Version und Update prüfen](screenshots/marked/guide-about.png)

[1] Hier steht die installierte Versionsnummer.

[2] Hier die Updatesuche starten.

### Ergebnis

Wenn du ein verfügbares Update installiert hast, entspricht die Versionsanzeige der heruntergeladenen Version.

## Beschädigte Lieferungen, Ersatz und Rücksendungen

1. Öffne im Wareneingang „Bestellung zur Lieferung suchen“. Suche nach Händler oder Bestellnummer und klappe die Bestellung auf. Prüfe Artikel und offene Menge.

2. Sind von drei Rollen zwei einwandfrei, trage bei „Teilmenge“ 2 ein und klicke „Lieferung einbuchen“. Öffne dieselbe Bestellung erneut. Bei der betroffenen Position öffnest du „Beschädigte Ware erfassen“, gibst 1 und den Grund ein, etwa „Spulenrand gebrochen“, und wählst „Zur Klärung vormerken“.

3. Öffne „Offene Aufgaben“. Der Eintrag nennt Artikel, Händler und Grund. Über „Zur Bestellung“ erreichst du den Beleg. In „Zur Klärung“ kannst du die Rolle behalten, eine Rücksendung vormerken oder die Zusage des Händlers mit „Ersatz angekündigt“ festhalten.

4. Für den Ersatz aktiviere „Ersatz angekündigt“ in der Bestellübersicht. Öffne die Bestellung und die Ersatzposition. Gib die ausgepackte Menge bei „Tatsächlich erhalten“ ein. Prüfe den vorgeschlagenen Rollenpreis und wähle „Ersatz einbuchen“. Eine Teilmenge lässt den restlichen Ersatz offen.

5. Für eine vorgemerkte Rücksendung öffne die Aufgabe, ergänze bei Bedarf Sendungsnummer und Einlieferungsbeleg und wähle „Zurückgesendet“. Erstattet der Händler eine offene Menge, öffne die Bestellung, gib die erstattete Teilmenge ein und wähle „Offene Menge erstatten“. Eine Gutschrift kannst du vorher anhängen.

### Beispiel

![TFL-Programm · Klärungsaufgabe mit Händlerantwort](screenshots/marked/guide-lieferklaerung.png)

Bei einer zusätzlichen oder falschen Lieferung öffne „Überlieferung oder falscher Artikel“. Hast du vier statt drei identische Rollen erhalten, gib 4 ein. Die Vorschau zeigt drei für die Bestellung und eine zusätzliche Rolle. Entscheide, ob du die zusätzliche Rolle behältst oder zurücksendest. Bei einer falschen Farbe aktiviere „Falscher Artikel“ und beschreibe die tatsächlich gelieferte Rolle.

### Ergebnis

Nach der Buchung von zwei einwandfreien Rollen und der Klärung der dritten stehen zwei Rollen im Bestand. Erst der gebuchte Ersatz oder das Behalten der beschädigten Rolle erhöht den Bestand auf drei. Eine Erstattung schließt die betreffende Menge ohne Lagerzugang.


## Lager und Material zurücksetzen

1. Öffne „Einstellungen“ und „Lager und Material zurücksetzen“. Wähle die betroffenen Bereiche. Bei „Gelernte Händlerzuordnungen“ kannst du einen Händler auswählen. Seine Bestellungen und Belege bleiben erhalten.
2. Lies den Umfang. Beim Zurücksetzen der Artikel zeigt die Vorschau, welche Artikel wegen ihres vorhandenen Bestands erhalten bleiben. Für das Löschen von Artikel und Menge wähle beide Optionen.
3. Bestätige „Bist du dir sicher?“ mit „Ja“. Übertrage die sechs Zeichen einschließlich Groß- und Kleinschreibung. Eine Änderung der Auswahl erzeugt einen neuen Code. Erst „Ausgewählte Bereiche zurücksetzen“ führt die Aktion aus.
4. Den vollständigen Neustart mit leerer Datenbank findest du separat unter „Datenbank zurücksetzen“. Er entfernt auch Journal, Profile, Druckerzugänge und zugeordnete TFL-Sicherungen. Prüfe den Umfang vor der letzten Bestätigung.

### Beispiel

![TFL-Programm · Ausgewählter Reset mit Sicherheitscode](screenshots/marked/guide-reset.png)

Wähle nur „Verbrauchsmaterialbestand“, um die Fachmengen auf null zu setzen. Artikel und Preise stehen danach weiterhin zur Verfügung.

### Ergebnis

Ein Bereichsreset erscheint im Journal. Beim vollständigen Datenbankreset beginnt TFL mit der Ersteinrichtung.

## Einzelnes Fach löschen und wiederherstellen

1. Wähle das Fach unter „Lagerplätze“. „Fach löschen“ zeigt bei belegten Fächern zuerst den Inhalt. Wähle ein Zielfach oder lagere die Rolle ins Zwischenlager aus. „Für später auslagern“ verschiebt die betroffene Verbrauchsmaterialmenge nach „ohne Lagerort“ und erzeugt eine Einlagerungsaufgabe.
2. Wähle das leere Fach erneut, klicke „Fach löschen“ und bestätige den angezeigten Namen. Bei einer irrtümlichen Löschung öffne das Lagerjournal.
3. Suche den Eintrag „Fach gelöscht“. Prüfe den vorgeschlagenen Namen und klicke „Fach wiederherstellen“. Ist der Name inzwischen vergeben, trage einen freien Namen ein und bestätige erneut.

### Beispiel

![TFL-Programm · Fach über das Lagerjournal zurückholen](screenshots/marked/guide-fach-wiederherstellen.png)

### Ergebnis

Das wiederhergestellte Fach hat seine frühere Fachart und Kapazität. Ausgelagerte Artikel bleiben an ihrem gebuchten Standort.

## Verbrauchsmaterial nach Kategorie suchen

1. Öffne „Verbrauchsmaterial“. „Alle Artikel“ zeigt bei leerem Suchfeld den gesamten Artikelbestand.
2. Trage unter „Neue Kategorie“ beispielsweise „Ersatzteile“ ein. Lass „Keine Oberkategorie“ gewählt und klicke auf „Kategorie anlegen“. Lege danach „Hotends“ an und wähle diesmal „Ersatzteile“ als Oberkategorie.
3. Doppelklicke in der Tabelle auf die Kategorie eines Artikels. Wähle im Fenster „Hotends“, prüfe die Änderung und bestätige den Wechsel.
4. Klicke links auf eine Oberkategorie, um die zugehörigen Unterkategorien aufzuklappen. Gib oben einen Artikelnamen oder eine Nummer ein. Hinter dem Suchfeld steht der Bereich, in dem TFL sucht.
5. Klicke in der Spalte „Artikel“ auf den Treffer. Rechts erscheinen die gespeicherten Kennungen und Bezugsquellen. Über „Kauflink öffnen“ erreichst du das Angebot des jeweiligen Händlers. Fehlt der Link, öffne rechts „Artikeldetails“, wähle den Händler und trage die Adresse unter „Kauflink“ ein. Speichere den Artikel.

### Beispiel

![TFL-Programm · Suche im Bereich Magnete / Scheibenmagnete](screenshots/marked/Verbrauchsmaterial-Unterkategorie.png)

Bei der Suche nach „Magnet“ im Bereich „Scheibenmagnete“ erscheint der dort eingeordnete Artikel „Magnet 6 × 3 mm“.

![TFL-Programm · Bezugsquelle eines Verbrauchsartikels](screenshots/marked/Verbrauchsmaterial-Bezugsquelle.png)

[1] Öffne den Artikel. [2] Prüfe Händler und Lieferantenartikelnummer. Öffne den Kauflink dieses Händlers. [3] Unter „Artikeldetails“ kannst du den Link ändern.

### Ergebnis

Ein Klick auf die Oberkategorie erweitert dieselbe Suche auf alle zugehörigen Artikel. „Alle Artikel“ durchsucht das gesamte Verbrauchsmateriallager.

## Artikelname und Fachbestand korrigieren

1. Doppelklicke auf den Artikelnamen. Gib den neuen Namen ein und drücke Enter. Prüfe beide Namen und wähle „Änderung bestätigen“. Mit „Abbrechen“ behält der Artikel seinen bisherigen Namen.
2. Zur Mengenkorrektur doppelklicke auf den Bestand. Sind mehrere Lagerorte vorhanden, öffnet sich die Artikelgruppe. Doppelklicke dann auf die Menge des gezählten Fachs.
3. Trage den gezählten Bestand ein. Unter „Grund der Korrektur“ kannst du den Anlass dazuschreiben. Bei „war“ schlägt TFL einen früher gespeicherten Grund wie „Wareneingang nachgezählt“ vor.
4. Prüfe den bisherigen und neuen Fachbestand und bestätige die Änderung. Im Lagerjournal findest du die Differenz und deinen Grund.

### Beispiel

![TFL-Programm · Alten und neuen Artikelnamen vergleichen](screenshots/marked/Artikelname-Bestaetigung.png)

Aus „Schraube M3“ wird „Schraube M3 × 10“. Die Artikelnummer bleibt gültig.

![TFL-Programm · Früheren Korrekturgrund auswählen](screenshots/marked/Korrekturgrund-Vorschlag.png)

### Ergebnis

Lagerorte und Händlerdaten gehören weiterhin zum selben Artikel. Eine Mengenkorrektur ändert den Bestand im ausgewählten Fach.

## Bezugsquelle einer Filamentrolle erfassen

1. Öffne „Wareneingang“, trage Hersteller, Material und Farbe ein. Die Bezugsdaten stehen direkt unter der Farbe.
2. Gib die EAN oder den Händler mit seiner Artikelnummer ein. Kennt TFL dazu einen eindeutigen Nachbestelllink, erscheint er im Linkfeld. Bei mehreren Händlern kannst du einen bekannten Händler auswählen.
3. Ergänze oder korrigiere den Link. Wenn dieser Händler künftig bei der EAN vorausgewählt werden soll, setze den Haken für den Standardhändler.
4. Wähle die Rollenanzahl, prüfe die Verteilung und bestätige den Wareneingang.
5. Öffne „Bestand“. Gib die EAN oder Händlerartikelnummer in „Rollen suchen“ ein. Der Hinweis neben dem Suchfeld zeigt die aktive Materialkategorie. Wähle „Alle Filamente“, um den gesamten Bestand zu durchsuchen.

### Beispiel

![TFL-Programm · Händlerartikel PLA100 beim Wareneingang](screenshots/marked/Wareneingang-Bezugsquelle.png)

### Ergebnis

![Filament über seine Händlerartikelnummer finden](screenshots/marked/filament-supplier-search.png)

[1] Im Suchfeld steht die Händlerartikelnummer PETG-W. Rechts daneben siehst du den Suchbereich „Alle Filamente“.

[2] Die weiße PETG-Rolle erscheint als Treffer. Wählst du links PLA, liegt diese Rolle außerhalb des Suchbereichs.

Wähle die einzelne Rolle im Bestand aus. Über „Nachbestelllink öffnen“ in ihren Details erreichst du die gespeicherte Produktseite.

## Handy mit dem Lager-PC verbinden

1. Verbinde PC und Handy mit demselben lokalen Netzwerk. Öffne in TFL am PC „Einstellungen“ und dann „Handy verbinden“.
2. Wähle die PC-Adresse des gemeinsamen Netzwerks. „Kopplung starten“ öffnet den Empfänger und zeigt den Kopplungs-QR an.
3. Wähle in der Handy-App „PC per QR koppeln“ und scanne den Code vom PC-Bildschirm. Rufe am Handy den PC-Status ab. Klicke am PC auf „Geräteliste aktualisieren“, prüfe Gerätenamen und Kennung und wähle für dein Gerät „Gerät freigeben“.
4. Öffne am Handy „Einlagerungen vorbereiten“. Scanne Rollen- und Fachetikett in beliebiger Reihenfolge. Ist am Fach kein Etikett angebracht, scanne zuerst die Rolle. Über „Zielfach auswählen“ kannst du dann ein Fach vom verbundenen PC auswählen.

### Beispiel

![TFL-Programm · PC-Adresse für die Handykopplung auswählen](screenshots/marked/Handykopplung-Einstieg.png)

Eine Rolle soll in „Werkstatt / A3“. Der Rollenscan bestimmt die einzelne Rolle. Der anschließende Fachscan bestimmt das Ziel.

### Ergebnis

Nach der Bestätigung ist die Rolle im gewählten Fach gebucht. Unter „Handy verbinden“ kannst du einzelne Geräte sperren. „Handykopplung entfernen“ beendet den Empfänger und entfernt die gespeicherte Verbindung.

## Einlagerungen am Handy sammeln und buchen

1. Öffne „Einlagerungen vorbereiten“ und aktiviere „Einlagerungen für später vormerken“. Scanne für jede Rolle ihr eigenes Etikett und das Etikett des gewünschten Fachs. Diese Paare bleiben auch nach dem Schließen der App vorgemerkt.
2. Sobald der Lager-PC erreichbar ist, tippe auf „Vormerkungen mit PC abgleichen“. Prüfe die angezeigten Rollen und Ziele. „Fachkapazitäten prüfen“ vergleicht die Zahl der vorgemerkten Rollen je Fach mit den dort freien Plätzen.
3. Reicht der Platz in einem Fach nicht aus, wähle bei der betreffenden Rolle „Anderes Fach wählen“ oder „Anderes Fach scannen“. Bei vielen ähnlichen Rollen kannst du ihr Etikett erneut scannen, um genau ihre Vormerkung zu finden.
4. Prüfe die Fachkapazitäten nach der Änderung erneut. Tippe auf „Geprüfte Einlagerungen buchen“. Prüfe bei weiteren vorgemerkten Rollen das jeweils angezeigte Ziel.

### Beispiel

![Ziel einer einzelnen Rolle am Handy wählen](screenshots/marked/Android-Fachwahl.png)

Drei Rollen sollen nach „Werkstatt / A3“. Dort sind zwei Plätze frei. Wähle bei der dritten Rolle „Werkstatt / B2“ und lege sie dort ab.

![Vorgemerkte Rollen und ihre Zielfächer am Handy prüfen](screenshots/marked/Android-Sammelvorschau.png)

### Ergebnis

Nach bestätigter Buchung zeigt der PC zwei Rollen in A3 und die dritte in B2. Eine reine Vormerkung verändert den Bestand noch nicht.

## Falsche Rolle oder altes Etikett beim Einlagern

1. Öffne am gekoppelten Handy „Einlagerungen vorbereiten“. Für die direkte Buchung lasse „Einlagerungen für später vormerken“ ausgeschaltet.
2. Hast du zuerst die falsche Rolle gescannt, scanne vor dem Fach einfach die richtige. Bei erreichbarem PC zeigt „Rolle gewechselt“ die neue Rollennummer, das Material und die Farbe. Prüfe diese Angaben und scanne das Zielfach.
3. Erscheint „Etikett ungültig“, prüfe die angezeigte gültige Etikettennummer. Über „Rolle anzeigen“ siehst du Material, Farbe und den zuletzt gebuchten Standort. Schließe die Ansicht und scanne das gültige Etikett.

### Beispiel

Du möchtest die rote PLA-Rolle in „Werkstatt / A3“ legen und hast zuerst die blaue gescannt. Scanne die rote Rolle und danach A3.

![Meldung nach dem Scan eines abgelösten Rollenetiketts](screenshots/marked/Android-Ungueltig.png)

![Rollenangaben nach Auswahl von „Rolle anzeigen“](screenshots/marked/Android-Rollenleseansicht.png)

### Ergebnis

Die rote Rolle wird A3 zugeordnet. Liegt sie laut Bestand bereits in A3, zeigt das Handy den vollständigen Fachnamen. Das Journal enthält weiterhin nur die ursprüngliche Umlagerung.

## Ein Filamentfach vor Ort kontrollieren

1. Öffne am gekoppelten Handy „Einlagerungen vorbereiten“. Lass die Vormerkung ausgeschaltet und scanne das Fachetikett ohne zuvor ausgewählte Rolle. Vergleiche Rollennummern, Material und Farbe mit dem Inhalt vor dir.
2. Fehlt genau eine Rolle, tippe auf ihre Rollennummer und anschließend auf „Rolle aus Fach buchen“. Die Anzeige „Frei“ steigt um einen Platz.
3. Ist das gesamte Fach vor dir leer, wähle „Fach leer buchen“. Am PC findest du beide Aktionen unter „Lagerplätze“ beim jeweiligen Filamentfach.

### Beispiel

![Rollenauswahl zur Fachkontrolle in Werkstatt / A3](screenshots/marked/Android-Fach-Belegung.png)

In A3 sind drei Rollen gebucht. Nur die blaue Rolle fehlt. Wähle ihre Nummer und buche diese Rolle aus. Bei „Frei 1/3“ ist einer der drei Plätze frei.

### Ergebnis

Die ausgebuchten Rollen bleiben im Bestand. Ihr Lagerort ist unbekannt, bis du sie wieder in ein Fach buchst. Im Journal steht für jede betroffene Rolle das bisherige Fach.

## Verbrauchsmaterial direkt aus einem Fach entnehmen

1. Öffne am PC „Lagerplätze“, wechsle zum Tab „Verbrauchsmaterial“ und wähle das Fach. Am gekoppelten Handy kannst du in „Einlagerungen vorbereiten“ das Fachetikett scannen. Lass dafür die Vormerkung ausgeschaltet.
2. Wähle den Artikel in der Belegungsliste. Gib die tatsächlich entnommene Menge ein. Neben der Menge kannst du für einen Meterbestand auch cm und für einen Literbestand auch ml wählen.
3. Am PC öffnet „Entnahme vorbereiten“ die Zusammenfassung mit Menge, Einheit, Artikel und Fach. Prüfe die Angaben und wähle „Entnahme buchen“. Am Handy buchst du die Menge direkt im Eingabefenster.

### Beispiel

![Entnahme von 30 cm aus dem Schlauchfach am PC](screenshots/marked/Materialfach-Entnahme.png)

Im Schlauchfach liegen 2 m. Du schneidest 30 cm ab. Gib 30 ein und wähle cm.

### Ergebnis

Im Fach bleiben 1,7 m. Das Lagerjournal zeigt für den Schlauch eine Entnahme von 30 cm aus diesem Fach.

## Ein Fach einem anderen Verbrauchsartikel zuordnen

1. Öffne „Lagerplätze“ und den Tab „Verbrauchsmaterial“. Doppelklicke auf das gewünschte Fach oder wähle es aus und klicke in den Details auf „Artikelzuordnung bearbeiten“.
2. Bei vorhandenem Bestand zeigt das Fenster Artikel, Restmenge und Einheit. Mit „Umlagern“ buchst du die Menge in ein anderes Fach. Ist das Fach vor Ort leer, zeigt „Fach leer buchen“ den Wechsel auf null. Prüfe die Menge und klicke auf „Leerbuchung bestätigen“.
3. Suche im leeren Fach nach Artikelname, TFL-Nummer, EAN oder Lieferantenartikelnummer. Bei gleicher Lieferantenartikelnummer prüfe den Händler im Treffer. Klicke den passenden Artikel an und prüfe die Zeile „Ausgewählt“.
4. Fehlt der Artikel, wähle „Artikel anlegen“. Ergänze die Artikeldaten und speichere. Das Auswahlfenster für dasselbe Fach zeigt jetzt den neuen Artikel. Erst „Zuordnung bestätigen“ ordnet ihn diesem Fach zu.

### Beispiel

![Zwei Artikel mit derselben Lieferantenartikelnummer nach Händler unterscheiden](screenshots/marked/Materialfach-Haendlertreffer.png)

Händler Nord verwendet TEST-4711 für einen Ersatzschlauch, Händler Süd für eine Ersatzdüse. Wähle die Ersatzdüse von Händler Süd.

### Ergebnis

Die Artikelübersicht zeigt die Ersatzdüse mit Bestand 0 und dem gewählten Fach. Beim ersten Wareneingang erfasst du Menge und Einheit. Nach der letzten Entnahme bleibt das Fach bei der Ersatzdüse sichtbar, bis du die Zuordnung änderst.

## Fachart bei der ersten Einlagerung wählen

1. Wähle im Wareneingang ein Fach mit der Fachart „Später festlegen“. Für Filament findest du diese Fächer in der manuellen Verteilung. Für Verbrauchsmaterial kannst du den Lagerort auswählen oder seinen Namen eingeben.
2. Bestätige den Zugang. TFL zeigt den vollständigen Fachnamen. Wähle „Als Filamentfach einlagern“ beziehungsweise „Als Verbrauchsmaterialfach einlagern“, wenn dieses Fach künftig dieser Warenart gehören soll.
3. Möchtest du die Fachart später festlegen, wähle „Einlagern und Fach offen lassen“. TFL merkt sich diese Entscheidung für genau dieses Fach. Bei „Abbrechen“ kannst du deine Eingaben vor der Buchung ändern.

### Beispiel

![Einmalige Wahl der Fachart beim Zugang von Verbrauchsmaterial](screenshots/marked/Erste-Fachartwahl.png)

Du buchst zwei Kontakte in „Werkstatt / Offen“ und lässt die Fachart offen. Am nächsten Tag kommt ein weiterer Kontakt ins gleiche Fach.

### Ergebnis

Im Fach liegen drei Kontakte. Beim zweiten Zugang entfällt die Abfrage. Die Fachart lässt sich unter „Lagerplätze“ bearbeiten.

## Ein anderes Fach scannen oder die Fachart am Handy ändern

1. Scanne die Filamentrolle und das Zielfach. Ist das Fach für Verbrauchsmaterial vorgesehen, zeigt das Handy die betroffene Rolle, den Fachnamen und den vorhandenen Inhalt.
2. Möchtest du die Rolle woanders ablegen, wähle „Anderes Fach scannen“. Die bereits gescannte Rolle bleibt ausgewählt.
3. Soll die Rolle in dieses Fach, wähle bei vorhandenem Bestand „Inhalt umlagern“. Wähle das Zielfach für den Artikel, prüfe Menge und beide Lagerorte und bestätige mit „Umlagern“.
4. Sobald das Fach leer ist, wähle „Fachart ändern und Rolle einlagern“. Der PC prüft bei der Buchung die tatsächliche Belegung.

### Beispiel

![Umlagerung des vorhandenen Fachinhalts am Handy prüfen](screenshots/marked/Android-Fachwechsel-Inhalt.png)

In A3 liegen 2 m Schlauch. Du legst den Schlauch ins Schlauchfach und bestätigst die Umlagerung. Anschließend lagerst du die vorgemerkte Rolle in A3 ein.

### Ergebnis

Im Schlauchfach stehen 2 m. A3 ist jetzt ein Filamentfach und enthält die zuvor gescannte Rolle.

## Mehrere Rollen auf Lagerfächer verteilen

1. Trage unter „Wareneingang“ die Daten einer Rolle ein. Gib bei der Anzahl an, wie viele gleiche Rollen angekommen sind. Mit „Rolle erfassen“ öffnest du die Verteilung.

2. Prüfe je Fach die vorgeschlagene Anzahl. Beim automatischen Vorschlag berücksichtigt TFL zuerst freie Plätze in Fächern mit passenden Rollen. Über die Pfeile kannst du die Anzahl ändern. Die übrigen Rollen erscheinen unter „Zwischenlager“.

3. Prüfe die Verteilung noch einmal, wenn TFL eine geänderte Fachbelegung meldet. Du kannst andere freie Fächer wählen oder die übrigen Rollen vorerst im Zwischenlager lassen.

### Beispiel

Du erfasst fünf weiße PLA-Basic-Rollen. Während der Dialog geöffnet ist, wird einer der beiden freien Plätze im Testfach belegt. Beim ersten Buchungsversuch aktualisiert TFL die Anzeige.

![Wareneingang nach einer geänderten Fachbelegung](screenshots/marked/receipt-allocation.png)

[1] Im Testfach ist jetzt ein Platz frei. Eine Rolle ist für dieses Fach vorgesehen.

[2] Vier Rollen würden ins Zwischenlager kommen. Du kannst die Verteilung noch anpassen.

[3] „5 Rollen erfassen“ bestätigt die angezeigte Verteilung für alle fünf Rollen.

### Ergebnis

Nach der Bestätigung liegen eine Rolle im Testfach und vier im Zwischenlager. Unter „Offene Aufgaben“ kannst du die wartenden Rollen später auf freie Fächer verteilen.

## Eine Nachlieferung aus einem PDF buchen

1. Öffne „Nachbestellvorschläge“, klicke auf „Bestell-PDF einlesen“ und wähle den Lieferschein. Vergleiche Händler und Bestellnummer mit dem Beleg. Bei einem Treffer erscheint „Bestellung bereits vorhanden“.

2. Wähle bei der passenden Bestellung „Nachlieferung prüfen“. Wenn du lediglich eine Rechnung ablegen möchtest, wähle „PDF als weiteren Beleg anhängen“. Damit bleibt die offene Liefermenge erhalten.

3. Vergleiche die Lieferscheinnummer mit dem Papier oder PDF. Prüfe für jede offene Position die tatsächlich erhaltene Menge. Lass die Menge leer, wenn der Artikel diesmal fehlt. Bei Verbrauchsmaterial gib den Lagerort an.

4. Klicke auf „Nachlieferung buchen“. Meldet TFL eine ähnliche Lieferung, vergleiche zuerst die Belege. Wähle „Kein Duplikat – neue Lieferung buchen“ nur für eine tatsächlich weitere Lieferung. Mit „Abbrechen“ kannst du die Angaben nochmals prüfen.

### Beispiel

Testwerk liefert zur Bestellung T-105 eine von drei ausstehenden Dichtungen. Der Lieferschein trägt die Nummer LS-07.

![Nachlieferung im PDF-Import](screenshots/marked/pdf-delivery.png)

[1] Prüfe die Zuordnung zur vorhandenen Bestellung T-105 bei Testwerk.

[2] Vergleiche LS-07 und die offene Menge von drei Dichtungen mit deinem Beleg.

[3] Trage eine gelieferte Dichtung und den Lagerort Anlieferung ein. Buche die Nachlieferung.

### Ergebnis

Eine Dichtung geht am Lagerort Anlieferung ein. Zwei bleiben in der Bestellung offen. Der Lieferschein ist an der Bestellung hinterlegt.

## Artikelnummern für Verbrauchsmaterial einrichten

1. Öffne „Verbrauchsmaterial“ und wähle unter „Details“ die Aktion „Artikelnummern einrichten“. Beim Anlegen deines ersten Artikels öffnet sich die Einrichtung automatisch, wenn noch kein Nummernkreis besteht.

2. Wähle die Länge des Zahlenteils. Mit drei Stellen beginnt eine neue Serie bei 000, mit vier bei 0000. Präfix und Suffix sind freiwillig. Je Feld sind bis zu drei Buchstaben aus A bis Z oder Ziffern erlaubt, auch Kleinbuchstaben. Lass Leerzeichen, Bindestriche und Sonderzeichen weg.

3. Prüfe die nächste freie Artikelnummer in der Vorschau und wähle „Nummernkreis speichern“. Speichere anschließend den Artikel. EAN und Lieferantenartikelnummer haben eigene Felder.

4. Ist die Serie voll, erhöhe die Stellenzahl oder wähle eine neue Kombination aus Präfix und Suffix. Bei einer früher verwendeten Kombination setzt TFL deren Zählung fort. Bereits vergebene Artikelnummern bleiben erhalten.

### Beispiel

Nach QA999 möchtest du mit QA1000 weiterarbeiten. Behalte das Präfix QA und erhöhe die Stellenzahl von drei auf vier.

![Nummernserie nach QA999 erweitern](screenshots/marked/article-series.png)

[1] Das Präfix QA bleibt vor dem Zahlenteil stehen.

[2] Vier Stellen lassen jetzt die Zahl 1000 zu.

[3] Ohne Suffix endet die Artikelnummer mit dem Zahlenteil.

[4] Prüfe die Vorschau QA1000 und speichere den Nummernkreis.

### Ergebnis

Der neue Artikel erhält QA1000. Den älteren Artikel findest du weiterhin unter QA999 oder über sein gedrucktes QR-Etikett. Wähle bei einer Suche über alle Kategorien „Alle Artikel“.

## Einen eigenen Etikettenbogen einrichten

1. Öffne „Etiketten drucken“, klappe „Eigenes Format“ auf und gib dem Bogen einen Namen. Miss Blatt und Etiketten in Millimetern. Zähle zusätzlich die Spalten und Reihen.

2. Miss den linken und oberen Rand von der Blattkante bis zum ersten Etikett. Miss den freien Abstand zwischen zwei benachbarten Etiketten jeweils von Kante zu Kante. Berühren sich die Etiketten, ist dieser Abstand 0.

3. Übertrage die Maße, wähle bei Bedarf „Schnittlinien“ und klicke auf „Format speichern“. Für einen Etikettendrucker verwende eine Spalte und eine Reihe. Entspricht die Seite genau einem Etikett, sind Seiten- und Etikettenmaße gleich, Ränder und Abstände jeweils 0.

4. Klicke in der Bogenvorschau das erste freie Feld an. Speichere die PDF und drucke zum Vergleich auf Normalpapier bei 100 % Skalierung. Halte den Ausdruck über den Etikettenbogen und vergleiche die Kanten der ersten und letzten Reihe.

### Beispiel

Auf einem A4-Blatt von 210 × 297 mm liegen zwei Spalten und sechs Reihen mit Etiketten von 90 × 45 mm. Ohne Zwischenräume bleiben bei mittiger Anordnung links 15 mm und oben 13,5 mm.

![Acht Maße im Dialog für eigene Etikettenformate](screenshots/marked/label-sheet-measurements.png)

[1–2] Breite und Höhe des ganzen Blatts.

[3–4] Breite und Höhe eines einzelnen Etiketts.

[5–6] Linker und oberer Rand bis zum ersten Etikett.

[7–8] Lücke zwischen Spalten beziehungsweise Reihen.

### Ergebnis

Das gespeicherte Format ist wieder auswählbar. Sind vier Felder verbraucht, starte bei Feld 5. Druckst du vier weitere Etiketten, merkt sich „Erfolgreichen Druck merken“ Feld 9 als nächsten Start. „Neuer Bogen“ beginnt bei Feld 1.
## Nachbestellreserve und offene Bestellungen prüfen

1. Öffne im „Bestand“ eine einzelne Rolle. Klappe rechts „Nachbestellreserve“ aus. Trage die Gewichtsreserve in g oder kg, die Zahl voller Reserverollen oder beide Werte ein. Prüfe bei einer Rollenzahl die Nennmenge und klicke „Reserve speichern“.
2. Öffne „Nachbestellvorschläge“. Vergleiche Bestand und Reserve. Bei einer Gewichtsreserve zählt das verbleibende Filament aller Rollen mit demselben Hersteller, Material und derselben Farbe. Eine angebrochene Rolle und eine Rolle im Zwischenlager zählen mit ihrer jeweiligen Restmenge.
3. Fehlt bei einer passenden AMS-Rolle der Füllstand, öffne über „AMS-Slot öffnen“ den angegebenen Drucker und Slot. Dort kannst du die Restmenge in Gramm eintragen. Ein neuer AMS-Messwert aktualisiert die Schätzung und den geöffneten Vorschlag.
4. Prüfe vor dem Bestellen „Bestellt, noch offen“. Für eine weitere Bestellung wähle „Als bestellt markieren“, prüfe die Menge, ergänze nach Wunsch Händler, Bestellnummer und Beleg und klicke „Bestellung speichern“.

### Beispiel

![TFL-Programm · Filamentreserve, Bestellmenge und Verbrauchsmaterial](screenshots/marked/Reserve-Bestellung.png)

[1] Eine Reserverolle zu 1.000 g plus 500 g Gewichtsreserve ergibt 1.500 g. Bei 1.400 g Bestand fehlen 100 g.

[2] Drei Rollen zu je 1.000 g sind bereits bestellt und noch offen.

[3] Im Schlauchfach liegen 220 von gewünschten 300 cm. Die fehlenden 80 cm sind bereits bestellt.

### Ergebnis

Die Bestellung erscheint sofort als offen. Erst der gebuchte Wareneingang erhöht den Bestand. Eine noch offene Bestelleingabe bleibt bei neuen AMS-Messwerten erhalten.
