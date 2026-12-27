<!-- source: b08b7c34 -->
# Solução de problemas

## Arquivos de log

O OrbisPro registra os problemas em `System\Logs`. Há um arquivo para cada dia, e o `Update.log` para o atualizador. Anexe o arquivo quando você [relatar um problema](https://github.com/SvenGDK/OrbisPro/issues). Ele contém nomes de jogos e de pastas do seu PC, então confira o conteúdo antes de publicá-lo.

## Inicialização

| Problema | Solução |
|---|---|
| O Windows informa que falta o .NET | Instale o [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe) |
| Nada acontece | Não é possível abrir o OrbisPro duas vezes. Procure-o na barra de tarefas. Se ele não reagir, finalize o `OrbisPro.exe` no Gerenciador de Tarefas |
| O OrbisPro não inicia depois de uma atualização, ou há arquivos ausentes | Inicie o `OrbisProUpdate.exe` na pasta do OrbisPro e escolha **Instalar novamente**. Veja [Reparar o OrbisPro](installation.md#repair-orbispro) |
| O Windows pede permissão a cada inicialização | O OrbisPro precisa de direitos de administrador para buscar em todas as pastas e para iniciar todos os programas |
| O plano de fundo fica escuro | As edições “N” do Windows precisam do Media Feature Pack. Sem ele, escolha uma imagem como plano de fundo |

## Controle

| Problema | Solução |
|---|---|
| Cada botão funciona duas vezes | Feche o DS4Windows e programas parecidos. O OrbisPro não precisa deles |
| O controle não reage | Abra **Configurações > Configurações do controle > Testar controle**. Se ele não aparecer lá, conecte-o por cabo |
| Um controle de PS3 não reage | Ele precisa do driver DsHidMini. Veja [Comandos](controls.md#special-controllers) |
| Não é possível emparelhar um novo controle Bluetooth | Segure Share (Create) e o botão PS até a luz piscar rapidamente e mantenha o controle perto do PC. Se o OrbisPro informar que o Windows está ocupado, desative o Bluetooth e ative-o de novo, ou reinicie o PC |
| Um controle Bluetooth emparelhado não se conecta | Pressione o botão PS ou Xbox dele. É o controle que precisa iniciar a conexão |
| Os símbolos não correspondem ao controle | Escolha outro layout em **Configurações > Configurações do controle > Símbolos dos botões** |
| O controle funciona no OrbisPro, mas não em um jogo | Configure-o no emulador: abra **Configurações > Emuladores**, selecione o emulador e depois o primeiro item, por exemplo, **Abrir o RPCS3** |

## Jogos

| Problema | Solução |
|---|---|
| A mensagem “Fechou logo após iniciar” aparece | O emulador encontrou um problema. Abra o próprio emulador e inicie o jogo nele para ver a mensagem |
| A mensagem “... foi fechado por causa de um erro” aparece | O emulador não é compatível com algo de que o jogo precisa ou encontrou um problema. Busque uma atualização do emulador ou escolha outro nas opções do jogo |
| O OrbisPro pede para você renomear um arquivo | Alguns emuladores mais antigos só reconhecem os caracteres do idioma do seu Windows. Renomeie o arquivo `.cue`, por exemplo, para `Game.cue`, mas mantenha os nomes dos arquivos ao lado dele |
| Um jogo de PS5 não inicia ou mostra erros | Instale o outro emulador, ou a atualização dele, em **Configurações > Emuladores > Configurar emuladores**. Depois, escolha-o nas opções do jogo |
| Falta um arquivo de BIOS | Copie-o para a pasta indicada na mensagem. Veja [Emuladores](emulators.md#bios-files) |
| Uma imagem de PS3 não inicia | Imagens criptografadas precisam de uma chave. Veja [Emuladores](emulators.md#ps3-disc-images) |
| O RPCS3 informa que não deve ser executado em um local temporário | Mova a pasta do OrbisPro para fora das pastas temporárias e das pastas do OneDrive |
| Um jogo de PC não é encontrado | Adicione o arquivo `.exe` do jogo no explorador de arquivos: pressione Options e escolha **Adicionar à biblioteca** |
| Um backup não está na lista | Abra **Biblioteca > Backups**, pressione Options e adicione a pasta dele. Arquivos compactados, como `.zip` e `.7z`, precisam ser extraídos antes |
| O botão PS ou Xbox não sai do jogo | Alguns jogos com proteção própria bloqueiam todos os outros programas. Feche o jogo no menu dele |
| Um jogo perde a conexão online depois de uma pausa | Ele para completamente enquanto você está na tela principal. Inicie-o novamente |

## Rede

| Problema | Solução |
|---|---|
| A lista de redes Wi-Fi está vazia | O Windows 11 só mostra as redes aos programas que podem usar a localização. Nas configurações do Windows, em **Privacidade e segurança > Localização**, ative **Serviços de localização** e **Permitir que os aplicativos da área de trabalho acessem sua localização** |
| Não é possível usar uma rede Wi-Fi | No caso de redes com nome de usuário ou certificado, conecte-se uma vez nas configurações do Windows. Depois disso, o OrbisPro consegue se conectar |
| Não é possível baixar um emulador | O GitHub só responde a 60 solicitações por hora. Tente novamente mais tarde, ou baixe o emulador no site oficial e copie-o para a pasta dele |
| Faltam unidades de rede no explorador de arquivos | O Windows não mostra as unidades de rede a programas com direitos de administrador. Copie os arquivos para uma unidade local |

## Começar com novas configurações

Feche o OrbisPro e renomeie `System\Settings.ini`. O OrbisPro então começa com a configuração inicial. Sua biblioteca é mantida.
