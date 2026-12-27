<!-- source: 80309e4b -->
# Discs

Lege eine Spiele-Disc ein, und OrbisPro zeigt sie mit Titel und Konsole am Anfang des Startbildschirms. Wähle sie aus, um das Spiel zu starten. In den Optionen der Disc kannst du sie auswerfen.

| Konsole | So funktioniert es | Braucht |
|---|---|---|
| PlayStation | Startet aus dem Laufwerk in ePSXe | BIOS-Datei |
| PlayStation 2 | Startet aus dem Laufwerk in PCSX2 | BIOS-Datei |
| PlayStation 3 | Startet aus dem Laufwerk in RPCS3 | Ein Blu-ray-Laufwerk, das PS3-Discs lesen kann, und den Schlüssel der Disc in `System\Emulators\rpcs3\data\redump` |
| Mega CD | Startet aus dem Laufwerk in Kega Fusion | BIOS-Dateien |
| PC Engine CD | OrbisPro kopiert die Disc auf deinen PC und fügt das Spiel zur Bibliothek hinzu. Nur das alte Mednafen 0.9 startet sie aus dem Laufwerk | `syscard3.pce` |
| Saturn | OrbisPro kopiert die Disc auf deinen PC und fügt das Spiel zur Bibliothek hinzu | Mednafen 1.21 oder neuer, BIOS-Datei |
| Dreamcast | Nur CD-Rs starten aus dem Laufwerk in Flycast | Nichts |

Mehr zu den BIOS-Dateien steht unter [Emulatoren](emulators.md).

## Was PC-Laufwerke nicht lesen können

- **Dreamcast (GD-ROM):** Ein PC-Laufwerk liest nur den kleinen inneren Teil einer Original-Disc. Das Spiel liegt im äußeren Teil. Verwende ein Disc-Image.
- **GameCube und Wii:** PC-Laufwerke lesen diese Discs nicht. Verwende ein Disc-Image.
- **Xbox und Xbox 360:** PC-Laufwerke finden das Spiel auf diesen Discs nicht. Verwende ein Disc-Image.

## Disc kopieren

Bei Discs für Saturn und PC Engine öffnet OrbisPro die Seite **Disc kopieren**.

1. Bestätige die Kopie. Sie kommt in den Ordner der Konsole unter `Games`.
2. Warte, bis die Kopie fertig ist. Sie läuft im Hintergrund weiter, wenn du die Seite verlässt.
3. Starte das Spiel aus der Bibliothek. Du brauchst die Disc nicht mehr.

Bei zerkratzten Discs kann die Kopie abbrechen. Reinige die Disc und versuche es erneut.
