<!-- source: 80309e4b -->
# Disks

Plaats een gamedisk, en OrbisPro toont die aan het begin van het beginscherm met titel en console. Selecteer de disk om de game te starten. Met de opties van de disk kun je die uitwerpen.

| Console | Zo werkt het | Nodig |
|---|---|---|
| PlayStation | Start vanuit het station in ePSXe | BIOS-bestand |
| PlayStation 2 | Start vanuit het station in PCSX2 | BIOS-bestand |
| PlayStation 3 | Start vanuit het station in RPCS3 | Een Blu-ray-station dat PS3-disks kan lezen, en de sleutel van de disk in `System\Emulators\rpcs3\data\redump` |
| Mega CD | Start vanuit het station in Kega Fusion | BIOS-bestanden |
| PC Engine CD | OrbisPro kopieert de disk naar je pc en voegt de game toe aan de bibliotheek. Alleen het oude Mednafen 0.9 start de disk vanuit het station | `syscard3.pce` |
| Saturn | OrbisPro kopieert de disk naar je pc en voegt de game toe aan de bibliotheek | Mednafen 1.21 of nieuwer, BIOS-bestand |
| Dreamcast | Alleen cd-r's starten vanuit het station in Flycast | Niets |

Zie [Emulators](emulators.md) voor de BIOS-bestanden.

## Wat pc-stations niet kunnen lezen

- **Dreamcast (GD-ROM):** een pc-station leest alleen het kleine binnenste deel van een originele disk. De game staat in het buitenste deel. Gebruik een disk-image.
- **GameCube en Wii:** pc-stations lezen deze disks niet. Gebruik een disk-image.
- **Xbox en Xbox 360:** pc-stations vinden de game op deze disks niet. Gebruik een disk-image.

## Een disk kopiëren

Voor disks van de Saturn en de PC Engine opent OrbisPro de pagina **Disk kopiëren**.

1. Bevestig het kopiëren. De kopie komt in de map van de console in `Games`.
2. Wacht tot het kopiëren klaar is. Het gaat door op de achtergrond als je de pagina verlaat.
3. Start de game vanuit de bibliotheek. Je hebt de disk niet meer nodig.

Bij een disk met krassen kan het kopiëren stoppen. Maak de disk schoon en probeer het opnieuw.
