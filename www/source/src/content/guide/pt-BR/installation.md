<!-- source: d223ef57 -->
# Instalação

## O que é necessário

| | Mínimo | Recomendado |
|---|---|---|
| Sistema | Windows 10 versão 1809 ou Windows 11, 64 bits | Windows 11, 64 bits |
| Processador | 4 núcleos com AVX | 6 núcleos ou mais com AVX2 |
| Placa de vídeo | OpenGL 4.3 | Vulkan 1.3 |
| Memória | 8 GB | 16 GB |
| Tela | 1280x720 | 1920x1080 ou superior |

O processador e a placa de vídeo são importantes para os emuladores. Jogos de PS5 precisam de um PC rápido com Vulkan 1.3. O OrbisPro em si também funciona em PCs mais lentos.

Instale primeiro este programa:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Estas partes só são necessárias em alguns casos:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) para o navegador de internet. O Windows 11 e a maioria dos PCs com Windows 10 já têm esse programa.
- Media Feature Pack para planos de fundo animados nas edições “N” do Windows. Ele fica nas configurações do Windows, nos recursos opcionais.
- A [fonte SST](https://font.download/font/sst), se você quiser a fonte do PS4. O OrbisPro a usa assim que ela estiver no Windows.

## Instalar o OrbisPro

1. Abra a [versão mais recente](https://github.com/SvenGDK/OrbisPro/releases/latest) e baixe todos os arquivos cujo nome começa com `OrbisPro`.
2. Coloque-os na mesma pasta e abra o arquivo `.exe`. Ele extrai o OrbisPro.
3. Mova a pasta extraída para uma unidade com espaço suficiente, por exemplo, para `D:\OrbisPro`. Evite pastas do OneDrive e pastas temporárias, porque o RPCS3 se recusa a iniciar nelas.
4. Abra o `OrbisPro.exe`.

O Windows pede permissão a cada inicialização. O OrbisPro precisa de direitos de administrador para buscar jogos em todas as pastas e para iniciar todos os programas.

Continue com a [primeira inicialização](first-start.md). Os emuladores para os seus consoles vêm depois: o OrbisPro [os instala para você](emulators.md#install-and-update-emulators).

## Atualizar da versão 0.4.1 ou anterior

Abra **OrbisPro Update** na tela principal. O OrbisPro baixa e inicia o atualizador e depois se fecha. A partir daí, o atualizador trabalha sem fazer perguntas:

1. Ele baixa a nova versão e a verifica.
2. Ele instala o .NET Desktop Runtime 11 da Microsoft se o seu PC não tiver esse programa.
3. Ele substitui os arquivos do programa e inicia o OrbisPro novamente.

Se a busca de atualizações não funcionar, baixe o [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), copie-o para a pasta que contém o `OrbisPro.exe` e inicie-o lá.

Suas configurações, a biblioteca, os jogos, os emuladores e os jogos salvos ficam como estão. O atualizador remove arquivos do programa de que o OrbisPro não precisa mais. Se algo der errado, ele restaura a versão antiga, mesmo depois de uma queda de energia.

## Atualizações posteriores

Abra **Atualização do OrbisPro** na tela principal ou **Configurações > Sistema > Buscar atualizações**. O OrbisPro baixa a nova versão, verifica os arquivos, substitui os próprios arquivos e inicia novamente. Você pode cancelar o download a qualquer momento.

## Reparar o OrbisPro

O OrbisPro não inicia porque há arquivos ausentes ou corrompidos? Inicie o `OrbisProUpdate.exe` na pasta do OrbisPro e escolha **Instalar novamente**. Se o arquivo não estiver lá, [baixe-o](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) e copie-o para a pasta. Suas configurações e seus jogos são mantidos.

Se uma atualização foi interrompida, por exemplo, porque o PC foi desligado, inicie o OrbisPro ou o `OrbisProUpdate.exe`. Os dois restauram a versão anterior à atualização.

## Remover o OrbisPro

Exclua a pasta do OrbisPro. Ela contém tudo o que o OrbisPro salva, incluindo os emuladores e os jogos salvos deles.

Três emuladores também salvam dados em outros locais:

| Emulador | Local |
|---|---|
| ePSXe | Chave do Registro `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 e posterior | `Documents\PCSX2`, a não ser que o PCSX2 funcione no modo portátil |
| Vita3K | `%APPDATA%\Vita3K`, a não ser que o Vita3K funcione no modo portátil |
