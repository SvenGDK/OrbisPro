<!-- source: 407a2b54 -->
# 更新 v0.5.0

- OrbisPro 已用 C# 重寫，需要 [.NET Desktop Runtime 11 (x64)](https://aka.ms/dotnet/11.0/windowsdesktop-runtime-win-x64.exe)。
- 不再需要 .NET Framework 3.5 和 DirectX End-User Runtime。
- 0.4.1 版的設定、遊戲庫、資料夾、遊戲和模擬器可以繼續使用。
- 更新程式會自動安裝 .NET Desktop Runtime。更新方法：[安裝](docs/installation.md#update-from-version-041-or-older)

# 新增
- 透過 KytyPS5 和 SharpEmu 執行 PlayStation 5 遊戲。可以安裝 PKG 檔案，並啟動遊戲資料夾以及 .zar 和 .exfat 映像檔
- 從官方來源下載並安裝 14 款模擬器，並依需要更新。存檔和 BIOS 檔案都會保留
- 可為每種主機設定慣用模擬器，也可為單一遊戲選擇其他模擬器
- 顯示 PS4 和 PS5 遊戲在各個模擬器中的執行情況
- 模擬器因錯誤關閉時會顯示訊息，並說明如何改用其他模擬器
- 18 種語言：阿拉伯文、中文（簡體、繁體）、荷蘭文、英文、法文、德文、希伯來文、義大利文、日文、韓文、波蘭文、葡萄牙文（巴西、葡萄牙）、俄文、西班牙文（西班牙、拉丁美洲）和土耳其文 (#14)
- 使用阿拉伯文和希伯來文時，頁面會由右至左排列
- 可直接使用 PlayStation 4 和 5、Nintendo Switch 和 Steam 控制器，也支援 Bluetooth。不再需要 DS4Windows
- 支援使用 DsHidMini 驅動程式的 PlayStation 3 控制器，部分型號不需要該驅動程式
- 最多可同時使用八個控制器
- 支援左搖桿和右搖桿，按住按鈕時會自動重複
- 按鈕圖示會隨使用的裝置變化
- 可以用滑鼠完成所有操作，鍵盤支援 Enter、Esc、空白鍵和 F2
- 所有頁面都適合各種解析度、長寬比和 Windows 縮放比例
- 透過 xemu 執行 Xbox 遊戲，透過 Xenia 執行 Xbox 360 遊戲 (#14)，透過 Flycast 執行 Dreamcast 遊戲
- 辨識 GameCube、Wii、Dreamcast、Saturn、Mega CD、PS3、Xbox 和 Xbox 360 的光碟 (#13)。[光碟](docs/discs.md)頁面說明了哪些光碟可以從電腦光碟機啟動
- 複製模擬器無法從光碟機讀取的光碟
- 在背景安裝 PS Vita 系統軟體，並顯示進度
- 備份：列出「Games」資料夾和自己的資料夾中的主機遊戲
- 主畫面選單：通知、下載、設定，以及包含睡眠模式、重新啟動和關機的電源選單
- 在所有文字欄位中都能使用螢幕鍵盤，包括網頁瀏覽器，並支援所有語言的文字
- 網頁瀏覽器：用左搖桿控制指標、首頁、縮放、在下載清單中顯示下載
- 媒體播放器：音量、音軌、字幕、速度、長寬比、音樂
- 圖片檢視器：縮放、上一張和下一張圖片
- 圖片和影片資料夾的相簿
- 更新直接在 OrbisPro 中安裝。每個檔案都會經過檢查，發生錯誤或斷電後會還原舊版本
- 新的更新程式 (OrbisProUpdate.exe)：單一檔案，不需要 .NET，可繼續中斷的下載，移除舊版本中不再使用的檔案，並可修復 OrbisPro
- 記錄檔在「System\Logs」中

# 補齊的功能
- 主畫面：選項選單中的「資訊」和「解除安裝」
- 設定：更新、影片、通知音量（現為系統音量）、網際網路測試、連線狀態、下載資料夾、全部四個控制器的輪詢間隔
- RPCS3、Mednafen 和 Fusion 的模擬器設定。現在，所有模擬器的設定都從其實際檔案中讀取，並寫入這些檔案
- 檔案瀏覽器：移動、新增資料夾、複製整個資料夾、進度和取消
- 下載：進度、取消、連線中斷後繼續

# 修正的問題
- 在沒有無線網路的電腦上，首次設定後以及每次啟動時都會當機 (#10, #12)
- 無法在最後一頁完成首次設定 (#11)
- 無法加入應用程式，已移除的應用程式會重新出現 (#15)
- 選擇「AutoScaling」後，每次啟動都會當機
- 離開和繼續遊戲的功能從未正常運作
- 從未辨識出光碟映像檔所屬的主機
- 某些操作之後 OrbisPro 停止回應，例如遊戲無法啟動之後
- 遇到已解除安裝的遊戲時當機
- 沒有網際網路連線、沒有 Bluetooth 介面卡，以及無法開啟資料夾時當機
- 在部分電腦上，遊戲搜尋一直不會結束，並用盡記憶體
- 電量指示始終顯示「嚴重不足」
- 從未儲存的設定：輪詢間隔、按鈕圖示、通知
- 將錯誤的索引鍵寫入 PCSX2、PPSSPP 和 Vita3K 的設定
- 複製發生錯誤後仍顯示「已完成」，而且無法取消
- 關閉一個視窗會結束整個程式及其所有視窗
- 更新會用原始清單取代應用程式清單
- PKG 安裝發生錯誤後仍顯示成功，並重複建立項目
- 無線網路密碼以純文字儲存。現在由 Windows 儲存
- 中斷無線網路連線時，會刪除其已儲存的密碼
- 無法連接 Bluetooth 控制器和耳機
- 在從未開啟過 PS1 模擬器的電腦上，該模擬器會立即關閉
- 在目前的 Windows 版本上，Kega Fusion 在全螢幕模式下只顯示黑色畫面
- Kega Fusion 遺失所有存檔，因為其設定中包含另一台電腦的資料夾
- 有些模擬器無法開啟名稱中有特殊字元的遊戲
- 模擬器仍在執行時，對模擬器設定的變更會遺失

# 內部變更
- 模擬器設定的文字有自己的資源檔
- 從 VB.NET 改寫為 C#，從 .NET 9 升級到 .NET 11
- 一個具有多個頁面的視窗取代了 25 個視窗
- 所有文字都在資源檔中，所有模擬器設定都在 JSON 檔案中
- 建置專案時，不再需要儲存庫中缺少的檔案
- 更換的套件：
  - SharpDX -> SDL3
  - CoreAudio -> NAudio
  - InTheHand.Net.Bluetooth -> Windows 的 Bluetooth 功能
  - Newtonsoft.Json -> System.Text.Json
  - PS4_Tools 和 orbis-pub-cmd -> LibOrbisPkg
  - DotNetZip、SharpZipLib -> SharpCompress
  - FontAwesome、DiscUtils、HtmlAgilityPack、GameArchives -> 自己的程式碼
- 更新的套件：
  - LibVLCSharp 3.10.2、LibVLC 3.0.24
  - ManagedNativeWifi 3.2.0
  - Microsoft.Web.WebView2 1.0.4443.33
  - System.Management 11.0.1
