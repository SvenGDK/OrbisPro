<!-- source: b08b7c34 -->
# Solución de problemas

## Archivos de registro

OrbisPro anota los problemas en `System\Logs`. Hay un archivo por cada día, y `Update.log` para el actualizador. Adjunta el archivo cuando [reportes un problema](https://github.com/SvenGDK/OrbisPro/issues). Contiene nombres de juegos y carpetas de tu PC, así que revísalo antes de publicarlo.

## Inicio

| Problema | Solución |
|---|---|
| Windows dice que falta .NET | Instala [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| No ocurre nada | OrbisPro no se puede abrir dos veces. Búscalo en la barra de tareas. Si no reacciona, finaliza `OrbisPro.exe` en el Administrador de tareas |
| OrbisPro no se inicia después de una actualización, o faltan archivos | Inicia `OrbisProUpdate.exe` en la carpeta de OrbisPro y elige **Volver a instalar**. Consulta [Reparar OrbisPro](installation.md#repair-orbispro) |
| Windows pide permiso en cada inicio | OrbisPro necesita permisos de administrador para buscar en todas las carpetas y para iniciar todos los programas |
| El fondo se queda oscuro | Las ediciones “N” de Windows necesitan Media Feature Pack. Sin él, elige una imagen como fondo |

## Control

| Problema | Solución |
|---|---|
| Cada botón funciona dos veces | Cierra DS4Windows y programas similares. OrbisPro no los necesita |
| El control no reacciona | Abre **Configuración > Controles > Probar control**. Si no aparece ahí, conéctalo con un cable |
| Un control de PS3 no reacciona | Necesita el driver DsHidMini. Consulta [Botones y teclas](controls.md#special-controllers) |
| No se puede emparejar un control Bluetooth nuevo | Mantén presionados Share (Crear) y el botón PS hasta que la luz parpadee rápido, y deja el control cerca de la PC. Si OrbisPro dice que Windows está ocupado, desactiva el Bluetooth y vuelve a activarlo, o reinicia la PC |
| Un control Bluetooth emparejado no se conecta | Presiona su botón PS o Xbox. El propio control tiene que iniciar la conexión |
| Los símbolos no coinciden con el control | Elige otro diseño en **Configuración > Controles > Íconos de los botones** |
| El control funciona en OrbisPro, pero no en un juego | Configúralo en el emulador: abre **Configuración > Emuladores**, selecciona el emulador y después su primer elemento, por ejemplo **Abrir RPCS3** |

## Juegos

| Problema | Solución |
|---|---|
| Aparece el mensaje “Se cerró justo después de iniciarse” | El emulador encontró un problema. Abre el propio emulador e inicia ahí el juego para ver su mensaje |
| Aparece el mensaje “... se cerró debido a un error” | El emulador no conoce algo que el juego necesita o encontró un problema. Busca una actualización del emulador o elige otro en las opciones del juego |
| OrbisPro te pide que cambies el nombre de un archivo | Algunos emuladores antiguos solo entienden los caracteres del idioma de tu Windows. Cambia el nombre del archivo `.cue`, por ejemplo a `Game.cue`, pero conserva los nombres de los archivos que lo acompañan |
| Un juego de PS5 no se inicia o muestra errores | Instala el otro emulador, o su actualización, en **Configuración > Emuladores > Configurar emuladores**. Después, elígelo en las opciones del juego |
| Falta un archivo de BIOS | Cópialo en la carpeta que muestra el mensaje. Consulta [Emuladores](emulators.md#bios-files) |
| Una imagen de PS3 no se inicia | Las imágenes cifradas necesitan una clave. Consulta [Emuladores](emulators.md#ps3-disc-images) |
| RPCS3 dice que no debe ejecutarse desde una ubicación temporal | Saca la carpeta de OrbisPro de las carpetas temporales y de OneDrive |
| No se encuentra un juego de PC | Agrega su archivo `.exe` en el explorador de archivos: presiona Options y elige **Agregar a la biblioteca** |
| Una copia no está en la lista | Abre **Biblioteca > Copias de juegos**, presiona Options y agrega su carpeta. Los archivos comprimidos, como `.zip` y `.7z`, se deben extraer antes |
| Con el botón PS o Xbox no se sale del juego | Algunos juegos con protección propia bloquean todos los demás programas. Cierra el juego desde su propio menú |
| Un juego pierde la conexión en línea después de una pausa | Se detiene por completo mientras estás en la pantalla de inicio. Inícialo de nuevo |

## Red

| Problema | Solución |
|---|---|
| La lista de redes Wi-Fi está vacía | Windows 11 solo las muestra a los programas que pueden usar la ubicación. En la Configuración de Windows, en **Privacidad y seguridad > Ubicación**, activa **Servicios de ubicación** y **Permitir que las aplicaciones de escritorio accedan a tu ubicación** |
| No se puede usar una red Wi-Fi | Las redes con nombre de usuario o certificado se deben configurar una vez en la Configuración de Windows. Después, OrbisPro puede conectarse |
| No se puede descargar un emulador | GitHub solo responde a 60 solicitudes por hora. Inténtalo de nuevo más tarde, o descarga el emulador desde su sitio web y cópialo en su carpeta |
| Faltan unidades de red en el explorador de archivos | Windows oculta a los programas con permisos de administrador las unidades de red conectadas. Copia los archivos en una unidad local |

## Empezar con una configuración nueva

Cierra OrbisPro y cambia el nombre de `System\Settings.ini`. OrbisPro empieza entonces con la configuración inicial. Tu biblioteca se conserva.
