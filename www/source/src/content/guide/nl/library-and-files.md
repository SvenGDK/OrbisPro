<!-- source: 7019ce54 -->
# Bibliotheek en bestanden

## Bibliotheek

**Bibliotheek** op het beginscherm bestaat uit twee delen:

| Deel | Inhoud |
|---|---|
| Bibliotheek | Alles wat je hebt toegevoegd: pc-games, applicaties en consolegames |
| Back-ups | Consolegames die OrbisPro in je back-upmappen vindt |

### Pc-games en applicaties toevoegen

1. Open de bibliotheek en druk op Options.
2. Kies **Naar games zoeken** of **Naar applicaties zoeken**.
3. Selecteer wat je wilt en bevestig je keuze.

OrbisPro vindt games van Steam, Epic Games, GOG, Ubisoft Connect en Xbox. Op de stations die je selecteert, zoekt het ook in de mappen `Games`, `Program Files` en `Program Files (x86)`.

Ontbreekt er een game? Open Bestandsbeheer, selecteer het `.exe`-bestand van de game, druk op Options en kies **Toevoegen aan bibliotheek**.

### Consolegames toevoegen

1. Kopieer je disk-images, ROM's of uitgepakte games naar de map `Games` van OrbisPro. Daarin staat een map voor elke console.
2. Open **Bibliotheek > Back-ups**. OrbisPro leest de bestanden en toont titel en console.
3. Druk op driehoek (Y op Xbox-controllers, A op het toetsenbord) om een game aan de bibliotheek en het beginscherm toe te voegen.

Je games mogen ook op andere plaatsen staan. Druk in de lijst met back-ups op Options en kies **Back-upmap toevoegen**.

Je kunt een back-up ook meteen starten, zonder die toe te voegen. **Starten met** in de opties gebruikt voor deze ene keer een andere emulator.

Heb je meerdere emulators geïnstalleerd die een game kunnen spelen? Open dan in de bibliotheek de opties van de game en kies **Emulator kiezen**. Zie [Meerdere emulators voor één console](emulators.md#several-emulators-for-one-console).

OrbisPro leest de inhoud van een bestand om de console te vinden. Een PS2-game en een GameCube-game mogen dus allebei op `.iso` eindigen. Is de inhoud onduidelijk, dan vraagt OrbisPro het aan jou. Gebruik bij games met meerdere bestanden het `.cue`-, `.gdi`- of `.m3u`-bestand.

### Covers en achtergronden

- Pc-games: OrbisPro bevat afbeeldingen voor veel games. Andere games tonen het pictogram van hun programma.
- PS1- en PS2-games: OrbisPro downloadt de cover van internet.
- PS3-, PS4-, PS5-, PSP- en PS Vita-games in mappen: de afbeeldingen komen uit de game.

Je kunt je eigen afbeeldingen toevoegen. Geef ze de naam van het programma of de titel van de game:

| Afbeelding | Map | Bestandsnaam voor `MyGame.exe` |
|---|---|---|
| Pictogram | `Assets\GameIcons` | `MyGame_icon.jpg` of `MyGame_icon.png` |
| Achtergrond | `Assets\GameBackgrounds` | `MyGame_BG.jpg` of `MyGame_BG.png` |

Druk op het beginscherm op F1 (L1 en R1 samen) om nieuwe afbeeldingen te laden.

## Bestandsbeheer

![Bestandsbeheer](images/file-browser.jpg)

De stations en de OrbisPro-map staan links. Druk op links om een andere te kiezen.

Met Selecteren open je een bestand in het juiste onderdeel van OrbisPro:

| Bestand | Wat er gebeurt |
|---|---|
| Programma (`.exe`) | Het programma start |
| Disk-image, ROM of gamemap | De game start in de juiste emulator |
| PS4- of PS5-pakket (`.pkg`) | De [PKG-installatie](emulators.md#ps4-and-ps5-packages) wordt geopend |
| Video of muziek | De [mediaspeler](media-and-web.md#media-player) wordt geopend |
| Afbeelding | De [afbeeldingsviewer](media-and-web.md#picture-viewer) wordt geopend |

Het optiemenu biedt meer:

- **Starten met**: kies de emulator voor alleen deze keer.
- **Toevoegen aan bibliotheek**, **Toevoegen aan applicaties** en **Alle games in deze map toevoegen**.
- **Kopiëren** en **Verplaatsen**: selecteer een of meer items, open de doelmap en kies **Plakken**. Bestaat een naam al, dan vraagt OrbisPro of je beide bestanden wilt behouden of het oude wilt vervangen.
- **Verwijderen**: verplaatst het item naar de Prullenbak. OrbisPro vraagt het je eerst.
- **Nieuwe map** en **Informatie**.
- **Openen in Windows**: gebruikt het programma dat Windows aan het bestand heeft gekoppeld.

Items met dezelfde naam uit verschillende mappen krijgen een nummer, zodat er niets verloren gaat. Kopieeracties gaan door op de achtergrond als je de pagina verlaat. Je vindt ze bij **Downloads** op het beginscherm.
