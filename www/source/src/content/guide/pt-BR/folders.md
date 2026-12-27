<!-- source: f5982af7 -->
# Pastas e arquivos

O OrbisPro mantém tudo na própria pasta.

| Pasta ou arquivo | Conteúdo |
|---|---|
| `OrbisPro.exe` e outros arquivos | O programa |
| `Apps\AppsList.json` | Seus aplicativos |
| `Games\GamesList.json` | Seus jogos |
| `Games\PS1`, `Games\PS2` e outras | Local para suas imagens de disco e ROMs |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Imagens dos jogos. As capas da internet ficam em `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Configurações do OrbisPro |
| `System\Folders.json` | Suas pastas na tela principal |
| `System\Emulators` | Emuladores com suas configurações, arquivos de BIOS e jogos salvos |
| `System\Backgrounds` | Planos de fundo animados |
| `System\Downloads` | Downloads, a não ser que você tenha escolhido outra pasta |
| `System\Emulators\Versions.json` | Versões dos emuladores que o OrbisPro instalou |
| `System\Cache` | Listas de títulos de jogos, imagens de jogos, links para jogos com caracteres especiais no nome e atualizações incompletas. Você pode excluir esta pasta enquanto o OrbisPro está fechado |
| `System\WebView2` | Cookies e outros dados do navegador de internet |
| `System\Logs` | Arquivos de log |

## Backup

Para salvar sua configuração, copie estes arquivos enquanto o OrbisPro está fechado:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Para os jogos salvos e os arquivos de BIOS, copie também `System\Emulators`.

## Mover o OrbisPro

Feche o OrbisPro e mova a pasta inteira. Os itens da biblioteca contêm o caminho completo de um jogo. Se os seus jogos estiverem dentro da pasta movida, adicione-os novamente.

## Arquivos corrompidos

Se o OrbisPro não conseguir ler uma das suas listas, ele começa com uma lista vazia e mantém o arquivo antigo com a extensão `.damaged`. Você pode reparar esse arquivo com um editor de texto e dar a ele o nome original novamente.
