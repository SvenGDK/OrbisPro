<!-- source: 407a2b54 -->
# Atualização v0.5.0

- O OrbisPro foi reescrito em C# e precisa do [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- O .NET Framework 3.5 e o DirectX End-User Runtime já não são necessários.
- As definições, a biblioteca, as pastas, os jogos e os emuladores da versão 0.4.1 continuam a funcionar.
- O programa de atualização instala sozinho o .NET Desktop Runtime. Como atualizar: [Instalação](docs/installation.md#update-from-version-041-or-older)

# Novidades
- Jogos de PlayStation 5 com o KytyPS5 e o SharpEmu. Instala pacotes e inicia pastas de jogos e as imagens .zar e .exfat
- Transfere e instala 14 emuladores das respetivas fontes oficiais e atualiza-os quando pedir. Os jogos guardados e os ficheiros de BIOS são mantidos
- Emulador preferido para cada consola e, se quiser, outro para um só jogo
- Mostra se os jogos de PS4 e PS5 funcionam bem em cada emulador
- Mostra uma mensagem quando um emulador é fechado devido a um erro e indica como escolher outro emulador
- 18 idiomas: árabe, chinês (simplificado, tradicional), neerlandês, inglês, francês, alemão, hebraico, italiano, japonês, coreano, polaco, português (Brasil, Portugal), russo, espanhol (Espanha, América Latina) e turco (#14)
- Páginas da direita para a esquerda em árabe e hebraico
- Os comandos de PlayStation 4 e 5, Nintendo Switch e Steam funcionam diretamente, também por Bluetooth. O DS4Windows já não é necessário
- Comandos de PlayStation 3 com o controlador DsHidMini, e alguns modelos sem ele
- Até oito comandos ao mesmo tempo
- Manípulo esquerdo, manípulo direito e repetição automática quando um botão é mantido premido
- Os símbolos dos botões mudam com o dispositivo em uso
- Controlo completo com o rato, e com Enter, Esc, Espaço e F2 no teclado
- Todas as páginas se adaptam a qualquer resolução, proporção da imagem e escala do Windows
- Jogos de Xbox com o xemu, jogos de Xbox 360 com o Xenia (#14) e jogos de Dreamcast com o Flycast
- Reconhece discos de GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox e Xbox 360 (#13). [Discos](docs/discs.md) mostra quais iniciam a partir de uma unidade de PC
- Copia discos que um emulador não consegue ler na unidade
- Instala o software do sistema da PS Vita em segundo plano e mostra o progresso
- Cópias de jogos: lista os jogos de consola na pasta «Games» e nas suas próprias pastas
- Menu do ecrã inicial: notificações, transferências, definições e um menu Energia para suspender, reiniciar e desligar
- Teclado no ecrã para todos os campos de texto, também no navegador de internet, com as letras de todos os idiomas
- Navegador de internet: ponteiro para o manípulo esquerdo, página inicial, zoom, transferências na lista de transferências
- Leitor de multimédia: volume, faixas de áudio, legendas, velocidade, proporção da imagem, música
- Visualizador de imagens: zoom, imagem seguinte e anterior
- Galeria para as pastas de imagens e vídeos
- As atualizações são instaladas dentro do OrbisPro. Cada ficheiro é verificado, e a versão antiga é restaurada após um erro ou uma falha de energia
- Novo programa de atualização (OrbisProUpdate.exe): um único ficheiro que não precisa do .NET, continua transferências interrompidas, remove ficheiros de versões anteriores que já não são utilizados e repara o OrbisPro
- Ficheiros de registo em «System\Logs»

# Concluído
- Ecrã inicial: «Informações» e «Desinstalar» no menu de opções
- Definições: atualização, vídeo, volume das notificações (agora o volume do sistema), teste da internet, estado da ligação, pasta de transferências, intervalo de leitura dos quatro comandos
- Definições dos emuladores RPCS3, Mednafen e Fusion. As definições de todos os emuladores são agora lidas dos ficheiros reais e escritas neles
- Explorador de ficheiros: mover, nova pasta, copiar pastas completas, progresso e cancelar
- Transferências: progresso, cancelar, continuar após uma ligação perdida

# Correções
- Falha após a configuração e em cada arranque em PCs sem Wi-Fi (#10, #12)
- Não era possível concluir a configuração na última página (#11)
- Não era possível adicionar aplicações, e as aplicações removidas voltavam a aparecer (#15)
- Falha em cada arranque depois de selecionar «AutoScaling»
- Sair de um jogo e continuá-lo nunca funcionou
- A consola das imagens de disco nunca era reconhecida
- O OrbisPro deixava de reagir após algumas ações, por exemplo, quando não era possível iniciar um jogo
- Falha com jogos que entretanto tinham sido desinstalados
- Falha sem ligação à internet, sem adaptador Bluetooth e quando não era possível abrir uma pasta
- Em alguns PCs, a procura de jogos nunca terminava e ocupava toda a memória
- O indicador da bateria mostrava sempre «crítica»
- Definições que nunca eram guardadas: intervalo de leitura, esquema de botões, notificações
- Eram escritas chaves erradas nas definições do PCSX2, do PPSSPP e do Vita3K
- As cópias indicavam «concluído» após erros e não podiam ser canceladas
- Fechar uma janela terminava o programa inteiro com todas as suas janelas
- As atualizações substituíam a lista de aplicações pela original
- A instalação de PKG indicava êxito após erros e criava itens em duplicado
- As palavras-passe de Wi-Fi eram guardadas como texto simples. Agora é o Windows que as guarda
- Terminar a ligação a uma rede Wi-Fi eliminava a palavra-passe guardada
- Não era possível ligar comandos e auscultadores Bluetooth
- O emulador de PS1 fechava-se de imediato em PCs em que nunca tinha sido aberto
- O Kega Fusion só mostrava uma imagem preta em ecrã inteiro nas versões atuais do Windows
- O Kega Fusion perdia todos os jogos guardados, porque as definições continham uma pasta de outro PC
- Alguns emuladores não conseguiam abrir jogos com carateres especiais no nome
- As alterações às definições dos emuladores perdiam-se quando o emulador ainda estava aberto

# Alterações internas
- Os textos das definições dos emuladores têm os seus próprios ficheiros de recursos
- Reescrita de VB.NET para C#, de .NET 9 para .NET 11
- Uma janela com páginas substitui 25 janelas
- Todos os textos estão em ficheiros de recursos, todas as definições dos emuladores em ficheiros JSON
- O projeto compila sem os ficheiros que faltavam no repositório
- Pacotes substituídos:
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> funções Bluetooth do Windows
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools e orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip, SharpZipLib -> SharpCompress
  - FontAwesome, DiscUtils, HtmlAgilityPack, GameArchives -> código próprio
- Pacotes atualizados:
  - LibVLCSharp 3.10.2, LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
