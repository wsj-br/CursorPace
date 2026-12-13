# CursorPace 0.5.0 Release Notes

## Highlights

- On the live cycle, a range shorter than one month keeps extra time on the scale after the current time, so the usage lines stop before the right edge. That lead is 2 hours on **1D**, 4 hours on **2D**, 5 hours on **5D**, 6 hours on **1W**, and 12 hours on **2W**, and it stops at renewal.
- The five-day range button is **5D**. **1W** is still seven days.

## Why this release matters

Short ranges no longer run the usage lines into the right edge of the chart, and the five-day button is labeled **5D** so it reads as five days beside the seven-day week.

## Detailed Changes

See [`dev/CHANGELOG.md`](https://github.com/wsj-br/CursorPace/blob/master/dev/CHANGELOG.md#050---2026-12-13) for the full list of changes in this release.

---

## Install

Download the package for your platform from this release:

- Windows: `CursorPace-0.5.0-win-x64-setup.exe`. The build is unsigned, so SmartScreen may ask you to choose **More info**, then **Run anyway**. **Sign in** needs the Microsoft Edge WebView2 Runtime; the installer offers the download page if it is missing.
- Linux: `CursorPace-0.5.0-linux-x64.AppImage` or `CursorPace-0.5.0-linux-arm64.AppImage`. Make the file executable (`chmod +x`) before running it. On Debian or Ubuntu, `CursorPace-0.5.0-linux-x64.deb` or `CursorPace-0.5.0-linux-arm64.deb` installs with `sudo apt install ./CursorPace-*.deb` and pulls GTK/WebKit dependencies.
- macOS: `CursorPace-0.5.0-osx-arm64.dmg` or `CursorPace-0.5.0-osx-x64.dmg`. Open the DMG and drag `CursorPace.app` to Applications, then right-click **Open** the first time to bypass Gatekeeper (the build is unsigned).

---

## Documentation

- [Quick start](https://github.com/wsj-br/CursorPace/blob/master/QUICKSTART.md) — install, sign-in, daily use, tray, troubleshooting.
- [Development](https://github.com/wsj-br/CursorPace/blob/master/dev/DEVELOPMENT.md) — build, test, package, contribute.
- [README](https://github.com/wsj-br/CursorPace/blob/master/README.md) — product overview and source build.

---

## License

MIT © [Waldemar Scudeller Jr.](https://github.com/wsj-br/CursorPace)
