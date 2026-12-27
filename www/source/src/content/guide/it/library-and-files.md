<!-- source: 7019ce54 -->
# Raccolta e file

## Raccolta

**Raccolta** nella schermata principale ha due parti:

| Parte | Contenuto |
|---|---|
| Raccolta | Tutto ciò che hai aggiunto: giochi per PC, applicazioni e giochi per console |
| Backup | I giochi per console che OrbisPro trova nelle tue cartelle di backup |

### Aggiungere giochi per PC e applicazioni

1. Apri la Raccolta e premi Opzioni.
2. Scegli **Cerca giochi** o **Cerca applicazioni**.
3. Seleziona ciò che vuoi e conferma.

OrbisPro trova i giochi di Steam, Epic Games, GOG, Ubisoft Connect e Xbox. Sulle unità che selezioni cerca anche nelle cartelle `Games`, `Program Files` e `Program Files (x86)`.

Se manca un gioco, apri Gestione file, seleziona il suo file `.exe`, premi Opzioni e scegli **Aggiungi alla Raccolta**.

### Aggiungere giochi per console

1. Copia le tue immagini disco, le ROM o i giochi estratti nella cartella `Games` di OrbisPro. Contiene una cartella per ogni console.
2. Apri **Raccolta > Backup**. OrbisPro legge i file e mostra titolo e console.
3. Premi triangolo (Y sui controller Xbox, A sulla tastiera) per aggiungere un gioco alla Raccolta e alla schermata principale.

I tuoi giochi possono restare anche in altri posti. Premi Opzioni nell'elenco dei backup e scegli **Aggiungi cartella di backup**.

Puoi anche avviare un backup direttamente, senza aggiungerlo. **Avvia con**, nelle sue opzioni, usa un altro emulatore solo per quell'avvio.

Se hai installato più emulatori che possono avviare un gioco, apri le sue opzioni nella Raccolta e seleziona **Scegli emulatore**. Vedi [Più emulatori per una console](emulators.md#several-emulators-for-one-console).

OrbisPro legge il contenuto di un file per riconoscere la console, quindi un gioco PS2 e uno GameCube possono avere entrambi l'estensione `.iso`. Se il contenuto non è chiaro, OrbisPro te lo chiede. Con i giochi composti da più file, usa il file `.cue`, `.gdi` o `.m3u`.

### Copertine e sfondi

- Giochi per PC: OrbisPro contiene immagini per molti giochi. Gli altri giochi mostrano l'icona del loro programma.
- Giochi PS1 e PS2: OrbisPro scarica la copertina da Internet.
- Giochi PS3, PS4, PS5, PSP e PS Vita in cartelle: le immagini vengono dal gioco.

Puoi aggiungere le tue immagini. Dai loro il nome del programma o il titolo del gioco:

| Immagine | Cartella | Nome del file per `MyGame.exe` |
|---|---|---|
| Icona | `Assets\GameIcons` | `MyGame_icon.jpg` o `MyGame_icon.png` |
| Sfondo | `Assets\GameBackgrounds` | `MyGame_BG.jpg` o `MyGame_BG.png` |

Premi F1 (L1 e R1 insieme) nella schermata principale per caricare le nuove immagini.

## Gestione file

![Gestione file](images/file-browser.jpg)

Le unità e la cartella di OrbisPro sono a sinistra. Premi Sinistra per scegliere un'altra unità.

Seleziona un file per aprirlo con la parte adatta di OrbisPro:

| File | Che cosa succede |
|---|---|
| Programma (`.exe`) | Si avvia |
| Immagine disco, ROM o cartella di gioco | Si avvia nell'emulatore adatto |
| Pacchetto PS4 o PS5 (`.pkg`) | Si apre l'[installazione dei pacchetti](emulators.md#ps4-and-ps5-packages) |
| Video o musica | Si apre il [lettore multimediale](media-and-web.md#media-player) |
| Immagine | Si apre il [visualizzatore di immagini](media-and-web.md#picture-viewer) |

Il menu delle opzioni offre altre funzioni:

- **Avvia con**: scegli l'emulatore solo per questo avvio.
- **Aggiungi alla Raccolta**, **Aggiungi alle applicazioni** e **Aggiungi tutti i giochi della cartella**.
- **Copia** e **Sposta**: seleziona uno o più elementi, apri la cartella di destinazione e scegli **Incolla**. Se un nome esiste già, OrbisPro chiede se mantenere entrambi i file o sostituire quello vecchio.
- **Elimina**: chiede conferma e sposta l'elemento nel Cestino.
- **Nuova cartella** e **Informazioni**.
- **Apri in Windows**: usa il programma che Windows ha associato al file.

Gli elementi con lo stesso nome che vengono da cartelle diverse ricevono un numero, così non si perde nulla. Le copie continuano in background quando lasci la pagina. Le trovi in **Download** nella schermata principale.
