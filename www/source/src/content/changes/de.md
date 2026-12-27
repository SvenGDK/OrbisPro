<!-- source: 407a2b54 -->
# Update v0.5.0

- OrbisPro wurde in C# neu geschrieben und braucht die [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 und die DirectX End-User Runtime sind nicht mehr nötig.
- Einstellungen, Bibliothek, Ordner, Spiele und Emulatoren von Version 0.4.1 funktionieren weiter.
- Der Updater installiert die .NET Desktop Runtime selbst. So aktualisierst du: [Installation](docs/installation.md#update-from-version-041-or-older)

# Neu
- PlayStation-5-Spiele mit KytyPS5 und SharpEmu. Installiert Pakete, startet Spielordner und Images mit der Endung .zar oder .exfat
- Lädt 14 Emulatoren aus ihren offiziellen Quellen herunter, installiert sie und aktualisiert sie auf Wunsch. Spielstände und BIOS-Dateien bleiben erhalten
- Bevorzugter Emulator für jede Konsole und auf Wunsch ein anderer für ein einzelnes Spiel
- Zeigt, wie gut PS4- und PS5-Spiele in jedem Emulator laufen
- Zeigt eine Mitteilung, wenn ein Emulator wegen eines Fehlers beendet wird, und erklärt, wie du einen anderen auswählst
- 18 Sprachen: Arabisch, Chinesisch (vereinfacht, traditionell), Deutsch, Englisch, Französisch, Hebräisch, Italienisch, Japanisch, Koreanisch, Niederländisch, Polnisch, Portugiesisch (Brasilien, Portugal), Russisch, Spanisch (Spanien, Lateinamerika) und Türkisch (#14)
- Seiten von rechts nach links auf Arabisch und Hebräisch
- Controller von PlayStation 4 und 5, Nintendo Switch und Steam funktionieren direkt, auch über Bluetooth. DS4Windows ist nicht mehr nötig
- Controller der PlayStation 3 mit dem Treiber DsHidMini, einige Modelle auch ohne ihn
- Bis zu acht Controller gleichzeitig
- Linker Stick, rechter Stick und automatische Wiederholung, wenn du eine Taste gedrückt hältst
- Die Tastenbilder richten sich nach dem verwendeten Gerät
- Vollständige Bedienung mit der Maus, dazu Eingabe, Esc, Leertaste und F2 auf der Tastatur
- Jede Seite passt zu jeder Auflösung, jedem Seitenverhältnis und jeder Skalierung von Windows
- Xbox-Spiele mit xemu, Xbox-360-Spiele mit Xenia (#14) und Dreamcast-Spiele mit Flycast
- Erkennt Discs von GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox und Xbox 360 (#13). [Discs](docs/discs.md) zeigt, welche davon aus einem PC-Laufwerk starten
- Kopiert Discs, die ein Emulator nicht im Laufwerk lesen kann
- Installiert die Systemsoftware der PS Vita im Hintergrund und zeigt den Fortschritt
- Backups: listet die Konsolenspiele im Ordner „Games“ und in deinen eigenen Ordnern auf
- Menü auf dem Startbildschirm: Mitteilungen, Downloads, Einstellungen und „Ein/Aus“ mit Energie sparen, Neustart und Herunterfahren
- Bildschirmtastatur für alle Textfelder, auch im Webbrowser, mit den Buchstaben aller Sprachen
- Webbrowser: Zeiger für den linken Stick, Startseite, Zoom, Downloads in der Liste der Downloads
- Medienwiedergabe: Lautstärke, Tonspuren, Untertitel, Geschwindigkeit, Seitenverhältnis, Musik
- Bildbetrachter: Zoom, nächstes und vorheriges Bild
- Galerie für die Ordner mit Bildern und Videos
- OrbisPro installiert Updates selbst. Es prüft jede Datei, und nach einem Fehler oder Stromausfall kehrt die alte Version zurück
- Neuer Updater (OrbisProUpdate.exe): eine Datei, die kein .NET braucht, unterbrochene Downloads fortsetzt, unbenutzte Dateien älterer Versionen entfernt und OrbisPro repariert
- Protokolle in „System\Logs“

# Fertiggestellt
- Startbildschirm: „Information“ und „Deinstallieren“ im Optionsmenü
- Einstellungen: Update, Video, Lautstärke der Mitteilungen (jetzt die Systemlautstärke), Internettest, Verbindungsstatus, Download-Ordner, Abfrageintervall aller vier Gamepads
- Einstellungen der Emulatoren RPCS3, Mednafen und Fusion. OrbisPro liest und schreibt jetzt die echten Dateien aller Emulatoren
- Dateibrowser: Verschieben, neuer Ordner, ganze Ordner kopieren, Fortschritt und Abbrechen
- Downloads: Fortschritt, Abbrechen, Fortsetzen nach einer verlorenen Verbindung

# Behobene Fehler
- Absturz nach der Einrichtung und bei jedem Start auf PCs ohne WLAN (#10, #12)
- Die Einrichtung ließ sich auf der letzten Seite nicht abschließen (#11)
- Anwendungen ließen sich nicht hinzufügen, und entfernte Anwendungen kamen zurück (#15)
- Absturz bei jedem Start nach der Auswahl von „AutoScaling“
- Das Verlassen und Fortsetzen von Spielen funktionierte nie
- Die Konsole von Disc-Images wurde nie erkannt
- OrbisPro reagierte nach einigen Aktionen nicht mehr, zum Beispiel wenn ein Spiel nicht starten konnte
- Absturz bei Spielen, die inzwischen deinstalliert waren
- Absturz ohne Internetverbindung, ohne Bluetooth-Adapter und bei Ordnern, die sich nicht öffnen lassen
- Die Spielesuche endete auf einigen PCs nie und belegte den ganzen Speicher
- Die Akkuanzeige zeigte immer „kritisch“
- Einstellungen, die nie gespeichert wurden: Abfrageintervall, Tastenanordnung, Mitteilungen
- In die Einstellungen von PCSX2, PPSSPP und Vita3K wurden falsche Schlüssel geschrieben
- Kopien meldeten nach Fehlern „abgeschlossen“ und ließen sich nicht abbrechen
- Das Schließen eines Fensters beendete das ganze Programm mit allen Fenstern
- Updates ersetzten die Liste der Anwendungen durch die ursprüngliche
- Die PKG-Installation meldete nach Fehlern einen Erfolg und legte Einträge doppelt an
- WLAN-Passwörter wurden im Klartext gespeichert. Jetzt speichert Windows sie
- Das Trennen eines WLAN-Netzwerks löschte sein gespeichertes Passwort
- Bluetooth-Gamepads und -Headsets ließen sich nicht verbinden
- Der PS1-Emulator schloss sich sofort auf PCs, auf denen er noch nie geöffnet worden war
- Kega Fusion zeigte im Vollbild auf aktuellen Windows-Versionen nur ein schwarzes Bild
- Kega Fusion verlor jeden Spielstand, weil seine Einstellungen einen Ordner eines anderen PCs enthielten
- Einige Emulatoren konnten Spiele mit Sonderzeichen im Namen nicht öffnen
- Änderungen an den Einstellungen eines Emulators gingen verloren, wenn er noch geöffnet war

# Interne Änderungen
- Die Texte für die Einstellungen der Emulatoren haben eigene Ressourcendateien
- Neu geschrieben in C# statt VB.NET, .NET 11 statt .NET 9
- Ein Fenster mit Seiten ersetzt 25 Fenster
- Alle Texte liegen in Ressourcendateien, alle Einstellungen der Emulatoren in JSON-Dateien
- Das Projekt lässt sich ohne die Dateien erstellen, die im Repository fehlten
- Ersetzte Pakete:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Bluetooth-Funktionen von Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools und orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> eigener Code
- Aktualisierte Pakete:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
