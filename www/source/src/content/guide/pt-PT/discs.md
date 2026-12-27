<!-- source: 80309e4b -->
# Discos

Insira um disco de jogo, e o OrbisPro mostra-o no início do ecrã inicial com o título e a consola. Selecione-o para iniciar o jogo. Pode ejetar o disco nas opções dele.

| Consola | Como funciona | O que precisa |
|---|---|---|
| PlayStation | Inicia a partir da unidade no ePSXe | Ficheiro de BIOS |
| PlayStation 2 | Inicia a partir da unidade no PCSX2 | Ficheiro de BIOS |
| PlayStation 3 | Inicia a partir da unidade no RPCS3 | Uma unidade Blu-ray que leia discos de PS3 e a chave do disco em `System\Emulators\rpcs3\data\redump` |
| Mega CD | Inicia a partir da unidade no Kega Fusion | Ficheiros de BIOS |
| PC Engine CD | O OrbisPro copia o disco para o PC e adiciona o jogo à biblioteca. Só o antigo Mednafen 0.9 o inicia a partir da unidade | `syscard3.pce` |
| Saturn | O OrbisPro copia o disco para o PC e adiciona o jogo à biblioteca | Mednafen 1.21 ou posterior, ficheiro de BIOS |
| Dreamcast | Só os discos CD-R iniciam a partir da unidade no Flycast | Nada |

Consulte [Emuladores](emulators.md) para mais informações sobre os ficheiros de BIOS.

## O que as unidades de PC não conseguem ler

- **Dreamcast (GD-ROM):** uma unidade de PC só lê a pequena parte interior de um disco original. O jogo está na parte exterior. Utilize uma imagem de disco.
- **GameCube e Wii:** as unidades de PC não leem estes discos. Utilize uma imagem de disco.
- **Xbox e Xbox 360:** as unidades de PC não encontram o jogo nestes discos. Utilize uma imagem de disco.

## Copiar um disco

Para discos de Saturn e PC Engine, o OrbisPro abre a página **Copiar disco**.

1. Confirme a cópia. O disco é copiado para a pasta da consola em `Games`.
2. Aguarde até a cópia estar concluída. A cópia continua em segundo plano quando sai da página.
3. Inicie o jogo a partir da biblioteca. Já não precisa do disco.

Os discos riscados podem interromper a cópia. Limpe o disco e tente novamente.
