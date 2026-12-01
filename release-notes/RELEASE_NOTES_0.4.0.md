# CursorPace 0.4.0 Release Notes

## Highlights

- Daily burn, the run-out date, and the projected percent at renewal follow the average pace since the cycle started, steadied by seven days at the expected pace. Quiet days between bursts no longer drag the renewal forecast far too low.
- When a reading is above the expected line, the run-out card adds a smaller **If usage stops, back on pace** line with that date and, on the live cycle, the wait.

## Why this release matters

Forecasts now keep up with bursty usage, so a stretch of quiet days no longer hides how soon a model runs out. When you are ahead of the expected line, the card also shows when stopping would bring that reading back on pace.

## Detailed Changes

See [`dev/CHANGELOG.md`](https://github.com/wsj-br/CursorPace/blob/master/dev/CHANGELOG.md#040---2026-12-01) for the full list of changes in this release.

---

## Install

Download the package for your platform from this release:

- Windows: `CursorPace-0.4.0-win-x64-setup.exe`. The build is unsigned, so SmartScreen may ask you to choose **More info**, then **Run anyway**. **Sign in** needs the Microsoft Edge WebView2 Runtime; the installer offers the download page if it is missing.
- Linux: `CursorPace-0.4.0-linux-x64.AppImage` or `CursorPace-0.4.0-linux-arm64.AppImage`. Make the file executable (`chmod +x`) before running it. On Debian or Ubuntu, `CursorPace-0.4.0-linux-x64.deb` or `CursorPace-0.4.0-linux-arm64.deb` installs with `sudo apt install ./CursorPace-*.deb` and pulls GTK/WebKit dependencies.
- macOS: `CursorPace-0.4.0-osx-arm64.dmg` or `CursorPace-0.4.0-osx-x64.dmg`. Open the DMG and drag `CursorPace.app` to Applications, then right-click **Open** the first time to bypass Gatekeeper (the build is unsigned).

---

## Documentation

- [Quick start](https://github.com/wsj-br/CursorPace/blob/master/QUICKSTART.md) — install, sign-in, daily use, tray, troubleshooting.
- [Development](https://github.com/wsj-br/CursorPace/blob/master/dev/DEVELOPMENT.md) — build, test, package, contribute.
- [README](https://github.com/wsj-br/CursorPace/blob/master/README.md) — product overview and source build.

---

## License

MIT © [Waldemar Scudeller Jr.](https://github.com/wsj-br/CursorPace)
