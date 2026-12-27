<!-- source: 8244e37b -->
# Emulatoren

OrbisPro startet Konsolenspiele mit anderen Programmen, den Emulatoren. Es kann sie installieren, aktualisieren und ihre Einstellungen ändern.

## Emulatoren installieren und aktualisieren

![Einrichtung der Emulatoren](images/emulators.jpg)

1. Öffne **Einstellungen > Emulatoren > Emulatoren einrichten**. Die Seite listet alle Emulatoren auf und zeigt, was fehlt.
2. Wähle einen Emulator aus und dann **Installieren**. OrbisPro lädt die neueste Version aus der offiziellen Quelle herunter, prüft sie und speichert sie im Ordner des Emulators.
3. Drücke Quadrat (X auf Xbox-Controllern, S auf der Tastatur), um nach Updates zu suchen. Wähle einen Emulator mit einer neueren Version aus, um sie zu installieren, oder wähle im Optionsmenü **Alle Updates installieren**.

Bei einem Update bleiben deine Einstellungen, Spielstände und BIOS-Dateien erhalten. Nur PCSX2 1.6, Mednafen 0.9 und die ursprüngliche Version von Xenia beginnen nach ihrem Update mit neuen Einstellungen. OrbisPro weist dich vorher darauf hin. Wenn etwas schiefgeht, kehrt die alte Version zurück. OrbisPro installiert Updates nur, wenn du es möchtest.

Fehlt beim Start eines Spiels der Emulator, bietet OrbisPro an, ihn zu installieren.

Du kannst einen Emulator auch selbst in seinen Ordner kopieren.

## Unterstützte Konsolen

| Konsole | Emulator | Ordner in `System\Emulators` | Dateitypen |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Mit **Starten mit** auch pbp und cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, und chd ab Version 1.7 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, Spielordner |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (installiert das Spiel), Spielordner |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Spielordner, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (installiert PS5-Spiele), Spielordner, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, Spielordner |
| PS Vita | Vita3K | `vita3k` | vpk, Spielordner |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 oder neuer | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (Images der vollständigen Disc und XISO-Images) |
| Xbox 360 | Xenia Canary oder Xenia | `Xenia` | iso, xex, zar und heruntergeladene Spiele, die keine Dateiendung haben |

Xenia kann beim allerersten Start einen Hinweis zeigen. Bestätige ihn einmal mit Maus oder Tastatur.

## Mehrere Emulatoren für eine Konsole

PS5-Spiele laufen in KytyPS5 und in SharpEmu, PS4-Spiele in shadPS4 und in SharpEmu. Ohne Auswahl verwendet OrbisPro SharpEmu für PS5-Spiele und shadPS4 für PS4-Spiele. Wenn du beide installiert hast, kannst du wählen:

- **Für alle Spiele einer Konsole:** Öffne **Einstellungen > Emulatoren > Bevorzugte Emulatoren** und wähle einen aus.
- **Für ein einzelnes Spiel:** Öffne die Optionen des Spiels und wähle **Emulator auswählen**.

**Information** in den Optionen eines Spiels zeigt, wie gut es in jedem Emulator läuft, soweit die Entwickler der Emulatoren Ergebnisse dazu veröffentlicht haben.

## PlayStation 5

Die Emulatoren für die PS5 sind noch jung. Einige Spiele sind spielbar, andere erreichen nur ihr Menü oder starten noch nicht. Wenn ein Spiel Probleme hat, versuche es mit dem anderen Emulator und installiere ab und zu neue Versionen.

Beide Emulatoren brauchen eine Grafikkarte mit Vulkan 1.3 und einen aktuellen Treiber. Sie brauchen keine BIOS-Datei und keine Systemsoftware.

- Kopiere entpackte Spiele nach `Games\PS5`, oder füge ihren Ordner unter **Bibliothek > Backups** hinzu. Ein Spielordner enthält die Datei `eboot.bin`.
- Spiele in einer `.zar`-Datei starten in beiden Emulatoren, `.exfat`-Images nur in SharpEmu.
- Halte in SharpEmu L1, R1 und R3 gedrückt, um sein Menü zu öffnen.
- Drücke in KytyPS5 F2, um die Bildrate anzuzeigen, und F11, um den Vollbildmodus zu verlassen.
- KytyPS5 braucht für jedes Spiel 13 GB freien Arbeitsspeicher.

## BIOS-Dateien

Einige Emulatoren brauchen das BIOS der Konsole. OrbisPro stellt diese Dateien nicht bereit. Kopiere sie von deiner eigenen Konsole in den Ordner des Emulators.

| Konsole | Ordner in `System\Emulators` | Datei |
|---|---|---|
| PlayStation | `ePSXe\bios` | Zum Beispiel `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | Die Datei mit mindestens 4 MB, zum Beispiel `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japan), `mpr-17933.bin` (andere Regionen) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` und `xbox_hdd.qcow2` |
| Mega CD | Beliebig | Öffne Kega Fusion und wähle die Dateien unter **Options > Set Config > Sega CD** aus |
| PlayStation 4 | `shadps4\user\sys_modules` | Systemmodule, die einige Spiele brauchen |

OrbisPro findet die BIOS-Dateien von PlayStation, PlayStation 2 und Xbox von selbst. Fehlt eine Datei, zeigt es eine Meldung mit dem richtigen Ordner. Die Datei `xbox_hdd.qcow2` ist eine leere Festplatte für die Xbox, die du [bei xemu](https://xemu.app/docs/required-files/) herunterladen kannst.

## Systemsoftware für PS3 und PS Vita

1. Öffne **Einstellungen > Emulatoren > Emulatoren einrichten** und wähle RPCS3 oder Vita3K.
2. Wähle **Systemsoftware herunterladen**. Die Datei kommt vom offiziellen PlayStation-Server.
3. Wähle **Systemsoftware installieren**. RPCS3 öffnet sich: Bestätige die Rückfrage mit Maus oder Tastatur und schließe es, wenn es fertig ist. Vita3K installiert die Datei im Hintergrund, und OrbisPro zeigt den Fortschritt.
4. Wiederhole für die PS Vita beide Schritte mit dem Schriftpaket.

## PS-Vita-Spiele

Der erste Start kopiert ein Spiel in Vita3K und dauert deshalb länger. Spielordner brauchen die Datei `work.bin` in `sce_sys\package`. Sie enthält die Lizenz des Spiels.

## PS3-Disc-Images

Images von PS3-Discs sind oft verschlüsselt. RPCS3 braucht dann den Schlüssel der Disc. Das ist eine kleine Datei mit demselben Namen wie das Image und der Endung `.dkey` oder `.key`.

OrbisPro findet den Schlüssel an einem dieser Orte:

- neben dem Image
- in einem Ordner neben dem Image oder neben dessen Ordner, zum Beispiel `PS3\Keys` für `PS3\Images\Game.iso`
- in `System\Emulators\rpcs3\data\redump`

Entschlüsselte Images und entpackte Spiele brauchen keinen Schlüssel.

## PS4- und PS5-Pakete

1. Wähle eine `.pkg`-Datei im Dateibrowser aus. OrbisPro zeigt ihren Inhalt und wie gut das Spiel in den Emulatoren läuft.
2. Wähle **Installieren**. Das Spiel erscheint in der Bibliothek, wenn die Installation fertig ist.

Installiere zuerst das Spiel, dann seine Updates und Zusatzinhalte.

SharpEmu installiert die PS5-Pakete. Danach laufen die Spiele auch in KytyPS5.

Pakete aus dem PlayStation Store sind für eine bestimmte Konsole verschlüsselt, und kein PC kann sie öffnen. OrbisPro weist dich vor der Installation darauf hin.

## Einstellungen der Emulatoren

**Einstellungen > Emulatoren** listet die Einstellungen jedes Emulators auf, damit du sie mit dem Gamepad ändern kannst. OrbisPro schreibt sie in die Originaldateien des Emulators und ändert nur die Zeile der Einstellung. Schließe den Emulator, bevor du seine Einstellungen änderst, denn er speichert beim Schließen seine eigenen Werte.

Neue Einstellungen verwenden die Sprache von OrbisPro, wenn die Konsole sie kennt. Ein Emulator ohne Einstellungen legt sie an, wenn du ihn einmal öffnest. Um Controller einzurichten oder andere Fenster des Emulators zu verwenden, wähle den ersten Eintrag der Liste, zum Beispiel **RPCS3 öffnen**. Das öffnet den Emulator selbst.

Mednafen hat kein Fenster für Einstellungen. Es fragt nach den Tasten eines Gamepads, wenn du in einem laufenden Spiel Alt+Umschalt+1 drückst.
