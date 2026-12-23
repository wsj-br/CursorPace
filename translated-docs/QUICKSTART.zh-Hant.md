# 快速入門

**以其他語言閱讀：**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

CursorPace 的終端使用者指南。若要從原始碼建置，請參閱 [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md)。

## 安裝

從此儲存庫的 Releases 頁面下載組建。

**Windows.** 執行 `CursorPace-*-win-x64-setup.exe`。如果 SmartScreen 警告該應用程式未簽署，請選擇 **更多資訊**，然後選擇 **仍要執行**。**登入** 需要 [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)。若缺少此元件，安裝程式會提供下載頁面。

**Linux.** 對於大多數發行版，請執行 `chmod +x CursorPace-*-linux-x64.AppImage`（或 `linux-arm64` 檔案）。在 Debian 或 Ubuntu 上，`sudo apt install ./CursorPace-*-linux-x64.deb`（或 `linux-arm64`）會拉取 GTK 和 WebKit。Google 登入可能會在 WebKit 中被封鎖；請改用 GitHub、電子郵件或在 Windows 上登入。

**macOS.** 開啟 `CursorPace-*-osx-arm64.dmg` (Apple Silicon) 或 `*-osx-x64.dmg` (Intel) 並將 `CursorPace.app` 拖曳至「應用程式」。如果 Gatekeeper 封鎖了未簽署的應用程式，請按右鍵選擇 **打開** 一次，然後在 **系統設定 → 隱私權與安全性** 中選擇 **仍要打開**。

完成封裝安裝後，CursorPace 會在啟動時檢查 GitHub Releases。如果有更新的版本，即使應用程式在通知匣中啟動，視窗仍會開啟，您可以選擇 **升級** 或 **略過**。**略過** 不會記住此選擇；下次啟動時會再次詢問。**升級** 會下載此安裝的套件、檢查已發佈的 SHA-256 檔案、進行安裝並重新啟動。使用 **設定** → **關於** → **檢查更新** 可立即檢查。如果您已是最新版本，應用程式會顯示相關訊息。Debian 套件升級需要管理員權限。未封裝的組建會開啟 Releases 頁面而非進行安裝。第一個包含此檢查功能的版本無法自行更新舊版安裝；請手動安裝該版本一次。

## 首次執行

**在通知匣中啟動** 預設為開啟，因此首次啟動可能只會顯示通知匣圖示。請從該圖示開啟視窗，或使用 `--show` 啟動。在 Linux 上，桌面選單啟動器會直接開啟視窗。

1. 選擇 **登入**。
2. 在嵌入式視窗中完成 Google、GitHub 或雙重驗證登入。當 Cursor 接受工作階段後，視窗會關閉。如果您已看到您的帳戶，請選擇 **繼續**。
3. 計費週期與使用量會顯示在圖表上。

您可以稍後從 **設定** → **Cursor 帳戶** 登入。更新成功後，該標題會顯示為 **Cursor 帳戶 (已連線)**。標題列中的 **重新整理**，或設定中的 **立即重新整理**，可立即擷取資料。

**登出** 會清除 Cursor 工作階段。在 Windows 和 macOS 上，已儲存的 Google 或 GitHub 登入資訊可能會保留，因此下次登入時可能會跳過密碼輸入。在 Linux 上，**登出** 會清除整個瀏覽器設定檔。使用量樣本會保留在磁碟上。

開啟 **自動更新使用量** 後，重新整理時間會落在當地午夜後的 1、2、4、6 或 12 小時標記點。啟動時，只有在上次成功更新已超過 20 分鐘，且錯過了排程時段或完整間隔已經過時，才會執行重新整理。

## 主視窗

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

圖表上方有三張卡片：

- **週期開始** 與 **下次續訂**。在當前週期中，剩餘時間會顯示在續訂日期旁邊。
- 每個模型的預測。在週期內，這是耗盡時間。當讀數高於虛線的預期用量時，下方會有一條較小的線條，顯示若停止使用，該線條何時會追上讀數。若無耗盡估算，高於線條的讀數則會顯示該追趕時間。在線條上或下方時，則顯示續訂時的預計百分比。在當前週期中，日期包含等待時間；當視窗較窄時，追趕線會自動換行顯示在卡片內。
- **上次測量**：此週期中的最新樣本，包含 Cursor %、Other %、預期用量 %，以及每個序列距離該進度還有多遠。

月份標題上的「上一頁」與「下一頁」可用於切換已儲存的週期。在該標題下方，`Cursor dd-MMM HH:mm` 為最新重新整理時間。紅點表示帳戶已登出或重新整理失敗。點擊它以開啟 **Cursor 帳戶**。當設定了同步伺服器時，**Sync server** 及其上次成功時間也會顯示在該處。紅點表示上次嘗試失敗。點擊它以開啟 **Sync Server**。

| 範圍 | 顯示內容 |
| --- | --- |
| **1D** / **2D** | 過去 24 或 48 小時 |
| **5D** | 過去 5 天 |
| **1W** | 過去 7 天 |
| **2W** | 過去 14 天 |
| **1M** | 整個顯示的週期，每天一個樣本 |

在即時週期中，短範圍會顯示截至目前為止的歷史記錄，並在刻度上保留額外時間，使線條在右邊緣前停止：**1D** 為 2 小時，**2D** 為 4 小時，**5D** 為 5 小時，**1W** 為 6 小時，**2W** 為 12 小時。該額外時間會在續訂時停止。在較早的週期中，範圍會在該週期的續訂時結束。當視窗原本會更早開始時，起點會保持在週期開始。

在圖表上拖曳即可縮放。按一下滑鼠右鍵可返回 **1 個月**。選擇範圍按鈕（包含已選取的按鈕）會保留縮放狀態並顯示該範圍。**每個樣本上限為**（**2D**、**4 天**、**7 天** 或 **14 天**，預設為 **14 天**）用於設定圖表繪製每個樣本並標註當地時間的範圍。較長的範圍會保留每一天的最後一個樣本，並標註該月的日期。垂直軸會自動調整以符合螢幕上的數值，最高可達 120%。

移動指標即可讀取該時間點的 Cursor、其他模型與預期用量。在最後一個樣本之後，Cursor 與其他模型會顯示預估值，並標記為 `estimated`。縮放期間，讀數也會顯示縮放開始時的每個數值以及自該點起的變化。

| 控制項 | 動作 |
| --- | --- |
| **Refresh** | 立即擷取 Cursor 用量。在「設定」頁面中隱藏 |
| **Settings** | 在此視窗中開啟「設定」 |
| **Back** | 返回圖表 |
| **Minimize** / **Maximize** | 標準視窗控制項。應用程式會保留在系統匣中 |
| Close | 隱藏視窗。應用程式會保留在系統匣中 |

視窗會記憶其大小、位置與最大化狀態。資訊標籤可被選取並複製。

## 預期與預估

- 圖表上的 **預期用量** 是從週期開始時的 0% 到下次續訂時 100% 的虛線。懸停功能使用此線。
- **Cursor** 和 **其他模型** 是測量樣本。
- 週期 CSV 中的 **預期** 位於每個樣本之後，然後將剩餘配額配速至續訂時的 100%。
- **預估** 是從最後一個樣本向續訂方向延伸的圓點投影線。在最後一個樣本之後，懸停功能使用此線。其日率是您自週期開始以來的平均速度與七天預期速度的混合，因此週期初期的爆發或平淡的一週不會導致預測大幅波動。耗盡時間和續訂時的預計百分比均使用相同的速率。

Cursor 模型與其他模型保持獨立。

## 設定

「設定」會取代圖表。**Back** 或 **Settings** 標題可返回圖表。下次開啟時會再次顯示上次的標籤頁，包括重新啟動後。

**同步伺服器** 為選用項目。[CursorPace 同步伺服器](https://github.com/wsj-br/CursorPace-SyncServer) 可在區域網路中的多台機器間共享使用量樣本與計費週期範圍，讓位於相同開發環境中的 Mac、Windows PC 與 Linux 機器顯示相同的圖表。請從該儲存庫安裝並執行伺服器。佈景主題、語言、視窗位置與啟動選項將保留在各台電腦上。

| 頁籤 | 您可以設定的項目 |
| --- | --- |
| 啟動與顯示 | **登入時啟動**、**在通知匣中啟動**、佈景主題（系統、淺色或深色）、**語言**（嵌入式 `locales/ui-languages.json` 中的地區設定，其中英文標示為 **English (US)** 與 **English (UK)**，以提供英國日期與小時格式；首次啟動時會使用作業系統的地區設定；若無法讀取該資訊清單，則預設為 English (US) 與 English (UK)），以及 **每個樣本上限為** |
| Cursor 帳戶 | **登入**（連線時隱藏）、**立即重新整理**、**登出**，以及每 1、2、4、6 或 12 小時自動重新整理 |
| 同步伺服器 | **與伺服器同步**、伺服器 URL、API 權杖、機器名稱（預設為主機名稱），以及 **立即重新同步**。該連結會開啟同步伺服器儲存庫 |
| 匯出與備份 | **匯出週期 CSV**（針對螢幕上的週期）、**匯出使用量**（針對登入期間儲存的所有樣本），以及設定與樣本的 **備份** / **還原**（以單一 zip 檔儲存）。**開啟資料夾** 可開啟目標位置 |
| 關於 | 版本、UTC 建置日期與時間、版權、MIT 授權條款、GitHub 儲存庫，以及 **檢查更新** |

備份與還原作業會保留此機器上的 Cursor 登入狀態。

## 通知匣

點擊圖示或選擇 **開啟** 以顯示視窗。**結束** 可退出程式。工具提示會顯示今日百分比，且在資料充足時，會顯示預計續約時的百分比。

在 macOS 上，點擊會開啟通知匣選單，當視窗隱藏或最小化時，Dock 圖示會隱藏。請透過通知匣、使用 `--show` 或再次啟動應用程式來顯示視窗。

若圖示遺失，請開啟通知溢位選單。在 GNOME 上，可能需要 AppIndicator 擴充功能。

第二次啟動會顯示已在執行的視窗。第二次 `--background` 啟動會使其保持隱藏。`--show` 會強制開啟視窗。**登入時啟動** 會遵循 **在通知匣中啟動** 的設定。

## 資料

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` 儲存偏好設定、視窗位置與週期範圍。`usage-samples.json` 儲存樣本。Cursor 登入資訊在 Windows 上位於 `WebView2`，在 Linux 與 macOS 上位於 `WebView`，或在執行 Linux AppImage 時位於 `WebView-AppImage`。無法解析的檔案會被複製到 `*.corrupt.json` 並以空白檔案取代。鎖定或無法讀取的檔案將保持原樣。

刪除該資料夾即可重新開始。在 Windows 上，解除安裝應用程式會將其移除。在 Linux 與 macOS 上，請自行刪除。

## 續約

當擷取到新的週期開始時，系統會封存上一個週期並保留其樣本。「上一個」與「下一個」按鈕可開啟這些週期。當本地日期達到儲存的續約日期時，應用程式也會重新整理。視窗可以保持隱藏。該檢查與自動更新功能必須在處理程序執行時才會運作。

## 解除安裝

請從通知匣選單結束程式。在 Windows 上，請從 **已安裝的應用程式** 解除安裝 **CursorPace**。在 Linux 與 macOS 上，請刪除應用程式；若要徹底清除，請一併刪除上述的資料資料夾。

## 疑難排解

**應用程式無法啟動。** 請結束任何 `CursorPace` 程序並重新啟動。在 Windows 上，請檢查「事件檢視器」。在 Linux 上，請嘗試 `journalctl --user -xe`。在 macOS 上，請檢查 Console.app。如果 Linux 卡在 100% CPU 使用率，或者 `crash.log` 顯示 `Could not create glyphTypeface`，請安裝比 0.3.0 更新的版本。如果 **登入時啟動** 仍然指向已刪除的 AppImage，請執行一次新的 AppImage。

**登入失敗，或顯示「找不到指定的模組」。** 在 Windows 上，請安裝 [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64)。在 Linux 上，請安裝 `libwebkit2gtk-4.1-0`。如果 Google 封鎖了嵌入式瀏覽器，請使用 GitHub 或電子郵件。當您的 Cursor 帳戶已顯示在畫面上時，請選擇 **繼續**。

**使用量未更新。** 請確認 **Cursor 帳戶 (已連線)** 與自動更新，或選擇 **重新整理**。請檢查系統日期、時間與時區。在達到 Cursor 速率限制後，應用程式會等待下一個間隔。

**在 macOS 上無法連線至本機同步伺服器。** 請參閱 [macOS 本機同步解決方案](#macos-local-sync-workarounds)。

**系統匣或工作列圖示遺失。** 請開啟通知溢位選單。在 Linux 上，請重新啟動應用程式，以便它能寫入 `~/.local/share/applications/CursorPace.desktop`。如果工作列圖示仍然是通用的齒輪，請登出一次；或者在 X11 上按下 Alt+F2，輸入 `r`，然後按下 Enter。

**AppManager 的「開啟」按鈕沒有反應 (Linux)。** 舊版本可能會刪除 AppManager 註冊的啟動器。請透過 AppManager 更新 CursorPace，以便它能註冊目前的啟動器。

**設定無法儲存，或今天的百分比看起來不正確。** 請確認您有權寫入資料資料夾。如果 `settings.corrupt.json` 存在，請將其刪除並 `settings.json` 以進行重設。然後檢查時鐘並選擇 **重新整理**。

**登入時啟動沒有反應。** 請確認該設定已開啟。Windows 會將 `CursorPace` 儲存在目前使用者的 Run 機碼中，並在開啟系統匣啟動時加入 `--background`。已簽署的 macOS 應用程式會出現在 **登入時開啟** 下。未簽署的組建會使用 `~/Library/LaunchAgents/com.cursorpace.app.plist` 並以 `/usr/bin/open` 啟動 `.app`。Linux 使用 `~/.config/autostart/cursor-pace.desktop`。AppImage 項目必須指向 `.AppImage` 檔案。請將該設定關閉再開啟，或執行一次新的 AppImage，以重新寫入該項目。

**出現兩個系統匣圖示，或在 Linux 重啟後被登出。** 請從系統匣結束程式並啟動應用程式一次。在 Linux 上，請在目前的組建中重新登入，以便將工作階段儲存在 `cookies.sqlite` 中。

### macOS 本機同步解決方案

在 macOS 15 或更新版本上，當 CursorPace 要求 **本機網絡** 存取權時，請允許它。請檢查 **系統設定 → 隱私權與安全性 → 本機網絡** 中的設定。應用程式的 `Info.plist` 解釋了為何要求存取權，但這不會授予存取權或取代簽署識別身分。如果未簽署的應用程式仍然無法連線到您的區域網絡同步伺服器，請嘗試以下選項之一：

1. **使用伺服器的 VPN 位址 (建議)。** 如果兩台裝置都使用 VPN（例如 Tailscale），請在 **設定 → 同步伺服器** 中輸入伺服器的 VPN 位址與現有連接埠。保留相同的 API 權杖並選擇 **立即重新同步**。這不會變更 macOS 的隱私權設定。
2. **嘗試直接從終端機啟動。** 從系統匣選單完全結束 CursorPace，然後從 Terminal.app 執行下方的執行檔，而不是使用 `open -a`。嘗試使用區域網絡 URL 進行同步。Apple 為從終端機啟動的命令列工具及其子程序記錄了「本機網絡」例外；這並非針對 Finder 或登入項目啟動的永久授權。

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **僅允許伺服器的區域網絡 IP 系統全域存取。** 在 macOS 15.5 或更新版本上，Apple 為每種介面類型記錄了位址例外。如果您需要區域網絡 URL 在 Finder 或登入時運作，請將 `192.0.2.10` 取代為您伺服器的 IPv4 位址，保留 `/32` 以將例外限制為該主機，並在執行命令後重新啟動您的 Mac。對於 Wi-Fi，請改用 `AllowedWiFiLocalNetworkAddresses`。

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

此例外允許 Mac 上的 **每個應用程式** 透過選定的介面類型在 **任何連接埠** 上存取該 IP。如果您希望保持每個應用程式的區域網絡保護不變，請使用 VPN 選項。

詳情請參閱 [Apple 的本機網絡隱私權技術說明](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations)。

本頁面的翻譯由系統自動產生。若翻譯內容與應用程式不符，請以英文頁面為準。
