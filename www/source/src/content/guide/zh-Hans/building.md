<!-- source: 5fdb34b8 -->
# 从源代码构建

## 工具

- 64 位 Windows 10（版本 1809 或更高）
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- 可选：带有 **.NET 桌面开发**工作负荷的 Visual Studio 2026
- 仅用于生成最终的更新程序：**使用 C++ 的桌面开发**工作负荷

## 构建

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

生成的程序在 `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64` 中。

仓库中没有背景、游戏图片和模拟器。要用现有安装的文件测试构建的程序，请将环境变量 `ORBISPRO_DATA` 设为该安装的文件夹：

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## 项目

| 项目 | 内容 |
|---|---|
| `OrbisPro` | 应用程序（C#、WPF） |
| `OrbisProUpdate` | 更新程序，用于 0.4.1 及更早版本和修复（C#，单个文件，无需 .NET 即可运行） |
| `LibOrbisPkg` | 处理 PS4 安装包的程序库，来自 [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg)，LGPL-3.0。日期和名称不再取决于 Windows 的语言 |

## 更新程序

以下命令生成最终的 `OrbisProUpdate.exe`：

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro 和更新程序共用 `OrbisPro\Updates` 中的代码。两者都会将自己的版本与仓库主文件夹中的 `LatestBuild.txt` 比较，并安装旁边的 `Update.zip`。

## 应用程序的结构

| 文件夹 | 内容 |
|---|---|
| `Shell` | 窗口及其页面、对话框、文本输入和消息 |
| `Home`、`Explorers`、`Multimedia`、`Queues`、`Dialogs`、`Settings`、`SystemSetup`、`EmulatorSetup` | 各个页面 |
| `Controls`、`Themes` | 共用的控件和样式 |
| `Input` | 手柄和按键图标 |
| `Emulators` | 每个模拟器一个类：文件夹、文件类型、命令行、BIOS 检查，以及最新版本的位置 |
| `Updates` | 下载、检查和安装新版本。也是更新程序的一部分 |
| `Services` | 所有没有界面的功能：游戏库、光盘镜像、游戏搜索、会话、网络、声音 |
| `Tasks` | 在后台进行的下载、复制和安装 |
| `Config` | INI、TOML、YAML、JSON 和其他设置文件的编辑器 |
| `Localization` | 所有语言的文字、字体和书写方向 |
| `Typing` | 屏幕键盘的按键，以及韩语、日语和中文的输入规则 |

以下规则让代码保持简单：

- 只有一个窗口。每个页面都派生自 `OrbisPage`，并通过 `OnButton` 接收按键。键盘、鼠标和手柄的输入都以 `PadButton` 的形式传入。
- 耗时的工作在后台运行。超过几秒钟的工作派生自 `BackgroundTask`。
- 文字放在 `Localization` 中，不放在代码中。
- 警告视为错误。

## 添加语言

`xx` 代表语言代码，例如 `fr` 或 `pt-BR`。

1. 将 `OrbisPro\Localization\Strings.resx` 复制为 `Strings.xx.resx`，然后翻译其中的值。保留 `{0}` 等占位符。
2. 将 `OrbisPro\Localization\Options.resx` 复制为 `Options.xx.resx`。其中是模拟器设置的文字，英文文字就是键。`|` 后面的词只用于说明该键，不要写入译文。
3. 将 `OrbisProUpdate\Texts\en.txt` 复制为 `xx.txt`，然后翻译更新程序的文字。
4. 将语言代码添加到 `LanguageCodes.cs`，将语言名称添加到 `Loc.cs` 中的列表 `Languages`，并将语言代码添加到 `OrbisPro.csproj` 中的 `SatelliteResourceLanguages`。
5. 将屏幕键盘的按键添加到 `Typing\KeyboardLayout.cs`，并将主机对该语言使用的编号添加到 `Emulators\ConsoleLanguage.cs`。

缺少译文的地方会使用英文。从右向左书写的语言无需其他处理：窗口会自动将页面左右翻转。

## 更改模拟器设置

模拟器设置的页面来自 `Settings\Definitions` 中的 JSON 文件。每个条目都指定模拟器设置文件中的节和键：

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

这些文字是英文。译文在 `Localization` 文件夹的 `Options` 文件中。

| 类型 | 含义 |
|---|---|
| `bool` | 开启或关闭 |
| `choice` | `choices` 中的值列表 |
| `number` | 带有 `min`、`max` 和 `step` 的数字 |
| `text` | 自由输入的文字 |
| `files` | `folder` 中与 `pattern` 匹配的文件之一 |
| `folder` | 用户选择的文件夹 |

## 添加模拟器

1. 在 `Emulators` 文件夹中从 `Emulator` 派生一个类。这个类指定文件夹、程序、主机、文件类型和下载来源，并生成命令行。
2. 将其添加到 `EmulatorCatalog`。
3. 为其设置在 `Settings\Definitions` 中添加一个文件，并在 `EmulatorSettings.cs` 中添加一个条目。
