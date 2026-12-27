<!-- source: 407a2b54 -->
# Actualización v0.5.0

- OrbisPro se ha reescrito en C# y necesita [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- .NET Framework 3.5 y DirectX End-User Runtime ya no hacen falta.
- Los ajustes, la biblioteca, las carpetas, los juegos y los emuladores de la versión 0.4.1 siguen funcionando.
- El actualizador instala .NET Desktop Runtime por sí solo. Cómo actualizar: [Instalación](docs/installation.md#update-from-version-041-or-older)

# Nuevo
- Juegos de PlayStation 5 con KytyPS5 y SharpEmu. Instala paquetes e inicia carpetas de juegos y las imágenes .zar y .exfat
- Descarga e instala 14 emuladores de sus fuentes oficiales, y los actualiza cuando se lo pides. Las partidas guardadas y los archivos de BIOS se conservan
- Emulador preferido para cada consola, y otro para un solo juego si quieres
- Muestra hasta qué punto funcionan los juegos de PS4 y PS5 en cada emulador
- Muestra un mensaje cuando un emulador se cierra debido a un error, e indica cómo elegir otro emulador
- 18 idiomas: árabe, chino (simplificado, tradicional), neerlandés, inglés, francés, alemán, hebreo, italiano, japonés, coreano, polaco, portugués (Brasil, Portugal), ruso, español (España, Latinoamérica) y turco (#14)
- Páginas de derecha a izquierda en árabe y hebreo
- Los mandos de PlayStation 4 y 5, Nintendo Switch y Steam funcionan directamente, también por Bluetooth. DS4Windows ya no hace falta
- Mandos de PlayStation 3 con el controlador DsHidMini, y algunos modelos sin él
- Hasta ocho mandos al mismo tiempo
- Joystick izquierdo, joystick derecho y repetición automática al mantener pulsado un botón
- Los iconos de los botones se adaptan al dispositivo que usas
- Control completo con el ratón, y con Intro, Esc, Espacio y F2 en el teclado
- Todas las páginas se adaptan a cualquier resolución, relación de aspecto y escala de Windows
- Juegos de Xbox con xemu, juegos de Xbox 360 con Xenia (#14) y juegos de Dreamcast con Flycast
- Reconoce discos de GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox y Xbox 360 (#13). [Discos](docs/discs.md) muestra cuáles se inician desde una unidad de PC
- Copia los discos que un emulador no puede leer desde la unidad
- Instala el software del sistema de PS Vita en segundo plano y muestra el progreso
- Copias de juegos: muestra los juegos de consola de la carpeta «Games» y de tus propias carpetas
- Menú de la pantalla de inicio: notificaciones, descargas, ajustes y un menú de alimentación para suspender, reiniciar y apagar
- Teclado en pantalla para todos los campos de texto, también en el navegador web, con las letras de todos los idiomas
- Navegador web: puntero para el joystick izquierdo, página de inicio, zoom, descargas en la lista de descargas
- Reproductor multimedia: volumen, pistas de audio, subtítulos, velocidad, relación de aspecto, música
- Visor de imágenes: zoom, imagen siguiente y anterior
- Galería para las carpetas de imágenes y vídeos
- Las actualizaciones se instalan dentro de OrbisPro. Se comprueba cada archivo, y la versión anterior se restaura después de un error o un corte de luz
- Actualizador nuevo (OrbisProUpdate.exe): un solo archivo que no necesita .NET, continúa las descargas interrumpidas, elimina los archivos que ya no se usan de versiones anteriores y repara OrbisPro
- Archivos de registro en «System\Logs»

# Terminado
- Pantalla de inicio: «Información» y «Desinstalar» en el menú de opciones
- Ajustes: actualización, vídeo, volumen de las notificaciones (ahora, el volumen del sistema), prueba de Internet, estado de la conexión, carpeta de descargas, intervalo de lectura de los cuatro mandos
- Ajustes de los emuladores RPCS3, Mednafen y Fusion. Los ajustes de todos los emuladores se leen y se escriben ahora en sus archivos reales
- Explorador de archivos: mover, nueva carpeta, copiar carpetas completas, progreso y cancelar
- Descargas: progreso, cancelar, continuar después de perder la conexión

# Correcciones
- Cierre inesperado después de la configuración y en cada inicio en los PC sin Wi-Fi (#10, #12)
- La configuración no se podía terminar en la última página (#11)
- No se podían añadir aplicaciones, y las que se quitaban volvían a aparecer (#15)
- Cierre inesperado en cada inicio después de seleccionar «AutoScaling»
- Salir de un juego y continuarlo no funcionaba nunca
- La consola de las imágenes de disco no se reconocía nunca
- OrbisPro dejaba de reaccionar después de algunas acciones, por ejemplo cuando no se podía iniciar un juego
- Cierre inesperado con juegos que ya se habían desinstalado
- Cierre inesperado sin conexión a Internet, sin adaptador Bluetooth y cuando no se podía abrir una carpeta
- En algunos PC, la búsqueda de juegos no terminaba nunca y usaba toda la memoria
- El indicador de la batería siempre mostraba «crítica»
- Ajustes que no se guardaban nunca: intervalo de lectura, diseño de los botones, notificaciones
- Se escribían claves incorrectas en los ajustes de PCSX2, PPSSPP y Vita3K
- Las copias mostraban «Completado» después de un error y no se podían cancelar
- Al cerrar una ventana se cerraba el programa entero con todas sus ventanas
- Las actualizaciones reemplazaban la lista de aplicaciones por la original
- La instalación de PKG indicaba que había terminado bien después de un error y creaba los elementos dos veces
- Las contraseñas de Wi-Fi se guardaban como texto sin cifrar. Ahora las guarda Windows
- Al desconectar una red Wi-Fi se eliminaba su contraseña guardada
- No se podían conectar mandos ni auriculares Bluetooth
- El emulador de PS1 se cerraba enseguida en los PC en los que nunca se había abierto
- Con las versiones actuales de Windows, Kega Fusion solo mostraba una imagen negra en pantalla completa
- Kega Fusion perdía todas las partidas guardadas, porque sus ajustes contenían una carpeta de otro PC
- Algunos emuladores no podían abrir juegos con caracteres especiales en el nombre
- Los cambios en los ajustes de un emulador se perdían si el emulador seguía abierto

# Cambios internos
- Los textos de los ajustes de los emuladores tienen sus propios archivos de recursos
- Reescritura de VB.NET a C#, y de .NET 9 a .NET 11
- Una sola ventana con páginas reemplaza 25 ventanas
- Todos los textos están en archivos de recursos, y todos los ajustes de los emuladores, en archivos JSON
- El proyecto se compila sin los archivos que faltaban en el repositorio
- Paquetes reemplazados:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> funciones de Bluetooth de Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools y orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> código propio
- Paquetes actualizados:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
