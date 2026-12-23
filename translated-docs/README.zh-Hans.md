# CursorPace

**阅读其他语言版本：**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

适用于 Windows、Linux 和 macOS 的桌面应用程序，用于跟踪整个计费周期内的 Cursor 模型配额。使用您的 Cursor 账户登录即可自动拉取用量。图表显示了两个独立的百分比：**Cursor 模型** 和 **其他模型**。

虚线的 **预期用量** 线表示从周期开始时的 0% 到下次续费时的 100% 的直线进度。Cursor 和其他模型遵循您的采样数据。一个单独的估算功能会根据您迄今为止的平均进度来预测每日消耗量和耗尽时间，并向预期进度平滑过渡，因此忙碌的一天或清闲的一周不会导致数据剧烈波动。[QUICKSTART.md](QUICKSTART.zh-Hans.md) 涵盖了图表、托盘图标和设置的相关内容。

登录功能使用嵌入式原生 WebView（Windows 上为 WebView2，macOS 上为 WKWebView，Linux 上为 WebKitGTK）以及您的 Cursor 仪表板会话。目前没有官方的个人计划 API，也没有团队 API 密钥。

## 要求

- Windows 10 或 11 x64，Linux x64 或 ARM64，或 macOS（Intel 或 Apple Silicon）
- 对于 Windows 发行版安装：应用程序包是自包含的。**登录** 还需要 [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)（大多数 Windows 11 电脑已预装；如果缺失，安装程序会提供下载页面）
- Linux：WebKitGTK 4.1（`libwebkit2gtk-4.1-0`；根据 Avalonia WebView 构建版本的不同，WPE 可能也适用）。GNOME 托盘图标可能需要 AppIndicator 扩展。该应用使用捆绑的 Inter 字体并忽略系统 `.woff` 字体，因此默认的 WOFF 字体不会导致启动挂起或崩溃。
- macOS：WKWebView（内置）。发行版未签名；Gatekeeper 可能需要在 **系统设置 → 隐私与安全性** 中选择 **仍要打开**。
- 从源码构建：[.NET 10 SDK](https://dotnet.microsoft.com/download)

## 安装

1. 从本仓库的 Releases 页面下载适用于您平台的构建版本：
   - **Windows**：`CursorPace-*-win-x64-setup.exe`
   - **Linux**：`CursorPace-*-linux-x64.AppImage` 或 `*-linux-x64.deb` (x86_64)，或对应的 `linux-arm64` 文件 (ARM64)
   - **macOS**：`CursorPace-*-osx-arm64.dmg` (Apple Silicon) 或 `*-osx-x64.dmg` (Intel)
2. **Windows**：运行安装程序。如果 SmartScreen 警告该应用未签名，请选择 **更多信息**，然后选择 **仍要运行**。如果缺少 WebView2 Runtime，请打开安装程序提供的下载页面。
3. **Linux**：使 AppImage 可执行（`chmod +x`），然后运行它。首次启动时，解压捆绑包可能需要一点时间。在 Debian 或 Ubuntu 上，`sudo apt install ./CursorPace-*.deb` 可安装该软件包并拉取 GTK/WebKit 依赖项。
4. **macOS**：打开 DMG，将 `CursorPace.app` 拖到“应用程序”文件夹，然后打开它。如果 Gatekeeper 阻止了未签名的应用，请右键点击选择 **打开**，然后在 **系统设置 → 隐私与安全性** 中选择 **仍要打开**。
5. 登录 Cursor。在 Linux 上，桌面菜单启动器会直接打开窗口。如果您启动可执行文件后它在通知托盘中打开，请从托盘图标打开窗口或使用 `--show` 启动。

打包安装程序会在启动时检查本仓库的 Releases 页面。如果存在更新版本，窗口会显示 **升级** 或 **跳过**。**跳过** 会在下次启动应用时再次询问。**升级** 会下载对应的软件包，验证其 SHA-256 校验和，安装并重启。**设置** → **关于** → **检查更新** 可执行相同的检查。Linux `.deb` 升级需要管理员权限。未打包的构建版本（例如 `dotnet run`）可以报告新版本并打开 Releases 页面，但不会自动替换自身。早于第一个包含此检查功能的版本的构建仍需手动升级一次。未签名的 Windows 和 macOS 软件包可能仍会触发 SmartScreen 或 Gatekeeper 警告。

有关首次运行设置、Cursor 账户登录、用量图表、托盘行为和故障排除，请参阅 [QUICKSTART.md](QUICKSTART.zh-Hans.md)。

在 macOS 15 或更高版本上，连接到局域网上的同步服务器可能会提示需要 **本地网络** 访问权限。如果允许后未签名的应用仍无法连接，请参阅 [macOS 本地同步解决方案](QUICKSTART.zh-Hans.md#macos-local-sync-workarounds)，了解无需对应用进行签名的 VPN、终端和单主机例外选项。

## 功能

- 登录 Cursor 并按需刷新使用情况，或每 1、2、4、6 或 12 小时自动刷新一次
- 周期开始和下次续费日期来自 Cursor。上一个和下一个周期可打开之前存储的周期
- 包含周期日期、各模型预测以及最新读数与预期进度对比的摘要卡片
- 图表范围 **1天**、**2D**、**5天**、**1周**、**2周** 和 **1月**，支持拖拽缩放和指针读数。短于 **1月** 的范围会在当前时间后留出几小时，以便线条在右边缘前停止
- 关闭至通知托盘。支持可选的“登录时启动”。再次启动将打开已在运行的窗口。
- 支持浅色、深色或系统主题，并可选择应用程序内嵌的 `locales/ui-languages.json` 语言。菜单将英语标记为 **English (US)**，同时也提供 **English (UK)**，后者保留英语字符串并使用英国日期和时间格式。首次启动，以及后续未保存语言设置时的启动，将自动选择操作系统中最接近的支持区域设置。当无法读取该清单时，将默认选择 English (US) 和 English (UK)。窗口会记住其大小、位置和最大化状态。
- 支持将使用情况导出为 CSV，以及备份或恢复设置和示例。
- 在启动时或通过 **Settings** → **About** 检查 GitHub Releases，并安装更新的打包版本。
- **可选。** [CursorPace 同步服务器](https://github.com/wsj-br/CursorPace-SyncServer) 可保持本地网络上的 CursorPace 安装同步。它共享使用样本和计费周期边界，因此同一开发环境中的 Mac、Windows PC 和 Linux 机器将显示相同的图表。请从该仓库安装并运行服务器。

## 从源码构建

在 Windows (PowerShell) 或 Linux/macOS (bash) 上：

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

或者使用维护脚本：`.\scripts\dev.ps1` / `./scripts/dev.sh`。这些脚本默认显示窗口；使用 `.\scripts\dev.ps1 -NoShow` 或 `./scripts/dev.sh --no-show` 以使用应用程序的正常启动可见性。

独立发布（保留 `PublishSingleFile=false`）：

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

Linux 登录需要在运行已发布二进制文件的机器上安装 WebKitGTK 4.1。
Linux 上的后台使用情况刷新使用 1x1 透明 WebView 主机，因此不会
闪烁登录窗口；macOS 和 Windows 将该主机保持在登录大小并置于屏幕外。

该项目在 `vendor/` 下携带了一个 Avalonia.Controls.WebView 12.1.0 的小型兼容性构建，
用于 macOS `CGRect`/`CGSize` 的 ABI 正确性。无需单独的 macOS WebView 运行时。

发布打包：

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

仅发布（跳过打包）：添加 `--skip-installer` / `-SkipInstaller`。

完整的贡献者工作流程位于 [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md)。

## 文档

| 文档 | 受众 |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.zh-Hans.md) | 安装、登录、日常使用、故障排除 |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | 构建、测试、运行、打包、贡献 |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | 用户可见的更改 |

## 免责声明

[Cursor](https://cursor.com/home) 是 Anysphere, Inc. 的产品。CursorPace 是一个独立项目，与 Cursor 或 Anysphere 无关联，也未得到其认可。

## 许可证

版权所有 2026 Waldemar Scudeller Jr.

本软件采用 MIT 许可证授权。有关详细信息，请参阅 [LICENSE](../LICENSE) 文件。

此页面的翻译由自动生成。如果翻译内容与应用程序不符，请以英文页面为准。
