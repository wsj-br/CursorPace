# CursorPace

**In anderen Sprachen lesen:**

<small id="lang-list">[English](../README.md) · [Português (Brasil)](./README.pt-BR.md) · [Deutsch](./README.de.md) · [Español](./README.es.md) · [Français](./README.fr.md) · [हिन्दी](./README.hi.md) · [日本語](./README.ja.md) · [한국어](./README.ko.md) · [简体中文](./README.zh-Hans.md) · [繁體中文](./README.zh-Hant.md)</small>

<p align="center">
  <img src="../Assets/cursor_pace_screenshot.png" alt="CursorPace" width="400">
</p>

Desktop-App für Windows, Linux und macOS, die das Kontingent der Cursor-Modelle über einen Abrechnungszeitraum hinweg verfolgt. Melden Sie sich mit Ihrem Cursor-Konto an, um die Nutzung automatisch abzurufen. Das Diagramm zeigt zwei unabhängige Prozentsätze: **Cursor-Modelle** und **Andere Modelle**.

Die gestrichelte Linie für die **Erwartete Nutzung** stellt einen geraden Verlauf von 0 % beim Zyklusstart bis 100 % bei der Nächsten Verlängerung dar. Cursor-Modelle und Andere Modelle folgen Ihren Stichproben. Eine separate Schätzung projiziert den täglichen Verbrauch und das Ende des Kontingents basierend auf Ihrem bisherigen Durchschnittstempo, geglättet auf das erwartete Tempo, damit ein arbeitsreicher Tag oder eine ruhige Woche das Ergebnis nicht verfälschen. [QUICKSTART.md](QUICKSTART.de.md) behandelt das Diagramm, die Taskleiste und die Einstellungen.

Die Anmeldung verwendet eine eingebettete native WebView (WebView2 unter Windows, WKWebView unter macOS, WebKitGTK unter Linux) und Ihre Sitzung im Cursor-Dashboard. Es gibt keine offizielle API für persönliche Pläne und keinen Team-API-Schlüssel.

## Anforderungen

- Windows 10 oder 11 x64, Linux x64 oder ARM64 oder macOS (Intel oder Apple Silicon)
- Für eine Windows-Release-Installation: Das App-Paket ist in sich geschlossen. **Anmelden** erfordert zudem die [Microsoft Edge WebView2 Runtime](https://go.microsoft.com/fwlink/p/?LinkId=2124703) (auf den meisten Windows 11-PCs bereits vorhanden; das Installationsprogramm bietet die Download-Seite an, falls sie fehlt)
- Linux: WebKitGTK 4.1 (`libwebkit2gtk-4.1-0`; WPE funktioniert möglicherweise je nach Avalonia WebView-Build). GNOME-Taskleistensymbole erfordern eventuell die AppIndicator-Erweiterung. Die App verwendet das gebündelte Inter und ignoriert System-`.woff`-Schriftarten, damit eine WOFF-Standardschriftart den Start nicht blockieren oder zum Absturz bringen kann.
- macOS: WKWebView (integriert). Releases sind nicht signiert; Gatekeeper erfordert möglicherweise **Dennoch öffnen** in den **Systemeinstellungen → Datenschutz & Sicherheit**
- Für das Erstellen aus dem Quellcode: [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Installieren

1. Laden Sie den Build für Ihre Plattform von der Releases-Seite dieses Repositorys herunter:
   - **Windows**: `CursorPace-*-win-x64-setup.exe`
   - **Linux**: `CursorPace-*-linux-x64.AppImage` oder `*-linux-x64.deb` (x86_64) oder die passenden `linux-arm64`-Dateien (ARM64)
   - **macOS**: `CursorPace-*-osx-arm64.dmg` (Apple Silicon) oder `*-osx-x64.dmg` (Intel)
2. **Windows**: Führen Sie das Installationsprogramm aus. Wenn SmartScreen warnt, dass die App nicht signiert ist, wählen Sie **Weitere Informationen** und dann **Trotzdem ausführen**. Wenn die WebView2 Runtime fehlt, öffnen Sie die Download-Seite, die das Installationsprogramm anbietet.
3. **Linux**: Machen Sie das AppImage ausführbar (`chmod +x`) und führen Sie es dann aus. Der erste Start kann einen Moment dauern, während das Paket entpackt wird. Unter Debian oder Ubuntu installiert `sudo apt install ./CursorPace-*.deb` das Paket und lädt die GTK/WebKit-Abhängigkeiten.
4. **macOS**: Öffnen Sie das DMG, ziehen Sie `CursorPace.app` in den Programme-Ordner und öffnen Sie es dann. Wenn Gatekeeper die nicht signierte App blockiert, klicken Sie mit der rechten Maustaste auf **Öffnen** und wählen Sie dann **Dennoch öffnen** in den **Systemeinstellungen → Datenschutz & Sicherheit**.
5. Bei Cursor anmelden. Unter Linux öffnet der Desktop-Menü-Launcher das Fenster direkt. Wenn Sie die ausführbare Datei starten und sie sich in der Benachrichtigungsleiste öffnet, öffnen Sie das Fenster über das Taskleistensymbol oder starten Sie es mit `--show`.

Gepackte Installationen prüfen beim Start die Releases-Seite dieses Repositorys. Wenn eine neuere Version vorhanden ist, öffnet sich das Fenster mit **Aktualisieren** oder **Überspringen**. **Überspringen** fragt beim nächsten App-Start erneut nach. **Aktualisieren** lädt das passende Paket herunter, überprüft dessen SHA-256-Prüfsumme, installiert es und startet neu. **Einstellungen** → **Info** → **Auf Updates prüfen** führt dieselbe Prüfung durch. Ein Linux-`.deb`-Update erfordert Administratorrechte. Ein ungepackter Build (zum Beispiel `dotnet run`) kann eine neue Version melden und die Releases-Seite öffnen, ersetzt sich jedoch nicht selbst. Builds, die älter sind als das erste Release, das diese Prüfung enthält, erfordern weiterhin ein manuelles Update. Nicht signierte Windows- und macOS-Pakete zeigen möglicherweise weiterhin SmartScreen- oder Gatekeeper-Meldungen an.

Siehe [QUICKSTART.md](QUICKSTART.de.md) für die Ersteinrichtung, die Anmeldung am Cursor-Konto, das Nutzungsdiagramm, das Verhalten der Taskleiste und die Fehlerbehebung.

Unter macOS 15 oder neuer kann die Verbindung zu einem Synchronisierungsserver in Ihrem LAN eine Aufforderung für den Zugriff auf das **Lokale Netzwerk** auslösen. Wenn die nicht signierte App nach der Erlaubnis immer noch keine Verbindung herstellen kann, finden Sie unter [macOS local sync workarounds](QUICKSTART.de.md#macos-local-sync-workarounds) Optionen für VPN, Terminal und Ausnahmen für einzelne Hosts, die kein Signieren der App erfordern.

## Funktionen

- Melden Sie sich bei Cursor an und aktualisieren Sie die Nutzung bei Bedarf oder automatisch alle 1, 2, 4, 6 oder 12 Stunden
- Zyklusstart und Nächste Verlängerung stammen von Cursor. Vorherige und Nächste öffnen früher gespeicherte Zyklen
- Zusammenfassungskarten für die Zyklusdaten, die Prognose jedes Modells und den neuesten Messwert im Vergleich zum erwarteten Tempo
- Diagramm-Bereiche **1T**, **2D**, **5T**, **1W**, **2W** und **1M**, mit Drag-to-Zoom und einer Cursor-Anzeige. Bereiche, die kürzer als **1M** sind, lassen nach der aktuellen Zeit einige Stunden frei, sodass die Linien vor dem rechten Rand enden
- Wird in die Taskleiste minimiert. Optionales Starten beim Anmelden. Ein zweiter Start öffnet das bereits laufende Fenster.
- Helles, dunkles oder System-Design sowie eine Sprachauswahl aus der in der Anwendung eingebetteten `locales/ui-languages.json`. Die Menübezeichnungen führen **Englisch (US)** und zusätzlich **Englisch (UK)** auf, wobei die englischen Zeichenfolgen beibehalten werden und die Datums- und Stundenformate des Vereinigten Königreichs verwendet werden. Beim ersten Start und bei jedem späteren Start ohne gespeicherte Sprache wird das am besten unterstützte Gebietsschema aus dem Betriebssystem ausgewählt. Englisch (US) und Englisch (UK) sind die Optionen, wenn dieses Manifest nicht gelesen werden kann. Das Fenster merkt sich seine Größe, Position und den maximierten Zustand.
- Nutzungsdaten als CSV exportieren sowie Einstellungen und Beispiele sichern oder wiederherstellen.
- Beim Start oder über **Einstellungen** → **Info** auf GitHub-Releases prüfen und eine neuere gepackte Version installieren.
- **Optional.** [CursorPace Sync-Server](https://github.com/wsj-br/CursorPace-SyncServer) hält CursorPace-Installationen in einem lokalen Netzwerk synchronisiert. Es teilt Nutzungsproben und Abrechnungszyklusgrenzen, sodass ein Mac, ein Windows-PC und ein Linux-Rechner in derselben Entwicklungsumgebung dasselbe Diagramm anzeigen. Installieren und starten Sie den Server aus diesem Repository.

## Aus Quellcode erstellen

Unter Windows (PowerShell) oder Linux/macOS (bash):

```bash
dotnet restore
dotnet build
dotnet test ./Tests/CursorPace.Tests.csproj
dotnet run --project ./CursorPace.csproj
```

Oder verwenden Sie die Maintainer-Skripte: `.\scripts\dev.ps1` / `./scripts/dev.sh`. Diese Skripte zeigen das Fenster standardmäßig an; verwenden Sie `.\scripts\dev.ps1 -NoShow` oder `./scripts/dev.sh --no-show`, um die normale Start-Sichtbarkeit der App zu nutzen.

Eigenständige Veröffentlichung (behalten Sie `PublishSingleFile=false`):

```bash
dotnet publish -c Release -r linux-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r linux-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-arm64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r osx-x64 --self-contained -p:PublishSingleFile=false
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=false
```

Die Linux-Anmeldung erfordert WebKitGTK 4.1 auf dem Rechner, auf dem das veröffentlichte Binary ausgeführt wird.
Eine Hintergrund-Aktualisierung der Nutzung unter Linux verwendet einen transparenten 1x1-WebView-Host, damit das Anmeldefenster nicht
aufblitzt; macOS und Windows halten diesen Host in Anmeldegröße außerhalb des Bildschirms.

Das Projekt enthält einen kleinen Kompatibilitäts-Build von Avalonia.Controls.WebView 12.1.0 unter
`vendor/` für die ABI-Korrektheit von macOS `CGRect`/`CGSize`. Es ist keine separate macOS WebView-Laufzeitumgebung
erforderlich.

Release-Paketierung:

```powershell
.\scripts\build.ps1          # Windows: Inno Setup installer
```

```bash
./scripts/build.sh             # Linux: AppImage and .deb; macOS: DMG
```

Nur veröffentlichen (Paketierung Überspringen): fügen Sie `--skip-installer` / `-SkipInstaller` hinzu.

Der vollständige Mitwirkenden-Workflow befindet sich in [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md).

## Dokumentation

| Dokument | Zielgruppe |
| --- | --- |
| [QUICKSTART.md](QUICKSTART.de.md) | Installation, Anmeldung, tägliche Nutzung, Fehlerbehebung |
| [dev/DEVELOPMENT.md](../dev/DEVELOPMENT.md) | Erstellen, Testen, Ausführen, Paketieren, Mitwirken |
| [dev/CHANGELOG.md](../dev/CHANGELOG.md) | Benutzersichtbare Änderungen |

## Haftungsausschluss

[Cursor](https://cursor.com/home) ist ein Produkt von Anysphere, Inc. CursorPace ist ein unabhängiges Projekt und ist nicht mit Cursor oder Anysphere verbunden oder von diesen unterstützt.

## Lizenz

Copyright 2026 Waldemar Scudeller Jr.

Diese Software ist unter der MIT-Lizenz lizenziert. Weitere Informationen finden Sie in der Datei [LICENSE](../LICENSE).

Übersetzungen dieser Seite werden automatisch erstellt. Bevorzugen Sie diese englische Seite, wenn eine Übersetzung nicht mit der App übereinstimmt.
