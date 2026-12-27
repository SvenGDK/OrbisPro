<!-- source: f5982af7 -->
# Carpetas y archivos

OrbisPro lo guarda todo en su propia carpeta.

| Carpeta o archivo | Contenido |
|---|---|
| `OrbisPro.exe` y otros archivos | El programa |
| `Apps\AppsList.json` | Tus aplicaciones |
| `Games\GamesList.json` | Tus juegos |
| `Games\PS1`, `Games\PS2` y otras | Lugar para tus imágenes de disco y ROM |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Imágenes de los juegos. Las carátulas de Internet están en `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Ajustes de OrbisPro |
| `System\Folders.json` | Tus carpetas de la pantalla de inicio |
| `System\Emulators` | Emuladores con sus ajustes, archivos de BIOS y partidas guardadas |
| `System\Backgrounds` | Fondos animados |
| `System\Downloads` | Descargas, si no has elegido otra carpeta |
| `System\Emulators\Versions.json` | Versiones de los emuladores que ha instalado OrbisPro |
| `System\Cache` | Listas de títulos de juegos, imágenes de juegos, enlaces a juegos con caracteres especiales en el nombre y actualizaciones sin terminar. Puedes eliminarla mientras OrbisPro está cerrado |
| `System\WebView2` | Cookies y otros datos del navegador web |
| `System\Logs` | Archivos de registro |

## Copia de seguridad

Para guardar tu configuración, copia estos archivos mientras OrbisPro está cerrado:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Para las partidas guardadas y los archivos de BIOS, copia también `System\Emulators`.

## Mover OrbisPro

Cierra OrbisPro y mueve la carpeta completa. Los elementos de la biblioteca contienen la ruta completa de cada juego. Si tus juegos están dentro de la carpeta que has movido, añádelos de nuevo.

## Archivos dañados

Si OrbisPro no puede leer una de sus listas, empieza con una vacía y conserva el archivo anterior con la extensión `.damaged`. Puedes reparar ese archivo con un editor de texto y devolverle su nombre original.
