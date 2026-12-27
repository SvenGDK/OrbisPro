<!-- source: b08b7c34 -->
# Resolução de problemas

## Ficheiros de registo

O OrbisPro regista os problemas em `System\Logs`. Há um ficheiro para cada dia, e o `Update.log` para o programa de atualização. Anexe o ficheiro quando [comunicar um problema](https://github.com/SvenGDK/OrbisPro/issues). Contém nomes de jogos e de pastas do seu PC, por isso verifique-o antes de o publicar.

## Arranque

| Problema | Solução |
|---|---|
| O Windows indica que falta o .NET | Instale o [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Não acontece nada | Não é possível abrir o OrbisPro duas vezes. Procure-o na barra de tarefas. Se não reagir, termine o `OrbisPro.exe` no Gestor de Tarefas |
| O OrbisPro não arranca após uma atualização, ou há ficheiros em falta | Inicie o `OrbisProUpdate.exe` na pasta do OrbisPro e escolha **Instalar novamente**. Consulte [Reparar o OrbisPro](installation.md#repair-orbispro) |
| O Windows pede autorização em cada arranque | O OrbisPro precisa de direitos de administrador para procurar em todas as pastas e para iniciar todos os programas |
| O fundo fica escuro | As edições «N» do Windows precisam do Media Feature Pack. Sem ele, escolha uma imagem como fundo |

## Comando

| Problema | Solução |
|---|---|
| Cada botão funciona duas vezes | Feche o DS4Windows e programas semelhantes. O OrbisPro não precisa deles |
| O comando não reage | Abra **Definições > Definições do comando > Testar comando**. Se não aparecer aí, ligue-o por cabo |
| Um comando de PS3 não reage | Precisa do controlador DsHidMini. Consulte [Controlos](controls.md#special-controllers) |
| Não é possível emparelhar um novo comando Bluetooth | Mantenha premidos Share (Create) e o botão PS até a luz piscar rapidamente, e mantenha o comando perto do PC. Se o OrbisPro indicar que o Windows está ocupado, desative e volte a ativar o Bluetooth, ou reinicie o PC |
| Um comando Bluetooth emparelhado não se liga | Prima o respetivo botão PS ou Xbox. É o comando que tem de iniciar a ligação |
| Os símbolos não correspondem ao comando | Escolha outro esquema em **Definições > Definições do comando > Símbolos dos botões** |
| O comando funciona no OrbisPro, mas não num jogo | Configure-o no emulador: abra **Definições > Emuladores**, selecione o emulador e depois o primeiro item, por exemplo, **Abrir o RPCS3** |

## Jogos

| Problema | Solução |
|---|---|
| Aparece a mensagem «Fechou logo após o arranque» | O emulador encontrou um problema. Abra o próprio emulador e inicie aí o jogo para ver a mensagem dele |
| Aparece a mensagem «... foi fechado devido a um erro» | O emulador não suporta algo de que o jogo precisa, ou encontrou um problema. Procure uma atualização do emulador, ou escolha outro nas opções do jogo |
| O OrbisPro pede para mudar o nome de um ficheiro | Alguns emuladores mais antigos só reconhecem os carateres do idioma do seu Windows. Mude o nome do ficheiro `.cue`, por exemplo, para `Game.cue`, mas mantenha os nomes dos ficheiros ao lado |
| Um jogo de PS5 não arranca ou mostra erros | Instale o outro emulador, ou a atualização dele, em **Definições > Emuladores > Configurar emuladores**. Depois, escolha-o nas opções do jogo |
| Falta um ficheiro de BIOS | Copie-o para a pasta indicada na mensagem. Consulte [Emuladores](emulators.md#bios-files) |
| Uma imagem de PS3 não arranca | As imagens encriptadas precisam de uma chave. Consulte [Emuladores](emulators.md#ps3-disc-images) |
| O RPCS3 indica que não deve ser executado a partir de um local temporário | Mova a pasta do OrbisPro para fora das pastas temporárias e das pastas do OneDrive |
| Um jogo de PC não é encontrado | Adicione o ficheiro `.exe` do jogo no explorador de ficheiros: prima Options e escolha **Adicionar à biblioteca** |
| A cópia de um jogo não está na lista | Abra **Biblioteca > Cópias de jogos**, prima Options e adicione a pasta dela. Os ficheiros comprimidos, como `.zip` e `.7z`, têm de ser extraídos primeiro |
| O botão PS ou Xbox não sai do jogo | Alguns jogos com proteção própria bloqueiam todos os outros programas. Feche o jogo no menu do próprio jogo |
| Um jogo perde a ligação online após uma pausa | O jogo para por completo enquanto está no ecrã inicial. Inicie-o novamente |

## Rede

| Problema | Solução |
|---|---|
| A lista de redes Wi-Fi está vazia | O Windows 11 só as mostra aos programas que podem utilizar a localização. Nas definições do Windows, em **Privacidade e segurança > Localização**, ative **Serviços de localização** e **Permitir que as aplicações de ambiente de trabalho acedam à sua localização** |
| Não é possível utilizar uma rede Wi-Fi | Nas redes com nome de utilizador ou certificado, estabeleça a ligação uma vez nas definições do Windows. Depois disso, o OrbisPro consegue ligar-se |
| Não é possível transferir um emulador | O GitHub só responde a 60 pedidos por hora. Tente novamente mais tarde, ou transfira o emulador do site oficial e copie-o para a respetiva pasta |
| Faltam unidades de rede no explorador de ficheiros | O Windows não mostra as unidades de rede a programas com direitos de administrador. Copie os ficheiros para uma unidade local |

## Começar com novas definições

Feche o OrbisPro e mude o nome de `System\Settings.ini`. O OrbisPro começa depois com a configuração. A sua biblioteca é mantida.
