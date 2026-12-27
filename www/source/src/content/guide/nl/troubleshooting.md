<!-- source: b08b7c34 -->
# Problemen oplossen

## Logboeken

OrbisPro schrijft problemen in `System\Logs`. Er is één bestand voor elke dag, en `Update.log` voor het updateprogramma. Voeg het bestand toe als je [een probleem meldt](https://github.com/SvenGDK/OrbisPro/issues). Het bevat namen van games en mappen op je pc, dus controleer het voordat je het publiceert.

## Starten

| Probleem | Oplossing |
|---|---|
| Windows meldt dat .NET ontbreekt | Installeer de [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Er gebeurt niets | Je kunt OrbisPro niet twee keer openen. Kijk of het op de taakbalk staat. Reageert het niet, sluit `OrbisPro.exe` dan in Taakbeheer |
| OrbisPro start niet na een update, of er ontbreken bestanden | Start `OrbisProUpdate.exe` in de OrbisPro-map en kies **Opnieuw installeren**. Zie [OrbisPro repareren](installation.md#repair-orbispro) |
| Windows vraagt bij elke start om toestemming | OrbisPro heeft beheerdersrechten nodig om in alle mappen te zoeken en elk programma te starten |
| De achtergrond blijft donker | De N-edities van Windows hebben het Media Feature Pack nodig. Heb je dat niet, kies dan een afbeelding als achtergrond |

## Controller

| Probleem | Oplossing |
|---|---|
| Elke toets werkt twee keer | Sluit DS4Windows en vergelijkbare programma's. OrbisPro heeft ze niet nodig |
| De controller reageert niet | Open **Instellingen > Controllerinstellingen > Controller testen**. Verschijnt de controller daar niet, sluit hem dan met een kabel aan |
| Een PS3-controller reageert niet | Hiervoor is het stuurprogramma DsHidMini nodig. Zie [Bediening](controls.md#special-controllers) |
| Een nieuwe Bluetooth-controller kan niet worden gekoppeld | Houd Share (Create) en de PS-toets ingedrukt tot het licht snel knippert, en houd de controller dicht bij de pc. Meldt OrbisPro dat Windows nog bezig is, schakel Bluetooth dan uit en weer in, of start de pc opnieuw op |
| Een gekoppelde Bluetooth-controller maakt geen verbinding | Druk op de PS- of Xbox-toets. De controller moet de verbinding zelf starten |
| De symbolen passen niet bij de controller | Kies een andere indeling bij **Instellingen > Controllerinstellingen > Toetspictogrammen** |
| De controller werkt in OrbisPro, maar niet in een game | Stel hem in de emulator in: open **Instellingen > Emulators**, selecteer de emulator en daarna het eerste item, bijvoorbeeld **RPCS3 openen** |

## Games

| Probleem | Oplossing |
|---|---|
| De melding “Direct na het starten gesloten” verschijnt | De emulator heeft een probleem gevonden. Open de emulator zelf en start de game daar om de melding te zien |
| De melding “... is gestopt vanwege een fout” verschijnt | De emulator kent iets niet wat de game nodig heeft, of heeft een probleem gevonden. Zoek naar een update van de emulator, of kies in de opties van de game een andere |
| OrbisPro vraagt je om een bestand een andere naam te geven | Sommige oudere emulators begrijpen alleen de tekens van je Windows-taal. Wijzig de naam van het `.cue`-bestand, bijvoorbeeld in `Game.cue`, maar laat de namen van de bestanden ernaast zoals ze zijn |
| Een PS5-game start niet of vertoont fouten | Installeer de andere emulator, of de update ervan, bij **Instellingen > Emulators > Emulators gereedmaken**. Kies die emulator daarna in de opties van de game |
| Een BIOS-bestand ontbreekt | Kopieer het naar de map die in de melding staat. Zie [Emulators](emulators.md#bios-files) |
| Een PS3-image start niet | Versleutelde images hebben een sleutel nodig. Zie [Emulators](emulators.md#ps3-disc-images) |
| RPCS3 meldt dat het niet vanaf een tijdelijke locatie moet worden gestart | Verplaats de OrbisPro-map. Deze mag niet in een tijdelijke map of een OneDrive-map staan |
| Een pc-game wordt niet gevonden | Voeg het `.exe`-bestand toe in Bestandsbeheer: druk op Options en kies **Toevoegen aan bibliotheek** |
| Een back-up staat niet in de lijst | Open **Bibliotheek > Back-ups**, druk op Options en voeg de map toe. Archieven zoals `.zip` en `.7z` moet je eerst uitpakken |
| Met de PS- of Xbox-toets kun je de game niet verlaten | Een paar games met een eigen beveiliging blokkeren alle andere programma's. Sluit de game in het menu van de game |
| Een game verliest na een pauze de onlineverbinding | De game staat volledig stil terwijl je op het beginscherm bent. Start de game opnieuw |

## Netwerk

| Probleem | Oplossing |
|---|---|
| De lijst met Wi-Fi-netwerken is leeg | Windows 11 toont ze alleen aan programma's die de locatie mogen gebruiken. Schakel in de Windows-instellingen bij **Privacy en beveiliging > Locatie** de opties **Locatieservices** en **Bureaublad-apps toegang geven tot uw locatie** in |
| Een Wi-Fi-netwerk kan niet worden gebruikt | Bij netwerken met een gebruikersnaam of certificaat maak je één keer verbinding via de Windows-instellingen. Daarna kan OrbisPro ook verbinding maken |
| Een emulator kan niet worden gedownload | GitHub beantwoordt maar 60 aanvragen per uur. Probeer het later opnieuw, of download de emulator van de website en kopieer die naar de juiste map |
| Netwerkstations ontbreken in Bestandsbeheer | Windows verbergt verbonden netwerkstations voor programma's met beheerdersrechten. Kopieer de bestanden naar een lokaal station |

## Beginnen met nieuwe instellingen

Sluit OrbisPro en geef `System\Settings.ini` een andere naam. Daarna begin je weer met de eerste start. Je bibliotheek blijft behouden.
