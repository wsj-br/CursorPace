# CursorPace

**他の言語で読む:**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Windows、Linux、macOS向けのデスクトップアプリで、請求サイクル全体を通じたCursorモデルのクォータ（使用量）を追跡します。Cursorアカウントでサインインすると、使用状況が自動的に取得されます。チャートには、**Cursorモデル**と**その他のモデル**という2つの独立したパーセンテージが表示されます。

破線の**予想使用量**ラインは、サイクル開始時の0%から次回の更新時の100%までを結ぶ直線的なペースを示しています。Cursorモデルとその他のモデルは、サンプリングデータに従います。これとは別に、これまでの平均ペースから日々の消費量と枯渇時期を予測する機能があり、忙しい日や静かな週によって変動しないよう、予想ペースに向けて平滑化されます。[QUICKSTART.md](QUICKSTART.ja.md)では、チャート、トレイ、設定について解説しています。

サインインには、組み込みのネイティブWebView（WindowsではWebView2、macOSではWKWebView、LinuxではWebKitGTK）とCursorダッシュボードのセッションを使用します。公式の個人プラン用APIやTeam APIキーは存在しません。

## 要件

- Windows 10または11 x64、Linux x64またはARM64、macOS（IntelまたはApple Silicon）
- Windowsリリースのインストール：アプリのペイロードは自己完結型です。**サインイン**には[Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)も必要です（ほとんどのWindows 11 PCには既にインストールされています。不足している場合はインストーラーがダウンロードページを案内します）
- Linux：WebKitGTK 4.1（`libwebkit2gtk-4.1-0`。Avalonia WebViewのビルドによってはWPEも動作する可能性があります）。GNOMEトレイアイコンにはAppIndicator拡張機能が必要な場合があります。このアプリはバンドルされたInterフォントを使用し、システムの`.woff`フォントを無視するため、WOFFのデフォルトフォントが原因で起動が停止したりクラッシュしたりすることはありません。
- macOS：WKWebView（組み込み）。リリースは署名されていないため、Gatekeeperにより**システム設定 → プライバシーとセキュリティ**で**強制的に開く**が必要になる場合があります
- ソースからビルドする場合：[.NET 10 SDK](https://dotnet.microsoft.com/download)

## インストール

1. このリポジトリのReleasesページから、お使いのプラットフォーム用のビルドをダウンロードします：
   - **Windows**：`CursorPace-*-win-x64-setup.exe`
   - **Linux**：`CursorPace-*-linux-x64.AppImage`または`*-linux-x64.deb`（x86_64）、あるいは対応する`linux-arm64`ファイル（ARM64）
   - **macOS**：`CursorPace-*-osx-arm64.dmg`（Apple Silicon）または`*-osx-x64.dmg`（Intel）
2. **Windows**：インストーラーを実行します。SmartScreenがアプリが署名されていないと警告した場合は、**詳細情報**を選択してから**実行**を選択してください。WebView2 Runtimeが不足している場合は、インストーラーが案内するダウンロードページを開いてください。
3. **Linux**：AppImageを実行可能にし（`chmod +x`）、実行します。初回起動時はバンドルの展開に少し時間がかかる場合があります。DebianまたはUbuntuでは、`sudo apt install ./CursorPace-*.deb`でパッケージをインストールし、GTK/WebKitの依存関係を取得できます。
4. **macOS**：DMGを開き、`CursorPace.app`をアプリケーションフォルダにドラッグしてから開きます。Gatekeeperが署名のないアプリをブロックした場合は、右クリックして**開く**を一度選択し、その後**システム設定 → プライバシーとセキュリティ**で**強制的に開く**を選択してください。
5. Cursorにサインインします。Linuxでは、デスクトップメニューのランチャーから直接ウィンドウが開きます。実行ファイルを開始して通知トレイに表示される場合は、トレイアイコンからウィンドウを開くか、`--show`で起動してください。

パッケージ化されたインストールでは、起動時にこのリポジトリのReleasesページを確認します。新しいバージョンが存在する場合、ウィンドウが開き、**アップグレード**または**スキップ**を選択できます。**スキップ**を選択すると、次回アプリ起動時に再度確認されます。**アップグレード**を選択すると、対応するパッケージがダウンロードされ、SHA-256チェックサムが検証された後、インストールと再起動が行われます。**設定** → **バージョン情報** → **アップグレードを確認**からも同じチェックを実行できます。Linuxの`.deb`アップグレードでは管理者権限が求められます。パッケージ化されていないビルド（例：`dotnet run`）は新しいバージョンの通知とReleasesページを開くことはできますが、自動的に置き換わることはありません。このチェック機能が含まれる最初のリリースより前のビルドは、一度手動でアップグレードする必要があります。署名されていないWindowsおよびmacOSパッケージでは、引き続きSmartScreenやGatekeeperが表示される場合があります。

初回セットアップ、Cursorアカウントへのサインイン、使用状況チャート、トレイの動作、トラブルシューティングについては、[QUICKSTART.md](QUICKSTART.ja.md)を参照してください。

macOS 15以降でLAN上の同期サーバーに接続する場合、**ローカルネットワーク**へのアクセス許可が求められることがあります。許可しても署名されていないアプリが接続できない場合は、[macOS local sync workarounds](QUICKSTART.ja.md#macos-local-sync-workarounds)を参照して、VPN、ターミナル、および単一ホストの例外オプション（アプリへの署名が不要な方法）を確認してください。

## 機能

- Cursorにサインインして使用状況をオンデマンドで更新するか、1、2、4、6、または12時間ごとに自動更新します
- サイクル開始と次回の更新はCursorから取得されます。前へおよび次へで、以前に保存されたサイクルを開くことができます
- サイクル期間、各モデルの予測、および予想ペースに対する最新の読み取り値のサマリーカードを表示します
- チャートの範囲は**1日**、**2D**、**5日**、**1週**、**2週**、および**1ヶ月**で、ドラッグしてズームしたり、ポインターで数値を読み取ったりできます。**1ヶ月**より短い範囲では、現在時刻の後に数時間の余裕を持たせているため、線は右端の手前で止まります
- 通知トレイに最小化します。オプションでログイン時に起動します。2回目の起動では、既に実行中のウィンドウが開きます。
- ライト、ダーク、システムテーマ、およびアプリケーションに組み込まれている`locales/ui-languages.json`から選択された言語設定。メニューラベルは英語を**English (US)** と表示し、**English (UK)** も提供します。これは英語の文字列を維持し、英国の日付と時刻形式を使用します。初回起動時、および保存された言語がない状態での以降の起動時には、オペレーティングシステムから最も近いサポート対象ロケールを選択します。マニフェストが読み取れない場合の選択肢はEnglish (US)とEnglish (UK)です。ウィンドウはサイズ、位置、最大化状態を記憶します。
- 使用状況をCSVとしてエクスポートし、設定とサンプルをバックアップまたは復元します。
- 起動時、または**設定** → **バージョン情報**からGitHub Releasesを確認し、新しいパッケージ版ビルドをインストールします。
- **オプション。** [CursorPace同期サーバー](https://github.com/wsj-br/CursorPace-SyncServer)は、ローカルネットワーク上のCursorPaceインストールを同期状態に保ちます。使用状況のサンプルと請求サイクルの境界を共有するため、同じ開発環境にあるMac、Windows PC、およびLinuxマシンで同じチャートを表示できます。そのリポジトリからサーバーをインストールして実行してください。

## ソースからのビルド

Windows (PowerShell) または Linux/macOS (bash) の場合:

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

またはメンテナンススクリプトを使用します: `.\scripts\dev.ps1` / `./scripts/dev.sh`。これらのスクリプトはデフォルトでウィンドウを表示します。アプリの通常の起動時の可視性を使用するには、`.\scripts\dev.ps1 -NoShow` または `./scripts/dev.sh --no-show` を使用してください。

自己完結型の公開 (`PublishSingleFile=false` を保持):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

Linuxでのサインインには、公開されたバイナリを実行するマシンにWebKitGTK 4.1がインストールされている必要があります。
Linuxでのバックグラウンド使用状況更新では、1x1の透明なWebViewホストを使用するため、
サインインウィンドウが点滅することはありません。macOSとWindowsでは、そのホストをログインサイズで画面外に保持します。

このプロジェクトには、macOS `CGRect`/`CGSize` ABIの正確性を確保するため、
`vendor/` 配下にAvalonia.Controls.WebView 12.1.0の小規模な互換性ビルドが含まれています。個別のmacOS WebViewランタイムは
不要です。

リリースパッケージング:

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

公開のみ (パッケージングをスキップ): `--skip-installer` / `-SkipInstaller` を追加します。

コントリビューター向けの完全なワークフローは [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) にあります。

## ドキュメント

| ドキュメント | 対象読者 |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.ja.md) | インストール、サインイン、日常的な使用、トラブルシューティング |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | ビルド、テスト、実行、パッケージング、貢献 |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | ユーザー向けの変更点 |

## 免責事項

[Cursor](https://cursor.com/home)はAnysphere, Inc.の製品です。CursorPaceは独立したプロジェクトであり、CursorまたはAnysphereとは関連しておらず、承認もされていません。

## ライセンス

Copyright 2026 Waldemar Scudeller Jr.

本ソフトウェアはMITライセンスの下でライセンスされています。詳細は[LICENSE](../LICENSE)ファイルを参照してください。

このページの翻訳は自動生成されたものです。翻訳内容がアプリと一致しない場合は、こちらの英語ページを優先してください。
