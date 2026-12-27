<!-- source: 80309e4b -->
# Discos

Introduce un disco de juego y OrbisPro lo muestra al principio de la pantalla de inicio, con su título y su consola. Selecciónalo para iniciar el juego. En las opciones del disco puedes expulsarlo.

| Consola | Cómo funciona | Necesita |
|---|---|---|
| PlayStation | Se inicia desde la unidad en ePSXe | Archivo de BIOS |
| PlayStation 2 | Se inicia desde la unidad en PCSX2 | Archivo de BIOS |
| PlayStation 3 | Se inicia desde la unidad en RPCS3 | Una unidad Blu-ray que pueda leer discos de PS3, y la clave del disco en `System\Emulators\rpcs3\data\redump` |
| Mega CD | Se inicia desde la unidad en Kega Fusion | Archivos de BIOS |
| PC Engine CD | OrbisPro copia el disco en tu PC y añade el juego a la biblioteca. Solo la versión antigua Mednafen 0.9 lo inicia desde la unidad | `syscard3.pce` |
| Saturn | OrbisPro copia el disco en tu PC y añade el juego a la biblioteca | Mednafen 1.21 o posterior, archivo de BIOS |
| Dreamcast | Solo los discos CD-R se inician desde la unidad en Flycast | Nada |

Consulta [Emuladores](emulators.md) para los archivos de BIOS.

## Lo que no pueden leer las unidades de PC

- **Dreamcast (GD-ROM):** una unidad de PC solo lee la pequeña parte interior de un disco original. El juego está en la parte exterior. Usa una imagen de disco.
- **GameCube y Wii:** las unidades de PC no leen estos discos. Usa una imagen de disco.
- **Xbox y Xbox 360:** las unidades de PC no encuentran el juego en estos discos. Usa una imagen de disco.

## Copiar un disco

Con los discos de Saturn y PC Engine, OrbisPro abre la página **Copiar disco**.

1. Confirma la copia. Se guarda en la carpeta de la consola, dentro de `Games`.
2. Espera a que termine la copia. Continúa en segundo plano cuando sales de la página.
3. Inicia el juego desde la biblioteca. Ya no necesitas el disco.

Los discos rayados pueden detener la copia. Limpia el disco e inténtalo de nuevo.
