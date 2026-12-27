# Build from source

## Tools

- Windows 10 version 1809 or later, 64-bit
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Optional: Visual Studio 2026 with the workload **.NET desktop development**
- Only for the finished updater: the workload **Desktop development with C++**

## Build

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

The program is in `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

The repository does not contain the backgrounds, the game pictures and the emulators. To test a build with the files of an existing installation, set the environment variable `ORBISPRO_DATA` to its folder:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projects

| Project | Content |
|---|---|
| `OrbisPro` | The application (C#, WPF) |
| `OrbisProUpdate` | The updater for versions up to 0.4.1 and for repairs (C#, one file that runs without .NET) |
| `LibOrbisPkg` | Library for PS4 packages from [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Dates and names no longer depend on the language of Windows |

## Updater

This command creates the finished `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro and the updater share the code in `OrbisPro\Updates`. Both compare their version with `LatestBuild.txt` in the main folder of the repository and install the `Update.zip` beside it.

## Structure of the application

| Folder | Content |
|---|---|
| `Shell` | The window, its pages, dialogs, text input and messages |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | The pages |
| `Controls`, `Themes` | Shared controls and styles |
| `Input` | Gamepads and button pictures |
| `Emulators` | One class for each emulator: folders, file types, command line, BIOS checks, and the place of its newest version |
| `Updates` | Downloads, checks and installs new versions. Also part of the updater |
| `Services` | Everything without an interface: library, disc images, game search, sessions, network, sound |
| `Tasks` | Downloads, copies and installations in the background |
| `Config` | Editors for INI, TOML, YAML, JSON and other settings files |
| `Localization` | Texts in all languages, fonts and writing direction |
| `Typing` | Keys of the on-screen keyboard, and the rules for Korean, Japanese and Chinese |

Some rules that keep the code simple:

- There is one window. Every page derives from `OrbisPage` and receives its buttons through `OnButton`. Keyboard, mouse and gamepads all arrive as `PadButton`.
- Slow work runs in the background. Work that takes longer than a few seconds derives from `BackgroundTask`.
- Texts belong into `Localization`, not into the code.
- Warnings count as errors.

## Add a language

`xx` stands for the language code, for example `fr` or `pt-BR`.

1. Copy `OrbisPro\Localization\Strings.resx` to `Strings.xx.resx` and translate the values. Keep the placeholders such as `{0}`.
2. Copy `OrbisPro\Localization\Options.resx` to `Options.xx.resx`. It contains the texts of the emulator settings. The English text is the key. A word behind `|` only explains the key, so leave it out of the translation.
3. Copy `OrbisProUpdate\Texts\en.txt` to `xx.txt` and translate the texts of the updater.
4. Add the code to `LanguageCodes.cs`, the name of the language to the list `Languages` in `Loc.cs`, and the code to `SatelliteResourceLanguages` in `OrbisPro.csproj`.
5. Add the keys of the on-screen keyboard to `Typing\KeyboardLayout.cs`, and the number that the consoles use for the language to `Emulators\ConsoleLanguage.cs`.

English is used where a text is missing. Languages that run from right to left need nothing else: the window mirrors its pages by itself.

## Change emulator settings

The pages for the emulator settings come from the JSON files in `Settings\Definitions`. Each entry names the section and the key in the settings file of the emulator:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

The texts are in English. Their translations are in the files `Options` in the folder `Localization`.

| Type | Meaning |
|---|---|
| `bool` | On or off |
| `choice` | A list of values under `choices` |
| `number` | A number with `min`, `max` and `step` |
| `text` | Free text |
| `files` | One of the files in `folder` that match `pattern` |
| `folder` | A folder that the user selects |

## Add an emulator

1. Derive a class from `Emulator` in the folder `Emulators`. It names the folder, the program, the consoles, the file types and the source of its downloads, and it creates the command line.
2. Add it to `EmulatorCatalog`.
3. For its settings, add a file to `Settings\Definitions` and an entry in `EmulatorSettings.cs`.
