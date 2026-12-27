<!-- source: 5fdb34b8 -->
# Compilare dal codice sorgente

## Strumenti

- Windows 10 versione 1809 o successiva, a 64 bit
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Facoltativo: Visual Studio 2026 con il carico di lavoro **Sviluppo per desktop .NET**
- Solo per il programma di aggiornamento finito: il carico di lavoro **Sviluppo per desktop con C++**

## Compilare

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Il programma si trova in `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

Il repository non contiene gli sfondi, le immagini dei giochi e gli emulatori. Per provare una build con i file di un'installazione esistente, imposta la variabile di ambiente `ORBISPRO_DATA` sulla sua cartella:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Progetti

| Progetto | Contenuto |
|---|---|
| `OrbisPro` | L'applicazione (C#, WPF) |
| `OrbisProUpdate` | Il programma di aggiornamento per le versioni fino alla 0.4.1 e per le riparazioni (C#, un solo file che funziona senza .NET) |
| `LibOrbisPkg` | Libreria per i pacchetti PS4 di [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Date e nomi non dipendono più dalla lingua di Windows |

## Programma di aggiornamento

Questo comando crea il file `OrbisProUpdate.exe` finito:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro e il programma di aggiornamento condividono il codice in `OrbisPro\Updates`. Entrambi confrontano la propria versione con `LatestBuild.txt` nella cartella principale del repository e installano il file `Update.zip` che si trova accanto.

## Struttura dell'applicazione

| Cartella | Contenuto |
|---|---|
| `Shell` | La finestra, le sue pagine, le finestre di dialogo, l'inserimento di testo e i messaggi |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Le pagine |
| `Controls`, `Themes` | Controlli e stili comuni |
| `Input` | Controller e icone dei tasti |
| `Emulators` | Una classe per ogni emulatore: cartelle, tipi di file, riga di comando, controlli del BIOS e la fonte della sua versione più recente |
| `Updates` | Scarica, verifica e installa le nuove versioni. Fa parte anche del programma di aggiornamento |
| `Services` | Tutto ciò che non ha un'interfaccia: Raccolta, immagini disco, ricerca dei giochi, sessioni, rete, audio |
| `Tasks` | Download, copie e installazioni in background |
| `Config` | Editor per INI, TOML, YAML, JSON e altri file di impostazioni |
| `Localization` | Testi in tutte le lingue, font e direzione di scrittura |
| `Typing` | Tasti della tastiera su schermo e le regole per coreano, giapponese e cinese |

Alcune regole che mantengono semplice il codice:

- C'è una sola finestra. Ogni pagina deriva da `OrbisPage` e riceve i suoi tasti tramite `OnButton`. Tastiera, mouse e controller arrivano tutti come `PadButton`.
- Le operazioni lente vengono eseguite in background. Quelle che durano più di qualche secondo derivano da `BackgroundTask`.
- I testi vanno in `Localization`, non nel codice.
- Gli avvisi valgono come errori.

## Aggiungere una lingua

`xx` sta per il codice della lingua, ad esempio `fr` o `pt-BR`.

1. Copia `OrbisPro\Localization\Strings.resx` in `Strings.xx.resx` e traduci i valori. Mantieni i segnaposto come `{0}`.
2. Copia `OrbisPro\Localization\Options.resx` in `Options.xx.resx`. Contiene i testi delle impostazioni degli emulatori. Il testo inglese è la chiave. Una parola dopo `|` spiega solo la chiave, quindi non inserirla nella traduzione.
3. Copia `OrbisProUpdate\Texts\en.txt` in `xx.txt` e traduci i testi del programma di aggiornamento.
4. Aggiungi il codice a `LanguageCodes.cs`, il nome della lingua all'elenco `Languages` in `Loc.cs` e il codice a `SatelliteResourceLanguages` in `OrbisPro.csproj`.
5. Aggiungi i tasti della tastiera su schermo a `Typing\KeyboardLayout.cs` e il numero che le console usano per la lingua a `Emulators\ConsoleLanguage.cs`.

Dove manca un testo viene usato l'inglese. Le lingue che vanno da destra a sinistra non richiedono altro: la finestra specchia da sola le sue pagine.

## Modificare le impostazioni degli emulatori

Le pagine per le impostazioni degli emulatori vengono dai file JSON in `Settings\Definitions`. Ogni voce indica la sezione e la chiave nel file di impostazioni dell'emulatore:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

I testi sono in inglese. Le loro traduzioni si trovano nei file `Options` nella cartella `Localization`.

| Tipo | Significato |
|---|---|
| `bool` | Attivato o disattivato |
| `choice` | Un elenco di valori in `choices` |
| `number` | Un numero con `min`, `max` e `step` |
| `text` | Testo libero |
| `files` | Uno dei file in `folder` che corrispondono a `pattern` |
| `folder` | Una cartella scelta dall'utente |

## Aggiungere un emulatore

1. Deriva una classe da `Emulator` nella cartella `Emulators`. Indica la cartella, il programma, le console, i tipi di file e la fonte dei download, e crea la riga di comando.
2. Aggiungila a `EmulatorCatalog`.
3. Per le sue impostazioni, aggiungi un file a `Settings\Definitions` e una voce in `EmulatorSettings.cs`.
