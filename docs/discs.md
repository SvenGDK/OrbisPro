# Discs

Insert a game disc, and OrbisPro shows it at the beginning of the Home screen with its title and console. Select it to start the game. You can eject the disc in its options.

| Console | How it works | Needs |
|---|---|---|
| PlayStation | Starts from the drive in ePSXe | BIOS file |
| PlayStation 2 | Starts from the drive in PCSX2 | BIOS file |
| PlayStation 3 | Starts from the drive in RPCS3 | A Blu-ray drive that can read PS3 discs, and the key of the disc in `System\Emulators\rpcs3\data\redump` |
| Mega CD | Starts from the drive in Kega Fusion | BIOS files |
| PC Engine CD | OrbisPro copies the disc to your PC and adds the game to the library. Only the old Mednafen 0.9 starts it from the drive | `syscard3.pce` |
| Saturn | OrbisPro copies the disc to your PC and adds the game to the library | Mednafen 1.21 or later, BIOS file |
| Dreamcast | Only CD-R discs start from the drive in Flycast | Nothing |

See [Emulators](emulators.md) for the BIOS files.

## What PC drives cannot read

- **Dreamcast (GD-ROM):** a PC drive only reads the small inner part of an original disc. The game is in the outer part. Use a disc image.
- **GameCube and Wii:** PC drives do not read these discs. Use a disc image.
- **Xbox and Xbox 360:** PC drives do not find the game on these discs. Use a disc image.

## Copy a disc

For Saturn and PC Engine discs, OrbisPro opens the page **Copy disc**.

1. Confirm the copy. It goes into the folder of the console in `Games`.
2. Wait until the copy is complete. It continues in the background when you leave the page.
3. Start the game from the library. You do not need the disc anymore.

Scratched discs may stop the copy. Clean the disc and try again.
