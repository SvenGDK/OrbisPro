<!-- source: 5fdb34b8 -->
# Bouwen vanuit broncode

## Hulpmiddelen

- Windows 10 versie 1809 of nieuwer, 64-bits
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Optioneel: Visual Studio 2026 met de workload **.NET desktop development**
- Alleen voor het kant-en-klare updateprogramma: de workload **Desktop development with C++**

## Bouwen

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Het programma staat in `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

De achtergronden, de afbeeldingen van games en de emulators staan niet in de repository. Wil je een build testen met de bestanden van een bestaande installatie? Stel dan de omgevingsvariabele `ORBISPRO_DATA` in op die map:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projecten

| Project | Inhoud |
|---|---|
| `OrbisPro` | De applicatie (C#, WPF) |
| `OrbisProUpdate` | Het updateprogramma voor versies tot en met 0.4.1 en voor reparaties (C#, één bestand dat zonder .NET werkt) |
| `LibOrbisPkg` | Bibliotheek voor PS4-pakketten van [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Datums en namen hangen niet meer af van de taal van Windows |

## Updateprogramma

Deze opdracht maakt het kant-en-klare `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro en het updateprogramma delen de code in `OrbisPro\Updates`. Beide vergelijken hun versie met `LatestBuild.txt` in de hoofdmap van de repository en installeren de `Update.zip` die ernaast staat.

## Structuur van de applicatie

| Map | Inhoud |
|---|---|
| `Shell` | Het venster en de bijbehorende pagina's, dialoogvensters, tekstinvoer en meldingen |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | De pagina's |
| `Controls`, `Themes` | Gedeelde besturingselementen en stijlen |
| `Input` | Controllers en toetspictogrammen |
| `Emulators` | Eén klasse voor elke emulator: mappen, bestandstypen, opdrachtregel, BIOS-controles en de plaats van de nieuwste versie |
| `Updates` | Downloadt, controleert en installeert nieuwe versies. Ook onderdeel van het updateprogramma |
| `Services` | Alles zonder interface: bibliotheek, disk-images, zoeken naar games, sessies, netwerk, geluid |
| `Tasks` | Downloads, kopieeracties en installaties op de achtergrond |
| `Config` | Editors voor INI, TOML, YAML, JSON en andere instellingenbestanden |
| `Localization` | Teksten in alle talen, lettertypen en schrijfrichting |
| `Typing` | Toetsen van het schermtoetsenbord en de regels voor Koreaans, Japans en Chinees |

Enkele regels die de code eenvoudig houden:

- Er is één venster. Elke pagina is afgeleid van `OrbisPage` en ontvangt de toetsen via `OnButton`. Toetsenbord, muis en controllers komen allemaal binnen als `PadButton`.
- Traag werk gebeurt op de achtergrond. Werk dat langer dan een paar seconden duurt, is afgeleid van `BackgroundTask`.
- Teksten horen in `Localization`, niet in de code.
- Waarschuwingen tellen als fouten.

## Een taal toevoegen

`xx` staat voor de taalcode, bijvoorbeeld `fr` of `pt-BR`.

1. Kopieer `OrbisPro\Localization\Strings.resx` naar `Strings.xx.resx` en vertaal de waarden. Behoud de placeholders zoals `{0}`.
2. Kopieer `OrbisPro\Localization\Options.resx` naar `Options.xx.resx`. Dit bestand bevat de teksten van de emulatorinstellingen. De Engelse tekst is de sleutel. Een woord achter `|` geeft alleen uitleg bij de sleutel, dus neem het niet op in de vertaling.
3. Kopieer `OrbisProUpdate\Texts\en.txt` naar `xx.txt` en vertaal de teksten van het updateprogramma.
4. Voeg de code toe aan `LanguageCodes.cs`, de naam van de taal aan de lijst `Languages` in `Loc.cs` en de code aan `SatelliteResourceLanguages` in `OrbisPro.csproj`.
5. Voeg de toetsen van het schermtoetsenbord toe aan `Typing\KeyboardLayout.cs` en het nummer dat de consoles voor de taal gebruiken aan `Emulators\ConsoleLanguage.cs`.

Ontbreekt er een tekst, dan wordt de Engelse gebruikt. Voor talen die van rechts naar links lopen, is verder niets nodig: het venster spiegelt de pagina's vanzelf.

## Emulatorinstellingen wijzigen

De pagina's voor de emulatorinstellingen komen uit de JSON-bestanden in `Settings\Definitions`. Elk item noemt de sectie en de sleutel in het instellingenbestand van de emulator:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

De teksten zijn in het Engels. De vertalingen staan in de bestanden `Options` in de map `Localization`.

| Type | Betekenis |
|---|---|
| `bool` | Aan of uit |
| `choice` | Een lijst met waarden onder `choices` |
| `number` | Een getal met `min`, `max` en `step` |
| `text` | Vrije tekst |
| `files` | Een van de bestanden in `folder` die overeenkomen met `pattern` |
| `folder` | Een map die de gebruiker selecteert |

## Een emulator toevoegen

1. Leid een klasse af van `Emulator` in de map `Emulators`. De klasse noemt de map, het programma, de consoles, de bestandstypen en de bron van de downloads, en maakt de opdrachtregel.
2. Voeg de klasse toe aan `EmulatorCatalog`.
3. Voeg voor de instellingen een bestand toe aan `Settings\Definitions` en een item in `EmulatorSettings.cs`.
