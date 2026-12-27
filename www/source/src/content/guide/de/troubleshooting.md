<!-- source: b08b7c34 -->
# Problemlösung

## Protokolle

OrbisPro schreibt Probleme nach `System\Logs`. Für jeden Tag gibt es eine Datei, für den Updater die Datei `Update.log`. Hänge die Datei bitte an, wenn du [ein Problem meldest](https://github.com/SvenGDK/OrbisPro/issues). Sie enthält Namen von Spielen und Ordnern deines PCs, also sieh sie durch, bevor du sie veröffentlichst.

## Start

| Problem | Lösung |
|---|---|
| Windows meldet, dass .NET fehlt | Installiere die [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Es passiert nichts | OrbisPro lässt sich nicht zweimal öffnen. Suche es in der Taskleiste. Reagiert es nicht, beende `OrbisPro.exe` im Task-Manager |
| OrbisPro startet nach einem Update nicht, oder es fehlen Dateien | Starte `OrbisProUpdate.exe` im OrbisPro-Ordner und wähle **Erneut installieren**. Mehr dazu: [OrbisPro reparieren](installation.md#repair-orbispro) |
| Windows fragt bei jedem Start um Erlaubnis | OrbisPro braucht Administratorrechte, um alle Ordner zu durchsuchen und jedes Programm zu starten |
| Der Hintergrund bleibt dunkel | Die „N“-Editionen von Windows brauchen das Media Feature Pack. Wähle ohne dieses Paket ein Bild als Hintergrund |

## Gamepad

| Problem | Lösung |
|---|---|
| Jede Taste wirkt doppelt | Schließe DS4Windows und ähnliche Programme. OrbisPro braucht sie nicht |
| Das Gamepad reagiert nicht | Öffne **Einstellungen > Gamepad-Einstellungen > Gamepad testen**. Erscheint es dort nicht, verbinde es mit einem Kabel |
| Ein PS3-Controller reagiert nicht | Er braucht den Treiber DsHidMini. Mehr dazu: [Steuerung](controls.md#special-controllers) |
| Ein neues Bluetooth-Gamepad lässt sich nicht koppeln | Halte Share (Create) und die PS-Taste gedrückt, bis das Licht schnell blinkt, und lege das Gamepad in die Nähe des PCs. Meldet OrbisPro, dass Windows beschäftigt ist, schalte Bluetooth aus und wieder ein oder starte den PC neu |
| Ein gekoppeltes Bluetooth-Gamepad verbindet sich nicht | Drücke seine PS- oder Xbox-Taste. Es muss die Verbindung selbst aufbauen |
| Die Symbole passen nicht zum Gamepad | Wähle eine andere Anordnung unter **Einstellungen > Gamepad-Einstellungen > Tastenbilder** |
| Das Gamepad funktioniert in OrbisPro, aber nicht in einem Spiel | Richte es im Emulator ein: Öffne **Einstellungen > Emulatoren**, wähle den Emulator und dann seinen ersten Eintrag, zum Beispiel **RPCS3 öffnen** |

## Spiele

| Problem | Lösung |
|---|---|
| Die Mitteilung „Direkt nach dem Start beendet“ erscheint | Der Emulator hat ein Problem gefunden. Öffne den Emulator selbst und starte das Spiel dort, um seine Meldung zu sehen |
| Die Mitteilung „... wurde wegen eines Fehlers beendet“ erscheint | Der Emulator kennt etwas nicht, was das Spiel braucht, oder hat ein Problem gefunden. Suche nach einem Update des Emulators, oder wähle in den Optionen des Spiels einen anderen |
| OrbisPro bittet dich, eine Datei umzubenennen | Einige ältere Emulatoren verstehen nur die Zeichen deiner Windows-Sprache. Benenne die `.cue`-Datei um, zum Beispiel in `Game.cue`, aber lass die Namen der Dateien daneben unverändert |
| Ein PS5-Spiel startet nicht oder zeigt Fehler | Installiere unter **Einstellungen > Emulatoren > Emulatoren einrichten** den anderen Emulator oder sein Update. Wähle ihn danach in den Optionen des Spiels aus |
| Eine BIOS-Datei fehlt | Kopiere sie in den Ordner, den die Meldung nennt. Mehr dazu: [Emulatoren](emulators.md#bios-files) |
| Ein PS3-Image startet nicht | Verschlüsselte Images brauchen einen Schlüssel. Mehr dazu: [Emulatoren](emulators.md#ps3-disc-images) |
| RPCS3 meldet, dass es nicht an einem temporären Ort laufen soll | Verschiebe den OrbisPro-Ordner aus temporären Ordnern und OneDrive-Ordnern heraus |
| Ein PC-Spiel wird nicht gefunden | Füge seine `.exe`-Datei im Dateibrowser hinzu: Öffne die Optionen und wähle **Zur Bibliothek hinzufügen** |
| Ein Backup steht nicht in der Liste | Öffne **Bibliothek > Backups** und füge in den Optionen seinen Ordner hinzu. Archive wie `.zip` und `.7z` musst du vorher entpacken |
| Die PS- oder Xbox-Taste verlässt das Spiel nicht | Einige Spiele mit eigenem Schutz blockieren alle anderen Programme. Schließe das Spiel in seinem eigenen Menü |
| Ein Spiel verliert nach einer Pause seine Online-Verbindung | Es hält vollständig an, während du auf dem Startbildschirm bist. Starte es neu |

## Netzwerk

| Problem | Lösung |
|---|---|
| Die Liste der WLAN-Netzwerke ist leer | Windows 11 zeigt sie nur Programmen, die den Standort verwenden dürfen. Schalte in den Windows-Einstellungen unter **Datenschutz und Sicherheit > Standort** die **Ortungsdienste** und **Desktop-Apps den Zugriff auf deinen Standort erlauben** ein |
| Ein WLAN-Netzwerk lässt sich nicht verwenden | Mit Netzwerken, die einen Benutzernamen oder ein Zertifikat verlangen, musst du dich einmal in den Windows-Einstellungen verbinden. Danach kann OrbisPro sie verwenden |
| Ein Emulator lässt sich nicht herunterladen | GitHub beantwortet nur 60 Anfragen pro Stunde. Versuche es später erneut, oder lade den Emulator von seiner Website herunter und kopiere ihn in seinen Ordner |
| Netzlaufwerke fehlen im Dateibrowser | Windows verbirgt verbundene Netzlaufwerke vor Programmen mit Administratorrechten. Kopiere die Dateien auf ein lokales Laufwerk |

## Mit neuen Einstellungen starten

Schließe OrbisPro und benenne `System\Settings.ini` um. OrbisPro beginnt dann mit der Einrichtung. Deine Bibliothek bleibt erhalten.
