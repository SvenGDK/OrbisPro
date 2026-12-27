<!-- source: 7019ce54 -->
# Biblioteka i pliki

## Biblioteka

**Biblioteka** na ekranie głównym ma dwie części:

| Część | Zawartość |
|---|---|
| Biblioteka | Wszystko, co dodasz: gry na PC, aplikacje i gry konsolowe |
| Kopie gier | Gry konsolowe, które OrbisPro znajduje w Twoich folderach z kopiami gier |

### Dodawanie gier na PC i aplikacji

1. Otwórz bibliotekę i naciśnij Options.
2. Wybierz **Wyszukaj gry** lub **Wyszukaj aplikacje**.
3. Zaznacz, co chcesz dodać, i potwierdź.

OrbisPro znajduje gry z platform Steam, Epic Games, GOG, Ubisoft Connect i Xbox. Na wybranych dyskach przeszukuje też foldery `Games`, `Program Files` i `Program Files (x86)`.

Jeśli brakuje gry, otwórz przeglądarkę plików, wybierz jej plik `.exe`, naciśnij Options i wybierz **Dodaj do biblioteki**.

### Dodawanie gier konsolowych

1. Skopiuj obrazy płyt, ROM-y lub rozpakowane gry do folderu `Games` w OrbisPro. Każda konsola ma w nim swój folder.
2. Otwórz **Biblioteka > Kopie gier**. OrbisPro odczytuje pliki i pokazuje tytuł i konsolę.
3. Naciśnij trójkąt (Y na kontrolerach Xbox, A na klawiaturze), aby dodać grę do biblioteki i na ekran główny.

Gry mogą też pozostać w innych miejscach. Naciśnij Options na liście kopii gier i wybierz **Dodaj folder z kopiami gier**.

Kopię gry możesz też uruchomić bezpośrednio, bez dodawania jej do biblioteki. Polecenie **Uruchom za pomocą** w jej opcjach używa innego emulatora tylko do tego jednego uruchomienia.

Jeśli masz zainstalowane kilka emulatorów, które obsługują grę, otwórz jej opcje w bibliotece i użyj pozycji **Wybierz emulator**. Zobacz [Kilka emulatorów dla jednej konsoli](emulators.md#several-emulators-for-one-console).

OrbisPro rozpoznaje konsolę po zawartości pliku, więc gra na PS2 i gra na GameCube mogą mieć to samo rozszerzenie `.iso`. Jeśli zawartość nie jest jednoznaczna, OrbisPro pyta o konsolę. W grach z kilkoma plikami użyj pliku `.cue`, `.gdi` lub `.m3u`.

### Okładki i tła

- Gry na PC: OrbisPro zawiera obrazy do wielu gier. Inne gry pokazują ikonę swojego programu.
- Gry na PS1 i PS2: OrbisPro pobiera okładkę z internetu.
- Gry na PS3, PS4, PS5, PSP i PS Vita w folderach: obrazy pochodzą z gry.

Możesz dodać własne obrazy. Nadaj im nazwę programu lub tytuł gry:

| Obraz | Folder | Nazwa pliku dla `MyGame.exe` |
|---|---|---|
| Ikona | `Assets\GameIcons` | `MyGame_icon.jpg` lub `MyGame_icon.png` |
| Tło | `Assets\GameBackgrounds` | `MyGame_BG.jpg` lub `MyGame_BG.png` |

Naciśnij F1 (L1 i R1 jednocześnie) na ekranie głównym, aby wczytać nowe obrazy.

## Przeglądarka plików

![Przeglądarka plików](images/file-browser.jpg)

Dyski i folder OrbisPro są po lewej stronie. Naciśnij „w lewo”, aby wybrać inny dysk.

Przycisk wyboru otwiera plik w odpowiedniej części OrbisPro:

| Plik | Co się dzieje |
|---|---|
| Program (`.exe`) | Uruchamia się |
| Obraz płyty, ROM lub folder gry | Uruchamia się w odpowiednim emulatorze |
| Pakiet PS4 lub PS5 (`.pkg`) | Otwiera się [instalator pakietów](emulators.md#ps4-and-ps5-packages) |
| Film lub muzyka | Otwiera się [odtwarzacz multimedialny](media-and-web.md#media-player) |
| Obraz | Otwiera się [przeglądarka obrazów](media-and-web.md#picture-viewer) |

Menu opcji oferuje więcej:

- **Uruchom za pomocą**: wybierasz emulator na to jedno uruchomienie.
- **Dodaj do biblioteki**, **Dodaj jako aplikację** i **Dodaj wszystkie gry z tego folderu**.
- **Kopiuj** i **Przenieś**: wybierz jeden lub kilka elementów, otwórz folder docelowy i wybierz **Wklej**. Jeśli nazwa już istnieje, OrbisPro pyta, czy zachować oba pliki, czy zastąpić stary.
- **Usuń**: po pytaniu przenosi element do Kosza.
- **Nowy folder** i **Informacje**.
- **Otwórz w systemie Windows**: używa programu, który Windows przypisał do pliku.

Elementy o tej samej nazwie z różnych folderów dostają numer, więc nic nie ginie. Kopiowanie trwa dalej w tle, gdy opuścisz stronę. Znajdziesz je na ekranie głównym w pozycji **Pobieranie**.
