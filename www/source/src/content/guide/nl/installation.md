<!-- source: d223ef57 -->
# Installatie

## Wat je nodig hebt

| | Minimaal | Aanbevolen |
|---|---|---|
| Systeem | Windows 10 versie 1809 of Windows 11, 64-bits | Windows 11, 64-bits |
| Processor | 4 kernen met AVX | 6 kernen of meer met AVX2 |
| Videokaart | OpenGL 4.3 | Vulkan 1.3 |
| Geheugen | 8 GB | 16 GB |
| Beeldscherm | 1280x720 | 1920x1080 of hoger |

De processor en de videokaart zijn belangrijk voor de emulators. PS5-games hebben een snelle pc met Vulkan 1.3 nodig. OrbisPro zelf werkt ook op tragere pc's.

Installeer eerst dit programma:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Deze onderdelen zijn alleen in sommige gevallen nodig:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) voor de webbrowser. Windows 11 en de meeste pc's met Windows 10 hebben dit al.
- Media Feature Pack voor bewegende achtergronden op de N-edities van Windows. Je vindt het in de Windows-instellingen bij de optionele functies.
- Het [lettertype SST](https://font.download/font/sst) als je het lettertype van de PS4 wilt. OrbisPro gebruikt het zodra het in Windows is geïnstalleerd.

## OrbisPro installeren

1. Open de [nieuwste versie](https://github.com/SvenGDK/OrbisPro/releases/latest) en download alle bestanden waarvan de naam met `OrbisPro` begint.
2. Zet ze in dezelfde map en open het `.exe`-bestand. Het pakt OrbisPro uit.
3. Verplaats de uitgepakte map naar een station met genoeg ruimte, bijvoorbeeld naar `D:\OrbisPro`. Vermijd OneDrive-mappen en tijdelijke mappen, omdat RPCS3 daar weigert te starten.
4. Open `OrbisPro.exe`.

Windows vraagt bij elke start om toestemming. OrbisPro heeft beheerdersrechten nodig om in alle mappen naar games te zoeken en elk programma te starten.

Ga verder met de [eerste start](first-start.md). De emulators voor je consoles komen later: OrbisPro [installeert ze voor je](emulators.md#install-and-update-emulators).

## Bijwerken vanaf versie 0.4.1 of ouder

Open **OrbisPro Update** op het beginscherm. OrbisPro downloadt het updateprogramma, start het en sluit zichzelf. Daarna werkt het updateprogramma zonder vragen:

1. Het downloadt de nieuwe versie en controleert die.
2. Het installeert de .NET Desktop Runtime 11 van Microsoft als die nog niet op je pc staat.
3. Het vervangt de programmabestanden en start OrbisPro opnieuw.

Werkt het zoeken naar updates in OrbisPro niet? Download dan [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), kopieer het naar de map met `OrbisPro.exe` en start het daar.

Je instellingen, bibliotheek, games, emulators en opgeslagen data blijven zoals ze zijn. Het updateprogramma verwijdert programmabestanden die OrbisPro niet meer nodig heeft. Als er iets misgaat, zet het de oude versie terug, ook na stroomuitval.

## Latere updates

Open **OrbisPro-update** op het beginscherm, of **Instellingen > Systeem > Naar updates zoeken**. OrbisPro downloadt de nieuwe versie, controleert die, vervangt zijn eigen bestanden en start opnieuw. Je kunt de download op elk moment annuleren.

## OrbisPro repareren

Wil OrbisPro niet starten omdat er bestanden ontbreken of beschadigd zijn? Start `OrbisProUpdate.exe` in de OrbisPro-map en kies **Opnieuw installeren**. Staat het bestand daar niet? [Download het](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) en kopieer het naar de map. Je instellingen en games blijven behouden.

Is een update onderbroken, bijvoorbeeld omdat de pc werd uitgeschakeld? Start OrbisPro of `OrbisProUpdate.exe`. Beide zetten de versie van vóór de update terug.

## OrbisPro verwijderen

Verwijder de OrbisPro-map. Daarin staat alles wat OrbisPro bewaart, ook de emulators en hun opgeslagen data.

Drie emulators bewaren ook gegevens op andere plaatsen:

| Emulator | Plaats |
|---|---|
| ePSXe | Registersleutel `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 en nieuwer | `Documents\PCSX2`, tenzij PCSX2 in de portable modus werkt |
| Vita3K | `%APPDATA%\Vita3K`, tenzij Vita3K in de portable modus werkt |
