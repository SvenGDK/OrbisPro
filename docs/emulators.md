# Emulators

OrbisPro starts console games with other programs, the emulators. It can install and update them, and change their settings.

## Install and update emulators

![Setup of the emulators](images/emulators.jpg)

1. Open **Settings > Emulators > Set up emulators**. The page lists all emulators and shows what is missing.
2. Select an emulator and choose **Install**. OrbisPro downloads the newest version from the official source, checks it and puts it into its folder.
3. Press Square (X on Xbox controllers, S on the keyboard) to search for updates. Select an emulator with a newer version to install it, or choose **Install all updates** in the options menu.

An update keeps your settings, saved games and BIOS files. Only PCSX2 1.6, Mednafen 0.9 and the original version of Xenia start with new settings after their update, and OrbisPro says so before. If something goes wrong, the old version returns. OrbisPro only installs updates when you ask for them.

If you start a game and its emulator is missing, OrbisPro offers to install it.

You can also copy an emulator into its folder yourself.

## Supported consoles

| Console | Emulator | Folder in `System\Emulators` | File types |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. With **Start with** also pbp and cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, and chd from version 1.7 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, game folders |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (installs the game), game folders |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Game folders, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (installs PS5 games), game folders, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, game folders |
| PS Vita | Vita3K | `vita3k` | vpk, game folders |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 or later | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (images of the complete disc and XISO images) |
| Xbox 360 | Xenia Canary or Xenia | `Xenia` | iso, xex, zar, and downloaded games, which have no file extension |

Xenia can show a notice at its very first start. Answer it once with a mouse or keyboard.

## Several emulators for one console

PS5 games run in KytyPS5 and in SharpEmu, PS4 games in shadPS4 and in SharpEmu. Without a choice, OrbisPro uses SharpEmu for PS5 games and shadPS4 for PS4 games. When you have installed both, you can choose:

- **For all games of a console:** open **Settings > Emulators > Preferred emulators** and choose one.
- **For a single game:** open the options of the game and choose **Choose emulator**.

**Information** in the options of a game shows how well it runs in each emulator, as far as the makers of the emulators have published results.

## PlayStation 5

The emulators for the PS5 are young. Some games are playable, others only reach their menu or do not start yet. If a game has problems, try the other emulator, and install new versions from time to time.

Both emulators need a graphics card with Vulkan 1.3 and a current driver. They need no BIOS file and no system software.

- Copy extracted games into `Games\PS5`, or add their folder under **Library > Backups**. A game folder contains the file `eboot.bin`.
- Games in a `.zar` file start in both emulators, `.exfat` images start in SharpEmu.
- Hold L1, R1 and R3 in SharpEmu to open its menu.
- Press F2 in KytyPS5 to show the frame rate, and F11 to leave the fullscreen mode.
- KytyPS5 needs 13 GB of free memory for every game.

## BIOS files

Some emulators need the BIOS of the console. OrbisPro does not provide these files. Copy them from your own console into the folder of the emulator.

| Console | Folder in `System\Emulators` | File |
|---|---|---|
| PlayStation | `ePSXe\bios` | For example `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | The file with 4 MB or more, for example `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japan), `mpr-17933.bin` (other regions) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` and `xbox_hdd.qcow2` |
| Mega CD | Any | Open Kega Fusion and select the files under **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | System modules, needed by some games |

OrbisPro finds the BIOS files of PlayStation, PlayStation 2 and Xbox by itself. If a file is missing, it shows a message with the right folder. The file `xbox_hdd.qcow2` is an empty hard disk for the Xbox, which you can download [from xemu](https://xemu.app/docs/required-files/).

## System software for PS3 and PS Vita

1. Open **Settings > Emulators > Set up emulators** and select RPCS3 or Vita3K.
2. Choose **Download system software**. The file comes from the official PlayStation server.
3. Choose **Install system software**. RPCS3 opens: confirm its question with a mouse or keyboard, and close it when it is done. Vita3K installs the file in the background, and OrbisPro shows the progress.
4. For the PS Vita, repeat both steps with the font package.

## PS Vita games

The first start copies a game into Vita3K, so it takes longer. Game folders need the file `work.bin` in `sce_sys\package`. It contains the license of the game.

## PS3 disc images

Images of PS3 discs are often encrypted. RPCS3 then needs the key of the disc. This is a small file with the same name as the image and the ending `.dkey` or `.key`.

OrbisPro finds the key in one of these places:

- next to the image
- in a folder next to the image or next to its folder, for example `PS3\Keys` for `PS3\Images\Game.iso`
- in `System\Emulators\rpcs3\data\redump`

Decrypted images and extracted games need no key.

## PS4 and PS5 packages

1. Select a `.pkg` file in the file browser. OrbisPro shows its content and how well the game runs in the emulators.
2. Choose **Install**. The game appears in the library when the installation is done.

Install the game first, then its updates and add-ons.

SharpEmu installs the PS5 packages. After that, the games also run in KytyPS5.

Packages from the PlayStation Store are encrypted for one console, and no PC can open them. OrbisPro says so before the installation.

## Settings of the emulators

**Settings > Emulators** lists the settings of each emulator, so you can change them with a gamepad. OrbisPro writes them into the original files of the emulator and only changes the line of the setting. Close the emulator before you change its settings, because it stores its own values when it closes.

New settings start in the language of OrbisPro if the console knows it. An emulator without settings creates them when you open it once. For controllers and other special windows, choose the first entry of the list, for example **Open RPCS3**. This opens the emulator itself.

Mednafen has no window for settings. It asks for the buttons of a gamepad when you press Alt+Shift+1 in a running game.
