# Library and files

## Library

**Library** on the Home screen has two parts:

| Part | Content |
|---|---|
| Library | Everything you added: PC games, applications and console games |
| Backups | Console games that OrbisPro finds in your backup folders |

### Add PC games and applications

1. Open the library and press Options.
2. Choose **Search for games** or **Search for applications**.
3. Select what you want and confirm.

OrbisPro finds games from Steam, Epic Games, GOG, Ubisoft Connect and Xbox. On the drives you select, it also searches the folders `Games`, `Program Files` and `Program Files (x86)`.

If a game is missing, open the file browser, select its `.exe` file, press Options and choose **Add to library**.

### Add console games

1. Copy your disc images, ROMs or extracted games into the `Games` folder of OrbisPro. It contains a folder for each console.
2. Open **Library > Backups**. OrbisPro reads the files and shows title and console.
3. Press Triangle (Y on Xbox controllers, A on the keyboard) to add a game to the library and the Home screen.

Your games can stay in other places. Press Options in the list of backups and choose **Add backup folder**.

You can also start a backup directly, without adding it. **Start with** in its options uses another emulator for this one start.

If you have installed several emulators that can play a game, open its options in the library and choose **Choose emulator**. See [Several emulators for one console](emulators.md#several-emulators-for-one-console).

OrbisPro reads the content of a file to find the console, so a PS2 game and a GameCube game may both end with `.iso`. If the content is unclear, OrbisPro asks you. For games with several files, use the `.cue`, `.gdi` or `.m3u` file.

### Covers and backgrounds

- PC games: OrbisPro contains pictures for many games. Other games show the icon of their program.
- PS1 and PS2 games: OrbisPro downloads the cover from the internet.
- PS3, PS4, PS5, PSP and PS Vita games in folders: the pictures come from the game.

You can add your own pictures. Name them after the program or the title of the game:

| Picture | Folder | File name for `MyGame.exe` |
|---|---|---|
| Icon | `Assets\GameIcons` | `MyGame_icon.jpg` or `MyGame_icon.png` |
| Background | `Assets\GameBackgrounds` | `MyGame_BG.jpg` or `MyGame_BG.png` |

Press F1 (L1 and R1 together) on the Home screen to load new pictures.

## File browser

![File browser](images/file-browser.jpg)

The drives and the OrbisPro folder are on the left. Press Left to choose another one.

Select opens a file with the matching part of OrbisPro:

| File | What happens |
|---|---|
| Program (`.exe`) | It starts |
| Disc image, ROM or game folder | It starts in the matching emulator |
| PS4 or PS5 package (`.pkg`) | The [package installer](emulators.md#ps4-and-ps5-packages) opens |
| Video or music | The [media player](media-and-web.md#media-player) opens |
| Picture | The [picture viewer](media-and-web.md#picture-viewer) opens |

The options menu offers more:

- **Start with**: choose the emulator for this one start.
- **Add to library**, **Add to applications** and **Add all games in this folder**.
- **Copy** and **Move**: select one or more entries, open the target folder and choose **Paste**. If a name exists already, OrbisPro asks whether to keep both files or to replace the old one.
- **Delete**: moves the entry to the Recycle Bin after a question.
- **New folder** and **Information**.
- **Open in Windows**: uses the program that Windows has assigned to the file.

Entries with the same name from different folders get a number, so nothing is lost. Copies continue in the background when you leave the page. Find them under **Downloads** on the Home screen.
