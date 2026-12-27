<!-- source: 407a2b54 -->
# 更新 v0.5.0

- OrbisPro 已用 C# 重写，需要 [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)。
- 不再需要 .NET Framework 3.5 和 DirectX End-User Runtime。
- 0.4.1 版本的设置、游戏库、文件夹、游戏和模拟器可以继续使用。
- 更新程序会自动安装 .NET Desktop Runtime。更新方法：[安装](docs/installation.md#update-from-version-041-or-older)

# 新增
- 通过 KytyPS5 和 SharpEmu 运行 PlayStation 5 游戏。可以安装 PKG 文件，并启动游戏文件夹以及 .zar 和 .exfat 镜像
- 从官方来源下载并安装 14 款模拟器，并按需更新。存档和 BIOS 文件都会保留
- 可为每种主机设置首选模拟器，也可为单个游戏选择其他模拟器
- 显示 PS4 和 PS5 游戏在各个模拟器中的运行情况
- 模拟器因错误关闭时会显示消息，并说明如何改用其他模拟器
- 18 种语言：阿拉伯语、中文（简体、繁体）、荷兰语、英语、法语、德语、希伯来语、意大利语、日语、韩语、波兰语、葡萄牙语（巴西、葡萄牙）、俄语、西班牙语（西班牙、拉丁美洲）和土耳其语 (#14)
- 使用阿拉伯语和希伯来语时，页面从右向左排列
- 可直接使用 PlayStation 4 和 5、Nintendo Switch 和 Steam 手柄，也支持 Bluetooth。不再需要 DS4Windows
- 支持使用 DsHidMini 驱动程序的 PlayStation 3 手柄，部分型号无需该驱动程序
- 最多可同时使用八个手柄
- 支持左摇杆和右摇杆，按住按键时会自动重复
- 按键图标随所用设备变化
- 可以用鼠标完成所有操作，键盘支持 Enter、Esc、空格键和 F2
- 所有页面都适配各种分辨率、宽高比和 Windows 缩放比例
- 通过 xemu 运行 Xbox 游戏，通过 Xenia 运行 Xbox 360 游戏 (#14)，通过 Flycast 运行 Dreamcast 游戏
- 识别 GameCube、Wii、Dreamcast、Saturn、Mega CD、PS3、Xbox 和 Xbox 360 的光盘 (#13)。[光盘](docs/discs.md)页面说明了哪些光盘可以从电脑光驱启动
- 复制模拟器无法从光驱读取的光盘
- 在后台安装 PS Vita 系统软件，并显示进度
- 备份：列出“Games”文件夹和自己的文件夹中的主机游戏
- 主界面菜单：通知、下载、设置，以及包含睡眠模式、重启和关机的电源菜单
- 在所有文本框中都能使用屏幕键盘，包括网页浏览器，并支持所有语言的文字
- 网页浏览器：用左摇杆控制指针、主页、缩放、在下载列表中显示下载
- 媒体播放器：音量、音轨、字幕、速度、宽高比、音乐
- 图片查看器：缩放、上一张和下一张图片
- 图片和视频文件夹的相册
- 更新直接在 OrbisPro 中安装。每个文件都会经过检查，出错或断电后会恢复旧版本
- 新的更新程序 (OrbisProUpdate.exe)：单个文件，无需 .NET，可继续中断的下载，移除旧版本中不再使用的文件，并可修复 OrbisPro
- 日志文件在“System\Logs”中

# 补全的功能
- 主界面：选项菜单中的“信息”和“卸载”
- 设置：更新、视频、通知音量（现为系统音量）、互联网测试、连接状态、下载文件夹、全部四个手柄的轮询间隔
- RPCS3、Mednafen 和 Fusion 的模拟器设置。现在，所有模拟器的设置都从其实际文件中读取，并写入这些文件
- 文件浏览器：移动、新建文件夹、复制整个文件夹、进度和取消
- 下载：进度、取消、连接中断后继续

# 修复的问题
- 在没有无线网络的电脑上，首次设置后以及每次启动时都会崩溃 (#10, #12)
- 无法在最后一页完成首次设置 (#11)
- 无法添加应用，已移除的应用会重新出现 (#15)
- 选择“AutoScaling”后，每次启动都会崩溃
- 离开和继续游戏的功能从未正常工作
- 从未识别出光盘镜像所属的主机
- 某些操作之后 OrbisPro 停止响应，例如游戏无法启动之后
- 遇到已被卸载的游戏时崩溃
- 没有互联网连接、没有 Bluetooth 适配器，以及无法打开文件夹时崩溃
- 在部分电脑上，游戏搜索一直不结束，并耗尽内存
- 电量指示始终显示“严重不足”
- 从未保存的设置：轮询间隔、按键图标、通知
- 将错误的键写入 PCSX2、PPSSPP 和 Vita3K 的设置
- 复制出错后仍然显示“已完成”，并且无法取消
- 关闭一个窗口会结束整个程序及其所有窗口
- 更新会用原始列表替换应用列表
- PKG 安装出错后仍然显示成功，并重复创建项目
- 无线网络密码以明文保存。现在由 Windows 保存
- 断开无线网络时，会删除其已保存的密码
- 无法连接 Bluetooth 手柄和耳机
- 在从未打开过 PS1 模拟器的电脑上，该模拟器会立即关闭
- 在当前的 Windows 版本上，Kega Fusion 在全屏模式下只显示黑色画面
- Kega Fusion 丢失所有存档，因为其设置中包含另一台电脑的文件夹
- 有些模拟器无法打开名称中有特殊字符的游戏
- 模拟器仍在运行时，对模拟器设置的更改会丢失

# 内部更改
- 模拟器设置的文字有自己的资源文件
- 从 VB.NET 改写为 C#，从 .NET 9 升级到 .NET 11
- 一个带有多个页面的窗口取代了 25 个窗口
- 所有文字都在资源文件中，所有模拟器设置都在 JSON 文件中
- 构建项目时，不再需要仓库中缺少的文件
- 替换的软件包：
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Windows 的 Bluetooth 功能
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools 和 orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip、SharpZipLib -> SharpCompress
  - FontAwesome、DiscUtils、HtmlAgilityPack、GameArchives -> 自己的代码
- 更新的软件包：
  - LibVLCSharp 3.10.2、LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
