<!-- source: d223ef57 -->
# Instalacja

## Wymagania

| | Minimalne | Zalecane |
|---|---|---|
| System | Windows 10 w wersji 1809 lub Windows 11, 64-bit | Windows 11, 64-bit |
| Procesor | 4 rdzenie z AVX | Co najmniej 6 rdzeni z AVX2 |
| Karta graficzna | OpenGL 4.3 | Vulkan 1.3 |
| Pamięć RAM | 8 GB | 16 GB |
| Ekran | 1280x720 | 1920x1080 lub więcej |

Procesor i karta graficzna są ważne dla emulatorów. Gry na PS5 wymagają szybkiego komputera z Vulkan 1.3. Sam OrbisPro działa też na wolniejszych komputerach.

Najpierw zainstaluj ten program:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Te składniki są potrzebne tylko w niektórych przypadkach:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) do przeglądarki internetowej. Windows 11 i większość komputerów z Windows 10 już go mają.
- Media Feature Pack do animowanych teł w edycjach Windows „N”. Znajdziesz go w ustawieniach systemu Windows, w funkcjach opcjonalnych.
- [Czcionka SST](https://font.download/font/sst), jeśli chcesz mieć czcionkę z PS4. OrbisPro używa jej, gdy tylko pojawi się w systemie Windows.

## Instalowanie OrbisPro

1. Otwórz [najnowsze wydanie](https://github.com/SvenGDK/OrbisPro/releases/latest) i pobierz wszystkie pliki, których nazwy zaczynają się od `OrbisPro`.
2. Umieść je w tym samym folderze i otwórz plik `.exe`. Rozpakuje on OrbisPro.
3. Przenieś rozpakowany folder na dysk z wystarczającą ilością miejsca, np. do `D:\OrbisPro`. Unikaj folderów OneDrive i folderów tymczasowych, bo RPCS3 się w nich nie uruchamia.
4. Otwórz `OrbisPro.exe`.

Windows prosi o zgodę przy każdym uruchomieniu. OrbisPro potrzebuje uprawnień administratora, aby szukać gier we wszystkich folderach i uruchamiać każdy program.

Dalsze kroki opisuje strona [Pierwsze uruchomienie](first-start.md). Emulatory do swoich konsol dodasz później, a OrbisPro [zainstaluje je za Ciebie](emulators.md#install-and-update-emulators).

## Aktualizacja z wersji 0.4.1 lub starszej

Otwórz **OrbisPro Update** na ekranie głównym. OrbisPro pobiera aktualizator, uruchamia go i się zamyka. Aktualizator działa potem bez pytań:

1. Pobiera nową wersję i ją sprawdza.
2. Instaluje .NET Desktop Runtime 11 firmy Microsoft, jeśli nie ma go na Twoim komputerze.
3. Zastępuje pliki programu i ponownie uruchamia OrbisPro.

Jeśli sprawdzanie aktualizacji nie działa, pobierz [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), skopiuj ten plik do folderu, w którym jest `OrbisPro.exe`, i tam go uruchom.

Ustawienia, biblioteka, gry, emulatory i zapisy gier pozostają bez zmian. Aktualizator usuwa pliki programu, których OrbisPro już nie potrzebuje. Jeśli coś się nie uda, przywraca starą wersję, nawet po przerwie w zasilaniu.

## Późniejsze aktualizacje

Otwórz **Aktualizacja OrbisPro** na ekranie głównym albo **Ustawienia > System > Sprawdź aktualizacje**. OrbisPro pobiera nową wersję, sprawdza ją, zastępuje własne pliki i uruchamia się ponownie. Pobieranie możesz w każdej chwili anulować.

## Naprawa OrbisPro

OrbisPro nie uruchamia się, bo brakuje plików lub są one uszkodzone? Uruchom `OrbisProUpdate.exe` w folderze OrbisPro i wybierz **Zainstaluj ponownie**. Jeśli nie ma tam tego pliku, [pobierz go](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) i skopiuj do folderu. Ustawienia i gry zostaną zachowane.

Jeśli aktualizacja została przerwana, np. przez wyłączenie komputera, uruchom OrbisPro lub `OrbisProUpdate.exe`. Oba programy przywracają wersję sprzed aktualizacji.

## Usuwanie OrbisPro

Usuń folder OrbisPro. Zawiera on wszystko, co OrbisPro przechowuje, także emulatory i ich zapisy gier.

Trzy emulatory przechowują dane także w innych miejscach:

| Emulator | Miejsce |
|---|---|
| ePSXe | Klucz rejestru `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 i nowsze wersje | `Documents\PCSX2`, chyba że PCSX2 działa w trybie przenośnym |
| Vita3K | `%APPDATA%\Vita3K`, chyba że Vita3K działa w trybie przenośnym |
