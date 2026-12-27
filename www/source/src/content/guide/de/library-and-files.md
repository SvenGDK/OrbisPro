<!-- source: 7019ce54 -->
# Bibliothek und Dateien

## Bibliothek

Die **Bibliothek** auf dem Startbildschirm hat zwei Teile:

| Teil | Inhalt |
|---|---|
| Bibliothek | Alles, was du hinzugefügt hast: PC-Spiele, Anwendungen und Konsolenspiele |
| Backups | Konsolenspiele, die OrbisPro in deinen Backup-Ordnern findet |

### PC-Spiele und Anwendungen hinzufügen

1. Öffne die Bibliothek und dann die Optionen.
2. Wähle **Nach Spielen suchen** oder **Nach Anwendungen suchen**.
3. Wähle die gewünschten Einträge aus und bestätige.

OrbisPro findet Spiele von Steam, Epic Games, GOG, Ubisoft Connect und Xbox. Auf den ausgewählten Laufwerken durchsucht es außerdem die Ordner `Games`, `Program Files` und `Program Files (x86)`.

Fehlt ein Spiel, öffne den Dateibrowser und wähle seine `.exe`-Datei aus. Öffne dann die Optionen und wähle **Zur Bibliothek hinzufügen**.

### Konsolenspiele hinzufügen

1. Kopiere deine Disc-Images, ROMs oder entpackten Spiele in den Ordner `Games` von OrbisPro. Er enthält einen Ordner für jede Konsole.
2. Öffne **Bibliothek > Backups**. OrbisPro liest die Dateien und zeigt Titel und Konsole.
3. Drücke Dreieck (Y auf Xbox-Controllern, A auf der Tastatur), um ein Spiel zur Bibliothek und zum Startbildschirm hinzuzufügen.

Deine Spiele können auch an anderen Orten bleiben. Öffne in der Liste der Backups die Optionen und wähle **Backup-Ordner hinzufügen**.

Du kannst ein Backup auch direkt starten, ohne es hinzuzufügen. **Starten mit** in seinen Optionen verwendet für diesen einen Start einen anderen Emulator.

Wenn du mehrere Emulatoren installiert hast, die ein Spiel starten können, öffne in der Bibliothek seine Optionen und wähle **Emulator auswählen**. Mehr dazu unter [Mehrere Emulatoren für eine Konsole](emulators.md#several-emulators-for-one-console).

OrbisPro liest den Inhalt einer Datei, um die Konsole zu erkennen. Deshalb dürfen ein PS2-Spiel und ein GameCube-Spiel beide auf `.iso` enden. Ist der Inhalt nicht eindeutig, fragt OrbisPro nach. Verwende bei Spielen mit mehreren Dateien die `.cue`-, `.gdi`- oder `.m3u`-Datei.

### Cover und Hintergründe

- PC-Spiele: OrbisPro enthält Bilder für viele Spiele. Andere Spiele zeigen das Symbol ihres Programms.
- PS1- und PS2-Spiele: OrbisPro lädt das Cover aus dem Internet.
- PS3-, PS4-, PS5-, PSP- und PS-Vita-Spiele in Ordnern: Die Bilder kommen aus dem Spiel.

Du kannst eigene Bilder hinzufügen. Benenne sie nach dem Programm oder dem Titel des Spiels:

| Bild | Ordner | Dateiname für `MyGame.exe` |
|---|---|---|
| Symbol | `Assets\GameIcons` | `MyGame_icon.jpg` oder `MyGame_icon.png` |
| Hintergrund | `Assets\GameBackgrounds` | `MyGame_BG.jpg` oder `MyGame_BG.png` |

Drücke auf dem Startbildschirm F1 (L1 und R1 gleichzeitig), um neue Bilder zu laden.

## Dateibrowser

![Dateibrowser](images/file-browser.jpg)

Links stehen die Laufwerke und der OrbisPro-Ordner. Drücke nach links, um ein anderes Laufwerk zu wählen.

Auswählen öffnet eine Datei mit dem passenden Teil von OrbisPro:

| Datei | Was passiert |
|---|---|
| Programm (`.exe`) | Es startet |
| Disc-Image, ROM oder Spielordner | Es startet im passenden Emulator |
| PS4- oder PS5-Paket (`.pkg`) | Die [PKG-Installation](emulators.md#ps4-and-ps5-packages) öffnet sich |
| Video oder Musik | Die [Medienwiedergabe](media-and-web.md#media-player) öffnet sich |
| Bild | Der [Bildbetrachter](media-and-web.md#picture-viewer) öffnet sich |

Das Optionsmenü bietet mehr:

- **Starten mit**: Wähle den Emulator für diesen einen Start.
- **Zur Bibliothek hinzufügen**, **Zu Anwendungen hinzufügen** und **Alle Spiele in diesem Ordner hinzufügen**.
- **Kopieren** und **Verschieben**: Wähle einen oder mehrere Einträge aus, öffne den Zielordner und wähle **Einfügen**. Gibt es einen Namen schon, fragt OrbisPro, ob es beide Dateien behalten oder die alte ersetzen soll.
- **Löschen**: Verschiebt den Eintrag nach einer Rückfrage in den Papierkorb.
- **Neuer Ordner** und **Information**.
- **In Windows öffnen**: Verwendet das Programm, das Windows der Datei zugeordnet hat.

Einträge mit demselben Namen aus verschiedenen Ordnern erhalten eine Nummer, damit nichts verloren geht. Kopien laufen im Hintergrund weiter, wenn du die Seite verlässt. Du findest sie unter **Downloads** auf dem Startbildschirm.
