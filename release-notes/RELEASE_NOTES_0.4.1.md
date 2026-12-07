# CursorPace 0.4.1 Release Notes

## Highlights

- Linux packages and the running app now share the same desktop launcher, so the taskbar and application menu match CursorPace.
- Launchers already installed by an AppImage manager are left in place.
- Opening CursorPace from the new desktop launcher shows the window even when start-in-tray is on.

## Why this release matters

On Linux, the shell can match the open window to the CursorPace icon, an AppImage manager's launcher stays put, and a menu launch opens the window even when the app is set to start in the tray.

## Detailed Changes

See [`dev/CHANGELOG.md`](https://github.com/wsj-br/CursorPace/blob/master/dev/CHANGELOG.md#041---2026-12-07) for the full list of changes in this release.

---

## Install

Download the package for your platform from this release:

- Windows: `CursorPace-0.4.1-win-x64-setup.exe`. The build is unsigned, so SmartScreen may ask you to choose **More info**, then **Run anyway**. **Sign in** needs the Microsoft Edge WebView2 Runtime; the installer offers the download page if it is missing.
- Linux: `CursorPace-0.4.1-linux-x64.AppImage` or `CursorPace-0.4.1-linux-arm64.AppImage`. Make the file executable (`chmod +x`) before running it. On Debian or Ubuntu, `CursorPace-0.4.1-linux-x64.deb` or `CursorPace-0.4.1-linux-arm64.deb` installs with `sudo apt install ./CursorPace-*.deb` and pulls GTK/WebKit dependencies.
- macOS: `CursorPace-0.4.1-osx-arm64.dmg` or `CursorPace-0.4.1-osx-x64.dmg`. Open the DMG and drag `CursorPace.app` to Applications, then right-click **Open** the first time to bypass Gatekeeper (the build is unsigned).

---

## Documentation

- [Quick start](https://github.com/wsj-br/CursorPace/blob/master/QUICKSTART.md) — install, sign-in, daily use, tray, troubleshooting.
- [Development](https://github.com/wsj-br/CursorPace/blob/master/dev/DEVELOPMENT.md) — build, test, package, contribute.
- [README](https://github.com/wsj-br/CursorPace/blob/master/README.md) — product overview and source build.

---

## License

MIT © [Waldemar Scudeller Jr.](https://github.com/wsj-br/CursorPace)
