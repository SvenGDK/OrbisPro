<!-- source: f5982af7 -->
# Mappen en bestanden

OrbisPro bewaart alles in zijn eigen map.

| Map of bestand | Inhoud |
|---|---|
| `OrbisPro.exe` en andere bestanden | Het programma |
| `Apps\AppsList.json` | Je applicaties |
| `Games\GamesList.json` | Je games |
| `Games\PS1`, `Games\PS2` en andere | Plaats voor je disk-images en ROM's |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Afbeeldingen van games. Covers van internet staan in `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Instellingen van OrbisPro |
| `System\Folders.json` | Je mappen op het beginscherm |
| `System\Emulators` | Emulators met hun instellingen, BIOS-bestanden en opgeslagen data |
| `System\Backgrounds` | Bewegende achtergronden |
| `System\Downloads` | Downloads, tenzij je een andere map hebt gekozen |
| `System\Emulators\Versions.json` | Versies van de emulators die OrbisPro heeft geïnstalleerd |
| `System\Cache` | Lijsten met gametitels, afbeeldingen van games, koppelingen naar games met speciale tekens in hun naam en onvoltooide updates. Je kunt deze map verwijderen als OrbisPro is gesloten |
| `System\WebView2` | Cookies en andere gegevens van de webbrowser |
| `System\Logs` | Logboeken |

## Back-up

Wil je je configuratie bewaren? Kopieer deze bestanden terwijl OrbisPro is gesloten:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Kopieer voor opgeslagen data en BIOS-bestanden ook `System\Emulators`.

## OrbisPro verplaatsen

Sluit OrbisPro en verplaats de hele map. Items in de bibliotheek bevatten het volledige pad van een game. Staan je games in de verplaatste map, voeg ze dan opnieuw toe.

## Beschadigde bestanden

Als OrbisPro een van zijn lijsten niet kan lezen, begint het met een lege lijst en bewaart het oude bestand met de extensie `.damaged`. Je kunt dit bestand met een teksteditor repareren en daarna de oude naam teruggeven.
