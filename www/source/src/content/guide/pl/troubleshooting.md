<!-- source: b08b7c34 -->
# Rozwiązywanie problemów

## Dzienniki

OrbisPro zapisuje problemy w `System\Logs`. Każdy dzień ma swój plik, a aktualizator ma plik `Update.log`. Dołącz plik, gdy [zgłaszasz problem](https://github.com/SvenGDK/OrbisPro/issues). Zawiera on nazwy gier i folderów z Twojego komputera, więc przejrzyj go, zanim go opublikujesz.

## Uruchamianie

| Problem | Rozwiązanie |
|---|---|
| Windows zgłasza, że brakuje .NET | Zainstaluj [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Nic się nie dzieje | OrbisPro nie można otworzyć dwa razy. Poszukaj go na pasku zadań. Jeśli nie reaguje, zakończ `OrbisPro.exe` w Menedżerze zadań |
| OrbisPro nie uruchamia się po aktualizacji albo brakuje plików | Uruchom `OrbisProUpdate.exe` w folderze OrbisPro i wybierz **Zainstaluj ponownie**. Zobacz [Naprawa OrbisPro](installation.md#repair-orbispro) |
| Windows prosi o zgodę przy każdym uruchomieniu | OrbisPro potrzebuje uprawnień administratora, aby przeszukiwać wszystkie foldery i uruchamiać każdy program |
| Tło pozostaje ciemne | Edycje Windows „N” wymagają Media Feature Pack. Bez niego wybierz obraz jako tło |

## Kontroler

| Problem | Rozwiązanie |
|---|---|
| Każdy przycisk działa dwa razy | Zamknij DS4Windows i podobne programy. OrbisPro ich nie potrzebuje |
| Kontroler nie reaguje | Otwórz **Ustawienia > Ustawienia kontrolerów > Przetestuj kontroler**. Jeśli kontroler się tam nie pojawi, podłącz go kablem |
| Kontroler PS3 nie reaguje | Potrzebuje sterownika DsHidMini. Zobacz [Sterowanie](controls.md#special-controllers) |
| Nie można sparować nowego kontrolera Bluetooth | Przytrzymaj Share (Create) i przycisk PS, aż światło zacznie szybko migać, i trzymaj kontroler blisko komputera. Jeśli OrbisPro zgłasza, że system Windows jest zajęty, wyłącz i ponownie włącz Bluetooth albo uruchom ponownie komputer |
| Sparowany kontroler Bluetooth się nie łączy | Naciśnij na nim przycisk PS lub Xbox. Kontroler musi sam rozpocząć połączenie |
| Symbole nie pasują do kontrolera | Wybierz inny układ w **Ustawienia > Ustawienia kontrolerów > Symbole przycisków** |
| Kontroler działa w OrbisPro, ale nie w grze | Skonfiguruj go w emulatorze: otwórz **Ustawienia > Emulatory**, wybierz emulator, a potem jego pierwszą pozycję, np. **Otwórz emulator RPCS3** |

## Gry

| Problem | Rozwiązanie |
|---|---|
| Pojawia się komunikat „Aplikacja zamknęła się tuż po uruchomieniu” | Emulator napotkał problem. Otwórz sam emulator i uruchom w nim grę, aby zobaczyć jego komunikat |
| Pojawia się komunikat „Emulator ... zamknął się z powodu błędu” | Emulator nie zna czegoś, czego potrzebuje gra, albo napotkał problem. Sprawdź, czy jest aktualizacja emulatora, albo wybierz inny w opcjach gry |
| OrbisPro prosi o zmianę nazwy pliku | Niektóre starsze emulatory rozumieją tylko znaki języka systemu Windows. Zmień nazwę pliku `.cue`, np. na `Game.cue`, ale zostaw nazwy plików obok niego |
| Gra na PS5 się nie uruchamia albo pokazuje błędy | Zainstaluj drugi emulator albo jego aktualizację w **Ustawienia > Emulatory > Skonfiguruj emulatory**. Potem wybierz go w opcjach gry |
| Brakuje pliku BIOS | Skopiuj go do folderu, który podaje komunikat. Zobacz [Emulatory](emulators.md#bios-files) |
| Obraz płyty PS3 się nie uruchamia | Zaszyfrowane obrazy potrzebują klucza. Zobacz [Emulatory](emulators.md#ps3-disc-images) |
| RPCS3 zgłasza, że nie powinien działać z lokalizacji tymczasowej | Przenieś folder OrbisPro poza foldery tymczasowe i foldery OneDrive |
| Brakuje gry na PC | Dodaj jej plik `.exe` w przeglądarce plików: naciśnij Options i wybierz **Dodaj do biblioteki** |
| Kopii gry nie ma na liście | Otwórz **Biblioteka > Kopie gier**, naciśnij Options i dodaj jej folder. Archiwa takie jak `.zip` i `.7z` trzeba najpierw rozpakować |
| Przycisk PS lub Xbox nie pozwala wyjść z gry | Kilka gier z własnymi zabezpieczeniami blokuje wszystkie inne programy. Zamknij grę w jej własnym menu |
| Gra po przerwie traci połączenie online | Gra całkowicie się zatrzymuje, gdy jesteś na ekranie głównym. Uruchom ją ponownie |

## Sieć

| Problem | Rozwiązanie |
|---|---|
| Lista sieci Wi-Fi jest pusta | Windows 11 pokazuje je tylko programom, które mogą używać lokalizacji. W ustawieniach systemu Windows w **Prywatność i zabezpieczenia > Lokalizacja** włącz **Usługi lokalizacyjne** i **Zezwalaj aplikacjom klasycznym na dostęp do Twojej lokalizacji** |
| Nie można użyć sieci Wi-Fi | Z sieciami, które wymagają nazwy użytkownika lub certyfikatu, połącz się raz w ustawieniach systemu Windows. Potem OrbisPro może się z nimi łączyć |
| Nie można pobrać emulatora | GitHub obsługuje tylko 60 zapytań na godzinę. Spróbuj ponownie później albo pobierz emulator z jego strony internetowej i skopiuj do jego folderu |
| W przeglądarce plików brakuje dysków sieciowych | Windows ukrywa podłączone dyski sieciowe przed programami z uprawnieniami administratora. Skopiuj pliki na dysk lokalny |

## Uruchomienie z nowymi ustawieniami

Zamknij OrbisPro i zmień nazwę pliku `System\Settings.ini`. OrbisPro zaczyna wtedy od konfiguracji. Biblioteka zostaje zachowana.
