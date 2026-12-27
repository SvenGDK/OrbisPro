<!-- source: 8244e37b -->
# Emulatory

OrbisPro uruchamia gry konsolowe za pomocą innych programów, czyli emulatorów. Może je instalować, aktualizować i zmieniać ich ustawienia.

## Instalowanie i aktualizowanie emulatorów

![Konfiguracja emulatorów](images/emulators.jpg)

1. Otwórz **Ustawienia > Emulatory > Skonfiguruj emulatory**. Strona pokazuje wszystkie emulatory i to, czego brakuje.
2. Wybierz emulator, a potem **Zainstaluj**. OrbisPro pobiera najnowszą wersję z oficjalnego źródła, sprawdza ją i umieszcza w jej folderze.
3. Naciśnij kwadrat (X na kontrolerach Xbox, S na klawiaturze), aby sprawdzić aktualizacje. Wybierz emulator z nowszą wersją, aby ją zainstalować, albo wybierz w menu opcji **Zainstaluj wszystkie aktualizacje**.

Aktualizacja zachowuje ustawienia, zapisy gier i pliki BIOS. Tylko PCSX2 1.6, Mednafen 0.9 i oryginalna wersja emulatora Xenia zaczynają po aktualizacji od nowych ustawień, a OrbisPro informuje o tym wcześniej. Jeśli coś się nie uda, wraca stara wersja. OrbisPro instaluje aktualizacje tylko wtedy, gdy tego chcesz.

Jeśli uruchomisz grę, a brakuje jej emulatora, OrbisPro proponuje jego instalację.

Możesz też samodzielnie skopiować emulator do jego folderu.

## Obsługiwane konsole

| Konsola | Emulator | Folder w `System\Emulators` | Typy plików |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Z opcją **Uruchom za pomocą** także pbp i cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, a od wersji 1.7 także chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, foldery gier |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (instaluje grę), foldery gier |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Foldery gier, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (instaluje gry na PS5), foldery gier, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, foldery gier |
| PS Vita | Vita3K | `vita3k` | vpk, foldery gier |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 lub nowszy | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (obrazy całej płyty i obrazy XISO) |
| Xbox 360 | Xenia Canary lub Xenia | `Xenia` | iso, xex, zar oraz pobrane gry, które nie mają rozszerzenia pliku |

Xenia może przy pierwszym uruchomieniu pokazać informację. Odpowiedz na nią jeden raz myszą lub klawiaturą.

## Kilka emulatorów dla jednej konsoli

Gry na PS5 działają w KytyPS5 i SharpEmu, a gry na PS4 w shadPS4 i SharpEmu. Jeśli nic nie wybierzesz, OrbisPro używa SharpEmu do gier na PS5 i shadPS4 do gier na PS4. Gdy masz zainstalowane oba emulatory, możesz wybrać:

- **Dla wszystkich gier na konsolę:** otwórz **Ustawienia > Emulatory > Preferowane emulatory** i wybierz jeden z nich.
- **Dla jednej gry:** otwórz opcje gry i użyj pozycji **Wybierz emulator**.

**Informacje** w opcjach gry pokazują, jak dobrze działa ona w każdym emulatorze, o ile twórcy emulatorów opublikowali wyniki.

## PlayStation 5

Emulatory PS5 są młode. Niektóre gry są grywalne, inne dochodzą tylko do menu albo jeszcze się nie uruchamiają. Jeśli gra sprawia problemy, wypróbuj drugi emulator i od czasu do czasu instaluj nowe wersje.

Oba emulatory wymagają karty graficznej z Vulkan 1.3 i aktualnego sterownika. Nie potrzebują pliku BIOS ani oprogramowania systemu.

- Skopiuj rozpakowane gry do `Games\PS5` albo dodaj ich folder w **Biblioteka > Kopie gier**. Folder gry zawiera plik `eboot.bin`.
- Gry w pliku `.zar` uruchamiają się w obu emulatorach, a obrazy `.exfat` w SharpEmu.
- Przytrzymaj L1, R1 i R3 w SharpEmu, aby otworzyć jego menu.
- Naciśnij F2 w KytyPS5, aby pokazać liczbę klatek na sekundę, a F11, aby wyjść z pełnego ekranu.
- KytyPS5 potrzebuje 13 GB wolnej pamięci dla każdej gry.

## Pliki BIOS

Niektóre emulatory potrzebują BIOS-u konsoli. OrbisPro nie udostępnia tych plików. Skopiuj je z własnej konsoli do folderu emulatora.

| Konsola | Folder w `System\Emulators` | Plik |
|---|---|---|
| PlayStation | `ePSXe\bios` | Na przykład `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | Plik o rozmiarze co najmniej 4 MB, np. `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japonia), `mpr-17933.bin` (inne regiony) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` i `xbox_hdd.qcow2` |
| Mega CD | Dowolny | Otwórz Kega Fusion i wybierz pliki w menu **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Moduły systemowe, potrzebne niektórym grom |

OrbisPro sam znajduje pliki BIOS do PlayStation, PlayStation 2 i Xbox. Jeśli brakuje pliku, pokazuje komunikat z właściwym folderem. Plik `xbox_hdd.qcow2` to pusty dysk twardy dla konsoli Xbox, który możesz pobrać [z witryny xemu](https://xemu.app/docs/required-files/).

## Oprogramowanie systemu PS3 i PS Vita

1. Otwórz **Ustawienia > Emulatory > Skonfiguruj emulatory** i wybierz RPCS3 lub Vita3K.
2. Wybierz **Pobierz oprogramowanie systemu**. Plik pochodzi z oficjalnego serwera PlayStation.
3. Wybierz **Zainstaluj oprogramowanie systemu**. Otwiera się RPCS3: potwierdź jego pytanie myszą lub klawiaturą i zamknij go po zakończeniu instalacji. Vita3K instaluje plik w tle, a OrbisPro pokazuje postęp.
4. W przypadku PS Vita powtórz oba kroki z pakietem czcionek.

## Gry na PS Vita

Pierwsze uruchomienie kopiuje grę do Vita3K, więc trwa dłużej. Foldery gier potrzebują pliku `work.bin` w `sce_sys\package`. Zawiera on licencję gry.

## Obrazy płyt PS3

Obrazy płyt PS3 są często zaszyfrowane. RPCS3 potrzebuje wtedy klucza płyty. To mały plik o tej samej nazwie co obraz i z rozszerzeniem `.dkey` lub `.key`.

OrbisPro znajduje klucz w jednym z tych miejsc:

- w folderze z obrazem
- w folderze obok obrazu lub obok jego folderu, np. `PS3\Keys` dla `PS3\Images\Game.iso`
- w `System\Emulators\rpcs3\data\redump`

Odszyfrowane obrazy i rozpakowane gry nie potrzebują klucza.

## Pakiety PS4 i PS5

1. Wybierz plik `.pkg` w przeglądarce plików. OrbisPro pokazuje jego zawartość i to, jak dobrze gra działa w emulatorach.
2. Wybierz **Zainstaluj**. Po zakończeniu instalacji gra pojawia się w bibliotece.

Najpierw zainstaluj grę, a potem jej aktualizacje i dodatki.

Pakiety PS5 instaluje SharpEmu. Potem gry działają też w KytyPS5.

Pakiety z PlayStation Store są zaszyfrowane dla jednej konsoli i żaden komputer nie może ich otworzyć. OrbisPro informuje o tym przed instalacją.

## Ustawienia emulatorów

**Ustawienia > Emulatory** zawiera ustawienia każdego emulatora, więc możesz je zmieniać kontrolerem. OrbisPro zapisuje je w oryginalnych plikach emulatora i zmienia tylko wiersz danego ustawienia. Zamknij emulator, zanim zmienisz jego ustawienia, bo przy zamykaniu zapisuje on własne wartości.

W nowych ustawieniach wybrany jest język OrbisPro, jeśli konsola go obsługuje. Emulator bez ustawień tworzy je, gdy otworzysz go jeden raz. Aby skonfigurować kontrolery lub otworzyć inne specjalne okna, wybierz pierwszą pozycję listy, np. **Otwórz emulator RPCS3**. Otwiera się wtedy sam emulator.

Mednafen nie ma okna ustawień. O przyciski kontrolera pyta, gdy w uruchomionej grze naciśniesz Alt+Shift+1.
