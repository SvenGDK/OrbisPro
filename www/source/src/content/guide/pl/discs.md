<!-- source: 80309e4b -->
# Płyty

Włóż płytę z grą, a OrbisPro pokaże ją z tytułem i konsolą na początku ekranu głównego. Wybierz ją, aby uruchomić grę. W opcjach płyty możesz ją wysunąć.

| Konsola | Jak to działa | Co jest potrzebne |
|---|---|---|
| PlayStation | Uruchamia się z napędu w ePSXe | Plik BIOS |
| PlayStation 2 | Uruchamia się z napędu w PCSX2 | Plik BIOS |
| PlayStation 3 | Uruchamia się z napędu w RPCS3 | Napęd Blu-ray, który czyta płyty PS3, i klucz płyty w `System\Emulators\rpcs3\data\redump` |
| Mega CD | Uruchamia się z napędu w Kega Fusion | Pliki BIOS |
| PC Engine CD | OrbisPro kopiuje płytę na komputer i dodaje grę do biblioteki. Tylko stary Mednafen 0.9 uruchamia ją z napędu | `syscard3.pce` |
| Saturn | OrbisPro kopiuje płytę na komputer i dodaje grę do biblioteki | Mednafen 1.21 lub nowszy, plik BIOS |
| Dreamcast | Z napędu uruchamiają się w Flycast tylko płyty CD-R | Nic |

Pliki BIOS opisuje strona [Emulatory](emulators.md).

## Czego nie odczytują napędy komputerowe

- **Dreamcast (GD-ROM):** napęd komputerowy odczytuje tylko małą, wewnętrzną część oryginalnej płyty. Gra jest w części zewnętrznej. Użyj obrazu płyty.
- **GameCube i Wii:** napędy komputerowe nie odczytują tych płyt. Użyj obrazu płyty.
- **Xbox i Xbox 360:** napędy komputerowe nie znajdują gry na tych płytach. Użyj obrazu płyty.

## Kopiowanie płyty

Dla płyt z konsol Saturn i PC Engine OrbisPro otwiera stronę **Kopiowanie płyty**.

1. Potwierdź kopiowanie. Kopia trafia do folderu konsoli w `Games`.
2. Poczekaj na koniec kopiowania. Trwa ono dalej w tle, gdy opuścisz stronę.
3. Uruchom grę z biblioteki. Płyta nie jest już potrzebna.

Porysowane płyty mogą przerwać kopiowanie. Wyczyść płytę i spróbuj ponownie.
