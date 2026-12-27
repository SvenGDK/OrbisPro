<!-- source: f5982af7 -->
# Pastas e ficheiros

O OrbisPro guarda tudo na sua própria pasta.

| Pasta ou ficheiro | Conteúdo |
|---|---|
| `OrbisPro.exe` e outros ficheiros | O programa |
| `Apps\AppsList.json` | As suas aplicações |
| `Games\GamesList.json` | Os seus jogos |
| `Games\PS1`, `Games\PS2` e outras | Local para as suas imagens de disco e ROMs |
| `Assets\GameIcons`, `Assets\GameBackgrounds` | Imagens dos jogos. As capas da internet estão em `Assets\GameIcons\Covers` |
| `System\Settings.ini` | Definições do OrbisPro |
| `System\Folders.json` | As suas pastas no ecrã inicial |
| `System\Emulators` | Emuladores com as respetivas definições, ficheiros de BIOS e jogos guardados |
| `System\Backgrounds` | Fundos animados |
| `System\Downloads` | Transferências, exceto se escolheu outra pasta |
| `System\Emulators\Versions.json` | Versões dos emuladores que o OrbisPro instalou |
| `System\Cache` | Listas de títulos de jogos, imagens de jogos, ligações para jogos com carateres especiais no nome e atualizações inacabadas. Pode eliminá-la enquanto o OrbisPro está fechado |
| `System\WebView2` | Cookies e outros dados do navegador de internet |
| `System\Logs` | Ficheiros de registo |

## Cópia de segurança

Para guardar a sua configuração, copie estes ficheiros enquanto o OrbisPro está fechado:

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

Para os jogos guardados e os ficheiros de BIOS, copie também `System\Emulators`.

## Mover o OrbisPro

Feche o OrbisPro e mova a pasta completa. Os itens da biblioteca contêm o caminho completo de um jogo. Se os seus jogos estiverem dentro da pasta movida, adicione-os novamente.

## Ficheiros danificados

Se o OrbisPro não conseguir ler uma das suas listas, começa com uma lista vazia e mantém o ficheiro antigo com a extensão `.damaged`. Pode reparar este ficheiro com um editor de texto e voltar a dar-lhe o nome original.
