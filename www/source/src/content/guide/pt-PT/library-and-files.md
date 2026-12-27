<!-- source: 7019ce54 -->
# Biblioteca e ficheiros

## Biblioteca

A **Biblioteca** no ecrã inicial tem duas partes:

| Parte | Conteúdo |
|---|---|
| Biblioteca | Tudo o que adicionou: jogos de PC, aplicações e jogos de consola |
| Cópias de jogos | Jogos de consola que o OrbisPro encontra nas suas pastas de cópias de jogos |

### Adicionar jogos de PC e aplicações

1. Abra a biblioteca e prima Options.
2. Escolha **Procurar jogos** ou **Procurar aplicações**.
3. Selecione o que quiser e confirme.

O OrbisPro encontra jogos da Steam, Epic Games, GOG, Ubisoft Connect e Xbox. Nas unidades que selecionar, procura também nas pastas `Games`, `Program Files` e `Program Files (x86)`.

Se faltar um jogo, abra o explorador de ficheiros, selecione o ficheiro `.exe` do jogo, prima Options e escolha **Adicionar à biblioteca**.

### Adicionar jogos de consola

1. Copie as suas imagens de disco, ROMs ou jogos extraídos para a pasta `Games` do OrbisPro. Esta contém uma pasta para cada consola.
2. Abra **Biblioteca > Cópias de jogos**. O OrbisPro lê os ficheiros e mostra o título e a consola.
3. Prima triângulo (Y nos comandos de Xbox, A no teclado) para adicionar um jogo à biblioteca e ao ecrã inicial.

Os seus jogos podem ficar noutros locais. Prima Options na lista de cópias de jogos e escolha **Adicionar pasta de cópias de jogos**.

Também pode iniciar um jogo diretamente a partir desta lista, sem o adicionar. **Iniciar com**, nas respetivas opções, usa outro emulador apenas desta vez.

Se tiver instalado vários emuladores para um jogo, abra as opções do jogo na biblioteca e escolha **Escolher emulador**. Consulte [Vários emuladores para uma consola](emulators.md#several-emulators-for-one-console).

O OrbisPro lê o conteúdo de um ficheiro para encontrar a consola, por isso um jogo de PS2 e um jogo de GameCube podem ambos terminar em `.iso`. Se o conteúdo não for claro, o OrbisPro pergunta. Nos jogos com vários ficheiros, utilize o ficheiro `.cue`, `.gdi` ou `.m3u`.

### Capas e fundos

- Jogos de PC: o OrbisPro contém imagens para muitos jogos. Os outros jogos mostram o ícone do respetivo programa.
- Jogos de PS1 e PS2: o OrbisPro transfere a capa da internet.
- Jogos de PS3, PS4, PS5, PSP e PS Vita em pastas: as imagens vêm do jogo.

Pode adicionar as suas próprias imagens. Dê-lhes o nome do programa ou o título do jogo:

| Imagem | Pasta | Nome do ficheiro para `MyGame.exe` |
|---|---|---|
| Ícone | `Assets\GameIcons` | `MyGame_icon.jpg` ou `MyGame_icon.png` |
| Fundo | `Assets\GameBackgrounds` | `MyGame_BG.jpg` ou `MyGame_BG.png` |

Prima F1 (L1 e R1 ao mesmo tempo) no ecrã inicial para carregar as novas imagens.

## Explorador de ficheiros

![Explorador de ficheiros](images/file-browser.jpg)

As unidades e a pasta do OrbisPro estão à esquerda. Prima para a esquerda para escolher outra.

O botão para selecionar abre um ficheiro com a parte certa do OrbisPro:

| Ficheiro | O que acontece |
|---|---|
| Programa (`.exe`) | É iniciado |
| Imagem de disco, ROM ou pasta de jogo | É iniciada no emulador certo |
| Pacote de PS4 ou PS5 (`.pkg`) | Abre-se o [instalador de pacotes](emulators.md#ps4-and-ps5-packages) |
| Vídeo ou música | Abre-se o [leitor de multimédia](media-and-web.md#media-player) |
| Imagem | Abre-se o [visualizador de imagens](media-and-web.md#picture-viewer) |

O menu de opções oferece mais:

- **Iniciar com**: escolha o emulador só para este arranque.
- **Adicionar à biblioteca**, **Adicionar às aplicações** e **Adicionar todos os jogos desta pasta**.
- **Copiar** e **Mover**: selecione um ou mais itens, abra a pasta de destino e escolha **Colar**. Se já existir um ficheiro com o mesmo nome, o OrbisPro pergunta se deve manter ambos ou substituir o antigo.
- **Eliminar**: move o item para a Reciclagem após uma pergunta.
- **Nova pasta** e **Informações**.
- **Abrir no Windows**: utiliza o programa que o Windows atribuiu ao ficheiro.

Os itens com o mesmo nome de pastas diferentes recebem um número, por isso nada se perde. As cópias continuam em segundo plano quando sai da página. Encontra-as em **Transferências** no ecrã inicial.
