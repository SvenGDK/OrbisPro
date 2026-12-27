<!-- source: d223ef57 -->
# Installation

## Das brauchst du

| | Mindestens | Empfohlen |
|---|---|---|
| System | Windows 10 Version 1809 oder Windows 11, 64-Bit | Windows 11, 64-Bit |
| Prozessor | 4 Kerne mit AVX | 6 Kerne oder mehr mit AVX2 |
| Grafikkarte | OpenGL 4.3 | Vulkan 1.3 |
| Arbeitsspeicher | 8 GB | 16 GB |
| Bildschirm | 1280x720 | 1920x1080 oder höher |

Prozessor und Grafikkarte sind für die Emulatoren wichtig. PS5-Spiele brauchen einen schnellen PC mit Vulkan 1.3. OrbisPro selbst läuft auch auf langsameren PCs.

Installiere zuerst dieses Programm:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Diese Teile brauchst du nur in einigen Fällen:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) für den Webbrowser. Windows 11 und die meisten PCs mit Windows 10 haben sie schon.
- Media Feature Pack für animierte Hintergründe auf den „N“-Editionen von Windows. Du findest es in den Windows-Einstellungen unter den optionalen Features.
- Die [Schrift SST](https://font.download/font/sst), wenn du die Schrift der PS4 möchtest. OrbisPro verwendet sie, sobald sie in Windows installiert ist.

## OrbisPro installieren

1. Öffne die [neueste Version](https://github.com/SvenGDK/OrbisPro/releases/latest) und lade alle Dateien herunter, deren Name mit `OrbisPro` beginnt.
2. Speichere sie im selben Ordner und öffne die `.exe`-Datei. Sie entpackt OrbisPro.
3. Verschiebe den entpackten Ordner auf ein Laufwerk mit genug Platz, zum Beispiel nach `D:\OrbisPro`. Vermeide OneDrive-Ordner und temporäre Ordner, denn dort startet RPCS3 nicht.
4. Öffne `OrbisPro.exe`.

Windows fragt bei jedem Start um Erlaubnis. OrbisPro braucht Administratorrechte, um alle Ordner nach Spielen zu durchsuchen und jedes Programm zu starten.

Weiter geht es mit dem [ersten Start](first-start.md). Die Emulatoren für deine Konsolen kommen später: OrbisPro [installiert sie für dich](emulators.md#install-and-update-emulators).

## Update von Version 0.4.1 oder älter

Öffne **OrbisPro Update** auf dem Startbildschirm. OrbisPro lädt den Updater herunter, startet ihn und schließt sich. Der Updater arbeitet dann ohne Rückfragen:

1. Er lädt die neue Version herunter und prüft sie.
2. Er installiert die .NET Desktop Runtime 11 von Microsoft, wenn sie auf deinem PC fehlt.
3. Er ersetzt die Programmdateien und startet OrbisPro wieder.

Wenn die Suche nach Updates nicht funktioniert, lade [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) herunter, kopiere sie in den Ordner mit `OrbisPro.exe` und starte sie dort.

Einstellungen, Bibliothek, Spiele, Emulatoren und Spielstände bleiben unverändert. Der Updater entfernt Programmdateien, die OrbisPro nicht mehr braucht. Wenn etwas schiefgeht, stellt er die alte Version wieder her, auch nach einem Stromausfall.

## Spätere Updates

Öffne **OrbisPro-Update** auf dem Startbildschirm oder **Einstellungen > System > Nach Updates suchen**. OrbisPro lädt die neue Version herunter, prüft sie, ersetzt seine Dateien und startet neu. Du kannst den Download jederzeit abbrechen.

## OrbisPro reparieren

OrbisPro startet nicht, weil Dateien fehlen oder beschädigt sind? Starte `OrbisProUpdate.exe` im OrbisPro-Ordner und wähle **Erneut installieren**. Wenn die Datei fehlt, [lade sie herunter](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) und kopiere sie in den Ordner. Einstellungen und Spiele bleiben erhalten.

Wurde ein Update unterbrochen, zum Beispiel weil der PC ausgeschaltet wurde, starte OrbisPro oder `OrbisProUpdate.exe`. Beide stellen die Version vor dem Update wieder her.

## OrbisPro entfernen

Lösche den OrbisPro-Ordner. Er enthält alles, was OrbisPro speichert, auch die Emulatoren und ihre Spielstände.

Drei Emulatoren speichern Daten auch an anderen Orten:

| Emulator | Ort |
|---|---|
| ePSXe | Registrierungsschlüssel `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 und neuer | `Dokumente\PCSX2`, außer wenn PCSX2 im portablen Modus läuft |
| Vita3K | `%APPDATA%\Vita3K`, außer wenn Vita3K im portablen Modus läuft |
