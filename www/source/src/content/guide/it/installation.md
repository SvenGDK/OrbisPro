<!-- source: d223ef57 -->
# Installazione

## Che cosa ti serve

| | Minimo | Consigliato |
|---|---|---|
| Sistema | Windows 10 versione 1809 o Windows 11, a 64 bit | Windows 11 a 64 bit |
| Processore | 4 core con AVX | Almeno 6 core con AVX2 |
| Scheda grafica | OpenGL 4.3 | Vulkan 1.3 |
| Memoria | 8 GB | 16 GB |
| Schermo | 1280x720 | 1920x1080 o superiore |

Il processore e la scheda grafica contano per gli emulatori. I giochi PS5 richiedono un PC veloce con Vulkan 1.3. OrbisPro da solo funziona anche su PC più lenti.

Installa prima questo programma:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Questi componenti servono solo in alcuni casi:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) per il browser web. Windows 11 e la maggior parte dei PC con Windows 10 lo hanno già.
- Media Feature Pack per gli sfondi animati nelle edizioni “N” di Windows. Lo trovi nelle impostazioni di Windows, tra le funzionalità facoltative.
- Il [font SST](https://font.download/font/sst), se vuoi il font della PS4. OrbisPro lo usa appena è installato in Windows.

## Installare OrbisPro

1. Apri l'[ultima versione](https://github.com/SvenGDK/OrbisPro/releases/latest) e scarica tutti i file il cui nome inizia con `OrbisPro`.
2. Mettili nella stessa cartella e apri il file `.exe`. Il file estrae OrbisPro.
3. Sposta la cartella estratta su un'unità con spazio sufficiente, ad esempio in `D:\OrbisPro`. Evita le cartelle di OneDrive e quelle temporanee, perché lì RPCS3 non si avvia.
4. Apri `OrbisPro.exe`.

Windows chiede l'autorizzazione a ogni avvio. OrbisPro richiede i diritti di amministratore per cercare i giochi in tutte le cartelle e per avviare ogni programma.

Continua con il [primo avvio](first-start.md). Gli emulatori per le tue console vengono dopo: OrbisPro [li installa per te](emulators.md#install-and-update-emulators).

## Aggiornare dalla versione 0.4.1 o precedente

Apri **OrbisPro Update** nella schermata principale. OrbisPro scarica il programma di aggiornamento, lo avvia e si chiude. Il programma di aggiornamento lavora poi senza fare domande:

1. Il programma scarica la nuova versione e la verifica.
2. Se sul tuo PC manca .NET Desktop Runtime 11 di Microsoft, lo installa.
3. Sostituisce i file del programma e riavvia OrbisPro.

Se la ricerca degli aggiornamenti non funziona, scarica [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), copialo nella cartella che contiene `OrbisPro.exe` e avvialo da lì.

Impostazioni, Raccolta, giochi, emulatori e salvataggi restano come sono. Il programma di aggiornamento rimuove i file del programma che non servono più a OrbisPro. Se qualcosa va storto, ripristina la vecchia versione, anche dopo un'interruzione di corrente.

## Aggiornamenti successivi

Apri **Aggiornamento OrbisPro** nella schermata principale, oppure **Impostazioni > Sistema > Cerca aggiornamenti**. OrbisPro scarica la nuova versione, la verifica, sostituisce i propri file e si riavvia. Puoi annullare il download in qualsiasi momento.

## Riparare OrbisPro

OrbisPro non si avvia perché alcuni file mancano o sono danneggiati? Avvia `OrbisProUpdate.exe` nella cartella di OrbisPro e scegli **Installa di nuovo**. Se il file non c'è, [scaricalo](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) e copialo nella cartella. Le impostazioni e i giochi vengono mantenuti.

Se un aggiornamento è stato interrotto, ad esempio perché il PC si è spento, avvia OrbisPro o `OrbisProUpdate.exe`. Entrambi ripristinano la versione precedente all'aggiornamento.

## Rimuovere OrbisPro

Elimina la cartella di OrbisPro. Contiene tutto ciò che OrbisPro salva, compresi gli emulatori e i loro salvataggi.

Tre emulatori salvano dati anche in altri posti:

| Emulatore | Posizione |
|---|---|
| ePSXe | Chiave di registro `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 e versioni successive | `Documents\PCSX2`, se PCSX2 non è in modalità portatile |
| Vita3K | `%APPDATA%\Vita3K`, se Vita3K non è in modalità portatile |
