<!-- source: 7019ce54 -->
# Biblioteca e arquivos

## Biblioteca

A **Biblioteca** na tela principal tem duas partes:

| Parte | Conteúdo |
|---|---|
| Biblioteca | Tudo o que você adicionou: jogos de PC, aplicativos e jogos de console |
| Backups | Jogos de console que o OrbisPro encontra nas suas pastas de backups |

### Adicionar jogos de PC e aplicativos

1. Abra a biblioteca e pressione Options.
2. Escolha **Buscar jogos** ou **Buscar aplicativos**.
3. Selecione o que você quiser e confirme.

O OrbisPro encontra jogos da Steam, Epic Games, GOG, Ubisoft Connect e Xbox. Nas unidades que você selecionar, ele também busca nas pastas `Games`, `Program Files` e `Program Files (x86)`.

Se faltar um jogo, abra o explorador de arquivos, selecione o arquivo `.exe` do jogo, pressione Options e escolha **Adicionar à biblioteca**.

### Adicionar jogos de console

1. Copie suas imagens de disco, ROMs ou jogos extraídos para a pasta `Games` do OrbisPro. Ela contém uma pasta para cada console.
2. Abra **Biblioteca > Backups**. O OrbisPro lê os arquivos e mostra o título e o console.
3. Pressione triângulo (Y nos controles de Xbox, A no teclado) para adicionar um jogo à biblioteca e à tela principal.

Seus jogos podem ficar em outros locais. Pressione Options na lista de backups e escolha **Adicionar pasta de backups**.

Você também pode iniciar um backup diretamente, sem adicioná-lo. **Iniciar com**, nas opções dele, usa outro emulador somente desta vez.

Se você tiver instalado vários emuladores para um jogo, abra as opções do jogo na biblioteca e escolha **Escolher emulador**. Veja [Vários emuladores para um console](emulators.md#several-emulators-for-one-console).

O OrbisPro lê o conteúdo de um arquivo para encontrar o console, então tanto um jogo de PS2 quanto um jogo de GameCube podem terminar em `.iso`. Se o conteúdo não for claro, o OrbisPro pergunta a você. Para jogos com vários arquivos, use o arquivo `.cue`, `.gdi` ou `.m3u`.

### Capas e planos de fundo

- Jogos de PC: o OrbisPro contém imagens para muitos jogos. Os outros jogos mostram o ícone do programa deles.
- Jogos de PS1 e PS2: o OrbisPro baixa a capa da internet.
- Jogos de PS3, PS4, PS5, PSP e PS Vita em pastas: as imagens vêm do jogo.

Você pode adicionar suas próprias imagens. Dê a elas o nome do programa ou o título do jogo:

| Imagem | Pasta | Nome do arquivo para `MyGame.exe` |
|---|---|---|
| Ícone | `Assets\GameIcons` | `MyGame_icon.jpg` ou `MyGame_icon.png` |
| Plano de fundo | `Assets\GameBackgrounds` | `MyGame_BG.jpg` ou `MyGame_BG.png` |

Pressione F1 (L1 e R1 ao mesmo tempo) na tela principal para carregar as novas imagens.

## Explorador de arquivos

![Explorador de arquivos](images/file-browser.jpg)

As unidades e a pasta do OrbisPro ficam à esquerda. Pressione para a esquerda para escolher outra.

O botão para selecionar abre um arquivo com a parte certa do OrbisPro:

| Arquivo | O que acontece |
|---|---|
| Programa (`.exe`) | Inicia |
| Imagem de disco, ROM ou pasta de jogo | Inicia no emulador certo |
| Pacote de PS4 ou PS5 (`.pkg`) | Abre no [instalador de pacotes](emulators.md#ps4-and-ps5-packages) |
| Vídeo ou música | Abre no [reprodutor de mídia](media-and-web.md#media-player) |
| Imagem | Abre no [visualizador de imagens](media-and-web.md#picture-viewer) |

O menu de opções oferece mais:

- **Iniciar com**: escolha o emulador só para esta vez.
- **Adicionar à biblioteca**, **Adicionar aos aplicativos** e **Adicionar todos os jogos desta pasta**.
- **Copiar** e **Mover**: selecione um ou mais itens, abra a pasta de destino e escolha **Colar**. Se já existir um arquivo com o mesmo nome, o OrbisPro pergunta se deve manter os dois ou substituir o antigo.
- **Excluir**: move o item para a Lixeira depois de uma pergunta.
- **Nova pasta** e **Informações**.
- **Abrir no Windows**: usa o programa que o Windows associou ao arquivo.

Itens com o mesmo nome de pastas diferentes recebem um número, então nada se perde. As cópias continuam em segundo plano quando você sai da página. Elas ficam em **Downloads** na tela principal.
