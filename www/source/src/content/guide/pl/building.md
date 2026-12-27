<!-- source: 5fdb34b8 -->
# Kompilacja ze źródeł

## Narzędzia

- Windows 10 w wersji 1809 lub nowszej, 64-bit
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Opcjonalnie: Visual Studio 2026 z pakietem roboczym **Tworzenie aplikacji klasycznych platformy .NET**
- Tylko do gotowego aktualizatora: pakiet roboczy **Programowanie aplikacji klasycznych w języku C++**

## Kompilacja

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

Program jest w folderze `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

Repozytorium nie zawiera teł, obrazów do gier ani emulatorów. Aby przetestować kompilację z plikami istniejącej instalacji, ustaw zmienną środowiskową `ORBISPRO_DATA` na jej folder:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projekty

| Projekt | Zawartość |
|---|---|
| `OrbisPro` | Aplikacja (C#, WPF) |
| `OrbisProUpdate` | Aktualizator dla wersji 0.4.1 i starszych oraz do napraw (C#, jeden plik, który działa bez .NET) |
| `LibOrbisPkg` | Biblioteka do pakietów PS4 z projektu [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Daty i nazwy nie zależą już od języka systemu Windows |

## Aktualizator

To polecenie tworzy gotowy plik `OrbisProUpdate.exe`:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro i aktualizator mają wspólny kod w `OrbisPro\Updates`. Oba programy porównują swoją wersję z plikiem `LatestBuild.txt` w głównym folderze repozytorium i instalują plik `Update.zip`, który jest obok niego.

## Budowa aplikacji

| Folder | Zawartość |
|---|---|
| `Shell` | Okno, jego strony, okna dialogowe, wpisywanie tekstu i komunikaty |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Strony |
| `Controls`, `Themes` | Wspólne elementy sterujące i style |
| `Input` | Kontrolery i symbole przycisków |
| `Emulators` | Jedna klasa dla każdego emulatora: foldery, typy plików, wiersz polecenia, sprawdzanie BIOS-u i miejsce najnowszej wersji |
| `Updates` | Pobiera, sprawdza i instaluje nowe wersje. Należy też do aktualizatora |
| `Services` | Wszystko bez interfejsu: biblioteka, obrazy płyt, wyszukiwanie gier, sesje, sieć, dźwięk |
| `Tasks` | Pobieranie, kopiowanie i instalowanie w tle |
| `Config` | Edytory plików INI, TOML, YAML, JSON i innych plików ustawień |
| `Localization` | Teksty we wszystkich językach, czcionki i kierunek pisma |
| `Typing` | Klawisze klawiatury ekranowej oraz reguły dla języka koreańskiego, japońskiego i chińskiego |

Kilka zasad, dzięki którym kod pozostaje prosty:

- Jest jedno okno. Każda strona dziedziczy po `OrbisPage` i otrzymuje przyciski przez `OnButton`. Klawiatura, mysz i kontrolery trafiają tam jako `PadButton`.
- Powolne zadania działają w tle. Zadania, które trwają dłużej niż kilka sekund, dziedziczą po `BackgroundTask`.
- Teksty należą do `Localization`, a nie do kodu.
- Ostrzeżenia są traktowane jak błędy.

## Dodawanie języka

`xx` oznacza kod języka, np. `fr` lub `pt-BR`.

1. Skopiuj `OrbisPro\Localization\Strings.resx` do `Strings.xx.resx` i przetłumacz wartości. Zachowaj symbole zastępcze takie jak `{0}`.
2. Skopiuj `OrbisPro\Localization\Options.resx` do `Options.xx.resx`. Plik zawiera teksty ustawień emulatorów. Kluczem jest tekst angielski. Słowo za znakiem `|` tylko objaśnia klucz, więc pomiń je w tłumaczeniu.
3. Skopiuj `OrbisProUpdate\Texts\en.txt` do `xx.txt` i przetłumacz teksty aktualizatora.
4. Dodaj kod do `LanguageCodes.cs`, nazwę języka do listy `Languages` w `Loc.cs`, a kod także do `SatelliteResourceLanguages` w `OrbisPro.csproj`.
5. Dodaj klawisze klawiatury ekranowej do `Typing\KeyboardLayout.cs`, a numer, którego konsole używają dla tego języka, do `Emulators\ConsoleLanguage.cs`.

Gdy brakuje tekstu, pojawia się tekst angielski. Języki pisane od prawej do lewej nie wymagają niczego więcej: okno samo odwraca swoje strony.

## Zmienianie ustawień emulatorów

Strony ustawień emulatorów pochodzą z plików JSON w `Settings\Definitions`. Każdy wpis podaje sekcję i klucz w pliku ustawień emulatora:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Teksty są po angielsku. Ich tłumaczenia są w plikach `Options` w folderze `Localization`.

| Typ | Znaczenie |
|---|---|
| `bool` | Włączone lub wyłączone |
| `choice` | Lista wartości w `choices` |
| `number` | Liczba z `min`, `max` i `step` |
| `text` | Dowolny tekst |
| `files` | Jeden z plików w `folder`, które pasują do `pattern` |
| `folder` | Folder, który wybiera użytkownik |

## Dodawanie emulatora

1. Utwórz w folderze `Emulators` klasę pochodną klasy `Emulator`. Podaje ona folder, program, konsole, typy plików i źródło pobierania oraz tworzy wiersz polecenia.
2. Dodaj ją do `EmulatorCatalog`.
3. Dla jej ustawień dodaj plik do `Settings\Definitions` i wpis w `EmulatorSettings.cs`.
