# Technoscope vMix Panel · Handbuch {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Hauptfenster](../ekran/panel-de-acik.png)

## Wofür ist es? {#ne}

Eine fertige vMix-Grafik für Live-Sendungen mit 1 bis 6 Gästen und ein kleines Programm, das sie steuert. Die Grafik hat einen Kamerarahmen pro Gast, eine Namens- und Funktionsbauchbinde pro Gast, unten eine Leiste mit Logo, Thema, Laufschrift, Uhr, Datum und Ort sowie oben ein LIVE-Badge und ein Label.

Die Grafik wird in vMix als **Web Browser**-Eingang hinzugefügt. Alle Texte werden im Programm eingegeben; nach **Auf Sendung** ändert sich die Grafik in vMix in etwa 1 Sekunde. Kein Reload in vMix, kein Flackern.

## Schnellstart {#hizli}

1. Zip herunterladen, entpacken, exe doppelklicken. Keine Installation nötig.
2. Im Reiter **vMix** auf **…** klicken und einen Ordner für die Vorlage wählen (z. B. `D:\vMix\Technoscope`). Das Programm installiert die Vorlage dort.
3. **vMix-Adresse kopieren** drücken.
4. In vMix **Add Input → Web Browser** öffnen. Adresse in **URL** einfügen, **Width 3840**, **Height 2160** eintragen (im 1080p-Projekt 1920 × 1080), **OK**.
5. Im Reiter **Gäste** Anzahl und Anordnung wählen, Namen eintragen und **Auf Sendung** (F5) drücken.

> Zeigt Windows „Unbekannter Herausgeber“: **Weitere Informationen → Trotzdem ausführen**.

## vMix-Einstellungen {#vmix}

- **Eingangstyp:** Web Browser. Browser Version kann bleiben, das CSS-Feld bleibt leer.
- **Width / Height:** wie die **Auflösung** im Programm: 3840 × 2160 für 2160p, 1920 × 1080 für 1080p. Den von vMix vorgeschlagenen Wert 4096 auf 3840 ändern, sonst ist die Grafik verschoben.
- **Kameras:** Grafik auf die oberste Ebene legen (Overlay oder oberste Ebene eines Multi View). Die Kamerarahmen sind transparent; Kameras darunter platzieren.
- **Ordner:** URL in vMix und Ordner im Programm müssen übereinstimmen. Eine anderswohin kopierte Vorlage wird vom Programm nicht aktualisiert.
- Die Schriften (Chakra Petch, Inter) werden aus dem Internet geladen. Ohne Internet wird eine Windows-Schrift verwendet.

## Gäste {#konuklar}

- **Gäste:** 1 bis 6. Beim Ändern der Zahl ordnen sich die Fenster automatisch an.
- **Vorlage:** wiederkehrende Sendungen (Gäste, Thema, Laufschrift, Farben, Logo, Anordnung) unter einem Namen speichern und mit einem Klick wieder laden. Details: [Vorlagen](#hazir).
- **Anordnung, Bauchbinden-Position, Namens- / Funktionsgröße und Funktionsposition** stellen Sie je Ausgang in dessen Reiter ein: [Ausgänge](#video). Der Reiter Gäste enthält nur Gästezahl, Vorlagen und Namen.
- Die Zeilen entsprechen den Fenstern von links nach rechts, oben nach unten.
- **Name** und **Funktion** erscheinen genau wie eingegeben (Groß- oder Kleinschreibung). **Funktion** ist optional.
- Ohne Name und Funktion blendet sich die Bauchbinde des Gastes selbst aus. Zum einzelnen Ein- und Ausblenden die [Fernsteuerung](#companion) verwenden.
- **Gästeliste:** regelmäßige Gäste speichern.
  - **+** speichert Name und Funktion der Zeile (bei gleichem Namen wird die Funktion aktualisiert).
  - Eine Person aus der Liste wählen schreibt Name und Funktion in die Zeile.
  - **−** löscht die gewählte Person aus der Liste.

## Sendungsangaben {#yayin}

| Feld | Wo es erscheint |
|---|---|
| Themen-Label | Blaue Box in der unteren Leiste (z. B. THEMA). Leer = ausgeblendet. |
| Thema | Große Schrift in der unteren Leiste. Leerzeichen am Anfang und dazwischen bleiben erhalten; so lässt sich das Thema mit Leerzeichen verschieben. Mit **Zentrieren** steht das Thema in der Mitte; das Themen-Label bleibt links. |
| Laufschrift | Laufende Zeile in der unteren Leiste. Ausgeblendet, wenn **Zeigen** aus oder leer. |
| Laufschrift-Tempo | Sekunden pro Durchlauf. Kleiner = schneller. |
| Oberes Label | Label oben rechts |
| LIVE-Badge | Badge mit rotem Punkt oben links; Text änderbar |
| Uhr und Datum | Unten rechts. In den zwei Listen daneben: **1. Uhr** (dieser Rechner oder eines von 30 Ländern) und **2. Uhr** (keine oder ein Land). Bei zwei Uhren stehen die Kürzel nebeneinander (z. B. TR 21:00  DE 19:00); das Datum folgt der 1. Uhr. Sommer- / Winterzeit automatisch. Für einen Ort, der nicht in der Liste steht, **Eigene…**: Namen eingeben und GMT-Abstand wählen (dort keine automatische Sommerzeit). |
| Ort | Unter der Uhr, z. B. MAINZ oder STUDIO 2 |
| Schrift | Schrift für Thema, Laufschrift, oberes Label, LIVE, Uhr und Ort: Google Fonts oder installierte Schriften (auch auf dem vMix-Rechner). |
| Abo-Video | Video, das anstelle der Uhr läuft (mp4 / webm; Greenscreen wird transparent). Angehakt läuft es alle N Minuten. **▶ Zeigen** spielt es einmal ab. **Einrichten…**: Video, Größe, rechts / links, hoch / runter, **Schleife** und **Mit Ton**. Ist beim vMix-Eingang **Automatically mix audio** an, hört man den Ton nur, wenn der Eingang auf Sendung ist. |

- **Auf Sendung (F5 oder Strg+Enter)** sendet die Änderungen an vMix.
- **Bei jeder Änderung automatisch senden** sendet eine halbe Sekunde nach dem Tippen. Ausgeschaltet lassen, wenn sich Texte nicht Buchstabe für Buchstabe auf Sendung ändern sollen.
- Ein oranger Hinweis unten rechts bedeutet: nicht gesendete Änderungen.
- Das Datum wird in der Programmsprache geschrieben (Türkçe, English, Deutsch).

## Aussehen {#gorunum}

**Farben:** neun Farben sind einzeln einstellbar: Akzent (Ecken, Uhr), Rahmen und Linien, Leistenhintergrund, Bauchbinden-Hintergrund, Bauchbinden-Streifen, Namensschrift, Funktionsschrift, Laufschrift und LIVE-Punkt.

- Farbcode eingeben (z. B. `#00A8FF`) oder auf das Farbfeld klicken. Ein ungültiger Code wird rot.
- Die dunkleren Töne der Hintergründe berechnet das Programm automatisch.
- **Farbvorlage:** Farben, Schriften und Fensterrahmen mit **Speichern…** unter einem Namen sichern und mit **Abrufen** zurückholen. Die 6 mit ★ markierten Vorlagen sind mitgeliefert (Blau = technoscope-Farben, Rot, Grün, Lila, Orange, Schwarz-Gold) und nicht löschbar.

**Fensterrahmen:** Farbe ("Fensterrahmen" in der Farbliste), Stärke (0 = kein Rahmen) und Eckenradius (0 = eckig); Eckakzente und Leuchten abschaltbar. Der Rahmen wird um die Kamera gezeichnet und bleibt sichtbar, auch wenn die Kameraebene oben liegt; die Kamerapositionen ändern sich nicht.

**Schriften:** eigene Schrift für Name und Funktion. **Laufschriftgröße** skaliert die Laufschrift unten (60–150 %). **Thementext** und **Themen-Label** skalieren Thema und THEMA-Label getrennt (60–250 %). Passen Thema und Laufschrift nicht zusammen in die Leiste, werden beide proportional kleiner. Namens- und Funktionsgröße sowie Bauchbinden- und Funktionsposition gelten je Ausgang (Reiter Ausgänge); zu lange Texte werden mit "…" gekürzt.

- Schriften aus der Liste werden aus dem Internet geladen (Google Fonts) und unterstützen Umlaute und türkische Zeichen.
- Sie können auch den Namen einer installierten Schrift eingeben (z. B. Segoe UI, Bahnschrift). Dann ist kein Internet nötig; die Schrift muss auf dem vMix-Rechner installiert sein.

## Logo {#logo}

Logo und Hintergrund stehen im Reiter **Aussehen**, im Bereich hinter der Schaltfläche **Logo und Hintergrund** oben rechts.

- **technoscope · rund** und **technoscope · breites Banner** sind in der Vorlage enthalten.
- **Eigenes Logo:** mit **Datei wählen…** eine PNG, JPG, WEBP, SVG oder GIF wählen. Eine PNG mit transparentem Hintergrund ist am besten. **Rund** oder **Breit** wählen (das Programm schätzt anhand des Seitenverhältnisses).
- Das Programm kopiert das Logo als `ozel_logo` in den Vorlagenordner. Wird dieselbe Datei geändert und erneut gesendet, erscheint die neue Version.

**Einstellungen zurücksetzen…** (Reiter vMix) setzt das Programm auf den Erststart zurück: Gästenamen und -liste, Sendungsangaben, Farben, Logo, Vorlagenordner, YouTube-Link, API-Schlüssel, Kommentare und Vorlagen werden gelöscht. Vorher sichern mit [Exportieren…](#yedek). Sprache und Thema bleiben. Vor der Weitergabe des Programms oder vor einer Bildschirmaufnahme verwenden.

**Nach Updates suchen** (oben neben Kontakt) prüft bei laufendem Programm auf eine neue Version; gibt es eine, wird nach Rückfrage geladen.

**Desktop-Verknüpfung** (Reiter vMix) legt die Verknüpfung „Technoscope vMix Panel" auf den Desktop oder richtet eine vorhandene auf diese Version aus. Aktualisiert sich das Programm selbst, öffnen Desktop-Verknüpfungen automatisch die neue Version.

**Hintergrund** (Reiter Aussehen → **Logo und Hintergrund**): **transparent** (Standard; vMix zeigt die Eingänge darunter), **einfarbig**, **zweifarbiger Verlauf** oder **Bild**. Farbfeld anklicken oder Farbcode eingeben; ein Klick auf eine Farbe darunter setzt Farbe 1 (**Umschalt + Klick**: Verlaufsfarbe 2). Das Bild wird als `arka_plan` in den Vorlagenordner kopiert und füllt den Bildschirm. Kameras liegen in vMix über der Grafik und sind nicht betroffen; ein eigener Hintergrund-Eingang ist nicht nötig. Der Hintergrund gehört zu den Vorlagen; beim Export wird das Bild eingebettet.

## YouTube-Kommentare {#yorumlar}

![YouTube-Kommentare](../ekran/yorumlar-de.png)

Die YouTube-Kommentare des Livestreams im Programm sehen, und den gewählten auf der **Fragekarte** zeigen. Ohne Ihr Zutun erscheint nichts auf Sendung.

1. Im Reiter **YouTube-Kommentare** den Stream-Link in **Livestream-Link** einfügen (z. B. `https://www.youtube.com/live/…` oder `https://www.youtube.com/watch?v=…`; der Link aus YouTube Studio geht auch).
2. Einmal den **YouTube-API-Schlüssel** eingeben (siehe unten).
3. **Kommentare holen** drücken. Kommentare kommen alle 10 Sekunden, die neuesten oben.
4. Auf einen Kommentar klicken: Name und Text kommen in den Bereich **Fragekarte** rechts im selben Reiter, mit Vorschau der Karte. Bei Bedarf korrigieren, dann **Zeigen** drücken. **Entfernen** nimmt die Karte vom Bildschirm.

- **Leere Karte** leert die Felder; eigene Frage eingeben und **Zeigen** drücken.
- Die Laufschrift kann auch **RSS**-Schlagzeilen und **Wechselkurse** (TCMB: USD, EUR, GBP / TRY und EUR/USD) zeigen: Sendungsangaben → **Zur Laufschrift**. Tempoänderung startet die Laufschrift nicht mehr neu. **Position im Bild** (gleicher Reiter) setzt oberes Label, LIVE-Badge und Ort in die Ecke oben links oder oben rechts; Uhr und Datum stehen immer rechts in der unteren Leiste. **Zusatzlogo…** (Aussehen → Logo und Hintergrund) platziert ein eigenes Logo frei; das Leistenlogo bleibt.
- **Aus Liste entfernen** (oder Entf) blendet einen unerwünschten Kommentar in der Eingangsliste aus.
- Emojis erscheinen in der Liste und in der Vorschau farbig, im Textfeld schwarz-weiß. Die farbigen YouTube-Gesichter erscheinen als eigene Zeichnungen des Programms in derselben Farbe; im Textfeld steht ihr Code (`:face-blue-smiling:`), bitte nicht ändern. Andere YouTube-Emojis werden durch ein ähnliches Emoji ersetzt; solche ohne Entsprechung werden entfernt.
- Beim Senden von der Fernsteuerung steht der Originalkommentar bereit; **Korrektur übernehmen** verwendet den Rechtschreibvorschlag.
- Je länger die Laufschrift, desto länger ein Durchlauf; das Tempo bleibt gleich.
- Endet der Stream, meldet das Programm es und stoppt. Sprach- oder Themenwechsel unterbricht nichts.

**API-Schlüssel bekommen** (einmalig, kostenlos)

1. Auf [console.cloud.google.com](https://console.cloud.google.com) mit dem Google-Konto anmelden und ein **Neues Projekt** anlegen (z. B. *Technoscope vMix*).
2. Unter **APIs & Dienste → Bibliothek** **YouTube Data API v3** suchen und **Aktivieren**.
3. **APIs & Dienste → Anmeldedaten → Anmeldedaten erstellen → API-Schlüssel**. Den Schlüssel (beginnt mit `AIza…`) ins Programm kopieren.
4. Optional einschränken: **Schlüssel einschränken → API-Einschränkungen → YouTube Data API v3**.

> Kontingent: YouTube erlaubt 10.000 Einheiten pro Tag; bei einer Abfrage alle 10 Sekunden reicht das für etwa 5,5 Stunden Stream. Es wird um 9:00 Uhr (MEZ) zurückgesetzt. Der Stream muss öffentlich oder nicht gelistet sein; Chats privater oder nur für Mitglieder freigegebener Streams sind nicht lesbar.

## Fragekarte {#kart}

Zeigt eine Zuschauerfrage oder eigenen Text in der unteren Leiste: solange die Karte an ist, ersetzt sie Thema und Laufschrift; Logo und Uhr bleiben. Die Karte ragt nicht in den Kamerabereich und liegt daher in vMix nicht unter den Kameras. Die Frage steht auf höchstens zwei Zeilen; lange Fragen werden automatisch kleiner. **Textgröße** (60–200 %) bestimmt die Größe des Kartentextes, in der unteren Leiste und im freien Platz des Video-Ausgangs; passt der Text nicht, wird er so weit verkleinert, bis er passt. Der Name erscheint in der Akzentfarbe, die Frage in der Farbe der Namensschrift. YouTube-Kommentare tragen das YouTube-Symbol, eigene Texte das Label **FRAGE**.

- Die Fragekarte steht rechts im Reiter **YouTube-Kommentare** (kein eigener Reiter). Kommentar anklicken, korrigieren, **Zeigen** drücken. Für eine eigene Frage **Leere Karte**.
- Nach Ablauf der **Anzeigedauer** schließt sich die Karte selbst (0 = bis **Karte entfernen**). Die Restzeit steht im Reiter.

## Gäste + Video {#video}

Ein zweiter Grafikausgang, damit Gäste in kleinen Fenstern sprechen, während ein Video läuft (früher DSF). Die Anordnung richtet sich nach der Gästezahl: **1–3 Gäste** Video links, Gäste rechts in einer Spalte; **4 Gäste** Video in der Mitte, je 2 Gäste links und rechts; **5 Gäste** 3 links, 2 rechts; **6 Gäste** je 3 auf jeder Seite. Die Gästespalten schließen oben und unten bündig mit dem Video ab; Bauchbinden unter den Fenstern. Das Video ist 16:9, die Gastfenster nicht: die Kameras werden seitlich beschnitten. Bei 1–3 Gästen hat das Video volle Höhe. Bei 4, 5 und 6 Gästen unter **Fenster** das Format wählen: **4:3**, **quadratisch** oder **Video volle Höhe** (größtes Video, schmale Fenster). Standard: quadratisch bei 4 Gästen, 4:3 bei 5 und 6. Die Wahl gilt je Gästezahl und auch für die fertigen Ausgänge.

**Freier Platz (5 Gäste):** unter **Freier Platz** wählen, was rechts im freien Platz erscheint: **Fragekarte** (die Frage erscheint dann hier statt in der unteren Leiste), **Wechselkurse**, **RSS-Schlagzeilen** (alle 8 Sekunden die nächste; RSS-Adresse unter Sendungsangaben), **Logo** oder **Leer**.

- In vMix für jeden Video-Ausgang einen eigenen **Web Browser**-Eingang anlegen; die Adresse aus dem passenden kleinen Reiter im Reiter **Ausgänge** kopieren (z. B. **5 Gäste + Video**). Width / Height wie beim normalen Eingang.
- Kameras und Video als Ebenen auf diesen Eingang legen. Die Werte stehen im Reiter **Gäste + Video** des Fensters **Fensterpositionen…**; die Videofläche steht am Ende der Liste. Die Werte der normalen Anordnung im Reiter **Normal** desselben Fensters.
- Die normale Anordnung und ihre Crops ändern sich nicht.
- **Feste Ausgänge:** kleine Reiter oben: für 1, 2, 3, 4, 5 und 6 Gäste je ein Ausgang ohne und mit Video (`&k=3`, `&video&k=3` …). Jeder mit Vorschau, Anordnung, vMix- und Netzwerkadresse (Kopieren) und dem Link **Manuelle Einrichtung und Kameraauflösungen…**. Jeden als eigenen Web-Browser-Eingang in vMix anlegen: die Schaltfläche **Zu vMix hinzufügen** erledigt das und benennt den Eingang (z. B. "5 Gäste + Video"); die vMix-Adresse steht im Reiter **vMix**. **Zu vMix hinzufügen** sendet auch die Kamerapositionen: dabei kommt vMix-Eingang 1 auf Ebene 1 (Gast 1), Eingang 2 auf Ebene 2 …; bei Video-Ausgängen ist der Eingang nach dem letzten Gast das Video. Position, Größe und Beschnitt nach Kameraauflösung (vMix 27 oder neuer). Ändern Sie später das **Fenster**-Format oder die Anordnung, sucht das Programm in vMix den gleichnamigen Eingang (z. B. "4 Gäste + Video") und aktualisiert Position, Größe und Beschnitt der Kameraebenen ohne Rückfrage. Width / Height wie beim Haupteingang; die Gästezahl ist je Ausgang fest. In der Sendung nur umschalten. Die Video-Anordnung nimmt bis zu 6 Gäste; bei "Video links" ist die Gästespalte bündig mit dem Video.
- **1 und 2 Gäste:** `&k=1`, `&k=2` (mit Video: `&video&k=1`, `&video&k=2`). Bei 1 Gast gibt es keinen Fensterrahmen: Kamera im Vollbild; Bauchbinde, untere Leiste und Uhr liegen darüber.
- Beim Ausgang **1 Gast + Video** sind die Position der **Bauchbinde** (unter dem Fenster oder im Rahmen) und der **Fensterrahmen** (an / aus) wählbar.
- **Einstellungen je Ausgang:** **Namensgröße** und **Funktionsgröße** (%, z. B. 100 bei 3 Gästen, 85 bei 4), **Funktion** (unter dem Namen oder rechts daneben in einer Zeile) und bei Ausgängen ohne Video **Bauchbinde** (unter dem Fenster oder im Rahmen; im Rahmen umschließt der Rahmen Kamera und Bauchbinde). Ändert sich die Bauchbinden-Position, ändern sich die Kamerafenster; das Programm aktualisiert die Kameraebenen des gleichnamigen vMix-Eingangs selbst. Bei Video-Ausgängen ist die Bauchbinde unter dem Fenster (bei 1 Gast + Video wählbar). Steht die Funktion unter dem Namen, verschiebt **Name ↕** nur den Namen und **Funktion ↕** nur die Funktion (Pixel; plus nach oben, minus nach unten), **Abstand** ändert den Abstand dazwischen und **Links** rückt beide vom linken Rand weg.
- Namen, Thema, Laufschrift, Uhr, LIVE und Logo sind in beiden Ausgängen gleich.

## Steuerpanel {#tuslar}

vMix mit Tasten auf dem Bildschirm bedienen, ohne Stream Deck. Die Tasten werden im Reiter **Steuerpanel** eingerichtet und arbeiten in einem eigenen Fenster (**Tastenfenster öffnen**). Ist dieses Fenster beim Schließen des Programms offen, öffnet es sich beim nächsten Start wieder.

- **Fenster:** sieht aus wie das Virtual Stream Deck von Elgato. An den Zwischenräumen der Tasten auf jeden Monitor ziehen; die Position wird gemerkt. Mit den Knöpfen oben rechts minimieren (Wiederherstellen über die Taskleiste) auf Vollbild schalten oder mit **×** schließen. Rechtsklick auf einen Zwischenraum öffnet das Menü. Es schließt zusammen mit dem Panel.
- **Fenstereinstellungen…:** Anzahl der Spalten und Zeilen (bis 50), Tastengröße, Rahmenfarbe, Randfarbe (Farbcode zum Kopieren und Einfügen) und -stärke, Deckkraft, immer oben, Tastenkürzel zum Ein- / Ausblenden, leere Tasten ausblenden, beim Verlassen oder nach Tastendruck ausblenden. Nutzt ein anderes Programm das Kürzel schon, ein anderes wählen.
- **Taste einrichten:** im Reiter anklicken und rechts den Typ wählen. **Preview** legt den Eingang auf Preview, **Program** schneidet ihn direkt auf Sendung, **Funktion** ist entweder **Key** (schaltet den Eingang in Overlay 1–8 ein / aus) oder ein Übergang, der Preview auf Sendung bringt (Cut, Fade, Stinger 1–4, Merge, Wipe…). Bei einer Key-Taste ersetzt der Text in **Name auf der Taste** (Logo, Werbung, Live…) KEY 1. Dauer in Millisekunden; bei 0 gilt die Dauer der gleichen Übergangstaste in vMix.
- Die Liste **Funktion** enthält außerdem: **Aufnahme** und **Stream** starten / stoppen, **Vollbild** ein / aus, **Video** Start / Pause, zum Anfang, Schleife (Eingang wählen; die Start-Taste zeigt die Restzeit). Der Streifen wird farbig, solange aktiv. Läuft der Stream ohne Aufnahme, blinkt die Aufnahmetaste **KEINE AUFN.** Für die Stream-Taste **Alle** oder **Stream 1–5** wählen. Diese Tasten können einen **Namen** und ein Logo bekommen. In der Liste **Logo** sind YouTube, Facebook, Instagram, Twitch, TikTok, X, Kick und Vimeo enthalten; **Eigenes Bild…** wählt ein anderes. Der Name steht oben, AN / AUS bleibt unten. Im Einstellungs-Reiter lässt sich eine Taste **ziehen**; auf eine belegte Taste gelegt, tauschen beide die Plätze. Um einen Key vor der Sendung zu sehen, einer Taste **Funktion > Key-Vorschau** zuweisen, Key-Nummer und Eingang wählen; sie ist grün, solange er in Preview liegt. Solange dieser Key auf Sendung ist, zeigt die Taste **ON AIR** und tut nichts. **Funktion > Soundeffekt abspielen**: Tondatei, **Tonausgang** und Lautstärke wählen. Drücken spielt ab (Taste rot), erneut drücken stoppt. **Tastentyp > Panel** sind die Schalter des Programms: Fragekarte, Laufschrift, LIVE, Text oben, Ort, Uhr. **Rot** = an, **grün** = aus. Übergangstasten (Fade, Wipe…) können über die Liste **Logo** ein eigenes Bild bekommen. Die Taste zeigt die Dauer; im Tastenfenster ändert das **Mausrad** darüber sie um 100 ms (Dauer 0 im Einstellungs-Reiter = wieder wie in vMix). Eine Preview-Taste ist **grün**, solange ihr Eingang in Preview ist, eine Program-Taste **rot**, wenn er auf Sendung ist; sonst grau. Aufnahme- und Stream-Tasten sind **rot**, wenn aktiv, und **grün**, wenn aus. **Zum Starten und Stoppen die Taste 1 Sekunde halten** (der Befehl geht ab, wenn der rote Balken voll ist). Das Fenster lässt sich **an Rand oder Ecke ziehen**; die Tastengröße (px) wird dabei angezeigt. **Tastentyp > Voicemeeter**: Position der Macro-Buttons-Taste eingeben (1 = erste). Die Taste drückt sie; die gewählte ist rot, die anderen grün. Verhalten auch „Ein / aus“. Voicemeeter muss auf demselben PC laufen. „Aus Stream Deck“ übernimmt auch Panel-Tasten, Stream-Deck-Audiotasten (Datei, Lautstärke, Bild) und Kopfhörertasten mit ihren Positionen. Panel-Tasten gibt es auch für das Abo-Video (abspielen, Ton, Schleife), Gastnamen, Vorlagen (halten zum Laden), Laufschrift-Tempo und den freien Platz. Mehrere **Seiten** sind möglich: „+ Seite“ / „Seite löschen“ im Reiter Steuerpanel; Umschalten mit den Nummern oben links im Fenster. „Aus Stream Deck“ fügt eine neue Seite hinzu. Name und Bilder kommen aus der Macro-Buttons-Datei (sonst über „Voicemeeter-Tastendatei…“ wählen). **Tastentyp > Seite**: eine Taste mit großer Nummer springt auf diese Seite; außerdem gibt es nächste / vorige Seite und eine Anzeige der aktuellen Seitennummer. **Tastentyp > Live-Untertitel**: steuert das Programm Technoscope Live-Untertitel (Start / Stopp, gesprochene Sprache und Untertitelsprache, gespeicherte Einstellung, Leiste, Schriftgröße, Position u. a.). Ist das Programm geschlossen, öffnet die Start-Taste es. **Tastentyp > Audiogerät**: wählt Mikrofon oder Kopfhörer / Lautsprecher in Windows; das gewählte ist rot, die anderen grün, ein nicht verbundenes Bluetooth-Gerät wird beim Drücken verbunden. **Funktion > Mikrofon: Ton ein / aus**: schaltet einen oder mehrere vMix-Eingänge stumm (grün = an, rot = aus). **Tastentyp > System**: Programm, Datei, Ordner oder Webseite öffnen, Tastenkürzel senden, fertigen Text schreiben und Medientasten (Start / Pause, nächster, voriger, lauter / leiser, stumm). Kürzel und Text gehen an das Programm, in dem Sie gerade arbeiten; Programme mit Administratorrechten erreichen sie nicht. **Aus Stream Deck** übernimmt auch die Programm-, Ordner-, Webseiten-, Tastenkürzel-, Text- und Seitentasten von Stream Deck; mit **ALLE SEITEN** ersetzen alle Seiten und Ordner der Sicherung Ihre Tasten. **Sichern… / Laden…**: alle Seiten des Steuerpanels mit Bildern, Soundeffekten und Dokumenten in einer Datei (.tpanel). Programme und Ordner sind nicht enthalten. **Tastentyp > System > Fenster**: legt das vorderste Fenster auf eine Hälfte oder ein Drittel des Bildschirms, maximiert es oder verschiebt es an eine eigene Position; der Bildschirm ist wählbar. Für eine eigene Position **Holen (in 3 s)** drücken und das gewünschte Fenster anklicken. Window-Mover-Tasten aus dem Stream Deck werden beim Import umgewandelt.
- **PTZ-Kamera:** in der Funktionsliste **PTZ-Kamera: Position anfahren** wählen. IP der Kamera, die in der Kamera gespeicherte Positionsnummer und einen Tastennamen eingeben. Der Befehl geht per VISCA over IP direkt an die Kamera (ohne Steuerpult und vMix). Zeigt die Taste **Keine Antwort**, **Verbindung** und **Port** ändern; ist die Position um eins verschoben, eins weniger / mehr eingeben.
- **Farben:** der Streifen einer Key-Taste ist rot, solange der Eingang auf Sendung ist, sonst grau.
- **Tonregler:** Master, Bus A–G und der Ton beliebig vieler Eingänge (**Eingänge wählen…**). Mausrad über dem Regler oder ziehen; **Strg + Rad** ist Gain (0–24 dB); Klick auf den Namen schaltet stumm / an. Radschritte im Reiter einstellbar. Die Auswahl gilt je Seite.
- **Vorschaubilder** gibt es nur, wenn vMix auf diesem Rechner läuft; sie belasten vMix etwas. Bei Bedarf ausschalten oder 5 Sekunden wählen.
- Wird ein Eingang gelöscht und mit gleichem Namen neu angelegt, findet die Taste ihn wieder. Bei zwei gleichnamigen Eingängen im Reiter wählen.
- In vMix muss **Settings → Web Controller** an sein; die Adresse steht im Reiter **vMix**. Tasten werden mit exportiert.
- **Vorlagen:** **Aktualisieren** oder **Speichern unter…** legt auch die aktuellen Tasten in der Vorlage ab; **Laden** wechselt die Tasten zusammen mit den Gästen. Position, Größe, Farben und Tonregler bleiben. Eine Vorlage ohne Tasten lässt sie unverändert.
- **Aus Sicherung…:** übernimmt die Preview-, Program- und Funktionstasten des Plugins **Kamil vMix Panel** aus einer Virtual-Stream-Deck- (oder Stream-Deck-) Sicherung an denselben Plätzen; sie ersetzen die Tasten im Fenster. Panel-, Ton- und andere Tasten werden nicht übernommen. Die Einstellungen des offiziellen vMix-Plugins stehen nicht in der Sicherung.

## Fernsteuerung: Handy, Tablet, Stream Deck {#companion}

Im Reiter **Fernsteuerung** steht oben **Fernsteuerung öffnen**, darunter Port, Befehlsadressen und Companion. Änderungen werden automatisch gespeichert. Der Zugriff von anderen Geräten im Netzwerk ist immer an.

**Fernsteuerung** (kein Zusatzgerät nötig): `http://localhost:8090/` im Browser öffnen (Reiter **Fernsteuerung** → **Fernsteuerung öffnen**). Bei den Tasten **rot = auf Sendung**, **grün = aus**; Antippen schaltet um. Es gibt Tasten für LIVE-Badge, oberes Label, Ort, Uhr, Laufschrift, Fragekarte und Vorlagen (Bauchbinden werden im Programm gesteuert). Der Status wird jede Sekunde aktualisiert, auch bei Änderungen im Programm.

Der Bereich **Sendung** hat An / Aus-Tasten für LIVE-Badge, oberes Label, Ort, Uhr und Datum, Laufschrift und Fragekarte. Im Bereich **Texte** lassen sich Themen-Label und Thema, Laufschrift und Dauer, Ort, oberes Label und LIVE-Text ändern. Geänderte Felder bekommen einen gelben Rand; **Texte auf Sendung** sendet nur die geänderten Felder. Im Bereich **Fragekarte** werden Frage, Fragesteller, YouTube-Symbol und Anzeigedauer gewählt; **Karte zeigen** / **Karte entfernen**. Gästenamen, Farben, Schriften, Logo und Gästezahl bleiben im Programm.

Der Bereich **YouTube-Kommentare** zeigt eingehende Kommentare (neueste oben): **Auf Karte** oder **Ausblenden**. Oben im Bereich den Stream-Link einfügen und den Abruf mit **▶ Kommentare holen** / **■ Stoppen** starten oder beenden. Unten im Panel erscheint der Web-Controller von vMix (Adresse aus **vMix-Adresse** im Reiter **Fernsteuerung** des Programms); mit **Shortcuts** lassen sich vMix-Shortcuts auslösen. Der API-Schlüssel ist nicht im Panel; er wird einmal im Programm eingegeben. Auf Handy oder Tablet die Adresse **Fernsteuerung** aus dem Fenster **Netzwerkadresse…** öffnen (gleiches Netz, Programm läuft). Nur an die Person geben, die die Sendung steuert.

**Fertige Datei für Stream Deck+:** im Programm-Zip liegt `Technoscope_vMix_Panel.companionconfig` (im Repository unter `companion/`). Für Bitfocus Companion 4.x / 5.x.

1. Bitfocus Companion installieren und starten (kostenlos). Die Stream-Deck-App schließen: das Stream Deck kann nur ein Programm gleichzeitig nutzen.
2. In Companion **Import / Export → Import** wählen, die Datei auswählen und **Full import** wählen. Das ersetzt Tasten, Verbindungen und Variablen in Companion, bei einer neuen Installation kein Problem. Fehlt das Modul Generic HTTP, unter **Modules** installieren.
3. Im Programm auf dem Reiter **Fernsteuerung** **Status an Companion melden** anhaken.

Tasten: obere Reihe **CANLI** (LIVE), **ÜST YAZI** (obere Zeile), **YER** (Ort), **SAAT** (Uhr); untere Reihe **KAYAN YAZI** (Laufschrift), **SORU KARTI** (Fragekarte). Eingeschaltet leuchtet die Taste rot, ausgeschaltet grün; Drücken schaltet um. Ist das Programm geschlossen oder hat Companion seit 20 Sekunden keinen Status bekommen, werden die Tasten grau.

Drehregler (von links nach rechts; der Touch-Streifen zeigt die aktuelle Auswahl):

1. **Vorlage:** Drehen bewegt die Auswahl in der Vorlagenliste auf dem Reiter **Gäste** und zeigt ihren Namen; Drücken lädt die Vorlage und sendet sie. Solange die gewählte Vorlage noch nicht geladen ist, leuchten der Streifen und die Schaltfläche **Laden** im Programm orange.
2. **Laufschrift-Tempo:** nach rechts schneller, nach links langsamer (2 Sekunden pro Klick). Der Streifen zeigt die Dauer eines Durchlaufs.
3. (leer: der Frage-Drehregler wurde in v5.4 entfernt)
4. **Freier Platz:** wählt, was der freie Platz in der Video-Anordnung mit 5 Gästen zeigt: Fragekarte, Wechselkurse, RSS-Schlagzeilen, Logo oder nichts.

Läuft das Programm auf einem anderen Rechner, in Companion unter **Connections → vMixPanel** `localhost` durch dessen IP-Adresse ersetzen. Öffnet sich Companion unter einer Netzwerkadresse (z. B. `http://192.168.1.10:8000`), diese Adresse im Feld **Companion-Adresse** des Programms eintragen, ohne Zusätze wie `/buttons/1`.

Mit Elgatos eigener Stream-Deck-App (ohne Companion): Aktion **System → Website**, URL `http://localhost:8090/abone/ver`, **GET-Anfrage im Hintergrund** anhaken. Andere Befehle gehen genauso.

**Stream Deck / Bitfocus Companion** (falls vorhanden):

1. In Companion eine **Generic HTTP**-Verbindung mit `http://localhost:8090/` als Basis-URL anlegen.
2. Jeder Taste eine **GET**-Aktion mit einem Befehl geben. Befehle gehen sofort auf Sendung.

| Befehl | Funktion |
|---|---|
| `isimlik/1/gizle`, `isimlik/1/goster`, `isimlik/1/degistir` | Bauchbinde Gast 1 (1–6): aus, ein, umschalten |
| `isimlik/hepsi/gizle`, `isimlik/hepsi/goster` | Alle Bauchbinden |
| `kart/goster`, `kart/kaldir` | Text aus dem Reiter Fragekarte zeigen / Karte entfernen. `kart/goster?ad=Anna&metin=Hallo` sendet auch Text |
| `canli/degistir` (goster, gizle) | LIVE-Badge |
| `kayan/degistir` (goster, gizle) | Laufschrift |
| `hazir/1`, `hazir/Sonntagsrunde` | Vorlage (Nummer oder Name) laden und auf Sendung |
| `hazir/sonraki`, `hazir/onceki`, `hazir/uygula` | Auswahl in der Vorlagenliste ändern / gewählte Vorlage senden |
| `kayan/hizli`, `kayan/yavas` | Laufschrift 2 Sekunden schneller / langsamer |
| `bosyer/sonraki`, `bosyer/onceki` | Ändern, was der freie Platz in der Video-Anordnung mit 5 Gästen zeigt |
| `gonder` | Auf Sendung (F5) |
| `abone/ses/degistir` (goster, gizle) | Ton des Abo-Videos an / aus |
| `abone/ver` | Abo-Video jetzt abspielen |
| `abone/dongu/degistir` (goster, gizle) | Abo-Video-Schleife |

- Standardmäßig erreicht nur dieser Rechner die Adresse. Läuft Companion woanders, **Andere Rechner im Netzwerk zulassen** ankreuzen und in Companion die IP dieses Rechners statt `localhost` verwenden; die Windows-Firewall fragt eventuell einmal.
- Ist der Port belegt, erscheint ein roter Hinweis; anderen Port wählen. Standardport ist **8090**. 8088 und 8099 sind die eigenen Ports von vMix (Web- und TCP-API) und nicht wählbar; eine alte Einstellung 8099 wird beim Start auf 8090 verlegt, mit einmaligem Hinweis.
- `http://localhost:8090/` im Browser zeigt alle Befehle als anklickbare Liste.

**Stream-Deck-Tastenfarben** (z. B. rot, solange eine Bauchbinde auf Sendung ist, grün wenn aus): das Programm meldet den Status bei jeder Änderung an Companion-Variablen. 1 = an / auf Sendung, 0 = aus.

| Variable | Zeigt |
|---|---|
| `isimlik1` … `isimlik6` | Ob die Bauchbinde dieses Gastes auf Sendung ist |
| `canli` | LIVE-Badge |
| `kayan` | Laufschrift |
| `kart` | Ob die Fragekarte auf Sendung ist |
| `ust` | Obere Zeile |
| `yer` | Ort |
| `saat` | Uhr |
| `hazirAd`, `kayanSure`, `bosYer` | Was die Drehregler auf dem Streifen zeigen |
| `nabiz` | Ob das Programm läuft (Tasten werden grau) |
| `hazirBekliyor` | Gewählte Vorlage noch nicht geladen: 1, geladen: 0 (Streifen orange) |

1. In Companion diese Variablen einmal unter **Variables → Custom Variables** anlegen (Startwert 0).
2. Tastenhintergrund auf die "Aus"-Farbe setzen (z. B. grün).
3. Das interne Feedback hinzufügen, das einen Variablenwert prüft (**Variable: Check value**): wenn `$(custom:isimlik1)` = `1`, Hintergrund rot.
4. Im Reiter **Fernsteuerung** **Status an Companion melden** ankreuzen (standardmäßig aus). Standardadresse ist `http://127.0.0.1:8000`; läuft Companion auf einem anderen Rechner, dessen Adresse eintragen.

Unten im Fenster stehen der Verbindungsstatus und in Companion fehlende Variablen. Ist Companion geschlossen, läuft das Programm still weiter.

**Grafik auf einem anderen Rechner öffnen** (z. B. vMix läuft auf einem anderen PC, oder zum Anschauen auf dem Tablet): am einfachsten im Reiter Logo und vMix die Schaltfläche **Netzwerkadresse…**. Das Programm schaltet bei Bedarf den Netzwerkzugriff ein (fragt vorher) und zeigt zwei Adressen, **Für vMix** und **Zum Ansehen im Browser**, jeweils mit **Kopieren**, bereit zum Einfügen in E-Mail oder Nachricht. Von Hand: ganz oben in der Liste im Reiter **Fernsteuerung** steht `http://<IP dieses Rechners>:8090/grafik/?vmix`, ebenso unten im Reiter Logo und vMix. Diese Adresse in vMix auf dem anderen Rechner als URL eines **Web Browser**-Eingangs einfügen (Width / Height wie die Auflösung). Die Grafik wird ohne Dateifreigabe von diesem Programm aktualisiert. Zum bloßen Ansehen im Browser `?vmix` am Ende entfernen. Die Windows-Firewall fragt eventuell einmal; für **Private Netzwerke** zulassen. Die Adresse funktioniert nur, solange das Programm läuft.

## Vorlagen {#hazir}

Für wöchentlich wiederkehrende Sendungen alle Sendungseinstellungen unter einem Namen speichern und mit einem Klick laden. Die Liste steht oben im Reiter **Gäste**.

- **Aktualisieren** überschreibt die in der Liste gewählte Vorlage mit den aktuellen Einstellungen (fragt vorher); Name und Position bleiben. Ändert sich nach dem Laden einer Vorlage eine Einstellung, leuchtet **Aktualisieren** orange; ist die gewählte Vorlage noch nicht geladen, leuchtet **Laden** orange.
- **Speichern unter…** speichert die aktuellen Einstellungen unter einem neuen Namen (z. B. *Sonntagsrunde*). Gibt es den Namen schon, fragt das Programm vor dem Überschreiben.
- Auswählen und **Laden** lädt die Vorlage ins Formular; auf Sendung geht sie mit **Auf Sendung** (F5), oder sofort, wenn "Bei jeder Änderung automatisch senden" an ist.
- **Löschen** entfernt die gewählte Vorlage.
- Beim Start ist die zuletzt geladene Vorlage ausgewählt.
- Eine Vorlage enthält: Gäste (Zahl, Anordnung, Rahmenformat, Namen und Funktionen), Themen-Label und Thema, Laufschrift, oberes Label, LIVE-Badge, Uhr und Ort, Farben, Logo, Schriften und Größen, Fensterrahmen, Position der Bauchbinde.
- Seit v4.1 ebenfalls enthalten: Vorlagenordner, Auflösung, Kameraauflösungen, vMix- und Companion-Adresse, YouTube-Link, API-Schlüssel und Kommentar-Einstellungen, Fernsteuerung. Eine Vorlage speichert also jede Einstellung. Ältere Vorlagen ohne diese Werte lassen sie unverändert. Beim Export ohne API-Schlüssel wird er auch aus den Vorlagen entfernt.
- Stream Deck / Companion: `hazir/1` (Position in der Liste) oder `hazir/Sonntagsrunde` (Name) lädt die Vorlage und sendet sie sofort.

## Einstellungen exportieren / importieren {#yedek}

Im Reiter **vMix**, neben **Einstellungen zurücksetzen…**. Zur Sicherung oder um die Einstellungen auf einen anderen Rechner zu bringen.

- **Exportieren…** schreibt alle Einstellungen, die Gästeliste, Vorlagen und eigene Logos in eine `.vmp`-Datei (ältere `.vgp`-Dateien lassen sich weiter öffnen). Die Logos sind in die Datei eingebettet; kein separates Kopieren nötig.
- Der YouTube-API-Schlüssel ist persönlich und wird standardmäßig nicht geschrieben. Bei Bedarf im Dialog **YouTube-API-Schlüssel einschließen** ankreuzen. Nicht einschließen, wenn Sie die Datei weitergeben.
- **Importieren…** fragt nach und ersetzt dann die aktuellen Einstellungen, Gästeliste und Vorlagen durch die aus der Datei. Sprache und Thema bleiben. Fehlt der API-Schlüssel in der Datei oder gibt es ihren Vorlagenordner auf diesem Rechner nicht, bleiben die aktuellen.
- Eingebettete Logos werden nach `%APPDATA%\Technoscope\Logolar` entpackt.
- Nach dem Import **Auf Sendung** (F5); hat sich die Position der Bauchbinde geändert, die Kamerawerte in vMix neu einfügen.

## Probleme {#sorunlar}

**Die Grafik in vMix ändert sich nicht.** Zeigen Ordner im Programm und URL in vMix auf denselben Ordner? Adresse mit **vMix-Adresse kopieren** neu holen und vergleichen. Steht unten rechts „Gesendet“?

Ab v1.25 erneuert das Programm eine alte Vorlage beim Start und die Seite in vMix lädt sich selbst neu; bei einer Vorlage aus v1.24 oder älter einmal von Hand. **Neue Funktionen (Gästezahl, Farben) erscheinen nicht in vMix.** Die Vorlage im Ordner ist veraltet; das Programm zeigt das unten rechts. **Vorlage installieren** drücken und in vMix einmal **Reload**.

**Die Grafik ist verschoben oder abgeschnitten.** Width / Height des vMix-Eingangs müssen zur Auflösung im Programm passen (3840 × 2160 oder 1920 × 1080). Bei falscher Größe erscheint mitten in der Grafik ein roter Hinweis mit der tatsächlichen Größe; nach der Korrektur verschwindet er. Der Hinweis erscheint nur mit der Adresse aus dem Programm (Endung `?vmix`); zum Ansehen in Chrome **Im Browser öffnen** verwenden; dort erscheint kein Hinweis. Für einen Eingang aus v1.14 oder älter die Adresse einmal mit **vMix-Adresse kopieren** erneuern.

**Ich möchte die Vorlage aktualisieren.** Ab v1.25 geschieht das automatisch: das Programm erneuert die Vorlage beim Start, die Seite in vMix lädt sich selbst neu. Von Hand: Eine neue Programmversion bringt eine neue Vorlage mit. **Vorlage installieren** drücken; Namen und Einstellungen bleiben erhalten. Danach in vMix einmal mit Rechtsklick auf den Eingang **Reload** wählen.

**Das Logo erscheint nicht.** Die Datei wurde evtl. verschoben oder gelöscht; das Programm zeigt „Datei nicht gefunden“. Logo neu wählen.

**Fehler „Nicht gesendet“.** Keine Schreibrechte im Ordner oder die Datei ist in einem anderen Programm geöffnet. Anderen Ordner wählen.

Fragen und Feedback: Link **Kontakt** in der Kopfzeile oder info@technoscopetv.com
