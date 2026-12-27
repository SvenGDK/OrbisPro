<!-- source: 8244e37b -->
# Emuladores

O OrbisPro inicia jogos de consola com outros programas, os emuladores. O OrbisPro também os pode instalar e atualizar, e alterar as respetivas definições.

## Instalar e atualizar emuladores

![Configuração dos emuladores](images/emulators.jpg)

1. Abra **Definições > Emuladores > Configurar emuladores**. A página lista todos os emuladores e mostra o que falta.
2. Selecione um emulador e escolha **Instalar**. O OrbisPro transfere a versão mais recente da fonte oficial, verifica-a e coloca-a na respetiva pasta.
3. Prima quadrado (X nos comandos de Xbox, S no teclado) para procurar atualizações. Selecione um emulador com uma versão mais recente para a instalar, ou escolha **Instalar todas as atualizações** no menu de opções.

Uma atualização mantém as suas definições, os jogos guardados e os ficheiros de BIOS. Só o PCSX2 1.6, o Mednafen 0.9 e a versão original do Xenia começam com novas definições após a atualização, e o OrbisPro avisa antes. Se algo correr mal, o OrbisPro restaura a versão antiga. O OrbisPro só instala atualizações quando as pedir.

Se iniciar um jogo e o emulador estiver em falta, o OrbisPro propõe instalá-lo.

Também pode copiar um emulador para a respetiva pasta.

## Consolas suportadas

| Consola | Emulador | Pasta em `System\Emulators` | Tipos de ficheiro |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue, bin, iso, img, ccd, mds, mdf, nrg, ecm. Com **Iniciar com** também pbp e cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso, bin, img, mdf, iso.gz, cso, elf e, a partir da versão 1.7, chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso, pastas de jogos |
| PlayStation 4 | shadPS4 | `shadps4` | pkg (instala o jogo), pastas de jogos |
| PlayStation 5 | KytyPS5 | `KytyPS5` | Pastas de jogos, zar |
| PlayStation 5, PlayStation 4 | SharpEmu | `SharpEmu` | pkg (instala jogos de PS5), pastas de jogos, zar, exfat |
| PSP | PPSSPP | `ppsspp` | iso, cso, chd, pbp, pastas de jogos |
| PS Vita | Vita3K | `vita3k` | vpk, pastas de jogos |
| GameCube, Wii | Dolphin | `Dolphin` | iso, gcm, rvz, wia, gcz, wbfs, ciso, tgc, wad, dol |
| Mega Drive, 32X, Mega CD, Master System, Game Gear | Kega Fusion | `Fusion` | md, gen, smd, bin, 32x, sms, gg, sg, sc, cue, iso |
| NES, SNES, Game Boy, Game Boy Advance, Virtual Boy, PC Engine, Neo Geo Pocket, Lynx, WonderSwan | Mednafen | `mednafen` | nes, fds, sfc, smc, gb, gbc, gba, vb, pce, sgx, cue, ngp, ngc, lnx, ws, wsc |
| Saturn | Mednafen 1.21 ou posterior | `mednafen` | cue, ccd, toc, m3u |
| Dreamcast | Flycast | `Flycast` | cdi, gdi, chd, cue |
| Xbox | xemu | `xemu` | iso (imagens do disco completo e imagens XISO) |
| Xbox 360 | Xenia Canary ou Xenia | `Xenia` | iso, xex, zar e jogos transferidos, que não têm extensão de ficheiro |

O Xenia pode mostrar um aviso no primeiro arranque. Responda-lhe uma vez com o rato ou o teclado.

## Vários emuladores para uma consola

Os jogos de PS5 funcionam no KytyPS5 e no SharpEmu, os jogos de PS4 no shadPS4 e no SharpEmu. Sem uma escolha, o OrbisPro usa o SharpEmu para os jogos de PS5 e o shadPS4 para os jogos de PS4. Se tiver instalado ambos, pode escolher:

- **Para todos os jogos de uma consola:** abra **Definições > Emuladores > Emuladores preferidos** e escolha um.
- **Para um só jogo:** abra as opções do jogo e escolha **Escolher emulador**.

A página **Informações**, nas opções de um jogo, mostra se ele funciona bem em cada emulador, desde que os autores dos emuladores tenham publicado resultados.

## PlayStation 5

Os emuladores da PS5 são recentes. Alguns jogos são jogáveis, outros só chegam ao menu ou ainda não arrancam. Se um jogo tiver problemas, experimente o outro emulador e instale novas versões de vez em quando.

Ambos os emuladores precisam de uma placa gráfica com Vulkan 1.3 e de um controlador atual. Não precisam de nenhum ficheiro de BIOS nem de software do sistema.

- Copie jogos extraídos para `Games\PS5` ou adicione a pasta deles em **Biblioteca > Cópias de jogos**. Uma pasta de jogo contém o ficheiro `eboot.bin`.
- Os jogos num ficheiro `.zar` iniciam nos dois emuladores, as imagens `.exfat` iniciam no SharpEmu.
- Mantenha premidos L1, R1 e R3 no SharpEmu para abrir o menu dele.
- Prima F2 no KytyPS5 para mostrar a taxa de fotogramas e F11 para sair do modo de ecrã inteiro.
- O KytyPS5 precisa de 13 GB de memória livre para cada jogo.

## Ficheiros de BIOS

Alguns emuladores precisam da BIOS da consola. O OrbisPro não fornece estes ficheiros. Copie-os da sua própria consola para a pasta do emulador.

| Consola | Pasta em `System\Emulators` | Ficheiro |
|---|---|---|
| PlayStation | `ePSXe\bios` | Por exemplo, `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | O ficheiro com 4 MB ou mais, por exemplo, `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japão), `mpr-17933.bin` (outras regiões) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` e `xbox_hdd.qcow2` |
| Mega CD | Qualquer uma | Abra o Kega Fusion e selecione os ficheiros em **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Módulos do sistema, necessários para alguns jogos |

O OrbisPro encontra sozinho os ficheiros de BIOS da PlayStation, da PlayStation 2 e da Xbox. Se faltar um ficheiro, mostra uma mensagem com a pasta certa. O ficheiro `xbox_hdd.qcow2` é um disco rígido vazio para a Xbox, que pode transferir [do site do xemu](https://xemu.app/docs/required-files/).

## Software do sistema da PS3 e da PS Vita

1. Abra **Definições > Emuladores > Configurar emuladores** e selecione o RPCS3 ou o Vita3K.
2. Escolha **Transferir software do sistema**. O ficheiro vem do servidor oficial da PlayStation.
3. Escolha **Instalar software do sistema**. O RPCS3 abre-se: confirme o pedido com o rato ou o teclado e feche-o quando terminar. O Vita3K instala o ficheiro em segundo plano, e o OrbisPro mostra o progresso.
4. Para a PS Vita, repita os dois passos com o pacote de tipos de letra.

## Jogos de PS Vita

O primeiro arranque copia o jogo para o Vita3K, por isso demora mais. As pastas de jogos precisam do ficheiro `work.bin` em `sce_sys\package`. Este contém a licença do jogo.

## Imagens de disco de PS3

As imagens de discos de PS3 estão muitas vezes encriptadas. Nesse caso, o RPCS3 precisa da chave do disco. É um ficheiro pequeno com o mesmo nome da imagem e a extensão `.dkey` ou `.key`.

O OrbisPro encontra a chave num destes locais:

- junto da imagem
- numa pasta ao lado da imagem ou ao lado da pasta da imagem, por exemplo, `PS3\Keys` para `PS3\Images\Game.iso`
- em `System\Emulators\rpcs3\data\redump`

As imagens desencriptadas e os jogos extraídos não precisam de chave.

## Pacotes de PS4 e PS5

1. Selecione um ficheiro `.pkg` no explorador de ficheiros. O OrbisPro mostra o conteúdo e se o jogo funciona bem nos emuladores.
2. Escolha **Instalar**. O jogo aparece na biblioteca quando a instalação terminar.

Instale primeiro o jogo e depois as atualizações e os conteúdos adicionais.

O SharpEmu instala os pacotes de PS5. Depois disso, os jogos também funcionam no KytyPS5.

Os pacotes da PlayStation Store estão encriptados para uma só consola, e nenhum PC os consegue abrir. O OrbisPro avisa antes da instalação.

## Definições dos emuladores

**Definições > Emuladores** lista as definições de cada emulador, para que as possa alterar com um comando. O OrbisPro escreve-as nos ficheiros originais do emulador e só altera a linha da definição. Feche o emulador antes de alterar as definições, porque ele guarda os próprios valores quando se fecha.

As novas definições começam no idioma do OrbisPro, se a consola o suportar. Um emulador sem definições cria-as quando o abre uma vez. Para comandos e outras janelas especiais, escolha o primeiro item da lista, por exemplo, **Abrir o RPCS3**. Isto abre o próprio emulador.

O Mednafen não tem uma janela de definições. Pede os botões de um comando quando prime Alt+Shift+1 num jogo em execução.
