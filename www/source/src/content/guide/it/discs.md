<!-- source: 80309e4b -->
# Dischi

Inserisci un disco di gioco e OrbisPro lo mostra all'inizio della schermata principale, con il titolo e la console. Selezionalo per avviare il gioco. Dalle opzioni del disco puoi espellerlo.

| Console | Come funziona | Che cosa serve |
|---|---|---|
| PlayStation | Si avvia dall'unità in ePSXe | File BIOS |
| PlayStation 2 | Si avvia dall'unità in PCSX2 | File BIOS |
| PlayStation 3 | Si avvia dall'unità in RPCS3 | Un'unità Blu-ray in grado di leggere i dischi PS3 e la chiave del disco in `System\Emulators\rpcs3\data\redump` |
| Mega CD | Si avvia dall'unità in Kega Fusion | File BIOS |
| PC Engine CD | OrbisPro copia il disco sul PC e aggiunge il gioco alla Raccolta. Solo il vecchio Mednafen 0.9 lo avvia dall'unità | `syscard3.pce` |
| Saturn | OrbisPro copia il disco sul PC e aggiunge il gioco alla Raccolta | Mednafen 1.21 o successivo, file BIOS |
| Dreamcast | Solo i dischi CD-R si avviano dall'unità in Flycast | Niente |

Per i file BIOS vedi [Emulatori](emulators.md).

## Che cosa non leggono le unità dei PC

- **Dreamcast (GD-ROM):** un'unità del PC legge solo la piccola parte interna di un disco originale. Il gioco si trova nella parte esterna. Usa un'immagine disco.
- **GameCube e Wii:** le unità dei PC non leggono questi dischi. Usa un'immagine disco.
- **Xbox e Xbox 360:** le unità dei PC non trovano il gioco su questi dischi. Usa un'immagine disco.

## Copiare un disco

Per i dischi Saturn e PC Engine, OrbisPro apre la pagina **Copia disco**.

1. Conferma la copia. Finisce nella cartella della console in `Games`.
2. Attendi che la copia sia completa. Continua in background quando lasci la pagina.
3. Avvia il gioco dalla Raccolta. Il disco non serve più.

I dischi graffiati possono interrompere la copia. Pulisci il disco e riprova.
