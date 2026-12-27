<!-- source: 5fdb34b8 -->
# Compilar a partir do código-fonte

## Ferramentas

- Windows 10, versão 1809 ou posterior, 64 bits
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Opcional: Visual Studio 2026 com a carga de trabalho **.NET desktop development**
- Só para o programa de atualização final: a carga de trabalho **Desktop development with C++**

## Compilar

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

O programa está em `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

O repositório não contém os fundos, as imagens dos jogos nem os emuladores. Para testar uma compilação com os ficheiros de uma instalação existente, defina a variável de ambiente `ORBISPRO_DATA` com a pasta dessa instalação:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projetos

| Projeto | Conteúdo |
|---|---|
| `OrbisPro` | A aplicação (C#, WPF) |
| `OrbisProUpdate` | O programa de atualização para versões até à 0.4.1 e para reparações (C#, um único ficheiro que funciona sem o .NET) |
| `LibOrbisPkg` | Biblioteca do [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg) para pacotes de PS4, LGPL-3.0. As datas e os nomes já não dependem do idioma do Windows |

## Programa de atualização

Este comando cria o `OrbisProUpdate.exe` final:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

O OrbisPro e o programa de atualização partilham o código em `OrbisPro\Updates`. Ambos comparam a própria versão com o ficheiro `LatestBuild.txt` na pasta principal do repositório e instalam o `Update.zip` que está ao lado.

## Estrutura da aplicação

| Pasta | Conteúdo |
|---|---|
| `Shell` | A janela, as suas páginas, caixas de diálogo, introdução de texto e mensagens |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | As páginas |
| `Controls`, `Themes` | Controlos e estilos partilhados |
| `Input` | Comandos e símbolos dos botões |
| `Emulators` | Uma classe para cada emulador: pastas, tipos de ficheiro, linha de comandos, verificações de BIOS e o local da versão mais recente |
| `Updates` | Transfere, verifica e instala novas versões. Também faz parte do programa de atualização |
| `Services` | Tudo o que não tem interface: biblioteca, imagens de disco, procura de jogos, sessões, rede, som |
| `Tasks` | Transferências, cópias e instalações em segundo plano |
| `Config` | Editores para INI, TOML, YAML, JSON e outros ficheiros de definições |
| `Localization` | Textos em todos os idiomas, tipos de letra e direção da escrita |
| `Typing` | Teclas do teclado no ecrã e as regras para coreano, japonês e chinês |

Algumas regras que mantêm o código simples:

- Há uma só janela. Cada página deriva de `OrbisPage` e recebe os botões através de `OnButton`. O teclado, o rato e os comandos chegam todos como `PadButton`.
- O trabalho lento é executado em segundo plano. O trabalho que demora mais do que alguns segundos deriva de `BackgroundTask`.
- Os textos pertencem a `Localization`, não ao código.
- Os avisos contam como erros.

## Adicionar um idioma

`xx` representa o código do idioma, por exemplo, `fr` ou `pt-BR`.

1. Copie `OrbisPro\Localization\Strings.resx` para `Strings.xx.resx` e traduza os valores. Mantenha os marcadores de posição, como `{0}`.
2. Copie `OrbisPro\Localization\Options.resx` para `Options.xx.resx`. Este ficheiro contém os textos das definições dos emuladores. O texto em inglês é a chave. Uma palavra depois de `|` só explica a chave, por isso não a inclua na tradução.
3. Copie `OrbisProUpdate\Texts\en.txt` para `xx.txt` e traduza os textos do programa de atualização.
4. Adicione o código a `LanguageCodes.cs`, o nome do idioma à lista `Languages` em `Loc.cs` e o código a `SatelliteResourceLanguages` em `OrbisPro.csproj`.
5. Adicione as teclas do teclado no ecrã a `Typing\KeyboardLayout.cs` e o número que as consolas utilizam para o idioma a `Emulators\ConsoleLanguage.cs`.

Onde falta um texto, é utilizado o inglês. Os idiomas escritos da direita para a esquerda não precisam de mais nada: a janela espelha as páginas sozinha.

## Alterar as definições dos emuladores

As páginas com as definições dos emuladores vêm dos ficheiros JSON em `Settings\Definitions`. Cada entrada indica a secção e a chave no ficheiro de definições do emulador:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Os textos estão em inglês. As traduções estão nos ficheiros `Options` na pasta `Localization`.

| Tipo | Significado |
|---|---|
| `bool` | Ativado ou desativado |
| `choice` | Uma lista de valores em `choices` |
| `number` | Um número com `min`, `max` e `step` |
| `text` | Texto livre |
| `files` | Um dos ficheiros em `folder` que correspondem a `pattern` |
| `folder` | Uma pasta que o utilizador seleciona |

## Adicionar um emulador

1. Derive uma classe de `Emulator` na pasta `Emulators`. A classe indica a pasta, o programa, as consolas, os tipos de ficheiro e a origem das transferências, e cria a linha de comandos.
2. Adicione-a a `EmulatorCatalog`.
3. Para as definições, adicione um ficheiro a `Settings\Definitions` e uma entrada em `EmulatorSettings.cs`.
