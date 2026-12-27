<!-- source: b08b7c34 -->
# Risoluzione dei problemi

## File di log

OrbisPro scrive i problemi in `System\Logs`. C'è un file per ogni giorno e `Update.log` per il programma di aggiornamento. Allega il file quando [segnali un problema](https://github.com/SvenGDK/OrbisPro/issues). Contiene nomi di giochi e cartelle del tuo PC, quindi controllalo prima di pubblicarlo.

## Avvio

| Problema | Soluzione |
|---|---|
| Windows segnala che manca .NET | Installa [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Non succede nulla | OrbisPro non si può aprire due volte. Cercalo nella barra delle applicazioni. Se non reagisce, termina `OrbisPro.exe` in Gestione attività |
| OrbisPro non si avvia dopo un aggiornamento, o mancano dei file | Avvia `OrbisProUpdate.exe` nella cartella di OrbisPro e scegli **Installa di nuovo**. Vedi [Riparare OrbisPro](installation.md#repair-orbispro) |
| Windows chiede l'autorizzazione a ogni avvio | OrbisPro richiede i diritti di amministratore per cercare in tutte le cartelle e per avviare ogni programma |
| Lo sfondo resta scuro | Le edizioni “N” di Windows richiedono Media Feature Pack. In alternativa, scegli un'immagine come sfondo |

## Controller

| Problema | Soluzione |
|---|---|
| Ogni tasto funziona due volte | Chiudi DS4Windows e i programmi simili. OrbisPro non ne ha bisogno |
| Il controller non reagisce | Apri **Impostazioni > Impostazioni controller > Verifica controller**. Se non appare lì, collegalo con un cavo |
| Un controller PS3 non reagisce | Richiede il driver DsHidMini. Vedi [Comandi](controls.md#special-controllers) |
| Un nuovo controller Bluetooth non si può associare | Tieni premuti SHARE (Crea) e il tasto PS finché la luce non lampeggia velocemente e tieni il controller vicino al PC. Se OrbisPro segnala che Windows è occupato, disattiva e riattiva il Bluetooth, oppure riavvia il PC |
| Un controller Bluetooth associato non si connette | Premi il suo tasto PS o Xbox. La connessione deve partire dal controller |
| I simboli non corrispondono al controller | Scegli un altro layout in **Impostazioni > Impostazioni controller > Icone dei tasti** |
| Il controller funziona in OrbisPro, ma non in un gioco | Configuralo nell'emulatore: apri **Impostazioni > Emulatori**, seleziona l'emulatore, poi la prima voce, ad esempio **Apri RPCS3** |

## Giochi

| Problema | Soluzione |
|---|---|
| Appare il messaggio “Chiusura subito dopo l'avvio” | L'emulatore ha trovato un problema. Apri l'emulatore stesso e avvia lì il gioco per vedere il suo messaggio |
| Appare il messaggio “... si è chiuso a causa di un errore” | L'emulatore non conosce qualcosa di cui il gioco ha bisogno, oppure ha trovato un problema. Cerca un aggiornamento dell'emulatore o scegline un altro nelle opzioni del gioco |
| OrbisPro ti chiede di rinominare un file | Alcuni emulatori più vecchi riconoscono solo i caratteri della lingua di Windows. Rinomina il file `.cue`, ad esempio in `Game.cue`, ma non cambiare i nomi dei file accanto |
| Un gioco PS5 non si avvia o mostra errori | Installa l'altro emulatore o il suo aggiornamento in **Impostazioni > Emulatori > Configura emulatori**. Poi sceglilo nelle opzioni del gioco |
| Manca un file BIOS | Copialo nella cartella indicata dal messaggio. Vedi [Emulatori](emulators.md#bios-files) |
| L'immagine di un disco PS3 non si avvia | Le immagini criptate richiedono una chiave. Vedi [Emulatori](emulators.md#ps3-disc-images) |
| RPCS3 segnala che non deve essere eseguito da una posizione temporanea | Sposta la cartella di OrbisPro fuori dalle cartelle temporanee e da quelle di OneDrive |
| Un gioco per PC non viene trovato | Aggiungi il suo file `.exe` in Gestione file: premi Opzioni e scegli **Aggiungi alla Raccolta** |
| Un backup non è nell'elenco | Apri **Raccolta > Backup**, premi Opzioni e aggiungi la sua cartella. Gli archivi come `.zip` e `.7z` vanno prima estratti |
| Con il tasto PS o Xbox non riesci a lasciare il gioco | Alcuni giochi con una protezione propria bloccano tutti gli altri programmi. Chiudi il gioco dal suo menu |
| Un gioco perde la connessione online dopo una pausa | Si ferma del tutto mentre sei nella schermata principale. Avvialo di nuovo |

## Rete

| Problema | Soluzione |
|---|---|
| L'elenco delle reti Wi-Fi è vuoto | Windows 11 le mostra solo ai programmi che possono usare la posizione. Nelle impostazioni di Windows, in **Privacy e sicurezza > Posizione**, attiva **Servizi di posizione** e **Consenti alle app desktop di accedere alla tua posizione** |
| Una rete Wi-Fi non si può usare | Alle reti con un nome utente o un certificato devi connetterti una volta dalle impostazioni di Windows. Poi può farlo anche OrbisPro |
| Un emulatore non si può scaricare | GitHub risponde solo a 60 richieste all'ora. Riprova più tardi, oppure scarica l'emulatore dal suo sito web e copialo nella sua cartella |
| In Gestione file mancano le unità di rete | Ai programmi con diritti di amministratore Windows nasconde le unità di rete connesse. Copia i file su un'unità locale |

## Ricominciare con nuove impostazioni

Chiudi OrbisPro e rinomina `System\Settings.ini`. Al prossimo avvio OrbisPro apre la configurazione. La tua Raccolta resta.
