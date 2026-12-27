<!-- source: 80309e4b -->
# 光碟

插入遊戲光碟後，OrbisPro 會在主畫面的開頭顯示該光碟，以及遊戲標題和主機。選擇光碟即可啟動遊戲。透過光碟的選項可以將其退出。

| 主機 | 啟動方式 | 需要 |
|---|---|---|
| PlayStation | 在 ePSXe 中從光碟機啟動 | BIOS 檔案 |
| PlayStation 2 | 在 PCSX2 中從光碟機啟動 | BIOS 檔案 |
| PlayStation 3 | 在 RPCS3 中從光碟機啟動 | 能讀取 PS3 光碟的藍光光碟機，以及 `System\Emulators\rpcs3\data\redump` 中的光碟金鑰 |
| Mega CD | 在 Kega Fusion 中從光碟機啟動 | BIOS 檔案 |
| PC Engine CD | OrbisPro 會將光碟複製到電腦，並將遊戲加入遊戲庫。只有舊版的 Mednafen 0.9 能從光碟機啟動 | `syscard3.pce` |
| Saturn | OrbisPro 會將光碟複製到電腦，並將遊戲加入遊戲庫 | Mednafen 1.21 或更新版本、BIOS 檔案 |
| Dreamcast | 只有 CD-R 光碟能在 Flycast 中從光碟機啟動 | 無 |

關於 BIOS 檔案，請參閱[模擬器](emulators.md)。

## 電腦光碟機無法讀取的光碟

- **Dreamcast（GD-ROM）**：電腦光碟機只能讀取原版光碟內側的一小部分，而遊戲位於外側。請使用光碟映像檔。
- **GameCube 和 Wii**：電腦光碟機無法讀取這些光碟。請使用光碟映像檔。
- **Xbox 和 Xbox 360**：電腦光碟機在這些光碟上找不到遊戲。請使用光碟映像檔。

## 複製光碟

對於 Saturn 和 PC Engine 光碟，OrbisPro 會開啟**複製光碟**頁面。

1. 確認複製。光碟會複製到 `Games` 中該主機的資料夾。
2. 等待複製完成。離開頁面後，複製會在背景繼續進行。
3. 從遊戲庫啟動遊戲。之後就不再需要光碟。

有刮痕的光碟可能會導致複製停止。請清潔光碟，然後再試一次。
