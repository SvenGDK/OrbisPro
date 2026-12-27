<!-- source: d223ef57 -->
# Instalação

## O que é necessário

| | Mínimo | Recomendado |
|---|---|---|
| Sistema | Windows 10, versão 1809, ou Windows 11, 64 bits | Windows 11, 64 bits |
| Processador | 4 núcleos com AVX | 6 núcleos ou mais com AVX2 |
| Placa gráfica | OpenGL 4.3 | Vulkan 1.3 |
| Memória | 8 GB | 16 GB |
| Ecrã | 1280x720 | 1920x1080 ou superior |

O processador e a placa gráfica são importantes para os emuladores. Os jogos de PS5 precisam de um PC rápido com Vulkan 1.3. O próprio OrbisPro também funciona em PCs mais lentos.

Instale primeiro este programa:

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

Estas partes só são necessárias em alguns casos:

- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) para o navegador de internet. O Windows 11 e a maioria dos PCs com Windows 10 já o têm.
- Media Feature Pack para fundos animados nas edições «N» do Windows. Encontra-o nas definições do Windows, nas funcionalidades opcionais.
- O [tipo de letra SST](https://font.download/font/sst), se quiser o tipo de letra da PS4. O OrbisPro utiliza-o assim que o Windows o tiver.

## Instalar o OrbisPro

1. Abra a [versão mais recente](https://github.com/SvenGDK/OrbisPro/releases/latest) e transfira todos os ficheiros cujo nome começa por `OrbisPro`.
2. Coloque-os na mesma pasta e abra o ficheiro `.exe`. O ficheiro extrai o OrbisPro.
3. Mova a pasta extraída para uma unidade com espaço suficiente, por exemplo, para `D:\OrbisPro`. Evite pastas do OneDrive e pastas temporárias, porque o RPCS3 recusa-se a iniciar aí.
4. Abra o `OrbisPro.exe`.

O Windows pede autorização em cada arranque. O OrbisPro precisa de direitos de administrador para procurar jogos em todas as pastas e para iniciar todos os programas.

Continue com o [primeiro arranque](first-start.md). Os emuladores para as suas consolas vêm depois: o OrbisPro [instala-os por si](emulators.md#install-and-update-emulators).

## Atualizar da versão 0.4.1 ou anterior

Abra **OrbisPro Update** no ecrã inicial. O OrbisPro transfere o programa de atualização, inicia-o e fecha-se. A partir daí, o programa de atualização funciona sem fazer perguntas:

1. Transfere a nova versão e verifica-a.
2. Instala o .NET Desktop Runtime 11 da Microsoft se o seu PC não o tiver.
3. Substitui os ficheiros do programa e volta a iniciar o OrbisPro.

Se a procura de atualizações não funcionar, transfira o [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe), copie-o para a pasta que contém o `OrbisPro.exe` e inicie-o aí.

As definições, a biblioteca, os jogos, os emuladores e os jogos guardados ficam como estão. O programa de atualização remove ficheiros do programa de que o OrbisPro já não precisa. Se algo correr mal, restaura a versão antiga, mesmo após uma falha de energia.

## Atualizações posteriores

Abra **Atualização do OrbisPro** no ecrã inicial ou **Definições > Sistema > Procurar atualizações**. O OrbisPro transfere a nova versão, verifica-a, substitui os próprios ficheiros e volta a iniciar. Pode cancelar a transferência a qualquer momento.

## Reparar o OrbisPro

O OrbisPro não arranca porque há ficheiros em falta ou danificados? Inicie o `OrbisProUpdate.exe` na pasta do OrbisPro e escolha **Instalar novamente**. Se o ficheiro não estiver lá, [transfira-o](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe) e copie-o para a pasta. As suas definições e os seus jogos são mantidos.

Se uma atualização foi interrompida, por exemplo, porque o PC se desligou, inicie o OrbisPro ou o `OrbisProUpdate.exe`. Ambos restauram a versão anterior à atualização.

## Remover o OrbisPro

Elimine a pasta do OrbisPro. Contém tudo o que o OrbisPro guarda, incluindo os emuladores e os respetivos jogos guardados.

Três emuladores também guardam dados noutros locais:

| Emulador | Local |
|---|---|
| ePSXe | Chave do Registo `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 e posterior | `Documents\PCSX2`, exceto se o PCSX2 funcionar no modo portátil |
| Vita3K | `%APPDATA%\Vita3K`, exceto se o Vita3K funcionar no modo portátil |
