<!-- source: 8244e37b -->
# Emuladores

O OrbisPro inicia jogos de console com outros programas, os emuladores. Ele também pode instalá-los, atualizá-los e alterar as configurações deles.

## Instalar e atualizar emuladores

![Configuração dos emuladores](images/emulators.jpg)

1. Abra **Configurações > Emuladores > Configurar emuladores**. A página lista todos os emuladores e mostra o que falta.
2. Selecione um emulador e escolha **Instalar**. O OrbisPro baixa a versão mais recente da fonte oficial, verifica os arquivos e os coloca na pasta certa.
3. Pressione quadrado (X nos controles de Xbox, S no teclado) para buscar atualizações. Selecione um emulador com uma versão mais recente para instalá-la, ou escolha **Instalar todas as atualizações** no menu de opções.

Uma atualização mantém suas configurações, os jogos salvos e os arquivos de BIOS. Só o PCSX2 1.6, o Mednafen 0.9 e a versão original do Xenia começam com novas configurações depois da atualização, e o OrbisPro avisa antes. Se algo der errado, o OrbisPro restaura a versão antiga. O OrbisPro só instala atualizações quando você pede.

Se você iniciar um jogo e o emulador dele não estiver instalado, o OrbisPro oferece a instalação.

Você também pode copiar um emulador para a pasta dele.

## Consoles compatíveis

| Console | Emulador | Pasta em `System\Emulators` | Tipos de arquivo |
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
| Xbox 360 | Xenia Canary ou Xenia | `Xenia` | iso, xex, zar e jogos baixados, que não têm extensão de arquivo |

O Xenia pode mostrar um aviso na primeira inicialização. Responda uma vez com o mouse ou o teclado.

## Vários emuladores para um console

Os jogos de PS5 funcionam no KytyPS5 e no SharpEmu, os jogos de PS4 no shadPS4 e no SharpEmu. Sem uma escolha, o OrbisPro usa o SharpEmu para os jogos de PS5 e o shadPS4 para os jogos de PS4. Se você tiver instalado os dois, pode escolher:

- **Para todos os jogos de um console:** abra **Configurações > Emuladores > Emuladores preferidos** e escolha um.
- **Para um só jogo:** abra as opções do jogo e escolha **Escolher emulador**.

A página **Informações**, nas opções de um jogo, mostra se ele funciona bem em cada emulador, desde que os autores dos emuladores tenham publicado resultados.

## PlayStation 5

Os emuladores de PS5 são recentes. Alguns jogos são jogáveis, outros só chegam ao menu ou ainda não iniciam. Se um jogo tiver problemas, tente o outro emulador e instale novas versões de vez em quando.

Os dois emuladores precisam de uma placa de vídeo com Vulkan 1.3 e de um driver atual. Eles não precisam de nenhum arquivo de BIOS nem de software do sistema.

- Copie jogos extraídos para `Games\PS5` ou adicione a pasta deles em **Biblioteca > Backups**. Uma pasta de jogo contém o arquivo `eboot.bin`.
- Jogos em um arquivo `.zar` iniciam nos dois emuladores, imagens `.exfat` iniciam no SharpEmu.
- Segure L1, R1 e R3 no SharpEmu para abrir o menu dele.
- Pressione F2 no KytyPS5 para mostrar a taxa de quadros e F11 para sair do modo de tela cheia.
- O KytyPS5 precisa de 13 GB de memória livre para cada jogo.

## Arquivos de BIOS

Alguns emuladores precisam da BIOS do console. O OrbisPro não fornece esses arquivos. Copie-os do seu próprio console para a pasta do emulador.

| Console | Pasta em `System\Emulators` | Arquivo |
|---|---|---|
| PlayStation | `ePSXe\bios` | Por exemplo, `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | O arquivo com 4 MB ou mais, por exemplo, `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin` (Japão), `mpr-17933.bin` (outras regiões) |
| Xbox | `xemu` | `mcpx_1.0.bin`, `Complex_4627.bin` e `xbox_hdd.qcow2` |
| Mega CD | Qualquer uma | Abra o Kega Fusion e selecione os arquivos em **Options > Set Config > Sega CD** |
| PlayStation 4 | `shadps4\user\sys_modules` | Módulos do sistema, necessários para alguns jogos |

O OrbisPro encontra sozinho os arquivos de BIOS do PlayStation, do PlayStation 2 e do Xbox. Se faltar um arquivo, ele mostra uma mensagem com a pasta certa. O arquivo `xbox_hdd.qcow2` é um disco rígido vazio para o Xbox, que você pode baixar [no site do xemu](https://xemu.app/docs/required-files/).

## Software do sistema do PS3 e do PS Vita

1. Abra **Configurações > Emuladores > Configurar emuladores** e selecione o RPCS3 ou o Vita3K.
2. Escolha **Baixar software do sistema**. O arquivo vem do servidor oficial da PlayStation.
3. Escolha **Instalar software do sistema**. O RPCS3 será aberto: confirme a solicitação com o mouse ou o teclado e feche-o quando terminar. O Vita3K instala o arquivo em segundo plano, e o OrbisPro mostra o andamento.
4. Para o PS Vita, repita os dois passos com o pacote de fontes.

## Jogos de PS Vita

A primeira inicialização copia o jogo para o Vita3K, por isso demora mais. As pastas de jogos precisam do arquivo `work.bin` em `sce_sys\package`. Ele contém a licença do jogo.

## Imagens de disco de PS3

As imagens de discos de PS3 muitas vezes estão criptografadas. Nesse caso, o RPCS3 precisa da chave do disco. É um arquivo pequeno com o mesmo nome da imagem e a extensão `.dkey` ou `.key`.

O OrbisPro encontra a chave em um destes locais:

- junto da imagem
- em uma pasta ao lado da imagem ou ao lado da pasta da imagem, por exemplo, `PS3\Keys` para `PS3\Images\Game.iso`
- em `System\Emulators\rpcs3\data\redump`

Imagens descriptografadas e jogos extraídos não precisam de chave.

## Pacotes de PS4 e PS5

1. Selecione um arquivo `.pkg` no explorador de arquivos. O OrbisPro mostra o conteúdo e se o jogo funciona bem nos emuladores.
2. Escolha **Instalar**. O jogo aparece na biblioteca quando a instalação terminar.

Instale primeiro o jogo e depois as atualizações e os conteúdos adicionais.

O SharpEmu instala os pacotes de PS5. Depois disso, os jogos também funcionam no KytyPS5.

Os pacotes da PlayStation Store são criptografados para um único console, e nenhum PC consegue abri-los. O OrbisPro avisa antes da instalação.

## Configurações dos emuladores

**Configurações > Emuladores** lista as configurações de cada emulador, para que você possa alterá-las com um controle. O OrbisPro grava as alterações nos arquivos originais do emulador e só altera a linha da configuração. Feche o emulador antes de alterar as configurações, porque ele salva os próprios valores quando é fechado.

As novas configurações começam no idioma do OrbisPro, se o console for compatível com ele. Um emulador sem configurações cria as próprias quando você o abre uma vez. Para controles e outras janelas especiais, escolha o primeiro item da lista, por exemplo, **Abrir o RPCS3**. Isso abre o próprio emulador.

O Mednafen não tem uma janela de configurações. Ele pede os botões de um controle quando você pressiona Alt+Shift+1 em um jogo em execução.
