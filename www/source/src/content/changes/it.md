<!-- source: 407a2b54 -->
# Aggiornamento v0.5.0

- OrbisPro è stato riscritto in C# e richiede [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 e DirectX End-User Runtime non servono più.
- Impostazioni, Raccolta, cartelle, giochi ed emulatori della versione 0.4.1 continuano a funzionare.
- Il programma di aggiornamento installa da solo .NET Desktop Runtime. Come aggiornare: [Installazione](docs/installation.md#update-from-version-041-or-older)

# Novità
- Giochi PlayStation 5 con KytyPS5 e SharpEmu. Installa i pacchetti, avvia le cartelle di gioco e le immagini .zar e .exfat
- Scarica e installa 14 emulatori dalle fonti ufficiali e li aggiorna quando lo chiedi. Salvataggi e file BIOS vengono mantenuti
- Emulatore preferito per ogni console e, se vuoi, un altro per un singolo gioco
- Mostra la compatibilità dei giochi PS4 e PS5 con ogni emulatore
- Mostra un messaggio quando un emulatore si chiude a causa di un errore e indica come passare a un altro emulatore
- 18 lingue: arabo, cinese (semplificato, tradizionale), olandese, inglese, francese, tedesco, ebraico, italiano, giapponese, coreano, polacco, portoghese (Brasile, Portogallo), russo, spagnolo (Spagna, America Latina) e turco (#14)
- Pagine da destra a sinistra in arabo e in ebraico
- I controller di PlayStation 4 e 5, Nintendo Switch e Steam funzionano direttamente, anche tramite Bluetooth. DS4Windows non serve più
- Controller PlayStation 3 con il driver DsHidMini, alcuni modelli anche senza
- Fino a otto controller nello stesso momento
- Levetta sinistra, levetta destra e ripetizione automatica quando tieni premuto un tasto
- Le icone dei tasti seguono il dispositivo in uso
- Comandi completi con il mouse, oltre a Invio, Esc, Spazio e F2 sulla tastiera
- Ogni pagina si adatta alla risoluzione e alle proporzioni dello schermo e alla scala di Windows
- Giochi Xbox con xemu, giochi Xbox 360 con Xenia (#14) e giochi Dreamcast con Flycast
- Riconosce i dischi di GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox e Xbox 360 (#13). [Dischi](docs/discs.md) mostra quali si avviano da un'unità del PC
- Copia i dischi che un emulatore non può leggere dall'unità
- Installa in background il software di sistema della PS Vita e mostra l'avanzamento
- Backup: elenca i giochi per console nella cartella “Games” e nelle tue cartelle
- Menu della schermata principale: notifiche, download, impostazioni e un menu Spegnimento con sospensione, riavvio e spegnimento
- Tastiera su schermo per tutti i campi di testo, anche nel browser web, con le lettere di tutte le lingue
- Browser web: puntatore per la levetta sinistra, pagina iniziale, zoom, download nell'elenco dei download
- Lettore multimediale: volume, tracce audio, sottotitoli, velocità, proporzioni, musica
- Visualizzatore di immagini: zoom, immagine successiva e precedente
- Galleria per le cartelle delle immagini e dei video
- Gli aggiornamenti si installano direttamente in OrbisPro. Ogni file viene verificato e, dopo un errore o un'interruzione di corrente, ritorna la vecchia versione
- Nuovo programma di aggiornamento (OrbisProUpdate.exe): un solo file che non richiede .NET, riprende i download interrotti, rimuove i file inutilizzati delle versioni precedenti e ripara OrbisPro
- File di log in “System\Logs”

# Funzioni completate
- Schermata principale: “Informazioni” e “Disinstalla” nel menu delle opzioni
- Impostazioni: aggiornamento, video, volume delle notifiche (ora il volume di sistema), verifica della connessione Internet, stato della connessione, cartella dei download, intervallo di lettura di tutti e quattro i controller
- Impostazioni di RPCS3, Mednafen e Fusion. Le impostazioni di tutti gli emulatori ora vengono lette dai loro file reali e scritte lì
- Gestione file: sposta, nuova cartella, copia di cartelle intere, avanzamento e annullamento
- Download: avanzamento, annullamento, ripresa dopo una connessione interrotta

# Correzioni
- Crash dopo la configurazione e a ogni avvio sui PC senza Wi-Fi (#10, #12)
- La configurazione non si poteva completare nell'ultima pagina (#11)
- Le applicazioni non si potevano aggiungere e quelle rimosse ricomparivano (#15)
- Crash a ogni avvio dopo la selezione di “AutoScaling”
- Lasciare e riprendere un gioco non funzionava mai
- La console delle immagini disco non veniva mai riconosciuta
- OrbisPro non reagiva più dopo alcune azioni, ad esempio quando un gioco non si poteva avviare
- Crash con i giochi disinstallati nel frattempo
- Crash senza connessione Internet, senza scheda Bluetooth e quando non si poteva aprire una cartella
- Su alcuni PC la ricerca dei giochi non finiva mai e usava tutta la memoria
- L'indicatore della batteria mostrava sempre “critico”
- Impostazioni che non venivano mai salvate: intervallo di lettura, layout dei tasti, notifiche
- Nelle impostazioni di PCSX2, PPSSPP e Vita3K venivano scritte chiavi sbagliate
- Le copie segnalavano “completato” dopo gli errori e non si potevano annullare
- La chiusura di una finestra terminava l'intero programma con tutte le sue finestre
- Gli aggiornamenti sostituivano l'elenco delle applicazioni con quello originale
- L'installazione dei PKG segnalava un successo dopo gli errori e creava elementi doppi
- Le password Wi-Fi venivano salvate come testo leggibile. Ora le salva Windows
- La disconnessione da una rete Wi-Fi eliminava la password salvata
- I controller e gli auricolari Bluetooth non si potevano connettere
- L'emulatore PS1 si chiudeva subito sui PC in cui non era mai stato aperto prima
- Kega Fusion mostrava solo un'immagine nera a schermo intero nelle versioni attuali di Windows
- Kega Fusion perdeva tutti i salvataggi, perché le sue impostazioni contenevano una cartella di un altro PC
- Alcuni emulatori non potevano aprire i giochi con caratteri speciali nel nome
- Le modifiche alle impostazioni di un emulatore andavano perse quando l'emulatore era ancora aperto

# Modifiche interne
- I testi delle impostazioni degli emulatori hanno file di risorse propri
- Riscrittura da VB.NET a C#, da .NET 9 a .NET 11
- Una finestra con pagine sostituisce 25 finestre
- Tutti i testi sono in file di risorse, tutte le impostazioni degli emulatori in file JSON
- Il progetto si compila senza file che mancavano nel repository
- Pacchetti sostituiti:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> funzioni Bluetooth di Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools e orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> codice proprio
- Pacchetti aggiornati:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
