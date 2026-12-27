<!-- source: f5982af7 -->
# Ordner und Dateien

OrbisPro speichert alles in seinem eigenen Ordner.

| Ordner oder Datei | Inhalt |
|---|---|
| `OrbisPro.exe` und andere Dateien | Das Programm |
| `Apps\AppsList.json` | Deine Anwendungen |
| `Games\GamesList.json` | Deine Spiele |
| `Games\PS1`, `Games\PS2` und andere | Platz für deine Disc-Images und ROMs |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Bilder von Spielen. Cover aus dem Internet liegen in `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Einstellungen von OrbisPro |
| `System\Folders.json` | Deine Ordner auf dem Startbildschirm |
| `System\Emulators` | Emulatoren mit ihren Einstellungen, BIOS-Dateien und Spielständen |
| `System\Backgrounds` | Animierte Hintergründe |
| `System\Downloads` | Downloads, wenn du keinen anderen Ordner gewählt hast |
| `System\Emulators\Versions.json` | Versionen der Emulatoren, die OrbisPro installiert hat |
| `System\Cache` | Listen von Spieletiteln, Bilder von Spielen, Verknüpfungen zu Spielen mit Sonderzeichen im Namen und unfertige Updates. Du kannst diesen Ordner löschen, während OrbisPro geschlossen ist |
| `System\WebView2` | Cookies und andere Daten des Webbrowsers |
| `System\Logs` | Protokolle |

## Sicherung

Um deine Einrichtung zu sichern, kopiere diese Dateien, während OrbisPro geschlossen ist:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Kopiere für Spielstände und BIOS-Dateien auch `System\Emulators`.

## OrbisPro verschieben

Schließe OrbisPro und verschiebe den ganzen Ordner. Einträge in der Bibliothek enthalten den vollständigen Pfad eines Spiels. Wenn deine Spiele in dem verschobenen Ordner liegen, füge sie erneut hinzu.

## Beschädigte Dateien

Kann OrbisPro eine seiner Listen nicht lesen, beginnt es mit einer leeren und behält die alte Datei mit der Endung `.damaged`. Du kannst diese Datei mit einem Texteditor reparieren und ihr wieder den alten Namen geben.
