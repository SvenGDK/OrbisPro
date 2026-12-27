<!-- source: 80309e4b -->
# Discos

Insira um disco de jogo, e o OrbisPro o mostra no início da tela principal com o título e o console. Selecione-o para iniciar o jogo. Você pode ejetar o disco nas opções dele.

| Console | Como funciona | O que precisa |
|---|---|---|
| PlayStation | Inicia direto da unidade no ePSXe | Arquivo de BIOS |
| PlayStation 2 | Inicia direto da unidade no PCSX2 | Arquivo de BIOS |
| PlayStation 3 | Inicia direto da unidade no RPCS3 | Uma unidade de Blu-ray que leia discos de PS3 e a chave do disco em `System\Emulators\rpcs3\data\redump` |
| Mega CD | Inicia direto da unidade no Kega Fusion | Arquivos de BIOS |
| PC Engine CD | O OrbisPro copia o disco para o PC e adiciona o jogo à biblioteca. Só o antigo Mednafen 0.9 inicia o disco direto da unidade | `syscard3.pce` |
| Saturn | O OrbisPro copia o disco para o PC e adiciona o jogo à biblioteca | Mednafen 1.21 ou posterior, arquivo de BIOS |
| Dreamcast | Só discos CD-R iniciam direto da unidade no Flycast | Nada |

Veja [Emuladores](emulators.md) para mais informações sobre os arquivos de BIOS.

## O que as unidades de PC não conseguem ler

- **Dreamcast (GD-ROM):** uma unidade de PC só lê a pequena parte interna de um disco original. O jogo está na parte externa. Use uma imagem de disco.
- **GameCube e Wii:** as unidades de PC não leem esses discos. Use uma imagem de disco.
- **Xbox e Xbox 360:** as unidades de PC não encontram o jogo nesses discos. Use uma imagem de disco.

## Copiar um disco

Para discos de Saturn e PC Engine, o OrbisPro abre a página **Copiar disco**.

1. Confirme a cópia. O disco é copiado para a pasta do console em `Games`.
2. Aguarde até a cópia terminar. Ela continua em segundo plano quando você sai da página.
3. Inicie o jogo pela biblioteca. Você não precisa mais do disco.

Discos riscados podem interromper a cópia. Limpe o disco e tente novamente.
