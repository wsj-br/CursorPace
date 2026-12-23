# CursorPace

**다른 언어로 읽기:**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Windows, Linux 및 macOS용 데스크톱 앱으로, 결제 주기 동안의 Cursor 모델 할당량을 추적합니다. Cursor 계정으로 로그인하여 사용량을 자동으로 가져오세요. 차트에는 **Cursor 모델**과 **기타 모델**이라는 두 개의 독립적인 백분율이 표시됩니다.

점선으로 표시된 **예상 사용량** 라인은 주기 시작 시점의 0%부터 다음 갱신 시점의 100%까지 일정한 속도로 이어집니다. Cursor 및 기타 모델은 사용자의 샘플을 따릅니다. 별도의 추정치는 지금까지의 평균 속도를 기반으로 일일 소모량과 소진 시점을 예측하며, 바쁜 하루나 한가한 일주일로 인해 수치가 크게 변동되지 않도록 예상 속도에 맞춰 완만하게 조정됩니다. [QUICKSTART.md](QUICKSTART.ko.md)에서 차트, 트레이 및 설정에 대해 다룹니다.

로그인은 내장된 네이티브 WebView(Windows의 경우 WebView2, macOS의 경우 WKWebView, Linux의 경우 WebKitGTK)와 Cursor 대시보드 세션을 사용합니다. 공식 개인 플랜 API나 팀 API 키는 없습니다.

## 요구 사항

- Windows 10 또는 11 x64, Linux x64 또는 ARM64, 또는 macOS (Intel 또는 Apple Silicon)
- Windows 릴리스 설치의 경우: 앱 페이로드는 독립형입니다. **로그인**을 하려면 [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703)도 필요합니다(대부분의 Windows 11 PC에는 이미 설치되어 있으며, 누락된 경우 설치 프로그램에서 다운로드 페이지를 제공합니다).
- Linux: WebKitGTK 4.1(`libwebkit2gtk-4.1-0`; Avalonia WebView 빌드에 따라 WPE가 작동할 수 있음). GNOME 트레이 아이콘의 경우 AppIndicator 확장이 필요할 수 있습니다. 이 앱은 번들된 Inter를 사용하며 시스템 `.woff` 글꼴을 무시하므로 WOFF 기본 서체가 시작 시 멈추거나 충돌을 일으키지 않습니다.
- macOS: WKWebView(내장됨). 릴리스는 서명되지 않았으므로 Gatekeeper에서 **System Settings → Privacy & Security**의 **Open Anyway**가 필요할 수 있습니다.
- 소스에서 빌드하는 경우: [.NET 10 SDK](https://dotnet.microsoft.com/download)

## 설치

1. 이 저장소의 Releases 페이지에서 플랫폼용 빌드를 다운로드하세요:
   - **Windows**: `CursorPace-*-win-x64-setup.exe`
   - **Linux**: `CursorPace-*-linux-x64.AppImage` 또는 `*-linux-x64.deb` (x86_64), 또는 일치하는 `linux-arm64` 파일 (ARM64)
   - **macOS**: `CursorPace-*-osx-arm64.dmg` (Apple Silicon) 또는 `*-osx-x64.dmg` (Intel)
2. **Windows**: 설치 프로그램을 실행하세요. SmartScreen이 앱이 서명되지 않았다고 경고하면 **추가 정보**를 선택한 다음 **실행**을 선택하세요. WebView2 Runtime이 누락된 경우 설치 프로그램이 제공하는 다운로드 페이지를 여세요.
3. **Linux**: AppImage를 실행 가능하게 만들고(`chmod +x`), 실행하세요. 번들이 추출되는 동안 첫 실행까지 잠시 시간이 걸릴 수 있습니다. Debian 또는 Ubuntu에서는 `sudo apt install ./CursorPace-*.deb` 명령어로 패키지를 설치하고 GTK/WebKit 종속성을 가져올 수 있습니다.
4. **macOS**: DMG를 열고 `CursorPace.app`을 Applications 폴더로 드래그한 다음 여세요. Gatekeeper가 서명되지 않은 앱을 차단하는 경우, 마우스 오른쪽 버튼으로 클릭하여 **열기**를 한 번 수행한 다음 **시스템 설정 → 개인정보 보호 및 보안**에서 **확인 없이 열기**를 선택하세요.
5. Cursor에 로그인하세요. Linux에서는 데스크톱 메뉴 런처가 창을 직접 엽니다. 실행 파일을 시작했는데 알림 트레이에서 열리는 경우, 트레이 아이콘에서 창을 열거나 `--show` 명령어로 실행하세요.

패키지 설치는 시작 시 이 저장소의 Releases 페이지를 확인합니다. 더 최신 버전이 존재하면 **업그레이드** 또는 **건너뛰기** 창이 열립니다. **건너뛰기**를 선택하면 앱이 다음번에 시작될 때 다시 묻습니다. **업그레이드**를 선택하면 일치하는 패키지를 다운로드하고 SHA-256 체크섬을 확인한 뒤 설치하고 재시작합니다. **설정** → **정보** → **업그레이드 확인**을 통해 동일한 확인을 실행할 수 있습니다. Linux `.deb` 업그레이드는 관리자 권한을 요청합니다. 패키지화되지 않은 빌드(예: `dotnet run`)는 새 버전을 알리고 Releases 페이지를 열 수는 있지만, 스스로를 대체하지는 않습니다. 이 확인 기능이 포함된 첫 번째 릴리스보다 이전 빌드는 여전히 한 번의 수동 업그레이드가 필요합니다. 서명되지 않은 Windows 및 macOS 패키지는 여전히 SmartScreen 또는 Gatekeeper가 표시될 수 있습니다.

첫 실행 설정, Cursor 계정 로그인, 사용량 차트, 트레이 동작 및 문제 해결에 대해서는 [QUICKSTART.md](QUICKSTART.ko.md)를 참조하세요.

macOS 15 이상에서 LAN의 동기화 서버에 연결할 때 **로컬 네트워크** 액세스 권한을 요청하는 메시지가 표시될 수 있습니다. 권한을 허용했는데도 서명되지 않은 앱이 여전히 연결되지 않는 경우, [macOS 로컬 동기화 해결 방법](QUICKSTART.ko.md#macos-local-sync-workarounds)을 참조하여 앱 서명이 필요 없는 VPN, 터미널 및 단일 호스트 예외 옵션을 확인하세요.

## 기능

- Cursor에 로그인하여 필요할 때 사용량을 새로고침하거나 1, 2, 4, 6, 12시간마다 자동으로 새로고침합니다.
- 주기 시작 및 다음 갱신 정보는 Cursor에서 가져옵니다. 이전 및 다음 버튼을 통해 이전에 저장된 주기를 열 수 있습니다.
- 주기 날짜, 각 모델별 예측, 예상 속도 대비 최신 사용량에 대한 요약 카드를 제공합니다.
- 차트 범위는 **1일**, **2D**, **5일**, **1주**, **2주**, **1개월**을 지원하며, 드래그하여 확대하거나 포인터로 값을 확인할 수 있습니다. **1개월**보다 짧은 범위는 현재 시간 이후 몇 시간을 여유로 두어 선이 오른쪽 끝에 닿기 전에 멈추도록 합니다.
- 알림 트레이로 닫힙니다. 선택적으로 로그인 시 실행할 수 있습니다. 두 번째로 실행하면 이미 실행 중인 창이 열립니다.
- 라이트, 다크 또는 시스템 테마를 사용할 수 있으며, 애플리케이션에 내장된 `locales/ui-languages.json`에서 언어 선택 항목을 가져옵니다. 메뉴에는 **영어(미국)** 로 표시되며 **영어(영국)** 옵션도 제공하는데, 이는 영어 문자열을 유지하면서 영국 날짜 및 시간 형식을 사용합니다. 처음 실행할 때나 저장된 언어가 없는 상태에서 나중에 시작할 때는 운영 체제에서 지원하는 가장 유사한 로캘을 선택합니다. 해당 매니페스트를 읽을 수 없는 경우 영어(미국) 및 영어(영국)가 선택지로 제공됩니다. 창은 크기, 위치 및 최대화 상태를 기억합니다.
- 사용량 내보내기를 CSV로 수행하고, 설정 및 샘플을 백업하거나 복원합니다.
- 시작 시 또는 **설정** → **정보**에서 GitHub Releases를 확인하고 최신 패키지 빌드를 설치합니다.
- **선택 사항.** [CursorPace 동기화 서버](https://github.com/wsj-br/CursorPace-SyncServer)는 로컬 네트워크에 있는 CursorPace 설치본을 동기화 상태로 유지합니다. 사용량 샘플과 결제 주기 범위를 공유하므로 동일한 개발 환경 내의 Mac, Windows PC, Linux 머신에서 동일한 차트를 볼 수 있습니다. 해당 저장소에서 서버를 설치하고 실행하십시오.

## 소스에서 빌드

Windows(PowerShell) 또는 Linux/macOS(bash) 환경:

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

또는 관리자 스크립트인 `.\scripts\dev.ps1` / `./scripts/dev.sh`을 사용하십시오. 이 스크립트는 기본적으로 창을 표시합니다. 앱의 일반적인 시작 가시성을 사용하려면 `.\scripts\dev.ps1 -NoShow` 또는 `./scripts/dev.sh --no-show`을 사용하십시오.

독립형 게시(`PublishSingleFile=false` 유지):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

Linux에서 로그인하려면 게시된 바이너리를 실행하는 머신에 WebKitGTK 4.1이 설치되어 있어야 합니다.
Linux의 백그라운드 사용량 새로고침은 1x1 투명 WebView 호스트를 사용하여
로그인 창이 깜빡이지 않도록 합니다. macOS와 Windows는 해당 호스트를 로그인 크기로 화면 밖에서 유지합니다.

이 프로젝트는 macOS `CGRect`/`CGSize` ABI 정확성을 위해
`vendor/` 하위에 Avalonia.Controls.WebView 12.1.0의 소형 호환성 빌드를 포함합니다. 별도의 macOS WebView 런타임은
필요하지 않습니다.

릴리스 패키징:

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

게시만 수행(패키징 건너뛰기): `--skip-installer` / `-SkipInstaller`을 추가하십시오.

전체 기여자 워크플로는 [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md)에 있습니다.

## 문서

| 문서 | 대상 |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.ko.md) | 설치, 로그인, 일상적인 사용, 문제 해결 |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | 빌드, 테스트, 실행, 패키징, 기여 |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | 사용자에게 보이는 변경 사항 |

## 면책 조항

[Cursor](https://cursor.com/home)는 Anysphere, Inc.의 제품입니다. CursorPace는 독립적인 프로젝트이며 Cursor 또는 Anysphere와 관련이 없으며 보증하지 않습니다.

## 라이선스

Copyright 2026 Waldemar Scudeller Jr.

이 소프트웨어는 MIT 라이선스에 따라 라이선스가 부여됩니다. 자세한 내용은 [LICENSE](../LICENSE) 파일을 참조하십시오.

이 페이지의 번역은 자동으로 생성되었습니다. 번역 내용이 앱과 일치하지 않는 경우 영어 페이지를 우선적으로 참조하십시오.
