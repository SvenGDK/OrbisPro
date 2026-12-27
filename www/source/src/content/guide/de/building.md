<!-- source: 5fdb34b8 -->
# Aus dem Quellcode erstellen

## Werkzeuge

- Windows 10 Version 1809 oder neuer, 64-Bit
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Optional: Visual Studio 2026 mit der Workload **.NET-Desktopentwicklung**
- Nur für den fertigen Updater: die Workload **Desktopentwicklung mit C++**

## Erstellen

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Das Programm liegt in `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

Das Repository enthält die Hintergründe, die Bilder der Spiele und die Emulatoren nicht. Um deine Version mit den Dateien einer vorhandenen Installation zu testen, setze die Umgebungsvariable `ORBISPRO_DATA` auf deren Ordner:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projekte

| Projekt | Inhalt |
|---|---|
| `OrbisPro` | Die Anwendung (C#, WPF) |
| `OrbisProUpdate` | Der Updater für Versionen bis 0.4.1 und für Reparaturen (C#, eine Datei, die ohne .NET läuft) |
| `LibOrbisPkg` | Bibliothek für PS4-Pakete von [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Datumsangaben und Namen hängen nicht mehr von der Sprache von Windows ab |

## Updater

Dieser Befehl erstellt die fertige `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro und der Updater teilen sich den Code in `OrbisPro\Updates`. Beide vergleichen ihre Version mit `LatestBuild.txt` im Hauptordner des Repositorys und installieren die `Update.zip` daneben.

## Aufbau der Anwendung

| Ordner | Inhalt |
|---|---|
| `Shell` | Das Fenster, seine Seiten, Dialoge, Texteingabe und Meldungen |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Die Seiten |
| `Controls`, `Themes` | Gemeinsame Steuerelemente und Stile |
| `Input` | Gamepads und Tastenbilder |
| `Emulators` | Eine Klasse für jeden Emulator: Ordner, Dateitypen, Befehlszeile, BIOS-Prüfung und die Quelle der neuesten Version |
| `Updates` | Lädt neue Versionen herunter, prüft und installiert sie. Auch Teil des Updaters |
| `Services` | Alles ohne Oberfläche: Bibliothek, Disc-Images, Spielesuche, Sitzungen, Netzwerk, Ton |
| `Tasks` | Downloads, Kopien und Installationen im Hintergrund |
| `Config` | Editoren für INI-, TOML-, YAML-, JSON- und andere Einstellungsdateien |
| `Localization` | Texte in allen Sprachen sowie Schriften und Schreibrichtung |
| `Typing` | Tasten der Bildschirmtastatur und die Regeln für Koreanisch, Japanisch und Chinesisch |

Einige Regeln halten den Code einfach:

- Es gibt ein Fenster. Jede Seite erbt von `OrbisPage` und erhält ihre Tasten über `OnButton`. Tastatur, Maus und Gamepads kommen alle als `PadButton` an.
- Langsame Arbeit läuft im Hintergrund. Arbeit, die länger als einige Sekunden dauert, erbt von `BackgroundTask`.
- Texte gehören nach `Localization`, nicht in den Code.
- Warnungen zählen als Fehler.

## Sprache hinzufügen

`xx` steht für den Sprachcode, zum Beispiel `fr` oder `pt-BR`.

1. Kopiere `OrbisPro\Localization\Strings.resx` nach `Strings.xx.resx` und übersetze die Werte. Platzhalter wie `{0}` müssen erhalten bleiben.
2. Kopiere `OrbisPro\Localization\Options.resx` nach `Options.xx.resx`. Diese Datei enthält die Texte für die Einstellungen der Emulatoren. Der englische Text ist der Schlüssel. Ein Wort hinter `|` erklärt nur den Schlüssel, also lass es in der Übersetzung weg.
3. Kopiere `OrbisProUpdate\Texts\en.txt` nach `xx.txt` und übersetze die Texte des Updaters.
4. Trage den Code in `LanguageCodes.cs` ein, den Namen der Sprache in die Liste `Languages` in `Loc.cs` und den Code unter `SatelliteResourceLanguages` in `OrbisPro.csproj`.
5. Trage die Tasten der Bildschirmtastatur in `Typing\KeyboardLayout.cs` ein und die Nummer der Sprache auf den Konsolen in `Emulators\ConsoleLanguage.cs`.

Wo ein Text fehlt, erscheint Englisch. Sprachen, die von rechts nach links laufen, brauchen nichts weiter: Das Fenster spiegelt seine Seiten von selbst.

## Einstellungen der Emulatoren ändern

Die Seiten für die Einstellungen der Emulatoren kommen aus den JSON-Dateien in `Settings\Definitions`. Jeder Eintrag nennt den Abschnitt und den Schlüssel in der Einstellungsdatei des Emulators:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Die Texte sind auf Englisch. Ihre Übersetzungen stehen in den Dateien `Options` im Ordner `Localization`.

| Typ | Bedeutung |
|---|---|
| `bool` | Ein oder aus |
| `choice` | Eine Liste von Werten unter `choices` |
| `number` | Eine Zahl mit `min`, `max` und `step` |
| `text` | Freier Text |
| `files` | Eine der Dateien in `folder`, die zu `pattern` passen |
| `folder` | Ein Ordner, den der Benutzer auswählt |

## Emulator hinzufügen

1. Leite im Ordner `Emulators` eine Klasse von `Emulator` ab. Sie nennt den Ordner, das Programm, die Konsolen, die Dateitypen und die Quelle der Downloads und erstellt die Befehlszeile.
2. Füge sie zu `EmulatorCatalog` hinzu.
3. Füge für ihre Einstellungen eine Datei in `Settings\Definitions` und einen Eintrag in `EmulatorSettings.cs` hinzu.
