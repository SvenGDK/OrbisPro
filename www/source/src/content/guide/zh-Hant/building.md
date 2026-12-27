<!-- source: 5fdb34b8 -->
# 從原始碼建置

## 工具

- 64 位元 Windows 10（版本 1809 或更新版本）
- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0)
- 選用：含有 **.NET 桌面開發**工作負載的 Visual Studio 2026
- 僅用於產生最終的更新程式：**使用 C++ 的桌面開發**工作負載

## 建置

```
git clone https://github.com/SvenGDK/OrbisPro.git
cd OrbisPro
dotnet build OrbisPro.slnx -c Release
```

產生的程式在 `OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64` 中。

儲存庫中沒有背景、遊戲圖片和模擬器。若要用現有安裝的檔案測試建置的程式，請將環境變數 `ORBISPRO_DATA` 設為該安裝的資料夾：

```
$env:ORBISPRO_DATA = "D:\OrbisPro"
OrbisPro\bin\Release\net11.0-windows10.0.19041.0\win-x64\OrbisPro.exe
```

## 專案

| 專案 | 內容 |
|---|---|
| `OrbisPro` | 應用程式（C#、WPF） |
| `OrbisProUpdate` | 更新程式，用於 0.4.1 及更舊版本和修復（C#，單一檔案，不需要 .NET 即可執行） |
| `LibOrbisPkg` | 處理 PS4 套件的程式庫，來自 [OpenOrbis](https://github.com/OpenOrbis/LibOrbisPkg)，LGPL-3.0。日期和名稱不再取決於 Windows 的語言 |

## 更新程式

以下命令會產生最終的 `OrbisProUpdate.exe`：

```
dotnet publish OrbisProUpdate\OrbisProUpdate.csproj -c Release -o ..\OrbisProUpdate
```

OrbisPro 和更新程式共用 `OrbisPro\Updates` 中的程式碼。兩者都會將自己的版本與儲存庫主資料夾中的 `LatestBuild.txt` 比較，並安裝旁邊的 `Update.zip`。

## 應用程式的結構

| 資料夾 | 內容 |
|---|---|
| `Shell` | 視窗及其頁面、對話方塊、文字輸入和訊息 |
| `Home`、`Explorers`、`Multimedia`、`Queues`、`Dialogs`、`Settings`、`SystemSetup`、`EmulatorSetup` | 各個頁面 |
| `Controls`、`Themes` | 共用的控制項和樣式 |
| `Input` | 控制器和按鈕圖示 |
| `Emulators` | 每個模擬器一個類別：資料夾、檔案類型、命令列、BIOS 檢查，以及最新版本的位置 |
| `Updates` | 下載、檢查和安裝新版本。也是更新程式的一部分 |
| `Services` | 所有沒有介面的功能：遊戲庫、光碟映像檔、遊戲搜尋、工作階段、網路、聲音 |
| `Tasks` | 在背景進行的下載、複製和安裝 |
| `Config` | INI、TOML、YAML、JSON 和其他設定檔的編輯器 |
| `Localization` | 所有語言的文字、字型和書寫方向 |
| `Typing` | 螢幕鍵盤的按鍵，以及韓文、日文和中文的輸入規則 |

以下規則讓程式碼保持簡單：

- 只有一個視窗。每個頁面都衍生自 `OrbisPage`，並透過 `OnButton` 接收按鈕。鍵盤、滑鼠和控制器的輸入都以 `PadButton` 的形式傳入。
- 耗時的工作在背景執行。超過幾秒鐘的工作衍生自 `BackgroundTask`。
- 文字放在 `Localization` 中，不放在程式碼中。
- 警告視為錯誤。

## 新增語言

`xx` 代表語言代碼，例如 `fr` 或 `pt-BR`。

1. 將 `OrbisPro\Localization\Strings.resx` 複製為 `Strings.xx.resx`，然後翻譯其中的值。保留 `{0}` 等預留位置。
2. 將 `OrbisPro\Localization\Options.resx` 複製為 `Options.xx.resx`。其中是模擬器設定的文字，英文文字就是索引鍵。`|` 後面的詞只用於說明該索引鍵，不要寫入譯文。
3. 將 `OrbisProUpdate\Texts\en.txt` 複製為 `xx.txt`，然後翻譯更新程式的文字。
4. 將語言代碼加入 `LanguageCodes.cs`，將語言名稱加入 `Loc.cs` 中的清單 `Languages`，並將語言代碼加入 `OrbisPro.csproj` 中的 `SatelliteResourceLanguages`。
5. 將螢幕鍵盤的按鍵加入 `Typing\KeyboardLayout.cs`，並將主機對該語言使用的編號加入 `Emulators\ConsoleLanguage.cs`。

缺少譯文的地方會使用英文。由右至左書寫的語言不需要其他處理：視窗會自動將頁面左右翻轉。

## 變更模擬器設定

模擬器設定的頁面來自 `Settings\Definitions` 中的 JSON 檔案。每個項目都指定模擬器設定檔中的區段和索引鍵：

```json
{
  "section": "EmuCore/GS",
  "key": "VsyncEnable",
  "type": "bool",
  "title": "VSync"
}
```

這些文字是英文。譯文在 `Localization` 資料夾的 `Options` 檔案中。

| 類型 | 意義 |
|---|---|
| `bool` | 開啟或關閉 |
| `choice` | `choices` 中的值清單 |
| `number` | 具有 `min`、`max` 和 `step` 的數字 |
| `text` | 自由輸入的文字 |
| `files` | `folder` 中符合 `pattern` 的檔案之一 |
| `folder` | 使用者選擇的資料夾 |

## 新增模擬器

1. 在 `Emulators` 資料夾中從 `Emulator` 衍生一個類別。這個類別會指定資料夾、程式、主機、檔案類型和下載來源，並產生命令列。
2. 將其加入 `EmulatorCatalog`。
3. 為其設定在 `Settings\Definitions` 中新增一個檔案，並在 `EmulatorSettings.cs` 中新增一個項目。
