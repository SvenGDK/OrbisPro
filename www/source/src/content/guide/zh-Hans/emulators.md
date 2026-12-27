<!-- source: 8244e37b -->
# 模拟器

OrbisPro 通过其他程序启动主机游戏，这些程序称为模拟器。OrbisPro 可以安装和更新模拟器，并更改其设置。

## 安装和更新模拟器

![模拟器初始设置](images/emulators.jpg)

1. 打开**设置 > 模拟器 > 模拟器初始设置**。页面会列出所有模拟器，并显示缺少的内容。
2. 选择一个模拟器，然后选择**安装**。OrbisPro 会从官方来源下载最新版本，进行检查，并放入对应的文件夹。
3. 按□键（Xbox 手柄为 X 键，键盘为 S 键）检查更新。选择有新版本的模拟器即可安装，或在选项菜单中选择**安装所有更新**。

更新时会保留设置、存档和 BIOS 文件。只有 PCSX2 1.6、Mednafen 0.9 和原版 Xenia 在更新后会使用新的设置，OrbisPro 会事先提示。如果出现问题，会恢复旧版本。OrbisPro 不会自行安装模拟器的更新。

启动游戏时，如果缺少对应的模拟器，OrbisPro 会提供安装选项。

也可以自己将模拟器复制到对应的文件夹。

## 支持的主机

| 主机 | 模拟器 | `System\Emulators` 中的文件夹 | 文件类型 |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue、bin、iso、img、ccd、mds、mdf、nrg、ecm。通过**选择启动方式**还可启动 pbp 和 cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso、bin、img、mdf、iso.gz、cso、elf，1.7 及更高版本还支持 chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso、游戏文件夹 |
| PlayStation 4 | shadPS4 | `shadps4` | pkg（安装游戏）、游戏文件夹 |
| PlayStation 5 | KytyPS5 | `KytyPS5` | 游戏文件夹、zar |
| PlayStation 5、PlayStation 4 | SharpEmu | `SharpEmu` | pkg（安装 PS5 游戏）、游戏文件夹、zar、exfat |
| PSP | PPSSPP | `ppsspp` | iso、cso、chd、pbp、游戏文件夹 |
| PS Vita | Vita3K | `vita3k` | vpk、游戏文件夹 |
| GameCube、Wii | Dolphin | `Dolphin` | iso、gcm、rvz、wia、gcz、wbfs、ciso、tgc、wad、dol |
| Mega Drive、32X、Mega CD、Master System、Game Gear | Kega Fusion | `Fusion` | md、gen、smd、bin、32x、sms、gg、sg、sc、cue、iso |
| NES、SNES、Game Boy、Game Boy Advance、Virtual Boy、PC Engine、Neo Geo Pocket、Lynx、WonderSwan | Mednafen | `mednafen` | nes、fds、sfc、smc、gb、gbc、gba、vb、pce、sgx、cue、ngp、ngc、lnx、ws、wsc |
| Saturn | Mednafen 1.21 或更高版本 | `mednafen` | cue、ccd、toc、m3u |
| Dreamcast | Flycast | `Flycast` | cdi、gdi、chd、cue |
| Xbox | xemu | `xemu` | iso（完整光盘的镜像和 XISO 镜像） |
| Xbox 360 | Xenia Canary 或 Xenia | `Xenia` | iso、xex、zar，以及没有扩展名的下载版游戏 |

Xenia 在第一次启动时可能会显示提示。用鼠标或键盘确认一次即可。

## 一种主机有多个模拟器

PS5 游戏可在 KytyPS5 和 SharpEmu 中运行，PS4 游戏可在 shadPS4 和 SharpEmu 中运行。如果没有选择，OrbisPro 会用 SharpEmu 运行 PS5 游戏，用 shadPS4 运行 PS4 游戏。如果两款都已安装，可以自行选择：

- **某种主机的所有游戏**：打开**设置 > 模拟器 > 首选模拟器**，然后选择一个。
- **单个游戏**：打开该游戏的选项，然后进入**选择模拟器**。

如果模拟器的开发者公布了测试结果，游戏选项中的**信息**会显示该游戏在各个模拟器中的运行情况。

## PlayStation 5

PS5 模拟器还处于早期阶段。有些游戏可以正常游玩，有些只能进入菜单，或者还无法启动。如果游戏出现问题，可以尝试另一款模拟器，并不时安装新版本。

两款模拟器都需要支持 Vulkan 1.3 的显卡和最新的驱动程序，不需要 BIOS 文件和系统软件。

- 将已解包的游戏复制到 `Games\PS5`，或在**游戏库 > 备份**中添加它们的文件夹。游戏文件夹中有 `eboot.bin` 文件。
- `.zar` 文件中的游戏可在两款模拟器中启动，`.exfat` 镜像可在 SharpEmu 中启动。
- 在 SharpEmu 中，按住 L1、R1 和 R3 可以打开菜单。
- 在 KytyPS5 中，按 F2 可以显示帧率，按 F11 可以退出全屏模式。
- KytyPS5 运行每个游戏都需要 13 GB 可用内存。

## BIOS 文件

有些模拟器需要主机的 BIOS。OrbisPro 不提供这些文件。请从自己的主机中复制，然后放入模拟器的文件夹。

| 主机 | `System\Emulators` 中的文件夹 | 文件 |
|---|---|---|
| PlayStation | `ePSXe\bios` | 例如 `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | 4 MB 或更大的文件，例如 `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin`（日本）、`mpr-17933.bin`（其他地区） |
| Xbox | `xemu` | `mcpx_1.0.bin`、`Complex_4627.bin` 和 `xbox_hdd.qcow2` |
| Mega CD | 任意 | 打开 Kega Fusion，在 **Options > Set Config > Sega CD** 中选择文件 |
| PlayStation 4 | `shadps4\user\sys_modules` | 系统模块，部分游戏需要 |

OrbisPro 会自动找到 PlayStation、PlayStation 2 和 Xbox 的 BIOS 文件。如果缺少文件，会显示一条消息，并指出正确的文件夹。`xbox_hdd.qcow2` 是 Xbox 的空硬盘文件，可以[从 xemu 网站](https://xemu.app/docs/required-files/)下载。

## PS3 和 PS Vita 的系统软件

1. 打开**设置 > 模拟器 > 模拟器初始设置**，然后选择 RPCS3 或 Vita3K。
2. 选择**下载系统软件**。文件来自 PlayStation 官方服务器。
3. 选择**安装系统软件**。RPCS3 会启动：请用鼠标或键盘确认提示，完成后将其关闭。Vita3K 会在后台安装文件，OrbisPro 会显示进度。
4. 对于 PS Vita，还要用字体包重复这两个步骤。

## PS Vita 游戏

第一次启动时，游戏会复制到 Vita3K 中，因此需要更长时间。游戏文件夹的 `sce_sys\package` 中必须有 `work.bin` 文件，其中包含游戏的许可证。

## PS3 光盘镜像

PS3 光盘的镜像通常经过加密，RPCS3 需要光盘的密钥。密钥是一个小文件，文件名与镜像相同，扩展名为 `.dkey` 或 `.key`。

OrbisPro 会在以下位置查找密钥：

- 镜像所在的文件夹
- 镜像旁边的文件夹，或镜像所在文件夹旁边的文件夹，例如 `PS3\Images\Game.iso` 对应的 `PS3\Keys`
- `System\Emulators\rpcs3\data\redump`

已解密的镜像和已解包的游戏不需要密钥。

## PS4 和 PS5 安装包

1. 在文件浏览器中选择 `.pkg` 文件。OrbisPro 会显示其内容，以及游戏在各个模拟器中的运行情况。
2. 选择**安装**。安装完成后，游戏会出现在游戏库中。

请先安装游戏，再安装更新和追加内容。

PS5 安装包由 SharpEmu 安装。安装后，这些游戏也可以在 KytyPS5 中运行。

从 PlayStation Store 下载的安装包只为一台主机加密，任何电脑都无法打开。OrbisPro 会在安装前提示。

## 模拟器的设置

**设置 > 模拟器**中列出了每个模拟器的设置，因此可以用手柄更改。OrbisPro 将设置写入模拟器原有的文件，并且只更改对应的那一行。更改设置前请先关闭模拟器，因为模拟器关闭时会保存自己的数值。

如果主机支持 OrbisPro 所用的语言，新的设置会使用该语言。如果模拟器还没有设置，打开一次就会创建。要设置手柄或打开其他特殊窗口，请选择列表中的第一项，例如**打开 RPCS3**。这会打开模拟器本身。

Mednafen 没有设置窗口。在运行中的游戏里按 Alt+Shift+1，它会依次询问手柄的各个按键。
