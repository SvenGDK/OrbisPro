<!-- source: f5982af7 -->
# 文件夹和文件

OrbisPro 的所有内容都在自己的文件夹中。

| 文件夹或文件 | 内容 |
|---|---|
| `OrbisPro.exe` 和其他文件 | 程序 |
| `Apps\AppsList.json` | 已添加的应用 |
| `Games\GamesList.json` | 已添加的游戏 |
| `Games\PS1`、`Games\PS2` 等 | 存放光盘镜像和 ROM |
| `Assets\GameIcons`、`Assets\GameBackgrounds` | 游戏的图片。从互联网下载的封面在 `Assets\GameIcons\Covers` 中 |
| `System\Settings.ini` | OrbisPro 的设置 |
| `System\Folders.json` | 主界面上的文件夹 |
| `System\Emulators` | 模拟器及其设置、BIOS 文件和存档 |
| `System\Backgrounds` | 动态背景 |
| `System\Downloads` | 下载的文件，选择了其他文件夹时除外 |
| `System\Emulators\Versions.json` | OrbisPro 所安装的模拟器的版本 |
| `System\Cache` | 游戏标题列表、游戏图片、名称中有特殊字符的游戏的链接，以及未完成的更新。可在 OrbisPro 关闭时删除 |
| `System\WebView2` | 网页浏览器的 Cookie 和其他数据 |
| `System\Logs` | 日志文件 |

## 备份

要保存现有的配置，请在 OrbisPro 关闭时复制以下文件：

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

要备份存档和 BIOS 文件，还需要复制 `System\Emulators`。

## 移动 OrbisPro

关闭 OrbisPro，然后移动整个文件夹。游戏库中的项目包含游戏的完整路径。如果游戏在被移动的文件夹内，请重新添加。

## 损坏的文件

如果 OrbisPro 无法读取某个列表，就会用空列表启动，并将旧文件以扩展名 `.damaged` 保留。可以用文本编辑器修复该文件，然后改回原来的名称。
