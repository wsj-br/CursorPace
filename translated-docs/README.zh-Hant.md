# CursorPace

**以其他語言閱讀：**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

適用於 Windows、Linux 和 macOS 的桌面應用程式，可追蹤您在計費週期內的 Cursor 模型配額。使用您的 Cursor 帳戶登入即可自動擷取用量。圖表顯示兩個獨立的百分比：**Cursor 模型** 和 **其他模型**。

虛線的 **預期用量** 線代表從週期開始時的 0% 到下次續訂時 100% 的平穩進度。Cursor 和其他模型會追蹤您的樣本。另有一個獨立的估算值，會根據您目前的平均速度來預測每日消耗量與耗盡時間，並向預期進度靠攏，確保單日繁忙或一週閒置不會造成數據劇烈波動。[QUICKSTART.md](QUICKSTART.zh-Hant.md) 涵蓋了圖表、系統匣和設定的相關說明。

登入功能使用內嵌的原生 WebView（Windows 為 WebView2、macOS 為 WKWebView、Linux 為 WebKitGTK）以及您的 Cursor 儀表板工作階段。目前沒有官方的個人方案 API，也沒有團隊 API 金鑰。

## 需求

- Windows 10 或 11 x64、Linux x64 或 ARM64，或 macOS (Intel 或 Apple Silicon)
- Windows 版本安裝：應用程式套件為獨立執行。**登入** 同時需要 [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)（大多數 Windows 11 電腦已內建；若缺少，安裝程式會提供下載頁面）
- Linux：WebKitGTK 4.1 (`libwebkit2gtk-4.1-0`；視 Avalonia WebView 建置版本而定，WPE 可能亦可運作)。GNOME 系統匣圖示可能需要 AppIndicator 擴充功能。本應用程式使用內建的 Inter 字型，並忽略系統 `.woff` 字型，以確保預設的 WOFF 字體不會導致啟動時當機或卡住。
- macOS：WKWebView（內建）。發行版本未經簽署；Gatekeeper 可能需要在 **系統設定 → 隱私權與安全性** 中選擇 **強制開啟**。
- 若要從原始碼建置：[.NET 10 SDK](https://dotnet.microsoft.com/download)

## 安裝

1. 從此儲存庫的「Releases」頁面下載適用於您平台的建置版本：
   - **Windows**：`CursorPace-*-win-x64-setup.exe`
   - **Linux**：`CursorPace-*-linux-x64.AppImage` 或 `*-linux-x64.deb` (x86_64)，或對應的 `linux-arm64` 檔案 (ARM64)
   - **macOS**：`CursorPace-*-osx-arm64.dmg` (Apple Silicon) 或 `*-osx-x64.dmg` (Intel)
2. **Windows**：執行安裝程式。若 SmartScreen 警告應用程式未經簽署，請選擇 **其他資訊**，然後選擇 **仍要執行**。若缺少 WebView2 Runtime，請開啟安裝程式提供的下載頁面。
3. **Linux**：將 AppImage 設為可執行檔 (`chmod +x`)，然後執行它。首次啟動時，套件解壓縮可能需要一點時間。在 Debian 或 Ubuntu 上，`sudo apt install ./CursorPace-*.deb` 可安裝套件並取得 GTK/WebKit 相依項目。
4. **macOS**：開啟 DMG，將 `CursorPace.app` 拖曳至「應用程式」資料夾，然後開啟它。若 Gatekeeper 封鎖未經簽署的應用程式，請按右鍵選擇 **開啟**，然後在 **系統設定 → 隱私權與安全性** 中選擇 **強制開啟**。
5. 登入 Cursor。在 Linux 上，桌面選單啟動器會直接開啟視窗。若您執行可執行檔後它在通知系統匣中開啟，請從系統匣圖示開啟視窗，或使用 `--show` 啟動。

封裝後的安裝程式會在啟動時檢查此儲存庫的「Releases」頁面。若有新版本，視窗會顯示 **升級** 或 **略過**。**略過** 會在下次啟動應用程式時再次詢問。**升級** 會下載對應的套件、驗證其 SHA-256 校驗碼、安裝並重新啟動。**設定** → **關於** → **檢查更新** 可執行相同的檢查。Linux `.deb` 升級需要管理員權限。未封裝的建置版本（例如 `dotnet run`）可以回報新版本並開啟「Releases」頁面，但不會自動替換自身。早於包含此檢查之首個發行版本的建置版本，仍需手動升級一次。未簽署的 Windows 和 macOS 套件仍可能顯示 SmartScreen 或 Gatekeeper 警告。

請參閱 [QUICKSTART.md](QUICKSTART.zh-Hant.md) 以了解首次執行設定、Cursor 帳戶登入、用量圖表、系統匣行為以及疑難排解。

在 macOS 15 或更新版本上，連線至區域網路 (LAN) 上的同步伺服器可能會提示需要 **區域網路** 存取權。若您允許後未經簽署的應用程式仍無法連線，請參閱 [macOS 本地同步解決方案](QUICKSTART.zh-Hant.md#macos-local-sync-workarounds) 以了解 VPN、終端機及單一主機例外設定等選項，這些選項無需對應用程式進行簽署。

## 功能

- 登入 Cursor 並按需重新整理使用量，或設定為每 1、2、4、6 或 12 小時自動重新整理一次
- 週期開始與下次續訂日期來自 Cursor。 「上一個」與「下一個」可開啟先前儲存的週期
- 包含週期日期、各模型預測以及最新讀數與預期進度對比的摘要卡片
- 圖表範圍 **1 天**、**2D**、**5 天**、**1 週**、**2 週** 與 **1 個月**，支援拖曳縮放與指標讀數。短於 **1 個月** 的範圍會在目前時間後保留幾個小時，使線條在右側邊緣前停止
- 關閉後會縮小至通知匣。可選「登入時啟動」。再次啟動時會開啟已在執行的視窗。
- 提供淺色、深色或系統主題，並可選擇取自應用程式內嵌 `locales/ui-languages.json` 的語言。選單將英語標示為 **English (US)**，並提供 **English (UK)** 選項，後者會保留英語字串並使用英國的日期與時間格式。首次啟動或後續啟動時若無已儲存的語言設定，系統會自動選取作業系統中最接近的支援語系。若無法讀取該清單，則預設為 English (US) 與 English (UK)。視窗會記憶其大小、位置及最大化狀態。
- 可將使用量「匯出使用量」為 CSV，並備份或還原設定與範例。
- 於啟動時或透過 **Settings** → **About** 檢查 GitHub Releases，並安裝較新的封裝版本。
- **選用。** [CursorPace 同步伺服器](https://github.com/wsj-br/CursorPace-SyncServer) 可保持區域網路內 CursorPace 安裝的同步。它會共享使用量範例與計費週期邊界，讓同一個開發環境中的 Mac、Windows PC 與 Linux 電腦顯示相同的圖表。請從該儲存庫安裝並執行伺服器。

## 從原始碼建置

在 Windows (PowerShell) 或 Linux/macOS (bash) 上：

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

或使用維護者指令碼：`.\scripts\dev.ps1` / `./scripts/dev.sh`。這些指令碼預設會顯示視窗；請使用 `.\scripts\dev.ps1 -NoShow` 或 `./scripts/dev.sh --no-show` 以使用應用程式正常的啟動可見性。

獨立發佈 (保留 `PublishSingleFile=false`):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

Linux 登入需要機器上安裝 WebKitGTK 4.1 才能執行發佈的二進位檔。
Linux 上的背景使用量重新整理會使用 1x1 透明 WebView 主機，因此不會
閃爍登入視窗；macOS 與 Windows 會將該主機保持在登入大小並置於螢幕外。

本專案在 `vendor/` 下攜帶了一個 Avalonia.Controls.WebView 12.1.0 的小型相容性建置，
用於 macOS `CGRect`/`CGSize` 的 ABI 正確性。無需額外的 macOS WebView 執行階段。

發佈封裝：

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

僅發佈 (跳過封裝)：新增 `--skip-installer` / `-SkipInstaller`。

完整的貢獻者工作流程位於 [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md)。

## 文件

| 文件 | 對象 |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.zh-Hant.md) | 安裝、登入、日常使用、疑難排解 |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | 建置、測試、執行、封裝、貢獻 |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | 使用者可見的變更 |

## 免責聲明

[Cursor](https://cursor.com/home) 是 Anysphere, Inc. 的產品。CursorPace 是一個獨立專案，與 Cursor 或 Anysphere 無關，亦未獲得其認可。

## 授權

版權所有 2026 Waldemar Scudeller Jr.

本軟體採用 MIT 授權條款。詳情請參閱 [LICENSE](../LICENSE) 檔案。

本頁面的翻譯由系統自動產生。若翻譯內容與應用程式不符，請以英文頁面為準。
