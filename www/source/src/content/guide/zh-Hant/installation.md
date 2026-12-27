<!-- source: d223ef57 -->
# 安裝

## 系統需求

| | 最低 | 建議 |
|---|---|---|
| 系統 | 64 位元 Windows 10（版本 1809）或 Windows 11 | 64 位元 Windows 11 |
| 處理器 | 4 核心，支援 AVX | 6 核心以上，支援 AVX2 |
| 顯示卡 | OpenGL 4.3 | Vulkan 1.3 |
| 記憶體 | 8 GB | 16 GB |
| 螢幕 | 1280x720 | 1920x1080 以上 |

處理器和顯示卡主要影響模擬器。PS5 遊戲需要支援 Vulkan 1.3 的高效能電腦。OrbisPro 本身在較慢的電腦上也能執行。

先安裝此程式：

- [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)

以下元件只在某些情況下需要：

- [WebView2 Runtime](https://developer.microsoft.com/zh-tw/microsoft-edge/webview2/)：用於網頁瀏覽器。Windows 11 和大多數 Windows 10 電腦已經安裝。
- Media Feature Pack（媒體功能套件）：在 Windows「N」版本上用於動態背景。可在 Windows 設定的選用功能中找到。
- [SST 字型](https://font.download/font/sst)：讓 OrbisPro 使用 PS4 的字型。在 Windows 中安裝後立即生效。

## 安裝 OrbisPro

1. 開啟[最新版本](https://github.com/SvenGDK/OrbisPro/releases/latest)的頁面，下載所有檔案名稱以 `OrbisPro` 開頭的檔案。
2. 將這些檔案放入同一個資料夾，然後開啟 `.exe` 檔案。它會將 OrbisPro 解壓縮。
3. 將解壓縮後的資料夾移到空間充足的磁碟機，例如 `D:\OrbisPro`。不要放在 OneDrive 資料夾或暫存資料夾中，因為 RPCS3 在這些位置無法啟動。
4. 開啟 `OrbisPro.exe`。

每次啟動時，Windows 都會要求許可。OrbisPro 需要系統管理員權限，才能在所有資料夾中搜尋遊戲，並啟動各種程式。

接下來請看[首次啟動](first-start.md)。各種主機的模擬器可以稍後再安裝：[OrbisPro 會代為安裝](emulators.md#install-and-update-emulators)。

## 從 0.4.1 或更舊版本更新

在主畫面上開啟 **OrbisPro Update**。OrbisPro 會下載並啟動更新程式，然後自行關閉。更新程式會自動完成以下步驟：

1. 下載新版本並進行檢查。
2. 如果電腦上沒有 .NET Desktop Runtime 11，則從 Microsoft 下載並安裝。
3. 取代程式檔案，然後重新啟動 OrbisPro。

如果無法檢查更新，請下載 [OrbisProUpdate.exe](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)，將其複製到 `OrbisPro.exe` 所在的資料夾，然後在該處啟動。

設定、遊戲庫、遊戲、模擬器和存檔都保持不變。更新程式會移除 OrbisPro 不再需要的程式檔案。如果發生問題，它會還原舊版本，斷電後也一樣。

## 之後的更新

在主畫面上開啟 **OrbisPro 更新**，或開啟**設定 > 系統 > 檢查更新**。OrbisPro 會下載新版本，進行檢查，取代自己的檔案，然後重新啟動。下載可以隨時取消。

## 修復 OrbisPro

如果 OrbisPro 因檔案遺失或損毀而無法啟動，請啟動 OrbisPro 資料夾中的 `OrbisProUpdate.exe`，然後選擇**重新安裝**。如果沒有這個檔案，請[下載](https://github.com/SvenGDK/OrbisPro/raw/main/OrbisProUpdate.exe)並複製到該資料夾。設定和遊戲都會保留。

如果更新中斷，例如電腦突然關機，請啟動 OrbisPro 或 `OrbisProUpdate.exe`。兩者都會還原更新前的版本。

## 移除 OrbisPro

刪除 OrbisPro 資料夾即可。OrbisPro 儲存的所有內容都在其中，包括模擬器及其存檔。

有三款模擬器還會在其他位置儲存資料：

| 模擬器 | 位置 |
|---|---|
| ePSXe | 登錄機碼 `HKEY_CURRENT_USER\Software\epsxe` |
| PCSX2 1.7 及更新版本 | `Documents\PCSX2`，以可攜模式執行時除外 |
| Vita3K | `%APPDATA%\Vita3K`，以可攜模式執行時除外 |
