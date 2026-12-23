# 快速入门

**阅读其他语言版本：**

<small id="lang-list">[English](../QUICKSTART.md) · [Português (Brasil)](./QUICKSTART.pt-BR.md) · [Deutsch](./QUICKSTART.de.md) · [Español](./QUICKSTART.es.md) · [Français](./QUICKSTART.fr.md) · [हिन्दी](./QUICKSTART.hi.md) · [日本語](./QUICKSTART.ja.md) · [한국어](./QUICKSTART.ko.md) · [简体中文](./QUICKSTART.zh-Hans.md) · [繁體中文](./QUICKSTART.zh-Hant.md)</small>

CursorPace 用户指南。如需从源码构建，请参阅 [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md)。

## 安装

从本仓库的“发布”页面下载构建版本。

**Windows。** 运行 `CursorPace-*-win-x64-setup.exe`。如果 SmartScreen 警告该应用未签名，请选择 **More info**，然后选择 **Run anyway**。**登录**功能需要 [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)。如果缺少该组件，安装程序会提供下载页面。

**Linux。** 对于大多数发行版，请使用 `chmod +x CursorPace-*-linux-x64.AppImage`（或 `linux-arm64` 文件）并运行它。在 Debian 或 Ubuntu 上，`sudo apt install ./CursorPace-*-linux-x64.deb`（或 `linux-arm64`）会拉取 GTK 和 WebKit 依赖。Google 登录在 WebKit 中可能会被阻止；请使用 GitHub、电子邮件或在 Windows 上登录。

**macOS。** 打开 `CursorPace-*-osx-arm64.dmg`（Apple Silicon）或 `*-osx-x64.dmg`（Intel），并将 `CursorPace.app` 拖动到“应用程序”文件夹。如果 Gatekeeper 阻止了未签名的应用，请右键点击并选择 **Open**，然后在 **System Settings → Privacy & Security** 中选择 **Open Anyway**。

安装打包版本后，CursorPace 会在启动时检查 GitHub Releases。如果有更新版本，即使应用在托盘中启动，窗口也会打开，您可以选择 **Upgrade** 或 **Skip**。**Skip** 不会记住此选择；下次启动时会再次询问。**Upgrade** 会下载当前安装的包，检查已发布的 SHA-256 文件，进行安装并重启。使用 **Settings** → **About** → **检查更新** 可立即检查。如果您已是最新版本，应用会提示。Debian 包升级需要管理员权限。未打包的构建版本会打开“发布”页面而不是进行安装。包含此检查功能的第一个版本无法自行更新旧安装；请手动安装该版本一次。

## 首次运行

**在通知托盘中启动** 默认开启，因此首次启动可能仅显示托盘图标。通过该图标打开窗口，或使用 `--show` 启动。在 Linux 上，桌面菜单启动器会直接打开窗口。

1. 选择 **登录**。
2. 在嵌入式窗口中完成 Google、GitHub 或双重验证登录。当 Cursor 接受会话后，窗口会自动关闭。如果您已看到自己的账户，请选择 **Continue**。
3. 账单周期和用量将显示在图表上。

您可以稍后从 **Settings** → **Cursor 账户** 登录。成功更新后，该标题将显示为 **Cursor 账户（已连接）**。点击标题栏中的 **Refresh**，或在设置中点击 **立即刷新**，即可立即获取数据。

**退出登录** 会清除 Cursor 会话。在 Windows 和 macOS 上，保存的 Google 或 GitHub 登录信息可能会保留，因此下次登录时可能会跳过密码输入。在 Linux 上，**退出登录** 会清除整个浏览器配置文件。用量样本会保留在磁盘上。

开启 **自动更新用量** 后，刷新时间将设定为当地午夜后的 1、2、4、6 或 12 小时整点。启动时，仅当上次成功刷新已过去至少 20 分钟且错过了预定时间槽，或者完整间隔已经过去时，才会执行刷新。

## 主窗口

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="600">
</p>

图表上方有三个卡片：

- **周期开始** 和 **下次续费**。在当前周期中，剩余时间显示在续费日期旁边。
- 每个模型的预测。在周期内，这是耗尽时间。当读数高于虚线的预期用量线时，下方的一条较短线条会显示如果停止使用，该线条何时会追上读数。如果没有耗尽估算值，高于线条的读数则显示该追赶时间。在线条上或下方时，显示的是续费时的预计百分比。在当前周期中，日期包含等待时间；当窗口较窄时，追赶线条会在卡片内换行。
- **上次测量**：本周期内的最新样本，包含 Cursor %、其他 %、预期用量 %，以及每个系列距离该进度还有多远。

月份标题上的“上一页”和“下一页”用于切换已存储的周期。在该标题下方，`Cursor dd-MMM HH:mm` 显示的是最新刷新时间。红点表示账户已登出或刷新失败。点击它可打开 **Cursor 账户**。当配置了同步服务器时，**Sync server** 及其上次成功时间也会显示在那里。红点表示上次尝试失败。点击它可打开 **Sync Server**。

| 范围 | 显示内容 |
| --- | --- |
| **1D** / **2D** | 最近 24 或 48 小时 |
| **5D** | 最近 5天 |
| **1W** | 最近 1周 |
| **2W** | 最近 2周 |
| **1M** | 整个显示的周期，每天一个采样点 |

在实时周期中，短时间范围会显示从开始到当前时间的历史记录，并在刻度上保留额外时间，使线条在右边缘之前停止：**1天**显示2小时，**2D**显示4小时，**5天**显示5小时，**1周**显示6小时，以及**2周**显示12小时。该额外时间会在更新时停止。在较早的周期中，范围会在该周期的更新处结束。当窗口本应更早开始时，起点将保持在周期开始处。

在图表上拖动即可缩放。右键点击可返回 **1M**。选择一个范围按钮（包括已选中的按钮）将退出缩放并显示该范围。**采样间隔上限**（**2D**、**4D**、**7D** 或 **14D**，默认为 **14D**）设置图表绘制每个采样点并标注本地时间的最大范围。更长的范围将保留每天的最后一个采样点并标注日期。纵轴会自动适应屏幕上的数值，最高可达 120%。

移动指针可查看该时间的 Cursor、其他模型和预期用量。在最后一个采样点之后，Cursor 和 Other 显示估算值，标记为 `estimated`。缩放期间，读数还会显示缩放起点处的每个数值及其变化量。

| 控件 | 操作 |
| --- | --- |
| **Refresh** | 立即获取 Cursor 用量。在设置页面中隐藏 |
| **Settings** | 在此窗口中打开设置 |
| **Back** | 返回图表 |
| **Minimize** / **Maximize** | 标准窗口控件。应用将保留在托盘中 |
| 关闭 | 隐藏窗口。应用将保留在托盘中 |

窗口会记住其大小、位置和最大化状态。信息标签可以被选中并复制。

## 预期与估算

- 图表中的 **预期用量** 是从周期开始时的 0% 到下次续费时 100% 的虚线。悬停显示使用此线。
- **Cursor** 和 **其他模型** 是实测样本。
- 周期 CSV 中的 **预期** 紧跟在每个样本之后，然后将剩余配额按比例分配至续费时的 100%。
- **预估** 是从最后一个样本向续费日期延伸的圆点投影线。在最后一个样本之后，悬停显示使用此线。其日速率是自周期开始以来的平均进度与七天预期进度的混合值，因此周期早期的爆发或安静的一周不会导致预测大幅波动。耗尽时间和续费时的投影百分比均使用该速率。

Cursor 模型和其他模型保持独立。

## 设置

设置会替换图表。**Back** 或 **Settings** 标题可返回图表。下次打开时会再次显示上次的标签页，包括重启后。

**同步服务器** 是可选的。[CursorPace 同步服务器](https://github.com/wsj-br/CursorPace-SyncServer) 可在本地网络的多台机器间共享使用情况采样和计费周期边界，因此在同一开发环境中的 Mac、Windows PC 和 Linux 机器将显示相同的图表。请从该存储库安装并运行服务器。主题、语言、窗口位置和启动选项将保留在每台计算机上。

| 选项卡 | 可设置内容 |
| --- | --- |
| 启动与显示 | **登录时启动**、**在通知托盘中启动**、主题（系统、浅色或深色）、**语言**（嵌入式 `locales/ui-languages.json` 中的区域设置，其中添加了 **English (US)** 和 **English (UK)** 以支持英国日期和时间格式；首次启动时使用操作系统区域设置；若无法读取该清单，则默认为 English (US) 和 English (UK)）以及 **采样间隔上限** |
| Cursor 账户 | **登录**（连接时隐藏）、**立即刷新**、**退出登录**，以及每 1、2、4、6 或 12 小时自动刷新 |
| 同步服务器 | **与服务器同步**、服务器 URL、API 令牌、计算机名称（默认为主机名）以及 **立即重新同步**。该链接将打开同步服务器存储库 |
| 导出与备份 | **导出周期 CSV**（针对屏幕上的周期）、**导出使用情况**（针对登录时存储的所有采样），以及设置和采样的 **备份** / **恢复**（打包为 zip）。**打开文件夹** 可打开目标位置 |
| 关于 | 版本、UTC 构建日期和时间、版权、MIT 许可证、GitHub 存储库以及 **检查更新** |

备份和恢复操作不会更改此机器上的 Cursor 登录状态。

## 托盘

点击图标或选择 **打开** 以显示窗口。**退出** 将关闭程序。工具提示会显示当天的百分比；在有足够数据后，还会显示预计续订时的百分比。

在 macOS 上，点击会打开托盘菜单，当窗口隐藏或最小化时，Dock 图标会被隐藏。通过托盘、`--show` 或再次启动应用程序来显示窗口。

如果图标丢失，请打开通知溢出区域。在 GNOME 上，可能需要 AppIndicator 扩展。

第二次启动会显示已在运行的窗口。第二次 `--background` 启动会使其保持隐藏状态。`--show` 会强制打开窗口。**登录时启动** 遵循 **在通知托盘中启动** 的设置。

## 数据

```text
Windows: %LocalAppData%\CursorPace\
Linux:   ~/.local/share/CursorPace/
macOS:   ~/Library/Application Support/CursorPace/
```

`settings.json` 存储偏好设置、窗口位置和周期边界。`usage-samples.json` 存储采样数据。Cursor 登录信息在 Windows 上位于 `WebView2`，在 Linux 和 macOS 上位于 `WebView`，或在运行 Linux AppImage 时位于 `WebView-AppImage`。无法解析的文件会被复制到 `*.corrupt.json` 并替换为空文件。锁定或不可读的文件将保持原样。

删除文件夹即可重新开始。在 Windows 上，卸载应用程序会将其移除。在 Linux 和 macOS 上，请手动删除。

## 续订

报告新周期开始的获取操作会归档上一个周期并保留其采样。上一个周期和下一个周期可打开这些周期。当本地日期达到存储的续订日期时，应用程序也会刷新。窗口可以保持隐藏状态。该进程必须保持运行以进行检查和自动更新。

## 卸载

从托盘菜单中退出。在 Windows 上，从 **已安装的应用** 中卸载 **CursorPace**。在 Linux 和 macOS 上，删除应用程序，若要彻底清除，请删除上述数据文件夹。

## 故障排除

**应用程序无法启动。** 结束任何 `CursorPace` 进程并重新启动。在 Windows 上，请检查“事件查看器”。在 Linux 上，尝试 `journalctl --user -xe`。在 macOS 上，请检查 Console.app。如果 Linux CPU 占用率持续保持在 100%，或者 `crash.log` 显示 `Could not create glyphTypeface`，请安装比 0.3.0 更新的版本。如果 **登录时启动** 仍然指向已删除的 AppImage，请运行一次新的 AppImage。

**登录失败，或显示“找不到指定的模块”。** 在 Windows 上，请安装 [WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (Evergreen x64)。在 Linux 上，请安装 `libwebkit2gtk-4.1-0`。如果 Google 阻止了嵌入式浏览器，请使用 GitHub 或电子邮件。当您的 Cursor 账户已显示在屏幕上时，请选择 **继续**。

**使用情况未更新。** 确认 **Cursor 账户（已连接）** 和自动更新，或者选择 **刷新**。检查系统日期、时间和时区。在达到 Cursor 速率限制后，应用程序会等待下一个时间间隔。

**在 macOS 上无法访问本地同步服务器。** 请参阅 [macOS 本地同步解决方案](#macos-local-sync-workarounds)。

**托盘或任务栏图标丢失。** 打开通知溢出区域。在 Linux 上，重启应用程序以便其写入 `~/.local/share/applications/CursorPace.desktop`。如果任务栏图标仍然是通用的齿轮图标，请注销一次，或者在 X11 上按 Alt+F2，输入 `r`，然后按回车键。

**AppManager 的“打开”按钮无效（Linux）。** 旧版本可能会删除 AppManager 注册的启动器。请通过 AppManager 更新 CursorPace，以便其能够注册当前的启动器。

**设置未保存，或者今天的百分比看起来不正确。** 确认您可以写入数据文件夹。如果 `settings.corrupt.json` 存在，请将其删除并 `settings.json` 以进行重置。然后检查时钟并选择 **刷新**。

**登录时启动无效。** 确认该设置已开启。Windows 将 `CursorPace` 存储在当前用户的 Run 键中，并在开启托盘启动时添加 `--background`。已签名的 macOS 应用程序会出现在 **登录时打开** 下。未签名的构建版本使用 `~/Library/LaunchAgents/com.cursorpace.app.plist` 并通过 `/usr/bin/open` 启动 `.app`。Linux 使用 `~/.config/autostart/cursor-pace.desktop`。AppImage 条目必须指向 `.AppImage` 文件。关闭并重新开启该设置，或运行一次新的 AppImage 以重新写入它。

**出现两个托盘图标，或在 Linux 重启后被注销。** 从托盘退出并启动一次应用程序。在 Linux 上，在当前版本中重新登录，以便将会话存储在 `cookies.sqlite` 中。

### macOS 本地同步解决方案

在 macOS 15 或更高版本上，当 CursorPace 请求 **本地网络** 访问权限时，请允许它。在 **系统设置 → 隐私与安全性 → 本地网络** 中检查该设置。应用程序的 `Info.plist` 解释了请求访问的原因，但它不会授予访问权限或替换签名标识。如果未签名的应用程序仍然无法连接到您的局域网同步服务器，请尝试以下选项之一：

1. **使用服务器的 VPN 地址（推荐）。** 如果两台设备都使用 Tailscale 等 VPN，请在 **设置 → 同步服务器** 中输入服务器的 VPN 地址和现有端口。保持相同的 API 令牌并选择 **立即重新同步**。这不会更改 macOS 的隐私设置。
2. **尝试直接从终端启动。** 从托盘菜单完全退出 CursorPace，然后从 Terminal.app 运行以下可执行文件，而不是使用 `open -a`。尝试使用局域网 URL 进行同步。Apple 记录了针对从终端启动的命令行工具及其子进程的本地网络例外；这对于 Finder 或登录项启动而言并非持久性授权。

   ```bash
   /Applications/CursorPace.app/Contents/MacOS/CursorPace
   ```

3. **在系统范围内仅允许服务器的局域网 IP。** 在 macOS 15.5 或更高版本上，Apple 记录了针对每种接口类型的地址例外。如果您需要局域网 URL 在 Finder 或登录时生效，请将 `192.0.2.10` 替换为您服务器的 IPv4 地址，保留 `/32` 以将例外限制为该主机，并在运行命令后重启您的 Mac。对于 Wi-Fi，请改用 `AllowedWiFiLocalNetworkAddresses`。

   ```bash
   sudo defaults write com.apple.network.local-network \
     AllowedEthernetLocalNetworkAddresses -array-add "192.0.2.10/32"
   ```

此例外允许 Mac 上的 **每个应用程序** 通过所选接口类型在 **任何端口** 上访问该 IP。如果您希望保持每个应用程序的局域网保护不变，请使用 VPN 选项。

有关详细信息，请参阅 [Apple 的本地网络隐私技术说明](https://developer.apple.com/documentation/technotes/tn3179-understanding-local-network-privacy#macOS-considerations) 。

此页面的翻译由自动生成。如果翻译内容与应用程序不符，请以英文页面为准。
