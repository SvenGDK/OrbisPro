<!-- source: 8244e37b -->
# Emulators

OrbisPro start consolegames met andere programma's: emulators. OrbisPro kan ze installeren, bijwerken en hun instellingen wijzigen.

## Emulators installeren en bijwerken

![Emulators gereedmaken](images/emulators.jpg)

1. Open **Instellingen > Emulators > Emulators gereedmaken**. De pagina toont alle emulators en wat er ontbreekt.
2. Selecteer een emulator en kies **Installeren**. OrbisPro downloadt de nieuwste versie van de officiële bron, controleert de download en zet de emulator in de juiste map.
3. Druk op vierkant (X op Xbox-controllers, S op het toetsenbord) om naar updates te zoeken. Selecteer een emulator met een nieuwere versie om die te installeren, of kies **Alle updates installeren** in het optiemenu.

Bij een update blijven je instellingen, opgeslagen data en BIOS-bestanden behouden. Alleen PCSX2 1.6, Mednafen 0.9 en de oorspronkelijke versie van Xenia beginnen na hun update met nieuwe instellingen. OrbisPro meldt dit vooraf. Als er iets misgaat, komt de oude versie terug. OrbisPro installeert updates alleen als jij dat wilt.

Start je een game waarvan de emulator ontbreekt? Dan biedt OrbisPro aan om de emulator te installeren.

Je kunt een emulator ook zelf naar de juiste map kopiëren.

## Ondersteunde consoles

| Console | Emulator | Map in `System\Emulators` | Bestandstypen |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Met **Starten met** ook pbp en cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, en chd vanaf versie 1.7 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, gamemappen |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (installeert de game), gamemappen |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Gamemappen, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (installeert PS5-games), gamemappen, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, gamemappen |
| PS Vita | Vita3K | `vita3k` | vpk, gamemappen |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 of nieuwer | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (images van de volledige disk en XISO-images) |
| Xbox 360 | Xenia Canary of Xenia | `Xenia` | iso, xex, zar en gedownloade games, die geen bestandsextensie hebben |

Xenia kan bij de allereerste start een melding tonen. Beantwoord die één keer met een muis of toetsenbord.

## Meerdere emulators voor één console

PS5-games werken in KytyPS5 en in SharpEmu, PS4-games in shadPS4 en in SharpEmu. Zonder keuze gebruikt OrbisPro SharpEmu voor PS5-games en shadPS4 voor PS4-games. Als je beide hebt geïnstalleerd, kun je kiezen:

- **Voor alle games van een console:** open **Instellingen > Emulators > Voorkeursemulators** en kies er een.
- **Voor één game:** open de opties van de game en kies **Emulator kiezen**.

Met **Informatie** in de opties van een game zie je hoe goed de game in elke emulator werkt, voor zover de makers van de emulators resultaten hebben gepubliceerd.

## PlayStation 5

De emulators voor de PS5 zijn nog jong. Sommige games zijn speelbaar, andere komen niet verder dan het menu of starten nog niet. Heeft een game problemen, probeer dan de andere emulator en installeer af en toe een nieuwe versie.

Beide emulators hebben een videokaart met Vulkan 1.3 en een recent stuurprogramma nodig. Een BIOS-bestand en systeemsoftware zijn niet nodig.

- Kopieer uitgepakte games naar `Games\PS5`, of voeg hun map toe bij **Bibliotheek > Back-ups**. Een gamemap bevat het bestand `eboot.bin`.
- Games in een `.zar`-bestand starten in beide emulators, `.exfat`-images starten in SharpEmu.
- Houd in SharpEmu L1, R1 en R3 ingedrukt om het menu te openen.
- Druk in KytyPS5 op F2 om de framerate te tonen, en op F11 om het volledige scherm te verlaten.
- KytyPS5 heeft voor elke game 13 GB vrij geheugen nodig.

## BIOS-bestanden

Sommige emulators hebben het BIOS van de console nodig. OrbisPro levert deze bestanden niet. Kopieer ze van je eigen console naar de map van de emulator.

| Console | Map in `System\Emulators` | Bestand |
|---|---|---|
| PlayStation | `ePSXe\bios` | Bijvoorbeeld `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | Het bestand van 4 MB of meer, bijvoorbeeld `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japan), `mpr-17933.bin` (andere regio's) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` en `xbox_hdd.qcow2` |
| Mega CD | Maakt niet uit | Open Kega Fusion en selecteer de bestanden onder **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Systeemmodules, nodig voor sommige games |

OrbisPro vindt de BIOS-bestanden van PlayStation, PlayStation 2 en Xbox zelf. Ontbreekt er een bestand, dan toont OrbisPro een melding met de juiste map. Het bestand `xbox_hdd.qcow2` is een lege harde schijf voor de Xbox. Je kunt het [bij xemu](https://xemu.app/docs/required-files/) downloaden.

## Systeemsoftware voor PS3 en PS Vita

1. Open **Instellingen > Emulators > Emulators gereedmaken** en selecteer RPCS3 of Vita3K.
2. Kies **Systeemsoftware downloaden**. Het bestand komt van de officiële PlayStation-server.
3. Kies **Systeemsoftware installeren**. RPCS3 wordt geopend: bevestig de vraag met een muis of toetsenbord en sluit RPCS3 als het klaar is. Vita3K installeert het bestand op de achtergrond, en OrbisPro toont de voortgang.
4. Herhaal voor de PS Vita beide stappen met het lettertypepakket.

## PS Vita-games

Bij de eerste start wordt een game naar Vita3K gekopieerd. Het starten duurt dan langer. Gamemappen hebben het bestand `work.bin` in `sce_sys\package` nodig. Daarin staat de licentie van de game.

## PS3-disk-images

Images van PS3-disks zijn vaak versleuteld. RPCS3 heeft dan de sleutel van de disk nodig. Dat is een klein bestand met dezelfde naam als de image en de extensie `.dkey` of `.key`.

OrbisPro vindt de sleutel op een van deze plaatsen:

- naast de image
- in een map naast de image of naast de map van de image, bijvoorbeeld `PS3\Keys` voor `PS3\Images\Game.iso`
- in `System\Emulators\rpcs3\data\redump`

Ontsleutelde images en uitgepakte games hebben geen sleutel nodig.

## PS4- en PS5-pakketten

1. Selecteer een `.pkg`-bestand in Bestandsbeheer. OrbisPro toont de inhoud en hoe goed de game in de emulators werkt.
2. Kies **Installeren**. De game verschijnt in de bibliotheek als de installatie klaar is.

Installeer eerst de game en daarna de updates en add-ons.

SharpEmu installeert de PS5-pakketten. Daarna werken de games ook in KytyPS5.

Pakketten uit de PlayStation Store zijn versleuteld voor één console, en geen enkele pc kan ze openen. OrbisPro meldt dit vóór de installatie.

## Instellingen van de emulators

Bij **Instellingen > Emulators** staan de instellingen van elke emulator, zodat je ze met een controller kunt wijzigen. OrbisPro schrijft ze in de originele bestanden van de emulator en verandert alleen de regel van de instelling. Sluit de emulator voordat je de instellingen wijzigt, want bij het sluiten slaat de emulator zijn eigen waarden op.

Nieuwe instellingen starten in de taal van OrbisPro, als de console die taal kent. Heeft een emulator nog geen instellingen? Open de emulator dan één keer, zodat die ze aanmaakt. Voor controllers en andere speciale vensters kies je het eerste item van de lijst, bijvoorbeeld **RPCS3 openen**. Daarmee open je de emulator zelf.

Mednafen heeft geen instellingenvenster. Het vraagt om de toetsen van een controller als je tijdens een game op Alt+Shift+1 drukt.
