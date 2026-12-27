<!-- source: 8244e37b -->
# Emuladores

OrbisPro inicia los juegos de consola con otros programas, los emuladores. Puede instalarlos, actualizarlos y cambiar su configuración.

## Instalar y actualizar emuladores

![Configuración de los emuladores](images/emulators.jpg)

1. Abre **Configuración > Emuladores > Configurar emuladores**. La página muestra todos los emuladores y lo que falta.
2. Selecciona un emulador y elige **Instalar**. OrbisPro descarga la última versión de la fuente oficial, la verifica y la coloca en su carpeta.
3. Presiona cuadrado (X en los controles de Xbox, S en el teclado) para buscar actualizaciones. Selecciona un emulador con una versión más reciente para instalarla, o elige **Instalar todas las actualizaciones** en el menú de opciones.

Al actualizar se conservan tu configuración, tus partidas guardadas y los archivos de BIOS. Solo PCSX2 1.6, Mednafen 0.9 y la versión original de Xenia empiezan con una configuración nueva después de actualizarse, y OrbisPro te avisa antes. Si algo sale mal, se restaura la versión anterior. OrbisPro solo instala actualizaciones cuando tú se lo pides.

Si inicias un juego y falta su emulador, OrbisPro ofrece instalarlo.

También puedes copiar tú mismo un emulador en su carpeta.

## Consolas compatibles

| Consola | Emulador | Carpeta en `System\Emulators` | Tipos de archivo |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Con **Iniciar con**, también pbp y cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf, y chd desde la versión 1.7 |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, carpetas de juegos |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (instala el juego), carpetas de juegos |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Carpetas de juegos, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (instala juegos de PS5), carpetas de juegos, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, carpetas de juegos |
| PS Vita | Vita3K | `vita3k` | vpk, carpetas de juegos |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 o posterior | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (imágenes del disco completo e imágenes XISO) |
| Xbox 360 | Xenia Canary o Xenia | `Xenia` | iso, xex, zar, y juegos descargados, que no tienen extensión de archivo |

Xenia puede mostrar un aviso la primera vez que se inicia. Respóndelo una vez con el mouse o el teclado.

## Varios emuladores para una consola

Los juegos de PS5 funcionan en KytyPS5 y en SharpEmu, y los de PS4, en shadPS4 y en SharpEmu. Si no eliges ninguno, OrbisPro usa SharpEmu para los juegos de PS5 y shadPS4 para los de PS4. Si instalaste los dos emuladores, puedes elegir:

- **Para todos los juegos de una consola:** abre **Configuración > Emuladores > Emuladores preferidos** y elige uno.
- **Para un solo juego:** abre las opciones del juego y selecciona **Elegir emulador**.

**Información**, en las opciones de un juego, muestra qué tan bien funciona en cada emulador, si los creadores de los emuladores publicaron resultados de ese juego.

## PlayStation 5

Los emuladores de PS5 son jóvenes. Algunos juegos son jugables, otros solo llegan al menú o todavía no arrancan. Si un juego da problemas, prueba el otro emulador e instala versiones nuevas de vez en cuando.

Los dos emuladores necesitan una tarjeta gráfica con Vulkan 1.3 y un driver actual. No necesitan archivos de BIOS ni software del sistema.

- Copia los juegos extraídos en `Games\PS5`, o agrega su carpeta en **Biblioteca > Copias de juegos**. Una carpeta de juego contiene el archivo `eboot.bin`.
- Los juegos en un archivo `.zar` se inician en los dos emuladores; las imágenes `.exfat`, en SharpEmu.
- En SharpEmu, mantén presionados L1, R1 y R3 para abrir su menú.
- En KytyPS5, presiona F2 para ver la tasa de cuadros y F11 para salir de la pantalla completa.
- KytyPS5 necesita 13 GB de memoria libre para cada juego.

## Archivos de BIOS

Algunos emuladores necesitan el BIOS de la consola. OrbisPro no incluye estos archivos. Cópialos de tu propia consola en la carpeta del emulador.

| Consola | Carpeta en `System\Emulators` | Archivo |
|---|---|---|
| PlayStation | `ePSXe\bios` | Por ejemplo, `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | El archivo de 4 MB o más, por ejemplo `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japón), `mpr-17933.bin` (otras regiones) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` y `xbox_hdd.qcow2` |
| Mega CD | Cualquiera | Abre Kega Fusion y selecciona los archivos en **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Módulos del sistema, necesarios para algunos juegos |

OrbisPro encuentra por sí solo los archivos de BIOS de PlayStation, PlayStation 2 y Xbox. Si falta un archivo, muestra un mensaje con la carpeta correcta. El archivo `xbox_hdd.qcow2` es un disco duro vacío para Xbox, que puedes descargar [de xemu](https://xemu.app/docs/required-files/).

## Software del sistema de PS3 y PS Vita

1. Abre **Configuración > Emuladores > Configurar emuladores** y selecciona RPCS3 o Vita3K.
2. Elige **Descargar software del sistema**. El archivo viene del servidor oficial de PlayStation.
3. Elige **Instalar software del sistema**. RPCS3 se abre: confirma el mensaje con el mouse o el teclado y ciérralo cuando termine. Vita3K instala el archivo en segundo plano, y OrbisPro muestra el progreso.
4. Para PS Vita, repite los dos pasos con el paquete de fuentes.

## Juegos de PS Vita

El primer inicio copia el juego en Vita3K, así que tarda más. Las carpetas de juegos necesitan el archivo `work.bin` en `sce_sys\package`. Contiene la licencia del juego.

## Imágenes de disco de PS3

Las imágenes de los discos de PS3 suelen estar cifradas. En ese caso, RPCS3 necesita la clave del disco. Es un archivo pequeño con el mismo nombre que la imagen y la extensión `.dkey` o `.key`.

OrbisPro encuentra la clave en uno de estos lugares:

- junto a la imagen
- en una carpeta al lado de la imagen o al lado de la carpeta de la imagen, por ejemplo `PS3\Keys` para `PS3\Images\Game.iso`
- en `System\Emulators\rpcs3\data\redump`

Las imágenes descifradas y los juegos extraídos no necesitan clave.

## Paquetes de PS4 y PS5

1. Selecciona un archivo `.pkg` en el explorador de archivos. OrbisPro muestra su contenido y qué tan bien funciona el juego en los emuladores.
2. Elige **Instalar**. El juego aparece en la biblioteca cuando termina la instalación.

Instala primero el juego y después sus actualizaciones y complementos.

SharpEmu instala los paquetes de PS5. Después, los juegos también funcionan en KytyPS5.

Los paquetes de PlayStation Store están cifrados para una consola específica, y ninguna PC puede abrirlos. OrbisPro te avisa antes de la instalación.

## Configuración de los emuladores

**Configuración > Emuladores** muestra las opciones de cada emulador, así que puedes cambiarlas con un control. OrbisPro las escribe en los archivos originales del emulador y solo cambia la línea de esa opción. Cierra el emulador antes de cambiar su configuración, porque guarda sus propios valores al cerrarse.

Una configuración nueva empieza en el idioma de OrbisPro si la consola lo conoce. Un emulador sin configuración la crea cuando lo abres una vez. Para los controles y otras ventanas especiales, elige el primer elemento de la lista, por ejemplo **Abrir RPCS3**. Así se abre el propio emulador.

Mednafen no tiene ventana de configuración. Te pide los botones de un control cuando presionas Alt+Shift+1 durante un juego.
