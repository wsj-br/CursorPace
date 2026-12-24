# Changelog

All notable changes to this project will be documented in this file.

Use conventional types (**Added**, **Changed**, **Fixed**, **Removed**), a short **scope** (UI area or subsystem), and a clear description.

Add new entries in the `## [Unreleased]` section. When releasing, move those entries to `## [x.y.z] - YYYY-MM-DD` using `dev/release-new-version-prompt.md`.

## [Unreleased]

## [0.5.2] - 2026-12-24

- **Changed**: sync - pull replaces a local sample when the server percent for the same UTC microsecond differs, so an admin correction on the sync server reaches this app on the next sync.

## [0.5.1] - 2026-12-23

- **Added**: settings - **Language** labels English as **English (US)** and adds **English (UK)**. UK keeps the English strings and uses UK date and hour formats.
- **Added**: settings - the first launch, and any start with no saved `uiLocale`, picks the closest supported language from the operating system and stores it.
- **Fixed**: chart - on an intraday range such as **1W**, the last regular grid line stays visible when the trailing hours after the clock sit inside the label gap.
- **Fixed**: window - the forecast card keeps the catch-up wait (`in …`) inside the card instead of clipping it to a leftover `in` in the gap beside **Last measure**.
- **Added**: install - check GitHub Releases on startup and from Settings **About** → **Check for upgrades**. A newer version shows **Upgrade** / **Skip**; Skip asks again on the next start. Packaged installs download, verify the `.sha256`, install, and restart. Unpackaged runs open the Releases page.
- **Changed**: window - the main window title and title-bar label read `CursorPace - GrokBuildPace`.
- **Added**: ci - `scripts/cleanup-actions.sh` deletes failed GitHub Actions runs, keeps the newest successful `Release` runs, and deletes every successful Dependabot Updates run.

## [0.5.0] - 2026-12-13

- **Changed**: chart - a live range shorter than one month extends the scale past the clock (`1D` 2 hours, `2D` 4 hours, `5D` 5 hours, `1W` 6 hours, `2W` 12 hours, clamped to renewal) so the lines stop before the right edge.
- **Changed**: chart - the **7D** range is **5D** (five days). **1W** remains seven days.

## [0.4.1] - 2026-12-07

- **Fixed**: install - Linux packages and CursorPace use the same `CursorPace.desktop` launcher ID. CursorPace preserves launchers installed by AppImage managers, and the new desktop launcher opens the window even when tray startup is enabled.

## [0.4.0] - 2026-12-01

- **Changed**: estimates - daily burn, run-out, and the projected percent at renewal now use the average pace since cycle start blended with seven days at the expected pace (`CycleCalculator.EstimatePriorDays`), replacing Theil-Sen. On real usage history, Theil-Sen's median slope was dragged down by quiet days between bursts and predicted renewal percents far too low.
- **Changed**: cards - when a reading is above the expected line, the run-out forecast adds a smaller **If usage stops, back on pace** line with that date and, on the live cycle, the wait.

## [0.3.9] - 2026-11-22

- **Added**: install - the macOS bundle declares `NSLocalNetworkUsageDescription` to explain why CursorPace connects to a local sync server.

## [0.3.8] - 2026-11-02

- **Fixed**: settings - **Language** on an installed build lists every locale. The menu reads the `locales/ui-languages.json` already embedded in the assembly.

## [0.3.7] - 2026-11-02

- **Added**: docs - `README.md` and `QUICKSTART.md` have machine translations under `translated-docs/`, linked from a language list on each English page.
- **Fixed**: docs - the source build steps start with `dotnet restore` again.
- **Added**: settings - **Language** on Startup & Display, stored as `uiLocale`. The choices come from `locales/ui-languages.json`. When that file is missing, the menu offers English only.
- **Fixed**: settings - choosing a language no longer crashes. A combo box selection was bubbling to the tab control, which replaced the theme list while that list was still updating.

## [0.3.6] - 2026-10-31

- **Changed**: dashboard - a run-out date on the live cycle shows how long until that instant, in the same form as the next-renewal wait.
- **Changed**: tests - `Microsoft.NET.Test.Sdk` 18.10.1 to 18.11.0.

## [0.3.5] - 2026-10-29

- **Added**: dashboard - the next renewal card shows how long until that instant on the live cycle, in the same form as the back-on-pace wait.
- **Changed**: install - `Avalonia.Controls.WebView` 12.1.0 to 12.1.1. macOS keeps the local ABI-fixed 12.1.0 assemblies, because 12.1.1 still declares `CGRect` and `CGSize` with `float` fields.

## [0.3.4] - 2026-10-15

- **Changed**: chart - while sample circles are shown, the hover guide snaps to a nearby sample time and stays there until the pointer moves clear of it.
- **Changed**: chart - past the last measured sample, the hover readout shows the estimated Cursor and Other percents, labelled `estimated`, instead of a dash.
- **Changed**: dashboard - when a model will not run out this cycle, its card shows when the dashed expected line catches a reading that is above that line, with the wait beside that date, or the projected percent at renewal when the reading is on or below it. A run-out date inside the cycle stays the headline.
- **Added**: dashboard - the last-measure card shows how far Cursor and Other are from linear Expected usage, with an arrow and a signed percent.

## [0.3.3] - 2026-10-11

- **Fixed**: chart - place the last-sample percent labels above or below that point, with a short tick, so they stay off the curve when values are close or the point is at the right edge of a zoom.
- **Changed**: chart - estimated Cursor and Other Models lines, and their legend swatches, are round dots instead of solid thin, distinct from the dashed Expected usage line.
- **Added**: install - Linux Debian packages (`CursorPace-<version>-linux-x64.deb` and `*-linux-arm64.deb`) via `scripts/build-deb.sh`, published next to the AppImage.
- **Changed**: install - macOS release archive is a DMG (`CursorPace-<version>-osx-arm64.dmg` / `*-osx-x64.dmg`) instead of a zip of `CursorPace.app`. The disk image opens with `CursorPace.app` on the left, an arrow, and Applications on the right.
- **Fixed**: install - the macOS DMG uses the same light TIFF background as a standard drag-to-Applications disk image, so the arrow between `CursorPace.app` and Applications is visible. Finder was ignoring that picture and showing the system window color.

## [0.3.2] - 2026-10-03

- **Changed**: chart - the Y axis never exceeds 120%, so a steep early-cycle estimate no longer stretches the scale to 1000% or more.

## [0.3.1] - 2026-09-26

- **Fixed**: linux - startup no longer hangs at 100% CPU or crash with `Could not create glyphTypeface` when fontconfig picks OpenDyslexic `.woff` as `$Default`. The app rejects WOFF system fonts and uses bundled Inter.
- **Fixed**: install - launching a newer AppImage retargets **Launch at login** to that file, including when the previous version is still running and this process exits as the second instance.

## [0.3.0] - 2026-09-25

- **Added**: settings - **Sync Server** shows install instructions when the server is not configured, and the GitHub repository link when it is.
- **Changed**: main-window - the Cursor refresh time uses `dd-MMM HH:mm`, the same format as the sync-server time.
- **Added**: main-window - when a sync server is configured, the status line under the cycle heading shows **Sync server** and the last successful sync time, with a red dot after a failed attempt. The Cursor time gets a red dot when the account is signed out or the latest refresh failed. Clicking the Cursor time opens **Cursor account**. Clicking the sync-server status opens **Sync Server**.
- **Changed**: settings - **Startup & Display** is the first Settings tab. A new install opens on that tab.
- **Added**: settings - the last Settings tab is restored the next time Settings opens, including after a restart.
- **Fixed**: chart - changing **Every sample up to** in Settings while a custom zoom is active no longer leaves the chart blank when returning to the main view.
- **Changed**: settings - renamed the **App** tab to **Startup & Display**.
- **Changed**: settings - renamed the **Data** tab to **Export & Backup**.
- **Changed**: settings - renamed the **Account & Usage** tab to **Cursor account**.

- **Fixed**: chart - an intraday range uses a wider hour interval for vertical grid lines and time labels so the times do not overlap.
- **Added**: chart - drag across the plot to zoom to that interval. Right-click returns to **1M**. Choosing a range button, including the selected one, leaves the zoom and shows that range. A zoom up to the **Every sample up to** setting plots every sample; a longer zoom keeps the last sample of each local day.
- **Changed**: chart - while a drag zoom is active, the hover readout shows each metric's value at the start of that zoom and the change from that start to the pointer. Preset ranges hide those rows.
- **Added**: chart - intervals up to the **Every sample up to** setting draw a small circle on each measured Cursor and Other Models sample. The expected line has no circles.
- **Added**: settings - **Settings** → **Startup & Display** → **Every sample up to** chooses **2D**, **4D**, **7D**, or **14D**. The default is **14D**. **2W** plots every sample at that default. **1M** keeps the last sample of each day.
- **Changed**: scripts - development scripts now show the main window by default; `-NoShow` / `--no-show` uses the app's normal startup visibility.
- **Changed**: chart - the hover readout sits at the top-left corner of the plot, below the date labels.
- **Changed**: chart - the legend sits beside the range selectors, right-aligned to the plot, with estimated series on a second row.
- **Changed**: dashboard - the last-measure time is on the same line as its label, in the same type.
- **Removed**: calendar - the main window no longer has a calendar view or calendar/chart toggle. Cycle day rows remain for CSV export and the tray tooltip.
- **Changed**: dashboard - cycle start and next renewal share one card, and the Cursor Models and Other Models run-out times share another.
- **Added**: dashboard - a last-measure card shows the newest in-cycle sample time, Cursor %, Other %, and linear Expected usage %.
- **Added**: chart - range buttons **1D**, **2D**, **7D**, **1W**, **2W**, and **1M**. **1M** is the displayed cycle. Shorter ranges end at the current time on the live cycle and at renewal on an earlier cycle, and the start is capped at cycle start. At the default **14D** cutoff, **1D** through **2W** plot every sample; **1M** keeps the last sample of each local day.
- **Added**: chart - moving the pointer draws a vertical guide and shows Cursor, Other Models, and Expected usage for that time.
- **Changed**: chart - the Y axis fits the values in the selected range, rounded outward to 10% steps.
- **Removed**: settings - `showChartView` is no longer stored. Existing settings files keep their other values.
- **Fixed**: sync - automatic refresh posts the Cursor fetch after the timer tick returns, so an open main window no longer freezes when the interval fires. On Linux, cookie persistence runs inline when it is already on the UI thread.
- **Fixed**: sync - a refresh due at launch no longer starts before the dispatcher loop, so the main window and tray icon can appear.

## [0.2.7] - 2026-09-22

- **Changed**: settings - group Settings into **Account & Usage**, **Sync Server**, **App**, **Data**, and **About** tabs instead of one long scrolling page.
- **Fixed**: sync - Linux silent refresh lowers the 400x300 AXAML minimum before sizing the host to 1x1, and drops window decorations, so **Refresh** does not flash a vertical line. macOS and Windows keep the login-size off-screen host.
- **Changed**: chart - label the last measured Cursor and Other Models percents (`xx.x%`, series color) to the right of those points, and draw a dotted vertical guide from the X axis to the Expected usage line at that same time with the linear expected percent.
- **Changed**: chart - endpoint percent labels use a plot-background outline so they stay readable over the grid and series.

## [0.2.6] - 2026-09-20

- **Added**: window - title-bar **Refresh** next to Settings runs the same Cursor fetch as Settings **Refresh now**.
- **Fixed**: install - macOS login registration now uses `SMAppService.mainApp` for signed bundles so System Settings shows `CursorPace` with its app icon under **Open at Login**; unsigned and older-system fallback plists include `AssociatedBundleIdentifiers` instead of appearing as `/usr/bin/open`.
- **Fixed**: install - macOS **Launch at login** now starts the `.app` with `/usr/bin/open` instead of exec'ing `Contents/MacOS/CursorPace` as a Launch Agent, so login gets a GUI process with a tray icon and a hidden Dock.
- **Changed**: install - the macOS bundle is now `CursorPace.app` (`CFBundleName` / `CFBundleDisplayName` match), so Finder and the zip no longer use `CursorPace.app`.

## [0.2.5] - 2026-09-19

- **Fixed**: tray - on macOS, apply the accessory Dock policy after the main window finishes hiding, so close-to-tray removes the Dock icon without changing the Linux window/taskbar path.
- **Removed**: tests - drop `RemoteSyncLiveTests`; the HTTP contract stays in `RemoteSyncServiceTests` without a live sync server.
- **Fixed**: install - Linux and Windows builds now resolve `Avalonia.Controls.WebView` from NuGet instead of depending on macOS-only compatibility assemblies, while macOS keeps using the ABI-fixed assemblies when available.

- **Changed**: tray - on macOS, hide the Dock icon while the main window is hidden or minimized, and restore it before tray **Open**, `--show`, or a second launch shows the window.
- **Fixed**: install - macOS `dotnet run` / `dev.sh` now sets `NSApplication.applicationIconImage` from `Assets/cursor_pace.png`, so the Dock shows the app icon instead of the generic Unix `exec` file.
- **Fixed**: sync - macOS no longer crashes with `Invalid view geometry: y is NaN` when the packaged app creates `WKWebView`. The sign-in host stays at a layout-safe size off-screen and attaches `NativeWebView` only after a finite arrange, instead of realizing it inside a 1x1 transparent window.
- **Fixed**: sync - use an ABI-compatible local Avalonia WebView build on macOS, where the released 12.1.0 interop passed 32-bit rectangles to 64-bit `CGFloat` APIs and could still crash Intel builds during `WKWebView` construction.
- **Fixed**: tray - wire Open/Quit commands onto the existing `App.axaml` `NativeMenu` instead of replacing `TrayIcon.Menu`, which crashed on macOS with `The menu being updated does not match`.
- **Added**: settings - optional sync server (URL, API key, machine name, **Re-sync now**) shares usage samples and cycle bounds across machines on launch, after each new Cursor sample, every 10 minutes, and on demand.
- **Changed**: settings - the sync-server **Machine name** field defaults to this computer's hostname.
- **Changed**: settings - the sync-server secret field is labeled **API token**, with a hint to create it on the server Tokens page and an eye control to show or hide it.
- **Fixed**: settings - sync-server push sends percentages as 4-decimal-digit strings so the server does not reject real Cursor samples with HTTP 400.

- **Fixed**: chart - the last top-axis date sits inside the plot instead of clipping at the right edge.
- **Fixed**: tray - **Open** and a tray-icon click raise the main window when it is already visible behind other windows.
- **Added**: calendar - Previous/Next chevrons on the shared month heading page stored billing cycles in both the calendar and the chart.
- **Changed**: persistence - a new Cursor billing-cycle start archives previous bounds in `cycleHistory` and keeps usage samples instead of clearing them.

- **Changed**: window - the main window is resizable (minimum 760x787) and maximizable, with custom caption Maximize/Restore, title-bar double-click, and edge resize grips; size and maximized state restore with position.
- **Fixed**: window - Linux/macOS resize grips drag the frame with pointer handlers (`WindowResizeDrag`); chrome `ElementRole` alone does not start a platform resize on an undecorated window.
- **Changed**: calendar - week cells and the four summary cards stretch to fill leftover window space.
- **Changed**: persistence - `settings.json` stores `windowWidth`, `windowHeight`, and `windowMaximized` (normal bounds, not the maximized frame).
- **Fixed**: tray - take the single-instance lock in `Program.Main` before Avalonia starts. Login can launch a second process (session restore plus **Launch at login**, or AppImageLauncher re-exec). The duplicate used to create another tray icon, then call `Shutdown()` during startup and crash with `Dispatcher shut down`.
- **Fixed**: install - Linux autostart `Exec` sets `APPIMAGELAUNCHER_DISABLE=1` so AppImageLauncher does not start a second copy of the same AppImage at login.
- **Changed**: chart - the month/year heading and last-update line now sit above the plot, matching the calendar header.
- **Fixed**: window - Linux no longer sets `ShowInTaskbar` to false while restoring the saved position, so an open main window keeps its taskbar icon on GNOME/Zorin.
- **Fixed**: install - Linux installs `~/.local/share/applications/CursorPace.desktop` (desktop id and `StartupWMClass` both `CursorPace`) with an absolute `Icon=` path to the PNG, so GNOME/Zorin can show the app icon instead of the generic gear.
- **Removed**: window - drop the title bar **Quit** button; exit from the tray menu instead.
- **Changed**: settings - About **Build date** includes the UTC compile time (`HH:mm:ss UTC`), not only the calendar day.
- **Added**: scripts - `update-packages.ps1` / `update-packages.sh` list or update NuGet packages in the app and test projects, then refresh both lock files. `dotnet package update` cannot take the `.slnx` yet.
- **Changed**: tests - `Microsoft.NET.Test.Sdk` 18.9.0 to 18.10.0.
- **Fixed**: sync - Linux WebKitGTK now persists the Cursor session to `cookies.sqlite` in the WebView profile. Avalonia's GTK adapter never called `webkit_cookie_manager_set_persistent_storage`, so cookies stayed in memory and the account looked signed out after a reboot (WebView2 on Windows already writes cookies to its user-data folder).
- **Fixed**: install - Linux **Launch at login** uses the `APPIMAGE` path instead of `Environment.ProcessPath`. An AppImage's process path is the FUSE mount under `/tmp/.mount_*`, which is gone after reboot, so autostart never relaunched the app.

## [0.2.3] - 2026-09-07

- **Changed**: install - Avalonia, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, and `Avalonia.Fonts.Inter` 12.1.1 to 12.1.2. `Avalonia.Controls.WebView` stays at 12.1.0 (newest published matching that line).
- **Added**: scripts - `version.ps1` / `version.sh` print the current app version, or set `x.y.z` in `CursorPace.csproj` and `setup.iss`.
- **Changed**: chart - replace sample markers with thicker solid Cursor and Other Models polylines through the last in-cycle sample of each local day; keep the dashed linear **Expected usage** line and thinner estimated lines.
- **Changed**: chart - replace the two sample-following expected curves with a single dashed linear **Expected usage** line from 0% at cycle start to 100% at next renewal. Calendar and CSV expected values are unchanged.
- **Added**: tray - `--show` forces the main window open on launch, overriding **Start in notification tray** and `--background`.
- **Added**: settings - About card at the bottom shows version, UTC build date, copyright, MIT license, and a link to the GitHub repository.
- **Fixed**: tray - launch honors **Start in notification tray** and `--background`. Avalonia's desktop lifetime always calls `MainWindow.Show()` after startup, so the window is no longer assigned as `desktop.MainWindow` until it should be visible.
- **Fixed**: window - apply the saved position before the window is mapped; on Linux keep opacity at 0 until that placement is applied so the compositor does not flash the default top-left position and then jump.

## [0.2.1] - 2026-08-30

- **Changed**: install - version is `0.2.1`.
- **Changed**: rebrand - renamed the app from `CursorUsageProgress` / Cursor Usage Progress to `CursorPace` / CursorPace across namespaces, project files, packaging, installer identity (`AppId`, mutex, AppData folder, desktop id, macOS bundle id), and documentation. No settings or WebView profile migration; a new `%LocalAppData%\CursorPace` folder starts empty.
- **Fixed**: install - `packaging/cursor-usage-progress.appdata.xml` is renamed to `packaging/io.github.wsj_br.CursorUsageProgress.appdata.xml` (matching the component `<id>`), and `build-appimage.sh` copies it into `usr/share/metainfo/` under that same name; `appstreamcli`'s tree validation flagged the previous mismatched filename as a `metainfo-filename-cid-mismatch` warning, which made `appimagetool` fail AppStream validation and abort the `linux-arm64` AppImage build in CI.

## [0.2.0] - 2026-08-30

- **Fixed**: window - on first launch, `MainWindow` restores the saved position from the `Opened` event (in addition to `Activated`), since Linux window managers do not reliably raise `Activated` when the window is first shown; previously the window sat at the WM's default position (left edge of the monitor) until the user's first click gave it focus.
- **Fixed**: build - `global.json` uses `rollForward: latestFeature` so local Windows/macOS installs with a newer 10.0 SDK (for example `10.0.400`) work while CI still pins `10.0.111`.
- **Changed**: ui - sync alert banner now uses a light-red border with a brighter, semi-transparent red fill instead of a flat, dull rose; the alert text color is themed (`SyncAlertForegroundBrush`) instead of hardcoded white so it stays readable against the lighter fill.
- **Added**: install - Linux ARM64 AppImage release build; `build-linux` in `.github/workflows/dotnet-desktop.yml` is now a matrix over `linux-x64` (`ubuntu-24.04`) and `linux-arm64` (`ubuntu-24.04-arm`), and `scripts/build.sh` / `scripts/build-appimage.sh` accept `--rid linux-arm64` and select the matching `linuxdeploy-aarch64` tool.
- **Added**: install - `packaging/cursor-usage-progress.appdata.xml` AppStream metadata, bundled into `usr/share/metainfo/` by `build-appimage.sh`, so `appimagetool` no longer warns about missing upstream metadata.

- **Fixed**: sync - a Linux AppImage run now uses a separate `WebView-AppImage` profile folder instead of sharing `WebView` with a `dotnet run`/`dev.sh` build; the AppImage bundles its own WebKitGTK, and the two WebKit builds reading/writing the same cookie database was causing recurring, false `AuthRequired` sign-outs.
- **Fixed**: sync - the app no longer treats "the WebView profile folder is non-empty" as evidence of a signed-in Cursor session; on Linux (WebKitGTK) that folder gets cache/HSTS/storage files as soon as the embedded browser is first used, even if sign-in is cancelled or `Continue` is clicked before Cursor accepts the session, which was showing `(connected)` for an account that was never actually authenticated. `ICursorUsageClient.HasPersistedProfile` is removed; "signed in" now comes only from `cursorAccountConnected`/prior sync evidence and actual fetch results.
- **Changed**: sync - `Sign out` deletes only `cursor.com` cookies via the WebView's cookie manager when the current platform backend supports one, keeping any Google or GitHub session stored in the same browser profile; it falls back to deleting the whole profile folder (Google/GitHub session included) when no cookie manager is available. Confirmed on Linux: the WebKitGTK backend in `Avalonia.Controls.WebView` 12.1.0 has no cookie manager, so Sign out still clears the whole profile there; Windows (WebView2) and macOS (WKWebView) back a cookie manager natively and are expected to keep the Google/GitHub session, but that is unverified on this change.
- **Fixed**: install - `build-appimage.sh` pins `linuxdeploy-plugin-gtk` to a commit SHA instead of tracking `master`, and caches `linuxdeploy`/the GTK plugin under version-qualified filenames so bumping either pinned ref actually re-downloads instead of silently reusing a stale `.appimage-build/` copy.
- **Changed**: install - tag-triggered release builds now validate version and notes once, build unsigned Windows/Linux plus both macOS architectures with read-only jobs, verify every checksum, and publish only after all packages succeed.
- **Changed**: install - use maintained GitHub Actions major versions and locked NuGet restores with Dependabot updates.
- **Fixed**: window - custom title bar drag on Linux/macOS tracks pointer movement and updates `Window.Position` (`BeginMoveDrag` is unreliable under WSLg and many Linux compositors); Windows still uses `BeginMoveDrag`.
- **Fixed**: ui - calendar, chart, and dialog text use `SelectableTextBlock`; Ctrl+C copies the current selection from the main window and dialogs.
- **Added**: window - sync alert for sign-in required shows **Sign in** and **Settings** actions; **Sign in** stays available in Settings when a session exists but sync needs re-authentication.
- **Added**: install - Linux AppImage packaging via `./scripts/build.sh` and `scripts/build-appimage.sh` (linuxdeploy + GTK plugin).
- **Added**: install - macOS `.app` bundle packaging via `./scripts/build.sh` and `scripts/build-appbundle.sh` (zipped for release).
- **Changed**: scripts - `build.sh` detects Linux/macOS and packages accordingly; Windows/Inno remains in `build.ps1` only.
- **Added**: scripts - bash equivalents of `dev`, `build`, `clean`, and `release` (`scripts/*.sh`) for Linux/macOS without PowerShell.
- **Fixed**: sync - Linux/macOS WebKit sign-in no longer fails with `Unsupported result type` after Google login; usage fetch returns a JSON string from `InvokeScript` and still accepts the `invokeCSharpAction` message path when the script result cannot be marshaled.
- **Changed**: window - move `Updated dd/MM HH:mm` under the calendar month heading / chart title (hidden while a sync alert banner is shown).
- **Fixed**: sync - launch refresh no longer runs mid-slot once the last update is 20+ minutes old; the 20-minute window is a hard floor, and after that only a missed aligned slot or a full interval triggers a start refresh.
- **Changed**: settings - completion dialogs place `Open Folder` on the left and `OK` on the right.
- **Changed**: settings - export and backup completion dialogs offer `Open Folder` for local destinations.
- **Changed**: settings - CSV and backup suggested filenames now include `yyyy-MM-dd-HH_mm_ss` timestamps to avoid filename clashes.
- **Changed**: install - version is `0.2.0`.
- **Fixed**: persistence - `Load()` treats only JSON parse failures as corruption; a locked or unreadable file no longer overwrites `settings.json` or `usage-samples.json`.
- **Fixed**: sync - auto-refresh timer ticks and Sign in / Refresh / Sign out commands catch exceptions instead of crashing the process.
- **Fixed**: settings - Backup/Restore file and store failures surface an error dialog instead of an unhandled exception; a failed sample write rolls back settings.
- **Fixed**: settings - a locked-down startup registry or Launch Agent failure no longer prevents the app from starting.
- **Changed**: calendar - theme-aware colors; projected percents show the number only (green for ≤100%, red for >100%); remove the cryptic legend under the month heading.
- **Changed**: window - first-run hides empty metric cards; syncing shows a progress bar; failed or auth-required updates use a banner.
- **Changed**: tray - tooltip spells out projected percent at renewal instead of `EOP`.
- **Changed**: chart - empty plot shows `Not enough data yet` and series colors follow the system theme.
- **Fixed**: window - title-bar Close tooltip is `Hide to tray`.
- **Changed**: settings - `Sign in` is hidden while connected; Export Cycle CSV explains why it is disabled.
- **Fixed**: dialogs - Escape cancels, focus starts on the safe button, and Windows uses primary-then-cancel order.
- **Changed**: install - keep `Avalonia.Controls.WebView` on the latest published version that matches Avalonia 12 (currently 12.1.0).
- **Fixed**: window - restore the `CursorPace` label to the left side of the custom title bar.
- **Changed**: window - add a small gap between `Quit` and the window controls.
- **Fixed**: window - use a fully custom fixed-size title bar so Minimize and Close are right-aligned without competing with Avalonia's overlay caption controls.
- **Changed**: settings - opens in the main window with a `Back` control and clickable `Settings` heading below the title bar.
- **Added**: settings - `Backup` and `Restore` write or read a zip of `settings.json` and `usage-samples.json` (the Cursor session is not included).

- **Fixed**: window - custom title text no longer overlaps the Avalonia 12 overlay caption on the main window (including the in-window Settings view).
- **Fixed**: chart - plot rebuilds from the host size so the canvas is not left empty after switching from the calendar.

- **Fixed**: build - `MainWindow` has a public parameterless constructor so Avalonia no longer warns `AVLN3001`.
- **Changed**: ui - replaced WinUI 3 with Avalonia 12 so the same desktop app runs on Windows, Linux, and macOS.
- **Changed**: install - Windows publish output is now `bin\Release\net10.0\win-x64\publish`; `scripts/build.ps1` no longer sets `WindowsAppSDKSelfContained`.
- **Removed**: settings - Windows-only Mica title bar; Fluent theme follows the system light/dark variant instead.
- **Added**: settings - launch-at-login on macOS (Launch Agent) and Linux (XDG autostart); the setting is labeled `Launch at login`.
- **Changed**: tray - notification icon uses Avalonia `TrayIcon` instead of `H.NotifyIcon.WinUI`.
- **Changed**: sync - usage fetch runs in Avalonia `NativeWebView` with a persistent per-OS profile; Windows still uses `%LocalAppData%\CursorPace\WebView2`.

- **Fixed**: build - (WinUI era) `dotnet test` and `scripts/build.ps1` succeed with `EnableMsixTooling` on RID-less AnyCPU builds (`AllowNeutralPackageWithAppHost`).
- **Fixed**: install - (WinUI era) unpackaged publish now includes `resources.pri`, so the Inno-installed exe no longer starts and exits immediately (`Microsoft.UI.Xaml.dll` `0xc000027b`).
- **Added**: settings - `Start in notification tray` beside `Run at Windows sign-in`; when on, launch hides the window and the Run key uses `--background`.
- **Changed**: settings - Startup toggles use a 48px gap and line up with automatic updates and the refresh interval.
- **Changed**: calendar - the renewal date shows expected and estimated percents when `NextRenewal` is after midnight.
- **Changed**: calendar - weekday labels are larger and closer to the grid, with the cycle-start month centered above them.
- **Changed**: window - cycle start, next renewal, and run-out cards use `dd-MMM HH:mm`.
- **Changed**: chart - the X axis is elapsed seconds from `CycleStart` to `NextRenewal`; midnight is a grid marker.
- **Changed**: chart - X axis slots are labeled with the day of the month instead of a cycle day number, so the axis matches the calendar view and the date row; the truncated slot before the first midnight is left unlabeled and the renewal-date slot now gets a label.
- **Changed**: cycle - `ExpectedPercentAt` interpolates `(0, 0%)`, every in-cycle sample timestamp, and `100%` at `NextRenewal`; days before the first sample rise toward that sample.
- **Changed**: cycle - Theil-Sen burn uses second offsets; estimated chart lines are two points from the last sample to `NextRenewal`.
- **Removed**: calendar - manual day edits, the edit panel, `Reset`, `Reset cycle`, `Change renewal day`, and the first-run renewal-day dialog.
- **Changed**: settings - `settings.json` is `version` 2; `renewalDay` and cycle `edits` are no longer written.
- **Added**: window - empty state with `Sign in` until a Cursor snapshot creates the cycle.
- **Fixed**: window - persist the last position on close-to-tray or quit and restore it on the next show and launch.

- **Changed**: sync - on launch, never refresh when `lastUsageSyncUtc` is under 20 minutes old; after that, refresh only when a clock-aligned slot was missed or the last update is older than the interval.
- **Changed**: sync - automatic updates run on the clock hour aligned to the configured interval (`1h` at 00:00/01:00/02:00, `2h` at 00:00/02:00/04:00, `4h` at 00:00/04:00/08:00, and the same pattern for `6h`/`12h`).

- **Added**: persistence - `cursorAccountConnected` in `settings.json` records whether the Cursor account is signed in so launch and other features can detect it.
- **Changed**: settings - cycle export is labeled `Export Cycle CSV`; `Export Usage` appears on the same row when the Cursor account is connected and writes collected usage samples as CSV.
- **Added**: chart - Calendar/Chart switch on the main window plots expected (dashed) and estimated (solid) Cursor and Other Models series, a 100% limit line, and sample markers plus the cycle-start origin.
- **Changed**: chart - calendar and chart icons sit on the info-card row; the selected icon uses the accent color.
- **Fixed**: chart - day labels sit in the day slot between midnight ticks, the last day has a full 24h close tick, the plot is boxed, vertical gridlines are subtle, and the legend no longer overlaps.
- **Changed**: settings - CSV headers use `expected` and `estimated`; expected columns write `ExpectedPercent` instead of the calendar-left sample overlay.
- **Changed**: settings - refresh interval sits on the same row as automatic updates; the account heading shows `(connected)` or `(disconnected)`; `Sign in` is disabled while signed in; Renewal Day is hidden while the Cursor account is connected.
- **Added**: ui - informational labels can be selected and copied.
- **Fixed**: estimates - projection uses the last sample per local date and a 0% cycle-start anchor so same-day clusters do not skew daily burn.
- **Changed**: settings - CSV export writes the calendar left (quota) and right (projection) percents into the existing linear and recalculated columns.
- **Changed**: settings - the Cursor account action is labeled `Sign out` instead of Disconnect.
- **Fixed**: sync - opening the app no longer shows a JSON string conversion error under the cards; WebView2 usage results are read as an object or a JSON string.
- **Fixed**: sync - sign-in completes automatically when Cursor accepts the session; the window explains this and has a Continue button if it does not.
- **Fixed**: window - extra height for the last-updated caption so the calendar is not cropped at the bottom.
- **Fixed**: sync - WebView2 native binaries now match the x64 process, so Sign in no longer fails with "The specified module could not be found".
- **Added**: settings - Cursor account sign-in, disconnect, refresh, and 1/2/4/6/12 hour sync interval.
- **Changed**: calendar - days with API samples show the last reading of that day (teal day number); days without samples still show the plan.
- **Changed**: tray - hover tooltip shows today's percent and the projected percent at the next renewal instant for Cursor and Other models.
- **Changed**: app — renamed product to Cursor Usage Progress (`CursorUsageProgress`); settings, mutex, startup registry, installer, and GitHub repo use the new name.
- **Fixed**: install - if the app is running, Retry waits until it is closed and Cancel aborts; previously both buttons aborted.
- **Changed**: scripts - moved `dev.ps1`, `build.ps1`, `clean.ps1`, and `release.ps1` to `scripts/`.
- **Fixed**: calendar - restore `CursorProjectedAtOrAbove100` and `OtherProjectedAtOrAbove100` on `CalendarCellViewModel` so compiled bindings can apply projected quota colors.

## [0.1.0] - 2026-08-17

- **Added**: app — Windows desktop planner for Cursor model quota across a monthly renewal cycle (no Cursor API).
- **Added**: calendar — current-cycle month view with today, renewal, and projected run-out days highlighted.
- **Added**: quotas — independent Cursor Models and Other Models percentages, with manual day edits as interpolation anchors.
- **Added**: estimates — Theil-Sen daily usage and run-out day projection.
- **Added**: tray — close hides the window; Quit exits; optional Run at Windows sign-in (per-user, no elevation).
- **Added**: process — single-instance mutex; a second launch shows the existing window.
- **Added**: install — per-user Inno Setup build (`CursorUsageProgress-<version>-win-x64-setup.exe`).
