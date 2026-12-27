# Troubleshooting

## Log files

OrbisPro writes problems into `System\Logs`. There is one file for each day, and `Update.log` for the updater. Please attach the file when you [report a problem](https://github.com/SvenGDK/OrbisPro/issues). It contains names of games and folders of your PC, so check it before you publish it.

## Start

| Problem | Solution |
|---|---|
| Windows says that .NET is missing | Install the [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Nothing happens | OrbisPro cannot be opened twice. Look for it in the taskbar. If it does not react, end `OrbisPro.exe` in the Task Manager |
| OrbisPro does not start after an update, or files are missing | Start `OrbisProUpdate.exe` in the OrbisPro folder and choose **Install again**. See [Repair OrbisPro](installation.md#repair-orbispro) |
| Windows asks for permission at every start | OrbisPro needs administrator rights to search all folders and to start every program |
| The background stays dark | Windows "N" editions need the Media Feature Pack. Without it, choose a picture as background |

## Gamepad

| Problem | Solution |
|---|---|
| Every button works twice | Close DS4Windows and similar programs. OrbisPro does not need them |
| The gamepad does not react | Open **Settings > Gamepad settings > Test gamepad**. If it does not appear there, connect it by cable |
| A PS3 controller does not react | It needs the driver DsHidMini. See [Controls](controls.md#special-controllers) |
| A new Bluetooth gamepad cannot be paired | Hold Share (Create) and the PS button until the light flashes quickly, and keep the gamepad close to the PC. If OrbisPro says that Windows is busy, turn Bluetooth off and on again, or restart the PC |
| A paired Bluetooth gamepad does not connect | Press its PS or Xbox button. It has to start the connection itself |
| The symbols do not match the gamepad | Choose another layout under **Settings > Gamepad settings > Button pictures** |
| The gamepad works in OrbisPro, but not in a game | Set it up in the emulator: open **Settings > Emulators**, select the emulator, then its first entry, for example **Open RPCS3** |

## Games

| Problem | Solution |
|---|---|
| The message "Closed right after the start" appears | The emulator found a problem. Open the emulator itself and start the game there to see its message |
| The message "... stopped because of an error" appears | The emulator does not support something that the game needs, or found a problem. Search for an update of the emulator, or choose another one in the options of the game |
| OrbisPro asks you to rename a file | Some older emulators only understand the characters of your Windows language. Rename the `.cue` file, for example to `Game.cue`, but keep the names of the files next to it |
| A PS5 game does not start, or shows errors | Install the other emulator, or its update, under **Settings > Emulators > Set up emulators**. Then choose it in the options of the game |
| A BIOS file is missing | Copy it into the folder that the message shows. See [Emulators](emulators.md#bios-files) |
| A PS3 image does not start | Encrypted images need a key. See [Emulators](emulators.md#ps3-disc-images) |
| RPCS3 says that it should not run from a temporary location | Move the OrbisPro folder out of temporary and OneDrive folders |
| A PC game is not found | Add its `.exe` file in the file browser: press Options and choose **Add to library** |
| A backup is not in the list | Open **Library > Backups**, press Options and add its folder. Archives such as `.zip` and `.7z` must be extracted first |
| The PS or Xbox button does not leave the game | A few games with their own protection block all other programs. Close the game in its own menu |
| A game loses its online connection after a break | It stops completely while you are on the Home screen. Start it again |

## Network

| Problem | Solution |
|---|---|
| The list of Wi-Fi networks is empty | Windows 11 only shows them to programs that may use the location. In the Windows settings under **Privacy & security > Location**, turn on **Location services** and **Let desktop apps access your location** |
| A Wi-Fi network cannot be used | Networks with a user name or certificate need the Windows settings once. After that, OrbisPro can connect |
| An emulator cannot be downloaded | GitHub only answers 60 requests per hour. Try it again later, or download the emulator from its website and copy it into its folder |
| Network drives are missing in the file browser | Windows hides connected network drives from programs with administrator rights. Copy the files to a local drive |

## Start with new settings

Close OrbisPro and rename `System\Settings.ini`. OrbisPro then starts with the setup. Your library stays.
