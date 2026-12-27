# Folders and files

OrbisPro keeps everything in its own folder.

| Folder or file | Content |
|---|---|
| `OrbisPro.exe` and other files | The program |
| `Apps\AppsList.json` | Your applications |
| `Games\GamesList.json` | Your games |
| `Games\PS1`, `Games\PS2` and others | Place for your disc images and ROMs |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Pictures of games. Covers from the internet are in `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Settings of OrbisPro |
| `System\Folders.json` | Your folders on the Home screen |
| `System\Emulators` | Emulators with their settings, BIOS files and save files |
| `System\Backgrounds` | Animated backgrounds |
| `System\Downloads` | Downloads, unless you chose another folder |
| `System\Emulators\Versions.json` | Versions of the emulators that OrbisPro installed |
| `System\Cache` | Lists of game titles, pictures of games, links to games with special characters in their names, and unfinished updates. You can delete it while OrbisPro is closed |
| `System\WebView2` | Cookies and other data of the web browser |
| `System\Logs` | Log files |

## Backup

To save your setup, copy these files while OrbisPro is closed:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

For save files and BIOS files, also copy `System\Emulators`.

## Move OrbisPro

Close OrbisPro and move the whole folder. Entries in the library contain the full path of a game. If your games are inside of the moved folder, add them again.

## Damaged files

If OrbisPro cannot read one of its lists, it starts with an empty one and keeps the old file with the ending `.damaged`. You can repair this file with a text editor and rename it back.
