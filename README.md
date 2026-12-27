# OrbisPro

OrbisPro is a media center and game launcher for Windows in the style of the PS4 interface. It starts PC games, applications and console games from one screen, and you can control everything with a gamepad. Use it on a TV, a desktop PC, a laptop or a portable gaming PC.

![Home screen](docs/images/home.jpg)

| | |
|---|---|
| ![File browser](docs/images/file-browser.jpg) | ![Emulator settings](docs/images/emulator-settings.jpg) |
| ![Gamepad test](docs/images/gamepad-test.jpg) | ![Setup of the emulators](docs/images/emulators.jpg) |

OrbisPro does not replace or change any part of Windows.

## Features

**Games and applications**
- Finds installed games from Steam, Epic Games, GOG, Ubisoft Connect and Xbox, and games in other folders
- Finds installed applications
- Leaves a running game with one button and continues it later, like a console
- Folders on the Home screen
- Switches between open programs and closes them

**Console games**
- PlayStation 1 to 5, PSP, PS Vita, GameCube, Wii, NES, SNES, Game Boy, Mega Drive, Saturn, Dreamcast, Xbox, Xbox 360 and more
- Installs 14 emulators and their updates, and changes their settings without leaving OrbisPro
- Recognizes disc images, ROMs and extracted games by their content
- Starts original discs of several consoles from the drive
- Downloads and installs the system software for PS3 and PS Vita
- Installs PS4 and PS5 packages and shows how well a game runs
- Lets you choose the emulator for a console or a single game

**Media and files**
- Media player for nearly all video and music formats
- Gallery and picture viewer
- Web browser with a pointer for gamepads
- File browser that copies, moves and deletes files

**System**
- PlayStation 4 and 5, Xbox, Switch and Steam controllers without extra drivers, keyboard and mouse
- Bluetooth, Wi-Fi, network test, system volume, power menu
- Animated backgrounds, navigation sounds from PS2 to PS5
- 18 languages, with an on-screen keyboard for each of them and pages from right to left for Arabic and Hebrew

## Requirements

- Windows 10 version 1809 or later, or Windows 11, 64-bit
- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)
- Administrator rights
- A processor with 4 cores and 8 GB memory. The emulators for newer consoles need more, see [Installation](docs/installation.md).

## Installation

1. Install the .NET Desktop Runtime 11.
2. Download `OrbisPro.v*.exe` (self-extracting 7z) and all its `OrbisPro.v*.7z.***` split files of the [latest release](https://github.com/SvenGDK/OrbisPro/releases/latest), and run `OrbisPro.v*.exe` to extract it.
3. Open `OrbisPro.exe` in the extracted folder and follow the setup.

Do you use version 0.4.1 or older? Open **OrbisPro Update** on its Home screen. Everything else works by itself, see [how to update](docs/installation.md#update-from-version-041-or-older).

OrbisPro installs the emulators for your consoles, but it does not contain BIOS files. [Emulators](docs/emulators.md) explains which files you need and where to put them.

## Most important buttons

| Function | PlayStation | Xbox | Keyboard |
|---|---|---|---|
| Select, start | Cross | A | X or Enter |
| Back | Circle | B | C or Esc |
| Options | Options | Menu | F2 |
| Open applications | Share | View | O |
| Home, or leave a game | PS button, or Share and Options together | Xbox button, or View and Menu together | Home |

All buttons: [Controls](docs/controls.md)

## Documentation

Everything else is in the [documentation](docs/README.md): first start, library, emulators, discs, settings, solutions for common problems, and how to build OrbisPro.

What changed in this version: [Changelog](Changelog%20v0.4.1%20-%20v0.5.0.md)

## Report a problem

Open an [issue](https://github.com/SvenGDK/OrbisPro/issues) and describe what you did and what happened. The log file in `System\Logs` helps to find the reason.

## Libraries and artwork

| Name | Used for | License |
|---|---|---|
| [LibOrbisPkg](https://github.com/OpenOrbis/LibOrbisPkg) | PS4 packages | LGPL-3.0 |
| [LibVLCSharp and LibVLC](https://code.videolan.org/videolan/LibVLCSharp) | Media player | LGPL-2.1 |
| [ManagedNativeWifi](https://github.com/emoacht/ManagedNativeWifi) | Wi-Fi | MIT |
| [NAudio](https://github.com/naudio/NAudio) | Sounds | MIT |
| [SharpCompress](https://github.com/adamhathcock/sharpcompress) | Archives of the emulators | MIT |
| [SDL3](https://github.com/libsdl-org/SDL) and [SDL3-CS](https://github.com/ppy/SDL3-CS) | Gamepads | Zlib, MIT |
| [WebView2](https://developer.microsoft.com/microsoft-edge/webview2/) | Web browser | Microsoft license |

The covers for PS1 and PS2 games come from the collections of [xlenore](https://github.com/xlenore). The information on how well PS4 and PS5 games run comes from [shadPS4](https://shadps4.net), [KytyPS5](https://kytyps5.github.io/compatibility) and [SharpEmu](https://sharpemu.app/compatibility/). The pronunciation of Chinese characters for the on-screen keyboard comes from [Unicode CLDR](https://cldr.unicode.org).

Names and pictures of games belong to their owners.

PlayStation, PS4 and all other product names belong to their owners. OrbisPro has no connection to them.
