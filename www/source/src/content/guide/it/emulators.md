<!-- source: 8244e37b -->
# Emulatori

OrbisPro avvia i giochi per console con altri programmi, gli emulatori. Può installarli, aggiornarli e modificarne le impostazioni.

## Installare e aggiornare gli emulatori

![Configurazione degli emulatori](images/emulators.jpg)

1. Apri **Impostazioni > Emulatori > Configura emulatori**. La pagina elenca tutti gli emulatori e mostra che cosa manca.
2. Seleziona un emulatore e scegli **Installa**. OrbisPro scarica la versione più recente dalla fonte ufficiale, la verifica e la mette nella sua cartella.
3. Premi quadrato (X sui controller Xbox, S sulla tastiera) per cercare aggiornamenti. Seleziona un emulatore con una versione più recente per installarla, oppure scegli **Installa tutti gli aggiornamenti** nel menu delle opzioni.

Un aggiornamento mantiene impostazioni, salvataggi e file BIOS. Solo PCSX2 1.6, Mednafen 0.9 e la versione originale di Xenia ripartono con impostazioni nuove dopo l'aggiornamento, e OrbisPro lo segnala prima. Se qualcosa va storto, ritorna la vecchia versione. OrbisPro installa gli aggiornamenti solo quando lo chiedi.

Se avvii un gioco e manca il suo emulatore, OrbisPro propone di installarlo.

Puoi anche copiare tu stesso un emulatore nella sua cartella.

## Console supportate

| Console | Emulatore | Cartella in `System\Emulators` | Tipi di file |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Con **Avvia con** anche pbp e cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf e, dalla versione 1.7, chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, cartelle di gioco |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (installa il gioco), cartelle di gioco |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Cartelle di gioco, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (installa i giochi PS5), cartelle di gioco, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, cartelle di gioco |
| PS Vita | Vita3K | `vita3k` | vpk, cartelle di gioco |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 o successivo | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (immagini del disco completo e immagini XISO) |
| Xbox 360 | Xenia Canary o Xenia | `Xenia` | iso, xex, zar e i giochi scaricati, che non hanno estensione |

Al primissimo avvio Xenia può mostrare un avviso. Rispondi una volta con il mouse o la tastiera.

## Più emulatori per una console

I giochi PS5 funzionano in KytyPS5 e in SharpEmu, i giochi PS4 in shadPS4 e in SharpEmu. Se non scegli, OrbisPro usa SharpEmu per i giochi PS5 e shadPS4 per i giochi PS4. Se hai installato entrambi gli emulatori, puoi scegliere:

- **Per tutti i giochi di una console:** apri **Impostazioni > Emulatori > Emulatori preferiti** e scegline uno.
- **Per un solo gioco:** apri le opzioni del gioco e seleziona **Scegli emulatore**.

**Informazioni** nelle opzioni di un gioco mostra la sua compatibilità con ogni emulatore, se gli sviluppatori degli emulatori hanno pubblicato i risultati.

## PlayStation 5

Gli emulatori per la PS5 sono giovani. Alcuni giochi sono giocabili, altri arrivano solo al menu o non si avviano ancora. Se un gioco ha problemi, prova l'altro emulatore e di tanto in tanto installa le nuove versioni.

Entrambi gli emulatori richiedono una scheda grafica con Vulkan 1.3 e un driver aggiornato. Non servono né un file BIOS né il software di sistema.

- Copia i giochi estratti in `Games\PS5`, oppure aggiungi la loro cartella in **Raccolta > Backup**. Una cartella di gioco contiene il file `eboot.bin`.
- I giochi in un file `.zar` si avviano in entrambi gli emulatori, le immagini `.exfat` in SharpEmu.
- In SharpEmu tieni premuti L1, R1 e R3 per aprire il suo menu.
- In KytyPS5 premi F2 per mostrare il frame rate e F11 per uscire dallo schermo intero.
- KytyPS5 richiede 13 GB di memoria libera per ogni gioco.

## File BIOS

Alcuni emulatori richiedono il BIOS della console. OrbisPro non fornisce questi file. Copiali dalla tua console nella cartella dell'emulatore.

| Console | Cartella in `System\Emulators` | File |
|---|---|---|
| PlayStation | `ePSXe\bios` | Ad esempio `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | Il file da almeno 4 MB, ad esempio `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Giappone), `mpr-17933.bin` (altre regioni) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` e `xbox_hdd.qcow2` |
| Mega CD | Qualsiasi | Apri Kega Fusion e seleziona i file in **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Moduli di sistema, che servono ad alcuni giochi |

OrbisPro trova da solo i file BIOS di PlayStation, PlayStation 2 e Xbox. Se manca un file, mostra un messaggio con la cartella giusta. Il file `xbox_hdd.qcow2` è un disco rigido vuoto per la Xbox, che puoi scaricare [dal sito di xemu](https://xemu.app/docs/required-files/).

## Software di sistema per PS3 e PS Vita

1. Apri **Impostazioni > Emulatori > Configura emulatori** e seleziona RPCS3 o Vita3K.
2. Scegli **Scarica software di sistema**. Il file viene dal server ufficiale di PlayStation.
3. Scegli **Installa software di sistema**. RPCS3 si apre: conferma la richiesta con il mouse o la tastiera e chiudilo quando ha finito. Vita3K installa il file in background e OrbisPro mostra l'avanzamento.
4. Per la PS Vita, ripeti entrambi i passaggi con il pacchetto font.

## Giochi PS Vita

Al primo avvio il gioco viene copiato in Vita3K, quindi serve più tempo. Le cartelle di gioco richiedono il file `work.bin` in `sce_sys\package`. Contiene la licenza del gioco.

## Immagini dei dischi PS3

Le immagini dei dischi PS3 sono spesso criptate. In questo caso RPCS3 richiede la chiave del disco. È un piccolo file con lo stesso nome dell'immagine e l'estensione `.dkey` o `.key`.

OrbisPro trova la chiave in uno di questi posti:

- accanto all'immagine
- in una cartella vicina all'immagine o alla sua cartella, ad esempio `PS3\Keys` per `PS3\Images\Game.iso`
- in `System\Emulators\rpcs3\data\redump`

Le immagini decriptate e i giochi estratti non richiedono una chiave.

## Pacchetti PS4 e PS5

1. Seleziona un file `.pkg` in Gestione file. OrbisPro mostra il contenuto e la compatibilità del gioco con gli emulatori.
2. Scegli **Installa**. Al termine dell'installazione il gioco appare nella Raccolta.

Installa prima il gioco, poi i suoi aggiornamenti e i contenuti aggiuntivi.

SharpEmu installa i pacchetti PS5. Dopo l'installazione i giochi funzionano anche in KytyPS5.

I pacchetti del PlayStation Store sono criptati per una sola console e nessun PC può aprirli. OrbisPro lo segnala prima dell'installazione.

## Impostazioni degli emulatori

**Impostazioni > Emulatori** elenca le impostazioni di ogni emulatore, così puoi modificarle con un controller. OrbisPro le scrive nei file originali dell'emulatore e cambia solo la riga dell'impostazione. Chiudi l'emulatore prima di modificarne le impostazioni, perché quando si chiude salva i propri valori.

Le nuove impostazioni usano la lingua di OrbisPro, se la console la supporta. Un emulatore senza impostazioni le crea quando lo apri una volta. Per i controller e altre finestre speciali, scegli la prima voce dell'elenco, ad esempio **Apri RPCS3**. Si apre così l'emulatore stesso.

Mednafen non ha una finestra per le impostazioni. Chiede i tasti di un controller quando premi Alt+Maiusc+1 durante un gioco.
