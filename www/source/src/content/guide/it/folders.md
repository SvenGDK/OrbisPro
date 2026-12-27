<!-- source: f5982af7 -->
# Cartelle e file

OrbisPro conserva tutto nella propria cartella.

| Cartella o file | Contenuto |
|---|---|
| `OrbisPro.exe` e altri file | Il programma |
| `Apps\AppsList.json` | Le tue applicazioni |
| `Games\GamesList.json` | I tuoi giochi |
| `Games\PS1`, `Games\PS2` e altre | Posto per le tue immagini disco e le tue ROM |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Immagini dei giochi. Le copertine scaricate da Internet sono in `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Impostazioni di OrbisPro |
| `System\Folders.json` | Le tue cartelle nella schermata principale |
| `System\Emulators` | Gli emulatori con le loro impostazioni, i file BIOS e i salvataggi |
| `System\Backgrounds` | Sfondi animati |
| `System\Downloads` | Download, se non hai scelto un'altra cartella |
| `System\Emulators\Versions.json` | Versioni degli emulatori installati da OrbisPro |
| `System\Cache` | Elenchi di titoli dei giochi, immagini dei giochi, collegamenti a giochi con caratteri speciali nel nome e aggiornamenti incompleti. Puoi eliminare la cartella quando OrbisPro è chiuso |
| `System\WebView2` | Cookie e altri dati del browser web |
| `System\Logs` | File di log |

## Backup

Per salvare la tua configurazione, copia questi file quando OrbisPro è chiuso:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Per i salvataggi e i file BIOS, copia anche `System\Emulators`.

## Spostare OrbisPro

Chiudi OrbisPro e sposta l'intera cartella. Gli elementi della Raccolta contengono il percorso completo di un gioco. Se i tuoi giochi si trovano nella cartella spostata, aggiungili di nuovo.

## File danneggiati

Se OrbisPro non riesce a leggere uno dei suoi elenchi, si avvia con un elenco vuoto e conserva il vecchio file con l'estensione `.damaged`. Puoi riparare questo file con un editor di testo e poi ridargli il nome originale.
