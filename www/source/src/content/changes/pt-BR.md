<!-- source: 407a2b54 -->
# Atualização v0.5.0

- O OrbisPro foi reescrito em C# e precisa do [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe).
- O .NET Framework 3.5 e o DirectX End-User Runtime não são mais necessários.
- As configurações, a biblioteca, as pastas, os jogos e os emuladores da versão 0.4.1 continuam funcionando.
- O atualizador instala sozinho o .NET Desktop Runtime. Como atualizar: [Instalação](docs/installation.md#update-from-version-041-or-older)

# Novidades
- Jogos de PlayStation 5 com o KytyPS5 e o SharpEmu. Instala pacotes e inicia pastas de jogos e as imagens .zar e .exfat
- Baixa e instala 14 emuladores das fontes oficiais e os atualiza quando você pedir. Os jogos salvos e os arquivos de BIOS são mantidos
- Emulador preferido para cada console e, se você quiser, outro para um só jogo
- Mostra se os jogos de PS4 e PS5 funcionam bem em cada emulador
- Mostra uma mensagem quando um emulador é fechado por causa de um erro e indica como escolher outro emulador
- 18 idiomas: árabe, chinês (simplificado, tradicional), holandês, inglês, francês, alemão, hebraico, italiano, japonês, coreano, polonês, português (Brasil, Portugal), russo, espanhol (Espanha, América Latina) e turco (#14)
- Páginas da direita para a esquerda em árabe e hebraico
- Os controles de PlayStation 4 e 5, Nintendo Switch e Steam funcionam diretamente, também por Bluetooth. O DS4Windows não é mais necessário
- Controles de PlayStation 3 com o driver DsHidMini, e alguns modelos sem ele
- Até oito controles ao mesmo tempo
- Analógico esquerdo, analógico direito e repetição automática quando você segura um botão
- Os símbolos dos botões mudam com o dispositivo em uso
- Uso completo com o mouse, e com Enter, Esc, Espaço e F2 no teclado
- Todas as páginas se adaptam a qualquer resolução, proporção da tela e escala do Windows
- Jogos de Xbox com o xemu, jogos de Xbox 360 com o Xenia (#14) e jogos de Dreamcast com o Flycast
- Reconhece discos de GameCube, Wii, Dreamcast, Saturn, Mega CD, PS3, Xbox e Xbox 360 (#13). [Discos](docs/discs.md) mostra quais iniciam direto de uma unidade de PC
- Copia discos que um emulador não consegue ler na unidade
- Instala o software do sistema do PS Vita em segundo plano e mostra o andamento
- Backups: lista os jogos de console na pasta “Games” e nas suas próprias pastas
- Menu da tela principal: notificações, downloads, configurações e um menu Energia para suspender, reiniciar e desligar
- Teclado virtual para todos os campos de texto, também no navegador de internet, com as letras de todos os idiomas
- Navegador de internet: ponteiro para o analógico esquerdo, página inicial, zoom, downloads na lista de downloads
- Reprodutor de mídia: volume, faixas de áudio, legendas, velocidade, proporção da tela, música
- Visualizador de imagens: zoom, próxima imagem e imagem anterior
- Galeria para as pastas de imagens e vídeos
- As atualizações são instaladas dentro do OrbisPro. Cada arquivo é verificado, e a versão antiga é restaurada depois de um erro ou de uma queda de energia
- Novo atualizador (OrbisProUpdate.exe): um único arquivo que não precisa do .NET, continua downloads interrompidos, remove arquivos de versões anteriores que não são mais usados e repara o OrbisPro
- Arquivos de log em “System\Logs”

# Concluído
- Tela principal: “Informações” e “Desinstalar” no menu de opções
- Configurações: atualização, vídeo, volume das notificações (agora o volume do sistema), teste da internet, status da conexão, pasta de downloads, intervalo de leitura dos quatro controles
- Configurações dos emuladores RPCS3, Mednafen e Fusion. As configurações de todos os emuladores agora são lidas dos arquivos reais e gravadas neles
- Explorador de arquivos: mover, nova pasta, copiar pastas inteiras, andamento e cancelar
- Downloads: andamento, cancelar, continuar depois de uma conexão perdida

# Correções
- Falha depois da configuração inicial e a cada inicialização em PCs sem Wi-Fi (#10, #12)
- Não era possível concluir a configuração inicial na última página (#11)
- Não era possível adicionar aplicativos, e os aplicativos removidos voltavam a aparecer (#15)
- Falha a cada inicialização depois de selecionar “AutoScaling”
- Sair de um jogo e continuar depois nunca funcionou
- O console das imagens de disco nunca era reconhecido
- O OrbisPro parava de reagir depois de algumas ações, por exemplo, quando não era possível iniciar um jogo
- Falha com jogos que tinham sido desinstalados nesse meio-tempo
- Falha sem conexão com a internet, sem adaptador Bluetooth e quando não era possível abrir uma pasta
- Em alguns PCs, a busca de jogos nunca terminava e ocupava toda a memória
- O indicador da bateria sempre mostrava “crítica”
- Configurações que nunca eram salvas: intervalo de leitura, layout de botões, notificações
- Chaves erradas eram gravadas nas configurações do PCSX2, do PPSSPP e do Vita3K
- As cópias informavam “concluído” depois de erros e não podiam ser canceladas
- Fechar uma janela encerrava o programa inteiro com todas as janelas
- As atualizações substituíam a lista de aplicativos pela original
- A instalação de PKG informava sucesso depois de erros e criava itens duplicados
- As senhas de Wi-Fi eram salvas como texto simples. Agora é o Windows que as guarda
- Desconectar-se de uma rede Wi-Fi excluía a senha salva
- Não era possível conectar controles e headsets Bluetooth
- O emulador de PS1 se fechava na hora em PCs em que nunca tinha sido aberto
- O Kega Fusion só mostrava uma imagem preta em tela cheia nas versões atuais do Windows
- O Kega Fusion perdia todos os jogos salvos, porque as configurações continham uma pasta de outro PC
- Alguns emuladores não conseguiam abrir jogos com caracteres especiais no nome
- As alterações nas configurações dos emuladores se perdiam quando o emulador ainda estava aberto

# Mudanças internas
- Os textos das configurações dos emuladores têm seus próprios arquivos de recursos
- Reescrita de VB.NET para C#, do .NET 9 para o .NET 11
- Uma janela com páginas substitui 25 janelas
- Todos os textos ficam em arquivos de recursos, todas as configurações dos emuladores em arquivos JSON
- O projeto compila sem os arquivos que faltavam no repositório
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
