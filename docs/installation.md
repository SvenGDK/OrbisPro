# Installation

## What you need

| | Minimum | Recommended |
|---|---|---|
| System | Windows 10 version 1809 or Windows 11, 64-bit | Windows 11, 64-bit |
| Processor | 4 cores with AVX | 6 cores or more with AVX2 |
| Graphics card | OpenGL 4.3 | Vulkan 1.3 |
| Memory | 8 GB | 16 GB |
| Display | 1280x720 | 1920x1080 or higher |

The processor and the graphics card matter for the emulators. PS5 games need a fast PC with Vulkan 1.3. OrbisPro itself also runs on slower PCs.

Install this program first:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

These parts are only needed in some cases:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) for the web browser. Windows 11 and most Windows 10 PCs already have it.
- Media Feature Pack for animated backgrounds on Windows "N" editions. You find it in the Windows settings under the optional features.
- The [SST font](https://font.download/font/sst) if you want the font of the PS4. OrbisPro uses it as soon as Windows has it.

## Install OrbisPro

1. Open the [latest release](https://github.com/SvenGDK/OrbisPro/releases/latest) and download all files whose names start with `OrbisPro`.
2. Put them into the same folder and open the `.exe` file. It extracts OrbisPro.
3. Move the extracted folder to a drive with enough space, for example to `D:\OrbisPro`. Avoid OneDrive folders and temporary folders, because RPCS3 refuses to start there.
4. Open `OrbisPro.exe`.

Windows asks for permission at every start. OrbisPro needs administrator rights to search all folders for games and to start every program.

Continue with the [first start](first-start.md). The emulators for your consoles come later: OrbisPro [installs them for you](emulators.md#install-and-update-emulators).

## Update from version 0.4.1 or older

Open **OrbisPro Update** on the Home screen. OrbisPro downloads the updater, starts it and closes itself. The updater then works without questions:

1. It downloads the new version and checks it.
2. It installs the .NET Desktop Runtime 11 from Microsoft if your PC does not have it.
3. It replaces the program files and starts OrbisPro again.

If the search for updates does not work, download [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), copy it into the folder that contains `OrbisPro.exe`, and start it there.

Your settings, library, games, emulators and save files stay as they are. The updater removes program files that OrbisPro no longer needs. If something goes wrong, it restores the old version, even after a power cut.

## Later updates

Open **OrbisPro Update** on the Home screen, or **Settings > System > Search for updates**. OrbisPro downloads the new version, checks it, replaces its own files and starts again. You can cancel the download at any time.

## Repair OrbisPro

Does OrbisPro not start because files are missing or damaged? Start `OrbisProUpdate.exe` in the OrbisPro folder and choose **Install again**. If the file is not there, [download it](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) and copy it into the folder. Your settings and games stay.

If an update was interrupted, for example because the PC was switched off, start OrbisPro or `OrbisProUpdate.exe`. Both restore the version before the update.

## Remove OrbisPro

Delete the OrbisPro folder. It contains everything that OrbisPro stores, including the emulators and their save files.

Three emulators also store data in other places:

| Emulator | Place |
|---|---|
| ePSXe | Registry key `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 and later | `Documents\PCSX2`, unless PCSX2 runs in portable mode |
| Vita3K | `%APPDATA%\Vita3K`, unless Vita3K runs in portable mode |
