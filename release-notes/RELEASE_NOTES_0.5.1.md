# CursorPace 0.5.1 Release Notes

## Highlights

- CursorPace checks GitHub Releases on startup and from Settings **About** → **Check for upgrades**. A newer version offers **Upgrade** or **Skip**. Packaged installs download the matching file, verify the `.sha256`, install, and restart. Unpackaged runs open the Releases page.
- **Language** labels English as **English (US)** and adds **English (UK)**, which keeps the English strings and uses UK date and hour formats. The first launch, and any start with no saved language, picks the closest supported language from the operating system.
- On an intraday range such as **1W**, the last regular grid line stays visible when the hours after the current time sit inside the label gap.
- The forecast card keeps the catch-up wait (`in …`) inside the card instead of clipping it beside **Last measure**.
- The main window title and title-bar label read `CursorPace - GrokBuildPace`.

## Why this release matters

A packaged install can upgrade itself when a newer GitHub Release is out, and the app now matches the operating system language on first launch, including UK English date and hour formats.

## Detailed Changes

See [`dev/CHANGELOG.md`](https://github.com/wsj-br/CursorPace/blob/master/dev/CHANGELOG.md#051---2026-12-23) for the full list of changes in this release.

---

## Install

Download the package for your platform from this release:

- Windows: `CursorPace-0.5.1-win-x64-setup.exe`. The build is unsigned, so SmartScreen may ask you to choose **More info**, then **Run anyway**. **Sign in** needs the Microsoft Edge WebView2 Runtime; the installer offers the download page if it is missing.
- Linux: `CursorPace-0.5.1-linux-x64.AppImage` or `CursorPace-0.5.1-linux-arm64.AppImage`. Make the file executable (`chmod +x`) before running it. On Debian or Ubuntu, `CursorPace-0.5.1-linux-x64.deb` or `CursorPace-0.5.1-linux-arm64.deb` installs with `sudo apt install ./CursorPace-*.deb` and pulls GTK/WebKit dependencies.
- macOS: `CursorPace-0.5.1-osx-arm64.dmg` or `CursorPace-0.5.1-osx-x64.dmg`. Open the DMG and drag `CursorPace.app` to Applications, then right-click **Open** the first time to bypass Gatekeeper (the build is unsigned).

---

## Documentation

- [Quick start](https://github.com/wsj-br/CursorPace/blob/master/QUICKSTART.md) — install, sign-in, daily use, tray, troubleshooting.
- [Development](https://github.com/wsj-br/CursorPace/blob/master/dev/DEVELOPMENT.md) — build, test, package, contribute.
- [README](https://github.com/wsj-br/CursorPace/blob/master/README.md) — product overview and source build.

---

## License

MIT © [Waldemar Scudeller Jr.](https://github.com/wsj-br/CursorPace)
