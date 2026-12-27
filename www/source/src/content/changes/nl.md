<!-- source: 407a2b54 -->
# Update v0.5.0

- OrbisPro is opnieuw geschreven in C# en heeft de [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) nodig.
- .NET Framework 3.5 en de DirectX End-User Runtime zijn niet meer nodig.
- Instellingen, bibliotheek, mappen, games en emulators van versie 0.4.1 blijven werken.
- Het updateprogramma installeert de .NET Desktop Runtime zelf. Zo werk je bij: [Installatie](docs/installation.md#update-from-version-041-or-older)

# Nieuw
- PlayStation 5-games met KytyPS5 en SharpEmu. Installeert pakketten en start gamemappen en images met de extensie .zar en .exfat
- Downloadt en installeert 14 emulators van hun officiële bronnen en werkt ze bij wanneer jij dat wilt. Opgeslagen data en BIOS-bestanden blijven behouden
- Een voorkeursemulator voor elke console en, als je wilt, een andere voor één game
- Toont hoe goed PS4- en PS5-games in elke emulator werken
- Toont een melding als een emulator vanwege een fout stopt en vertelt hoe je een andere emulator kiest
- 18 talen: Arabisch, Chinees (vereenvoudigd, traditioneel), Nederlands, Engels, Frans, Duits, Hebreeuws, Italiaans, Japans, Koreaans, Pools, Portugees (Brazilië, Portugal), Russisch, Spaans (Spanje, Latijns-Amerika) en Turks (#14)
- Pagina's van rechts naar links in het Arabisch en Hebreeuws
- Controllers van PlayStation 4 en 5, Nintendo Switch en Steam werken direct, ook via Bluetooth. DS4Windows is niet meer nodig
- Controllers van de PlayStation 3 met het stuurprogramma DsHidMini, sommige modellen ook zonder
- Maximaal acht controllers tegelijk
- Linker joystick, rechter joystick en automatische herhaling als je een toets ingedrukt houdt
- De toetspictogrammen volgen het apparaat dat je gebruikt
- Volledige bediening met de muis, en met Enter, Esc, spatiebalk en F2 op het toetsenbord
- Elke pagina past bij elke resolutie, beeldverhouding en schaal van Windows
- Xbox-games met xemu, Xbox 360-games met Xenia (#14) en Dreamcast-games met Flycast
- Herkent disks van GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox en Xbox 360 (#13). Bij [Disks](docs/discs.md) staat welke vanuit een pc-station starten
- Kopieert disks die een emulator niet vanuit het station kan lezen
- Installeert de systeemsoftware van de PS Vita op de achtergrond en toont de voortgang
- Back-ups: toont de consolegames in de map “Games” en in je eigen mappen
- Menu op het beginscherm: meldingen, downloads, instellingen en een aan/uit-menu met slaapstand, opnieuw opstarten en uitschakelen
- Schermtoetsenbord voor alle tekstvelden, ook in de webbrowser, met de letters van alle talen
- Webbrowser: aanwijzer voor de linker joystick, startpagina, zoomen, downloads in de lijst met downloads
- Mediaspeler: volume, audiosporen, ondertiteling, snelheid, beeldverhouding, muziek
- Afbeeldingsviewer: zoomen, volgende en vorige afbeelding
- Galerie voor de mappen met afbeeldingen en video's
- Updates worden in OrbisPro zelf geïnstalleerd. Elk bestand wordt gecontroleerd, en na een fout of stroomuitval komt de oude versie terug
- Nieuw updateprogramma (OrbisProUpdate.exe): één bestand dat geen .NET nodig heeft, onderbroken downloads voortzet, ongebruikte bestanden van oudere versies verwijdert en OrbisPro repareert
- Logboeken in “System\Logs”

# Voltooid
- Beginscherm: “Informatie” en “De-installeren” in het optiemenu
- Instellingen: update, video, volume van meldingen (nu het systeemvolume), internettest, verbindingsstatus, downloadmap, leesinterval van alle vier de controllers
- Emulatorinstellingen van RPCS3, Mednafen en Fusion. De instellingen van alle emulators worden nu uit hun echte bestanden gelezen en daarin opgeslagen
- Bestandsbeheer: verplaatsen, nieuwe map, hele mappen kopiëren, voortgang en annuleren
- Downloads: voortgang, annuleren, verdergaan na een verbroken verbinding

# Opgelost
- Crash na het instellen en bij elke start op pc's zonder Wi-Fi (#10, #12)
- Het instellen kon op de laatste pagina niet worden voltooid (#11)
- Applicaties konden niet worden toegevoegd, en verwijderde applicaties kwamen terug (#15)
- Crash bij elke start nadat “AutoScaling” was geselecteerd
- Een game verlaten en later verderspelen werkte nooit
- De console van disk-images werd nooit herkend
- OrbisPro reageerde na sommige acties niet meer, bijvoorbeeld als een game niet kon worden gestart
- Crash bij games die intussen niet meer waren geïnstalleerd
- Crash zonder internetverbinding, zonder Bluetooth-adapter en als een map niet kon worden geopend
- Het zoeken naar games stopte op sommige pc's nooit en gebruikte al het geheugen
- De batterijmeter toonde altijd “kritiek”
- Instellingen die nooit werden opgeslagen: leesinterval, toetsindeling, meldingen
- In de instellingen van PCSX2, PPSSPP en Vita3K werden verkeerde sleutels geschreven
- Kopieeracties meldden na fouten “voltooid” en konden niet worden geannuleerd
- Als je één venster sloot, werd het hele programma met alle vensters gesloten
- Updates vervingen de lijst met applicaties door de oorspronkelijke lijst
- De PKG-installatie meldde na fouten dat alles was gelukt en maakte items dubbel aan
- Wi-Fi-wachtwoorden werden als leesbare tekst opgeslagen. Nu bewaart Windows ze
- Als je de verbinding met een Wi-Fi-netwerk verbrak, werd het opgeslagen wachtwoord verwijderd
- Bluetooth-controllers en Bluetooth-headsets konden niet worden verbonden
- De PS1-emulator werd meteen gesloten op pc's waarop die nog nooit was geopend
- Kega Fusion toonde in volledig scherm alleen een zwart beeld op recente Windows-versies
- Kega Fusion verloor alle opgeslagen data, omdat in de instellingen een map van een andere pc stond
- Sommige emulators konden geen games met speciale tekens in de naam openen
- Wijzigingen in emulatorinstellingen gingen verloren als de emulator nog was geopend

# Interne wijzigingen
- De teksten van de emulatorinstellingen hebben eigen resourcebestanden
- Overstap van VB.NET naar C# en van .NET 9 naar .NET 11
- Eén venster met pagina's vervangt 25 vensters
- Alle teksten staan in resourcebestanden, alle emulatorinstellingen in JSON-bestanden
- Je kunt het project bouwen zonder de bestanden die in de repository ontbraken
- Vervangen pakketten:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Bluetooth-functies van Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools en orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> eigen code
- Bijgewerkte pakketten:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
