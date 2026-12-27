<!-- source: d223ef57 -->
# 安装

## 系统要求

| | 最低 | 推荐 |
|---|---|---|
| 系统 | 64 位 Windows 10（版本 1809）或 Windows 11 | 64 位 Windows 11 |
| 处理器 | 4 核，支持 AVX | 6 核或更高，支持 AVX2 |
| 显卡 | OpenGL 4.3 | Vulkan 1.3 |
| 内存 | 8 GB | 16 GB |
| 屏幕 | 1280x720 | 1920x1080 或更高 |

处理器和显卡主要影响模拟器。PS5 游戏需要支持 Vulkan 1.3 的高性能电脑。OrbisPro 本身在较慢的电脑上也能运行。

首先安装此程序：

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

以下组件只在某些情况下需要：

- [WebView2 Runtime](https://developer.microsoft.com/zh-cn/microsoft-edge/webview2/)：用于网页浏览器。Windows 11 和大多数 Windows 10 电脑已经安装。
- 媒体功能包：在 Windows“N”版本上用于动态背景。可在 Windows 设置的可选功能中找到。
- [SST 字体](https://font.download/font/sst)：让 OrbisPro 使用 PS4 的字体。在 Windows 中安装后立即生效。

## 安装 OrbisPro

1. 打开[最新版本](https://github.com/SvenGDK/OrbisPro/releases/latest)的页面，下载所有文件名以 `OrbisPro` 开头的文件。
2. 将这些文件放入同一个文件夹，然后打开 `.exe` 文件。它会解压 OrbisPro。
3. 将解压后的文件夹移到空间充足的驱动器，例如 `D:\OrbisPro`。不要放在 OneDrive 文件夹或临时文件夹中，因为 RPCS3 在这些位置无法启动。
4. 打开 `OrbisPro.exe`。

每次启动时，Windows 都会请求许可。OrbisPro 需要管理员权限，才能在所有文件夹中搜索游戏，并启动各种程序。

接下来请看[首次启动](first-start.md)。各种主机的模拟器可以稍后再安装：[OrbisPro 会代为安装](emulators.md#install-and-update-emulators)。

## 从 0.4.1 或更早版本更新

在主界面上打开 **OrbisPro Update**。OrbisPro 会下载并启动更新程序，然后自行关闭。更新程序会自动完成以下步骤：

1. 下载新版本并进行检查。
2. 如果电脑上没有 .NET Desktop Runtime 11，则从 Microsoft 下载并安装。
3. 替换程序文件，然后重新启动 OrbisPro。

如果无法检查更新，请下载 [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)，将其复制到 `OrbisPro.exe` 所在的文件夹，然后在那里启动。

设置、游戏库、游戏、模拟器和存档都保持不变。更新程序会移除 OrbisPro 不再需要的程序文件。如果出现问题，它会恢复旧版本，断电后也一样。

## 以后的更新

在主界面上打开 **OrbisPro 更新**，或打开**设置 > 系统 > 检查更新**。OrbisPro 会下载新版本，进行检查，替换自己的文件，然后重启。下载可以随时取消。

## 修复 OrbisPro

如果 OrbisPro 因文件缺失或损坏而无法启动，请启动 OrbisPro 文件夹中的 `OrbisProUpdate.exe`，然后选择**重新安装**。如果没有这个文件，请[下载](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)并复制到该文件夹。设置和游戏都会保留。

如果更新被中断，例如电脑突然关闭，请启动 OrbisPro 或 `OrbisProUpdate.exe`。两者都会恢复更新前的版本。

## 移除 OrbisPro

删除 OrbisPro 文件夹即可。OrbisPro 保存的所有内容都在其中，包括模拟器及其存档。

有三款模拟器还会在其他位置保存数据：

| 模拟器 | 位置 |
|---|---|
| ePSXe | 注册表项 `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 及更高版本 | `Documents\PCSX2`，以便携模式运行时除外 |
| Vita3K | `%APPDATA%\Vita3K`，以便携模式运行时除外 |
