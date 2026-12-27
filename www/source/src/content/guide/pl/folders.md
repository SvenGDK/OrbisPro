<!-- source: f5982af7 -->
# Foldery i pliki

OrbisPro przechowuje wszystko we własnym folderze.

| Folder lub plik | Zawartość |
|---|---|
| `OrbisPro.exe` i inne pliki | Program |
| `Apps\AppsList.json` | Twoje aplikacje |
| `Games\GamesList.json` | Twoje gry |
| `Games\PS1`, `Games\PS2` i inne | Miejsce na obrazy płyt i ROM-y |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Obrazy do gier. Okładki z internetu są w `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Ustawienia OrbisPro |
| `System\Folders.json` | Twoje foldery na ekranie głównym |
| `System\Emulators` | Emulatory z ustawieniami, plikami BIOS i zapisami gier |
| `System\Backgrounds` | Animowane tła |
| `System\Downloads` | Pobrane pliki, jeśli nie wybierzesz innego folderu |
| `System\Emulators\Versions.json` | Wersje emulatorów, które zainstalował OrbisPro |
| `System\Cache` | Listy tytułów gier, obrazy do gier, linki do gier ze znakami specjalnymi w nazwie i niedokończone aktualizacje. Możesz usunąć ten folder, gdy OrbisPro jest zamknięty |
| `System\WebView2` | Pliki cookie i inne dane przeglądarki internetowej |
| `System\Logs` | Dzienniki |

## Kopia zapasowa

Aby zachować swoją konfigurację, skopiuj te pliki, gdy OrbisPro jest zamknięty:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Aby zachować też zapisy gier i pliki BIOS, skopiuj `System\Emulators`.

## Przenoszenie OrbisPro

Zamknij OrbisPro i przenieś cały folder. Elementy biblioteki zawierają pełną ścieżkę gry. Jeśli Twoje gry są w przeniesionym folderze, dodaj je ponownie.

## Uszkodzone pliki

Jeśli OrbisPro nie może odczytać jednej ze swoich list, zaczyna od pustej listy i zachowuje stary plik z końcówką `.damaged`. Możesz naprawić ten plik w edytorze tekstu i przywrócić mu dawną nazwę.
