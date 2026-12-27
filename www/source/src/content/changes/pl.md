<!-- source: 407a2b54 -->
# Aktualizacja v0.5.0

- OrbisPro został napisany od nowa w C# i wymaga [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 i DirectX End-User Runtime nie są już potrzebne.
- Ustawienia, biblioteka, foldery, gry i emulatory z wersji 0.4.1 działają dalej.
- Aktualizator sam instaluje .NET Desktop Runtime. Jak zaktualizować: [Instalacja](docs/installation.md#update-from-version-041-or-older)

# Nowości
- Gry na PlayStation 5 dzięki KytyPS5 i SharpEmu. OrbisPro instaluje pakiety, uruchamia foldery gier oraz obrazy .zar i .exfat
- Pobiera i instaluje 14 emulatorów z ich oficjalnych źródeł i aktualizuje je, gdy tego chcesz. Zapisy gier i pliki BIOS zostają zachowane
- Preferowany emulator dla każdej konsoli, a na życzenie inny dla wybranej gry
- Pokazuje, jak dobrze gry na PS4 i PS5 działają w każdym emulatorze
- Pokazuje komunikat, gdy emulator zamknie się z powodu błędu, i podpowiada, jak wybrać inny emulator
- 18 języków: arabski, chiński (uproszczony, tradycyjny), niderlandzki, angielski, francuski, niemiecki, hebrajski, włoski, japoński, koreański, polski, portugalski (Brazylia, Portugalia), rosyjski, hiszpański (Hiszpania, Ameryka Łacińska) i turecki (#14)
- Strony od prawej do lewej w języku arabskim i hebrajskim
- Kontrolery PlayStation 4 i 5, Nintendo Switch i Steam działają bezpośrednio, także przez Bluetooth. DS4Windows nie jest już potrzebny
- Kontrolery PlayStation 3 ze sterownikiem DsHidMini, a niektóre modele także bez niego
- Do ośmiu kontrolerów jednocześnie
- Lewy drążek, prawy drążek i automatyczne powtarzanie po przytrzymaniu przycisku
- Symbole przycisków dopasowują się do używanego urządzenia
- Pełna obsługa myszą oraz Enter, Esc, Spacja i F2 na klawiaturze
- Każda strona pasuje do każdej rozdzielczości, proporcji obrazu i skali systemu Windows
- Gry na Xbox dzięki xemu, gry na Xbox 360 dzięki Xenia (#14) i gry na Dreamcast dzięki Flycast
- Rozpoznaje płyty GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox i Xbox 360 (#13). Strona [Płyty](docs/discs.md) pokazuje, które z nich uruchamiają się z napędu komputerowego
- Kopiuje płyty, których emulator nie odczytuje z napędu
- Instaluje oprogramowanie systemu PS Vita w tle i pokazuje postęp
- Kopie gier: lista gier konsolowych z folderu „Games” i z własnych folderów
- Menu na ekranie głównym: powiadomienia, pobieranie, ustawienia i menu zasilania z trybem uśpienia, ponownym uruchomieniem i wyłączeniem komputera
- Klawiatura ekranowa w każdym polu tekstowym, także w przeglądarce internetowej, z literami wszystkich języków
- Przeglądarka internetowa: wskaźnik sterowany lewym drążkiem, strona startowa, powiększenie, pobierane pliki na liście pobierania
- Odtwarzacz multimedialny: głośność, ścieżki dźwiękowe, napisy, prędkość, proporcje obrazu, muzyka
- Przeglądarka obrazów: powiększenie, następny i poprzedni obraz
- Galeria folderów z obrazami i filmami
- Aktualizacje instalują się w OrbisPro. Każdy plik jest sprawdzany, a po błędzie lub przerwie w zasilaniu wraca stara wersja
- Nowy aktualizator (OrbisProUpdate.exe): jeden plik, który nie potrzebuje .NET, wznawia przerwane pobieranie, usuwa nieużywane pliki starszych wersji i naprawia OrbisPro
- Dzienniki w „System\Logs”

# Ukończone
- Ekran główny: „Informacje” i „Odinstaluj” w menu opcji
- Ustawienia: aktualizacja, wideo, głośność powiadomień (teraz głośność systemu), test internetu, stan połączenia, folder pobierania, interwał odczytu wszystkich czterech kontrolerów
- Ustawienia emulatorów RPCS3, Mednafen i Fusion. Ustawienia wszystkich emulatorów są teraz odczytywane z ich prawdziwych plików i w nich zapisywane
- Przeglądarka plików: przenoszenie, nowy folder, kopiowanie całych folderów, postęp i anulowanie
- Pobieranie: postęp, anulowanie, wznawianie po utracie połączenia

# Poprawki
- Awaria po konfiguracji i przy każdym uruchomieniu na komputerach bez Wi-Fi (#10, #12)
- Na ostatniej stronie nie można było zakończyć konfiguracji (#11)
- Nie można było dodać aplikacji, a usunięte aplikacje wracały (#15)
- Awaria przy każdym uruchomieniu po wybraniu „AutoScaling”
- Wyjście z gry i powrót do niej nigdy nie działały
- Konsola obrazów płyt nigdy nie była rozpoznawana
- OrbisPro przestawał reagować po niektórych czynnościach, np. gdy nie udało się uruchomić gry
- Awaria przy grach, które w międzyczasie odinstalowano
- Awaria bez połączenia internetowego, bez adaptera Bluetooth i gdy nie można otworzyć folderu
- Na niektórych komputerach wyszukiwanie gier nigdy się nie kończyło i zajmowało całą pamięć
- Wskaźnik baterii zawsze pokazywał stan krytyczny
- Ustawienia, które nigdy nie były zapisywane: interwał odczytu, układ przycisków, powiadomienia
- Do ustawień PCSX2, PPSSPP i Vita3K trafiały błędne klucze
- Kopiowanie zgłaszało zakończenie mimo błędów i nie można było go anulować
- Zamknięcie jednego okna kończyło cały program ze wszystkimi oknami
- Aktualizacje zastępowały listę aplikacji listą pierwotną
- Instalacja PKG zgłaszała powodzenie mimo błędów i tworzyła podwójne elementy
- Hasła Wi-Fi były zapisywane zwykłym tekstem. Teraz przechowuje je Windows
- Rozłączenie sieci Wi-Fi usuwało jej zapisane hasło
- Nie można było połączyć kontrolerów ani zestawów słuchawkowych Bluetooth
- Emulator PS1 od razu się zamykał na komputerach, na których nigdy wcześniej go nie otwarto
- W aktualnych wersjach Windows program Kega Fusion pokazywał na pełnym ekranie tylko czarny obraz
- Kega Fusion tracił każdy zapis gry, bo jego ustawienia zawierały folder z innego komputera
- Niektóre emulatory nie mogły otworzyć gier ze znakami specjalnymi w nazwie
- Zmiany ustawień emulatora ginęły, gdy emulator był jeszcze otwarty

# Zmiany wewnętrzne
- Teksty ustawień emulatorów mają własne pliki zasobów
- Przejście z VB.NET na C# i z .NET 9 na .NET 11
- Jedno okno ze stronami zastępuje 25 okien
- Wszystkie teksty są w plikach zasobów, a wszystkie ustawienia emulatorów w plikach JSON
- Projekt kompiluje się bez plików, których brakowało w repozytorium
- Zastąpione pakiety:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> funkcje Bluetooth systemu Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools i orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> własny kod
- Zaktualizowane pakiety:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
