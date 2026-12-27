<!-- source: 5fdb34b8 -->
# Compilar el código fuente

## Herramientas

- Windows 10 versión 1809 o posterior, de 64 bits
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Opcional: Visual Studio 2026 con la carga de trabajo **Desarrollo de escritorio de .NET**
- Solo para el actualizador terminado: la carga de trabajo **Desarrollo para el escritorio con C++**

## Compilar

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

El programa está en `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

El repositorio no contiene los fondos, las imágenes de los juegos ni los emuladores. Para probar una compilación con los archivos de una instalación existente, asigna su carpeta a la variable de entorno `ORBISPRO_DATA`:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Proyectos

| Proyecto | Contenido |
|---|---|
| `OrbisPro` | La aplicación (C#, WPF) |
| `OrbisProUpdate` | El actualizador para versiones hasta la 0.4.1 y para reparaciones (C#, un solo archivo que funciona sin .NET) |
| `LibOrbisPkg` | Biblioteca para paquetes de PS4 de [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg), LGPL-3.0. Las fechas y los nombres ya no dependen del idioma de Windows |

## Actualizador

Este comando crea el archivo `OrbisProUpdate.exe` terminado:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro y el actualizador comparten el código de `OrbisPro\Updates`. Los dos comparan su versión con `LatestBuild.txt`, en la carpeta principal del repositorio, e instalan el archivo `Update.zip` que está al lado.

## Estructura de la aplicación

| Carpeta | Contenido |
|---|---|
| `Shell` | La ventana, sus páginas, los diálogos, la entrada de texto y los mensajes |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | Las páginas |
| `Controls`, `Themes` | Elementos de la interfaz y estilos compartidos |
| `Input` | Controles e íconos de los botones |
| `Emulators` | Una clase para cada emulador: carpetas, tipos de archivo, línea de comandos, verificación del BIOS y el lugar de su última versión |
| `Updates` | Descarga, verifica e instala versiones nuevas. También forma parte del actualizador |
| `Services` | Todo lo que no tiene interfaz: biblioteca, imágenes de disco, búsqueda de juegos, sesiones, red, sonido |
| `Tasks` | Descargas, copias e instalaciones en segundo plano |
| `Config` | Editores de archivos de configuración INI, TOML, YAML, JSON y otros |
| `Localization` | Textos en todos los idiomas, fuentes y dirección de escritura |
| `Typing` | Teclas del teclado en pantalla y reglas para el coreano, el japonés y el chino |

Algunas reglas que mantienen el código sencillo:

- Hay una sola ventana. Cada página deriva de `OrbisPage` y recibe sus botones a través de `OnButton`. El teclado, el mouse y los controles llegan siempre como `PadButton`.
- El trabajo lento se ejecuta en segundo plano. El trabajo que dura más de unos segundos deriva de `BackgroundTask`.
- Los textos van en `Localization`, no en el código.
- Las advertencias cuentan como errores.

## Agregar un idioma

`xx` es el código del idioma, por ejemplo `fr` o `pt-BR`.

1. Copia `OrbisPro\Localization\Strings.resx` como `Strings.xx.resx` y traduce los valores. Conserva los marcadores, como `{0}`.
2. Copia `OrbisPro\Localization\Options.resx` como `Options.xx.resx`. Contiene los textos de las opciones de los emuladores. El texto en inglés es la clave. Una palabra detrás de `|` solo explica la clave, así que no la incluyas en la traducción.
3. Copia `OrbisProUpdate\Texts\en.txt` como `xx.txt` y traduce los textos del actualizador.
4. Agrega el código a `LanguageCodes.cs`, el nombre del idioma a la lista `Languages` de `Loc.cs`, y el código a `SatelliteResourceLanguages` en `OrbisPro.csproj`.
5. Agrega las teclas del teclado en pantalla a `Typing\KeyboardLayout.cs`, y a `Emulators\ConsoleLanguage.cs` el número que las consolas usan para el idioma.

Si falta un texto, se usa el inglés. Los idiomas que se escriben de derecha a izquierda no necesitan nada más: la ventana refleja sus páginas por sí sola.

## Cambiar las opciones de los emuladores

Las páginas de las opciones de los emuladores vienen de los archivos JSON de `Settings\Definitions`. Cada entrada indica la sección y la clave en el archivo de configuración del emulador:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Los textos están en inglés. Sus traducciones están en los archivos `Options` de la carpeta `Localization`.

| Tipo | Significado |
|---|---|
| `bool` | Activado o desactivado |
| `choice` | Una lista de valores en `choices` |
| `number` | Un número con `min`, `max` y `step` |
| `text` | Texto libre |
| `files` | Uno de los archivos de `folder` que coinciden con `pattern` |
| `folder` | Una carpeta que selecciona el usuario |

## Agregar un emulador

1. Deriva una clase de `Emulator` en la carpeta `Emulators`. Indica la carpeta, el programa, las consolas, los tipos de archivo y la fuente de sus descargas, y crea la línea de comandos.
2. Agrégala a `EmulatorCatalog`.
3. Para sus opciones, agrega un archivo a `Settings\Definitions` y una entrada en `EmulatorSettings.cs`.
