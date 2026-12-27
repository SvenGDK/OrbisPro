<!-- source: 80309e4b -->
# 光盘

插入游戏光盘后，OrbisPro 会在主界面的开头显示该光盘，以及游戏标题和主机。选择光盘即可启动游戏。通过光盘的选项可以将其弹出。

| 主机 | 启动方式 | 需要 |
|---|---|---|
| PlayStation | 在 ePSXe 中从光驱启动 | BIOS 文件 |
| PlayStation 2 | 在 PCSX2 中从光驱启动 | BIOS 文件 |
| PlayStation 3 | 在 RPCS3 中从光驱启动 | 能读取 PS3 光盘的蓝光光驱，以及 `System\Emulators\rpcs3\data\redump` 中的光盘密钥 |
| Mega CD | 在 Kega Fusion 中从光驱启动 | BIOS 文件 |
| PC Engine CD | OrbisPro 会将光盘复制到电脑，并将游戏添加到游戏库。只有旧版的 Mednafen 0.9 能从光驱启动 | `syscard3.pce` |
| Saturn | OrbisPro 会将光盘复制到电脑，并将游戏添加到游戏库 | Mednafen 1.21 或更高版本、BIOS 文件 |
| Dreamcast | 只有 CD-R 光盘能在 Flycast 中从光驱启动 | 无 |

关于 BIOS 文件，参见[模拟器](emulators.md)。

## 电脑光驱无法读取的光盘

- **Dreamcast（GD-ROM）**：电脑光驱只能读取原版光盘内侧的一小部分，而游戏位于外侧。请使用光盘镜像。
- **GameCube 和 Wii**：电脑光驱无法读取这些光盘。请使用光盘镜像。
- **Xbox 和 Xbox 360**：电脑光驱在这些光盘上找不到游戏。请使用光盘镜像。

## 复制光盘

对于 Saturn 和 PC Engine 光盘，OrbisPro 会打开**复制光盘**页面。

1. 确认复制。光盘会复制到 `Games` 中该主机的文件夹。
2. 等待复制完成。离开页面后，复制会在后台继续。
3. 从游戏库启动游戏。之后不再需要光盘。

有划痕的光盘可能会导致复制停止。请清洁光盘，然后重试。
