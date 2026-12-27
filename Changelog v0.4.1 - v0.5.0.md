# Update v0.5.0

- OrbisPro is rewritten in C# and needs the [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 and the DirectX End-User Runtime are no longer needed.
- Settings, library, folders, games and emulators of version 0.4.1 keep working.
- The updater installs the .NET Desktop Runtime by itself. How to update: [Installation](docs/installation.md#update-from-version-041-or-older)

# New
- PlayStation 5 games with KytyPS5 and SharpEmu. Installs packages, starts game folders and the images .zar and .exfat
- Downloads and installs 14 emulators from their official sources, and updates them when you ask for it. Saved games and BIOS files stay
- Preferred emulator for each console, and another one for a single game if you want
- Shows how well PS4 and PS5 games run in each emulator
- Shows a message when an emulator stops because of an error, and says how to choose another emulator
- 18 languages: Arabic, Chinese (Simplified, Traditional), Dutch, English, French, German, Hebrew, Italian, Japanese, Korean, Polish, Portuguese (Brazil, Portugal), Russian, Spanish (Spain, Latin America) and Turkish (#14)
- Pages from right to left in Arabic and Hebrew
- PlayStation 4 and 5, Nintendo Switch and Steam controllers work directly, also over Bluetooth. DS4Windows is no longer needed
- PlayStation 3 controllers with the driver DsHidMini, and some models without it
- Up to eight controllers at the same time
- Left stick, right stick and automatic repetition when a button is held
- The button pictures follow the device in use
- Complete control with the mouse, and Enter, Esc, Space and F2 on the keyboard
- Every page fits every resolution, aspect ratio and Windows scaling
- Xbox games with xemu, Xbox 360 games with Xenia (#14) and Dreamcast games with Flycast
- Recognizes discs of GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox and Xbox 360 (#13). [Discs](docs/discs.md) shows which ones start from a PC drive
- Copies discs that an emulator cannot read from the drive
- Installs the PS Vita system software in the background, with progress
- Backups: lists the console games in the "Games" folder and in your own folders
- Home menu: notifications, downloads, settings and a power menu with sleep mode, restart and shut down
- On-screen keyboard for all text fields, also in the web browser, with the letters of all languages
- Web browser: pointer for the left stick, start page, zoom, downloads in the list of downloads
- Media player: volume, audio tracks, subtitles, speed, aspect ratio, music
- Picture viewer: zoom, next and previous picture
- Gallery for the picture and video folders
- Updates install inside OrbisPro. Every file is checked, and the old version returns after an error or a power cut
- New updater (OrbisProUpdate.exe): one file that needs no .NET, continues interrupted downloads, removes unused files of older versions and repairs OrbisPro
- Log files in "System\Logs"

# Finished
- Home: "Information" and "Uninstall" in the options menu
- Settings: update, video, notification volume (now the system volume), internet test, connection status, download folder, polling interval of all four gamepads
- Emulator settings of RPCS3, Mednafen and Fusion. The settings of all emulators are now read from and written to their real files
- File browser: move, new folder, copy whole folders, progress and cancel
- Downloads: progress, cancel, continue after a lost connection

# Fixes
- Crash after the setup and at every start on PCs without Wi-Fi (#10, #12)
- The setup could not be finished on the last page (#11)
- Applications could not be added, and removed applications came back (#15)
- Crash at every start after "AutoScaling" was selected
- Leaving and continuing a game never worked
- The console of disc images was never recognized
- OrbisPro stopped reacting after some actions, for example after a game could not be started
- Crash with games that were uninstalled in the meantime
- Crash without internet connection, without Bluetooth adapter, and when a folder cannot be opened
- The game search never ended on some PCs and used all memory
- Battery indicator always showed "critical"
- Settings that were never saved: polling interval, button layout, notifications
- Wrong keys were written into the settings of PCSX2, PPSSPP and Vita3K
- Copies reported "completed" after errors, and could not be cancelled
- Closing one window ended the whole program with all its windows
- Updates replaced the list of applications with the original one
- PKG installation reported success after errors, and created entries twice
- Wi-Fi passwords were stored as plain text. Windows stores them now
- Disconnecting a Wi-Fi network deleted its saved password
- Bluetooth gamepads and headsets could not be connected
- The PS1 emulator closed at once on PCs on which it was never opened before
- Kega Fusion only showed a black picture in fullscreen on current Windows versions
- Kega Fusion lost every saved game, because its settings contained a folder of another PC
- Some emulators could not open games with special characters in their name
- Changes of emulator settings were lost when the emulator was still open

# Internal changes
- The texts of the emulator settings have their own resource files
- Rewrite from VB.NET to C#, .NET 9 to .NET 11
- One window with pages replaces 25 windows
- All texts are in resource files, all emulator settings in JSON files
- The project builds without files that were missing in the repository
- Replaced packages:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Windows Bluetooth functions
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools and orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> own code
- Updated packages:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
