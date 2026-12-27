<!-- source: d223ef57 -->
# Instalación

## Qué necesitas

| | Mínimo | Recomendado |
|---|---|---|
| Sistema | Windows 10 versión 1809 o Windows 11, de 64 bits | Windows 11 de 64 bits |
| Procesador | 4 núcleos con AVX | 6 núcleos o más con AVX2 |
| Tarjeta gráfica | OpenGL 4.3 | Vulkan 1.3 |
| Memoria RAM | 8 GB | 16 GB |
| Pantalla | 1280x720 | 1920x1080 o más |

El procesador y la tarjeta gráfica son importantes para los emuladores. Los juegos de PS5 necesitan una PC rápida con Vulkan 1.3. OrbisPro en sí también funciona en PC más lentas.

Instala primero este programa:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Estos componentes solo hacen falta en algunos casos:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) para el navegador web. Windows 11 y la mayoría de las PC con Windows 10 ya lo tienen.
- Media Feature Pack para los fondos animados en las ediciones “N” de Windows. Lo encontrarás en la Configuración de Windows, en las características opcionales.
- La [fuente SST](https://font.download/font/sst) si quieres el tipo de letra de PS4. OrbisPro la usa en cuanto está instalada en Windows.

## Instalar OrbisPro

1. Abre la [última versión](https://github.com/SvenGDK/OrbisPro/releases/latest) y descarga todos los archivos cuyo nombre empieza con `OrbisPro`.
2. Ponlos en la misma carpeta y abre el archivo `.exe`. Este archivo extrae OrbisPro.
3. Mueve la carpeta extraída a una unidad con espacio suficiente, por ejemplo a `D:\OrbisPro`. Evita las carpetas de OneDrive y las carpetas temporales, porque RPCS3 no se inicia en ellas.
4. Abre `OrbisPro.exe`.

Windows pide permiso en cada inicio. OrbisPro necesita permisos de administrador para buscar juegos en todas las carpetas y para iniciar todos los programas.

Continúa con el [primer inicio](first-start.md). Los emuladores para tus consolas vienen después: OrbisPro [los instala por ti](emulators.md#install-and-update-emulators).

## Actualizar desde la versión 0.4.1 o anterior

Abre **OrbisPro Update** en la pantalla de inicio. OrbisPro descarga el actualizador, lo inicia y se cierra. El actualizador trabaja después sin hacer preguntas:

1. Descarga la nueva versión y la verifica.
2. Instala .NET Desktop Runtime 11 de Microsoft si tu PC no lo tiene.
3. Reemplaza los archivos del programa y vuelve a iniciar OrbisPro.

Si la búsqueda de actualizaciones no funciona, descarga [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), cópialo en la carpeta donde está `OrbisPro.exe` e inícialo desde ahí.

Tu configuración, tu biblioteca, tus juegos, los emuladores y las partidas guardadas se conservan. El actualizador elimina los archivos del programa que OrbisPro ya no necesita. Si algo sale mal, restaura la versión anterior, incluso después de un corte de luz.

## Actualizaciones posteriores

Abre **Actualizar OrbisPro** en la pantalla de inicio, o **Configuración > Sistema > Buscar actualizaciones**. OrbisPro descarga la nueva versión, la verifica, reemplaza sus propios archivos y se inicia de nuevo. Puedes cancelar la descarga en cualquier momento.

## Reparar OrbisPro

¿OrbisPro no se inicia porque faltan archivos o están dañados? Inicia `OrbisProUpdate.exe` en la carpeta de OrbisPro y elige **Volver a instalar**. Si el archivo no está ahí, [descárgalo](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) y cópialo en la carpeta. Tu configuración y tus juegos se conservan.

Si se interrumpió una actualización, por ejemplo porque se apagó la PC, inicia OrbisPro u `OrbisProUpdate.exe`. Los dos restauran la versión anterior a la actualización.

## Eliminar OrbisPro

Elimina la carpeta de OrbisPro. Contiene todo lo que guarda OrbisPro, incluidos los emuladores y sus partidas guardadas.

Tres emuladores también guardan datos en otros lugares:

| Emulador | Lugar |
|---|---|
| ePSXe | Clave del Registro de Windows `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 y posteriores | `Documents\PCSX2`, salvo si PCSX2 se ejecuta en modo portátil |
| Vita3K | `%APPDATA%\Vita3K`, salvo si Vita3K se ejecuta en modo portátil |
