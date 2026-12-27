<!-- source: 5fdb34b8 -->
# Compilar a partir do código-fonte

## Ferramentas

- Windows 10 versão 1809 ou posterior, 64 bits
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- Opcional: Visual Studio 2026 com a carga de trabalho **Desenvolvimento para desktop com .NET**
- Só para o atualizador final: a carga de trabalho **Desenvolvimento para desktop com C++**

## Compilar

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

O programa fica em `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64`.

O repositório não contém os planos de fundo, as imagens dos jogos nem os emuladores. Para testar uma compilação com os arquivos de uma instalação existente, defina a variável de ambiente `ORBISPRO_DATA` com a pasta dessa instalação:

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## Projetos

| Projeto | Conteúdo |
|---|---|
| `OrbisPro` | O aplicativo (C#, WPF) |
| `OrbisProUpdate` | O atualizador para versões até a 0.4.1 e para reparos (C#, um único arquivo que funciona sem o .NET) |
| `LibOrbisPkg` | Biblioteca do [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg) para pacotes de PS4, LGPL-3.0. Datas e nomes não dependem mais do idioma do Windows |

## Atualizador

Este comando cria o `OrbisProUpdate.exe` final:

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

O OrbisPro e o atualizador compartilham o código em `OrbisPro\Updates`. Os dois comparam a própria versão com o arquivo `LatestBuild.txt` na pasta principal do repositório e instalam o `Update.zip` que está ao lado.

## Estrutura do aplicativo

| Pasta | Conteúdo |
|---|---|
| `Shell` | A janela, suas páginas, caixas de diálogo, entrada de texto e mensagens |
| `Home`, `Explorers`, `Multimedia`, `Queues`, `Dialogs`, `Settings`, `SystemSetup`, `EmulatorSetup` | As páginas |
| `Controls`, `Themes` | Controles e estilos compartilhados da interface |
| `Input` | Controles de jogo e símbolos dos botões |
| `Emulators` | Uma classe para cada emulador: pastas, tipos de arquivo, linha de comando, verificações de BIOS e o local da versão mais recente |
| `Updates` | Baixa, verifica e instala novas versões. Também faz parte do atualizador |
| `Services` | Tudo o que não tem interface: biblioteca, imagens de disco, busca de jogos, sessões, rede, som |
| `Tasks` | Downloads, cópias e instalações em segundo plano |
| `Config` | Editores para INI, TOML, YAML, JSON e outros arquivos de configurações |
| `Localization` | Textos em todos os idiomas, fontes e direção da escrita |
| `Typing` | Teclas do teclado virtual e as regras para coreano, japonês e chinês |

Algumas regras que mantêm o código simples:

- Há uma só janela. Cada página deriva de `OrbisPage` e recebe os botões por meio de `OnButton`. Teclado, mouse e controles chegam todos como `PadButton`.
- Trabalho lento é executado em segundo plano. Trabalho que demora mais do que alguns segundos deriva de `BackgroundTask`.
- Os textos ficam em `Localization`, não no código.
- Avisos contam como erros.

## Adicionar um idioma

`xx` representa o código do idioma, por exemplo, `fr` ou `pt-BR`.

1. Copie `OrbisPro\Localization\Strings.resx` para `Strings.xx.resx` e traduza os valores. Mantenha os espaços reservados, como `{0}`.
2. Copie `OrbisPro\Localization\Options.resx` para `Options.xx.resx`. Esse arquivo contém os textos das configurações dos emuladores. O texto em inglês é a chave. Uma palavra depois de `|` só explica a chave, então não a inclua na tradução.
3. Copie `OrbisProUpdate\Texts\en.txt` para `xx.txt` e traduza os textos do atualizador.
4. Adicione o código a `LanguageCodes.cs`, o nome do idioma à lista `Languages` em `Loc.cs` e o código a `SatelliteResourceLanguages` em `OrbisPro.csproj`.
5. Adicione as teclas do teclado virtual a `Typing\KeyboardLayout.cs` e o número que os consoles usam para o idioma a `Emulators\ConsoleLanguage.cs`.

Onde falta um texto, o inglês é usado. Idiomas escritos da direita para a esquerda não precisam de mais nada: a janela espelha as páginas sozinha.

## Alterar as configurações dos emuladores

As páginas com as configurações dos emuladores vêm dos arquivos JSON em `Settings\Definitions`. Cada entrada indica a seção e a chave no arquivo de configurações do emulador:

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

Os textos estão em inglês. As traduções ficam nos arquivos `Options` na pasta `Localization`.

| Tipo | Significado |
|---|---|
| `bool` | Ativado ou desativado |
| `choice` | Uma lista de valores em `choices` |
| `number` | Um número com `min`, `max` e `step` |
| `text` | Texto livre |
| `files` | Um dos arquivos em `folder` que correspondem a `pattern` |
| `folder` | Uma pasta que o usuário seleciona |

## Adicionar um emulador

1. Derive uma classe de `Emulator` na pasta `Emulators`. Ela informa a pasta, o programa, os consoles, os tipos de arquivo e a origem dos downloads, e cria a linha de comando.
2. Adicione-a a `EmulatorCatalog`.
3. Para as configurações, adicione um arquivo a `Settings\Definitions` e uma entrada em `EmulatorSettings.cs`.
