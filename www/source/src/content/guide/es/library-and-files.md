<!-- source: 7019ce54 -->
# Biblioteca y archivos

## Biblioteca

**Biblioteca**, en la pantalla de inicio, tiene dos partes:

| Parte | Contenido |
|---|---|
| Biblioteca | Todo lo que has añadido: juegos de PC, aplicaciones y juegos de consola |
| Copias de juegos | Los juegos de consola que OrbisPro encuentra en tus carpetas de copias |

### Añadir juegos de PC y aplicaciones

1. Abre la biblioteca y pulsa Options.
2. Elige **Buscar juegos** o **Buscar aplicaciones**.
3. Selecciona lo que quieras y confirma.

OrbisPro encuentra juegos de Steam, Epic Games, GOG, Ubisoft Connect y Xbox. En las unidades que selecciones, también busca en las carpetas `Games`, `Program Files` y `Program Files (x86)`.

Si falta un juego, abre el explorador de archivos, selecciona su archivo `.exe`, pulsa Options y elige **Añadir a la biblioteca**.

### Añadir juegos de consola

1. Copia tus imágenes de disco, ROM o juegos extraídos en la carpeta `Games` de OrbisPro. Contiene una carpeta para cada consola.
2. Abre **Biblioteca > Copias de juegos**. OrbisPro lee los archivos y muestra el título y la consola.
3. Pulsa triángulo (Y en los mandos de Xbox, A en el teclado) para añadir un juego a la biblioteca y a la pantalla de inicio.

Tus juegos pueden quedarse en otros lugares. Pulsa Options en la lista de copias y elige **Añadir carpeta de copias**.

También puedes iniciar una copia directamente, sin añadirla. **Iniciar con**, en sus opciones, usa otro emulador solo para ese inicio.

Si has instalado varios emuladores que pueden ejecutar un juego, abre las opciones del juego en la biblioteca y selecciona **Elegir emulador**. Consulta [Varios emuladores para una consola](emulators.md#several-emulators-for-one-console).

OrbisPro lee el contenido de un archivo para encontrar la consola, así que un juego de PS2 y otro de GameCube pueden terminar los dos en `.iso`. Si el contenido no está claro, OrbisPro te pregunta. Si un juego tiene varios archivos, usa el archivo `.cue`, `.gdi` o `.m3u`.

### Carátulas y fondos

- Juegos de PC: OrbisPro contiene imágenes para muchos juegos. Los demás muestran el icono de su programa.
- Juegos de PS1 y PS2: OrbisPro descarga la carátula de Internet.
- Juegos de PS3, PS4, PS5, PSP y PS Vita en carpetas: las imágenes vienen del propio juego.

Puedes añadir tus propias imágenes. Ponles el nombre del programa o el título del juego:

| Imagen | Carpeta | Nombre de archivo para `MyGame.exe` |
|---|---|---|
| Icono | `Assets\GameIcons` | `MyGame_icon.jpg` o `MyGame_icon.png` |
| Fondo | `Assets\GameBackgrounds` | `MyGame_BG.jpg` o `MyGame_BG.png` |

Pulsa F1 (L1 y R1 a la vez) en la pantalla de inicio para cargar las imágenes nuevas.

## Explorador de archivos

![Explorador de archivos](images/file-browser.jpg)

A la izquierda están las unidades y la carpeta de OrbisPro. Pulsa Izquierda para elegir otra.

Al seleccionar un archivo, se abre con la parte adecuada de OrbisPro:

| Archivo | Qué ocurre |
|---|---|
| Programa (`.exe`) | Se inicia |
| Imagen de disco, ROM o carpeta de juego | Se inicia en el emulador adecuado |
| Paquete de PS4 o PS5 (`.pkg`) | Se abre el [instalador de paquetes](emulators.md#ps4-and-ps5-packages) |
| Vídeo o música | Se abre el [reproductor multimedia](media-and-web.md#media-player) |
| Imagen | Se abre el [visor de imágenes](media-and-web.md#picture-viewer) |

El menú de opciones ofrece más:

- **Iniciar con**: elige el emulador solo para este inicio.
- **Añadir a la biblioteca**, **Añadir a las aplicaciones** y **Añadir todos los juegos de esta carpeta**.
- **Copiar** y **Mover**: selecciona uno o varios elementos, abre la carpeta de destino y elige **Pegar**. Si ya existe un nombre, OrbisPro pregunta si quieres conservar los dos archivos o reemplazar el anterior.
- **Eliminar**: mueve el elemento a la Papelera de reciclaje después de preguntar.
- **Nueva carpeta** e **Información**.
- **Abrir en Windows**: usa el programa que Windows tiene asignado para el archivo.

Los elementos con el mismo nombre de carpetas distintas reciben un número, así que no se pierde nada. Las copias continúan en segundo plano cuando sales de la página. Las encontrarás en **Descargas**, en la pantalla de inicio.
