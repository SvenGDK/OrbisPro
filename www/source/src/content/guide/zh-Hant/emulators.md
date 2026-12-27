<!-- source: 8244e37b -->
# 模擬器

OrbisPro 透過其他程式啟動主機遊戲，這些程式稱為模擬器。OrbisPro 可以安裝和更新模擬器，並變更其設定。

## 安裝和更新模擬器

![模擬器初始設定](images/emulators.jpg)

1. 開啟**設定 > 模擬器 > 模擬器初始設定**。頁面會列出所有模擬器，並顯示缺少的內容。
2. 選擇一個模擬器，然後選擇**安裝**。OrbisPro 會從官方來源下載最新版本，進行檢查，並放入對應的資料夾。
3. 按□按鈕（Xbox 控制器為 X 按鈕，鍵盤為 S 鍵）檢查更新。選擇有新版本的模擬器即可安裝，或在選項選單中選擇**安裝所有更新**。

更新時會保留設定、存檔和 BIOS 檔案。只有 PCSX2 1.6、Mednafen 0.9 和原版 Xenia 在更新後會使用新的設定，OrbisPro 會事先提示。如果發生問題，會還原舊版本。OrbisPro 不會自行安裝模擬器的更新。

啟動遊戲時，如果缺少對應的模擬器，OrbisPro 會提供安裝選項。

也可以自己將模擬器複製到對應的資料夾。

## 支援的主機

| 主機 | 模擬器 | `System\Emulators` 中的資料夾 | 檔案類型 |
|---|---|---|---|
| PlayStation | ePSXe | `ePSXe` | cue、bin、iso、img、ccd、mds、mdf、nrg、ecm。透過**選擇啟動方式**還可啟動 pbp 和 cdi |
| PlayStation 2 | PCSX2 | `PCSX2` | iso、bin、img、mdf、iso.gz、cso、elf，1.7 及更新版本還支援 chd |
| PlayStation 3 | RPCS3 | `rpcs3` | iso、遊戲資料夾 |
| PlayStation 4 | shadPS4 | `shadps4` | pkg（安裝遊戲）、遊戲資料夾 |
| PlayStation 5 | KytyPS5 | `KytyPS5` | 遊戲資料夾、zar |
| PlayStation 5、PlayStation 4 | SharpEmu | `SharpEmu` | pkg（安裝 PS5 遊戲）、遊戲資料夾、zar、exfat |
| PSP | PPSSPP | `ppsspp` | iso、cso、chd、pbp、遊戲資料夾 |
| PS Vita | Vita3K | `vita3k` | vpk、遊戲資料夾 |
| GameCube、Wii | Dolphin | `Dolphin` | iso、gcm、rvz、wia、gcz、wbfs、ciso、tgc、wad、dol |
| Mega Drive、32X、Mega CD、Master System、Game Gear | Kega Fusion | `Fusion` | md、gen、smd、bin、32x、sms、gg、sg、sc、cue、iso |
| NES、SNES、Game Boy、Game Boy Advance、Virtual Boy、PC Engine、Neo Geo Pocket、Lynx、WonderSwan | Mednafen | `mednafen` | nes、fds、sfc、smc、gb、gbc、gba、vb、pce、sgx、cue、ngp、ngc、lnx、ws、wsc |
| Saturn | Mednafen 1.21 或更新版本 | `mednafen` | cue、ccd、toc、m3u |
| Dreamcast | Flycast | `Flycast` | cdi、gdi、chd、cue |
| Xbox | xemu | `xemu` | iso（完整光碟的映像檔和 XISO 映像檔） |
| Xbox 360 | Xenia Canary 或 Xenia | `Xenia` | iso、xex、zar，以及沒有副檔名的下載版遊戲 |

Xenia 在第一次啟動時可能會顯示提示。用滑鼠或鍵盤確認一次即可。

## 一種主機有多個模擬器

PS5 遊戲可在 KytyPS5 和 SharpEmu 中執行，PS4 遊戲可在 shadPS4 和 SharpEmu 中執行。如果沒有選擇，OrbisPro 會用 SharpEmu 執行 PS5 遊戲，用 shadPS4 執行 PS4 遊戲。如果兩款都已安裝，可以自行選擇：

- **某種主機的所有遊戲**：開啟**設定 > 模擬器 > 慣用模擬器**，然後選擇一個。
- **單一遊戲**：開啟該遊戲的選項，然後進入**選擇模擬器**。

如果模擬器的開發者公布了測試結果，遊戲選項中的**資訊**會顯示該遊戲在各個模擬器中的執行情況。

## PlayStation 5

PS5 模擬器還處於早期階段。有些遊戲可以正常遊玩，有些只能進入選單，或者還無法啟動。如果遊戲發生問題，可以試試另一款模擬器，並不時安裝新版本。

兩款模擬器都需要支援 Vulkan 1.3 的顯示卡和最新的驅動程式，不需要 BIOS 檔案和系統軟體。

- 將已解包的遊戲複製到 `Games\PS5`，或在**遊戲庫 > 備份**中加入它們的資料夾。遊戲資料夾中有 `eboot.bin` 檔案。
- `.zar` 檔案中的遊戲可在兩款模擬器中啟動，`.exfat` 映像檔可在 SharpEmu 中啟動。
- 在 SharpEmu 中，按住 L1、R1 和 R3 可以開啟選單。
- 在 KytyPS5 中，按 F2 可以顯示影格率，按 F11 可以結束全螢幕模式。
- KytyPS5 執行每款遊戲都需要 13 GB 可用記憶體。

## BIOS 檔案

有些模擬器需要主機的 BIOS。OrbisPro 不提供這些檔案。請從自己的主機複製，然後放入模擬器的資料夾。

| 主機 | `System\Emulators` 中的資料夾 | 檔案 |
|---|---|---|
| PlayStation | `ePSXe\bios` | 例如 `scph1001.bin` |
| PlayStation 2 | `PCSX2\bios` | 4 MB 以上的檔案，例如 `SCPH-70012.bin` |
| PC Engine CD | `mednafen\firmware` | `syscard3.pce` |
| Famicom Disk System | `mednafen\firmware` | `disksys.rom` |
| Lynx | `mednafen\firmware` | `lynxboot.img` |
| Saturn | `mednafen\firmware` | `sega_101.bin`（日本）、`mpr-17933.bin`（其他地區） |
| Xbox | `xemu` | `mcpx_1.0.bin`、`Complex_4627.bin` 和 `xbox_hdd.qcow2` |
| Mega CD | 任意 | 開啟 Kega Fusion，在 **Options > Set Config > Sega CD** 中選擇檔案 |
| PlayStation 4 | `shadps4\user\sys_modules` | 系統模組，部分遊戲需要 |

OrbisPro 會自動找到 PlayStation、PlayStation 2 和 Xbox 的 BIOS 檔案。如果缺少檔案，會顯示一則訊息，並指出正確的資料夾。`xbox_hdd.qcow2` 是 Xbox 的空硬碟檔案，可以[從 xemu 網站](https://xemu.app/docs/required-files/)下載。

## PS3 和 PS Vita 的系統軟體

1. 開啟**設定 > 模擬器 > 模擬器初始設定**，然後選擇 RPCS3 或 Vita3K。
2. 選擇**下載系統軟體**。檔案來自 PlayStation 官方伺服器。
3. 選擇**安裝系統軟體**。RPCS3 會啟動：請用滑鼠或鍵盤確認提示，完成後將其關閉。Vita3K 會在背景安裝檔案，OrbisPro 會顯示進度。
4. 對於 PS Vita，還要用字型套件重複這兩個步驟。

## PS Vita 遊戲

第一次啟動時，遊戲會複製到 Vita3K 中，因此需要更長的時間。遊戲資料夾的 `sce_sys\package` 中必須有 `work.bin` 檔案，其中包含遊戲的授權。

## PS3 光碟映像檔

PS3 光碟的映像檔通常經過加密，RPCS3 需要光碟的金鑰。金鑰是一個小檔案，檔案名稱與映像檔相同，副檔名為 `.dkey` 或 `.key`。

OrbisPro 會在以下位置尋找金鑰：

- 映像檔所在的資料夾
- 映像檔旁邊的資料夾，或映像檔所在資料夾旁邊的資料夾，例如 `PS3\Images\Game.iso` 對應的 `PS3\Keys`
- `System\Emulators\rpcs3\data\redump`

已解密的映像檔和已解包的遊戲不需要金鑰。

## PS4 和 PS5 套件

1. 在檔案瀏覽器中選擇 `.pkg` 檔案。OrbisPro 會顯示其內容，以及遊戲在各個模擬器中的執行情況。
2. 選擇**安裝**。安裝完成後，遊戲會出現在遊戲庫中。

請先安裝遊戲，再安裝更新和追加內容。

PS5 套件由 SharpEmu 安裝。安裝後，這些遊戲也可以在 KytyPS5 中執行。

從 PlayStation Store 下載的套件只為一台主機加密，任何電腦都無法開啟。OrbisPro 會在安裝前提示。

## 模擬器的設定

**設定 > 模擬器**中列出了每個模擬器的設定，因此可以用控制器變更。OrbisPro 會將設定寫入模擬器原有的檔案，並且只變更對應的那一行。變更設定前請先關閉模擬器，因為模擬器關閉時會儲存自己的數值。

如果主機支援 OrbisPro 所用的語言，新的設定會使用該語言。如果模擬器還沒有設定，開啟一次就會建立。若要設定控制器或開啟其他特殊視窗，請選擇清單中的第一項，例如**開啟 RPCS3**。這會開啟模擬器本身。

Mednafen 沒有設定視窗。在執行中的遊戲裡按 Alt+Shift+1，它會依序詢問控制器的各個按鈕。
