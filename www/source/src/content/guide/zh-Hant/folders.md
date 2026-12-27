<!-- source: f5982af7 -->
# 資料夾和檔案

OrbisPro 的所有內容都在自己的資料夾中。

| 資料夾或檔案 | 內容 |
|---|---|
| `OrbisPro.exe` 和其他檔案 | 程式 |
| `Apps\AppsList.json` | 已加入的應用程式 |
| `Games\GamesList.json` | 已加入的遊戲 |
| `Games\PS1`、`Games\PS2` 等 | 存放光碟映像檔和 ROM |
| `Assets\GameIcons`、`Assets\GameBackgrounds` | 遊戲的圖片。從網際網路下載的封面在 `Assets\GameIcons\Covers` 中 |
| `System\Settings.ini` | OrbisPro 的設定 |
| `System\Folders.json` | 主畫面上的資料夾 |
| `System\Emulators` | 模擬器及其設定、BIOS 檔案和存檔 |
| `System\Backgrounds` | 動態背景 |
| `System\Downloads` | 下載的檔案，選擇了其他資料夾時除外 |
| `System\Emulators\Versions.json` | OrbisPro 所安裝的模擬器的版本 |
| `System\Cache` | 遊戲標題清單、遊戲圖片、名稱中有特殊字元的遊戲的連結，以及未完成的更新。可在 OrbisPro 關閉時刪除 |
| `System\WebView2` | 網頁瀏覽器的 Cookie 和其他資料 |
| `System\Logs` | 記錄檔 |

## 備份

若要儲存現有的設定，請在 OrbisPro 關閉時複製以下檔案：

- `System\Settings.ini`
- `System\Folders.json`
- `Apps\AppsList.json`
- `Games\GamesList.json`

若要備份存檔和 BIOS 檔案，還需要複製 `System\Emulators`。

## 移動 OrbisPro

關閉 OrbisPro，然後移動整個資料夾。遊戲庫中的項目包含遊戲的完整路徑。如果遊戲在移動的資料夾內，請重新加入。

## 損毀的檔案

如果 OrbisPro 無法讀取某份清單，就會以空白清單啟動，並將舊檔案以副檔名 `.damaged` 保留。可以用文字編輯器修復該檔案，然後改回原來的名稱。
