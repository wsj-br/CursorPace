using System.Diagnostics;
using CursorPace.Models;

namespace CursorPace.Services;

public static class AppUpdateInstaller
{
    public static AppUpdateApplyResult StartApply(
        AppInstallKind kind,
        string verifiedPackagePath,
        string? processPath,
        string? appImagePath,
        int processId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(verifiedPackagePath);
        if (!File.Exists(verifiedPackagePath))
            return AppUpdateApplyResult.Failed("The downloaded update file is missing.");

        try
        {
            return kind switch
            {
                AppInstallKind.WindowsSetup => StartWindows(verifiedPackagePath, processId),
                AppInstallKind.LinuxAppImage => StartLinuxAppImage(verifiedPackagePath, appImagePath, processId),
                AppInstallKind.LinuxDeb => StartLinuxDeb(verifiedPackagePath, processId),
                AppInstallKind.MacApp => StartMac(verifiedPackagePath, processPath, processId),
                AppInstallKind.Unpackaged => AppUpdateApplyResult.Failed("This copy of CursorPace cannot install updates automatically."),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown install kind.")
            };
        }
        catch (Exception ex)
        {
            return AppUpdateApplyResult.Failed(
                string.IsNullOrWhiteSpace(ex.Message)
                    ? "Could not start the update installer."
                    : ex.Message);
        }
    }

    internal static string BuildWindowsHelperScript() =>
        """
        param(
          [Parameter(Mandatory = $true)][int]$ProcessId,
          [Parameter(Mandatory = $true)][string]$SetupPath,
          [Parameter(Mandatory = $true)][string]$ExePath
        )
        $ErrorActionPreference = 'Stop'
        try { Wait-Process -Id $ProcessId -ErrorAction SilentlyContinue } catch { }
        $deadline = (Get-Date).AddSeconds(30)
        while ((Get-Date) -lt $deadline) {
          $mutex = $null
          try {
            $mutex = [System.Threading.Mutex]::OpenExisting('CursorPace_SingleInstance')
            $mutex.Dispose()
            Start-Sleep -Milliseconds 200
          } catch {
            break
          }
        }
        Start-Process -FilePath $SetupPath -ArgumentList '/VERYSILENT','/NORESTART','/SUPPRESSMSGBOXES' -Wait
        if (Test-Path -LiteralPath $ExePath) {
          Start-Process -FilePath $ExePath -ArgumentList '--show'
        }
        """;

    internal static string BuildUnixHelperScript() =>
        """
        #!/usr/bin/env bash
        set -u
        PID="$1"
        ACTION="$2"
        shift 2
        while kill -0 "$PID" 2>/dev/null; do
          sleep 0.2
        done
        sleep 0.4
        relaunch() {
          if [[ "$ACTION" == "appimage" ]]; then
            local target="$1"
            if [[ -x "$target" ]]; then
              exec env APPIMAGELAUNCHER_DISABLE=1 "$target" --show
            fi
          elif [[ "$ACTION" == "deb" ]]; then
            if [[ -x /opt/CursorPace/CursorPace ]]; then
              exec /opt/CursorPace/CursorPace --show
            fi
          elif [[ "$ACTION" == "mac" ]]; then
            local bundle="$1"
            if [[ -d "$bundle" ]]; then
              exec /usr/bin/open "$bundle" --args --show
            fi
          fi
        }
        if [[ "$ACTION" == "appimage" ]]; then
          NEW="$1"
          TARGET="$2"
          if cp -f "$NEW" "$TARGET" && chmod +x "$TARGET"; then
            relaunch "$TARGET"
          fi
          relaunch "$TARGET"
        elif [[ "$ACTION" == "deb" ]]; then
          DEB="$1"
          if command -v pkexec >/dev/null 2>&1; then
            if command -v apt-get >/dev/null 2>&1; then
              pkexec apt-get install -y "$DEB" || pkexec dpkg -i "$DEB" || true
            else
              pkexec dpkg -i "$DEB" || true
            fi
          fi
          relaunch
        elif [[ "$ACTION" == "mac" ]]; then
          DMG="$1"
          BUNDLE="$2"
          MOUNT="$(mktemp -d /tmp/cursorpace-update.XXXXXX)"
          cleanup() {
            /usr/bin/hdiutil detach "$MOUNT" -quiet >/dev/null 2>&1 || true
            rmdir "$MOUNT" >/dev/null 2>&1 || true
          }
          trap cleanup EXIT
          if /usr/bin/hdiutil attach -nobrowse -mountpoint "$MOUNT" "$DMG" >/dev/null; then
            SRC="$MOUNT/CursorPace.app"
            PARENT="$(dirname "$BUNDLE")"
            replace() {
              rm -rf "$BUNDLE"
              /usr/bin/ditto "$SRC" "$BUNDLE"
              /usr/bin/xattr -dr com.apple.quarantine "$BUNDLE" >/dev/null 2>&1 || true
            }
            if [[ -w "$PARENT" ]]; then
              replace || true
            else
              /usr/bin/osascript - "$SRC" "$BUNDLE" <<'EOF' || true
        on run argv
          set src to item 1 of argv
          set dest to item 2 of argv
          set cmd to "rm -rf " & quoted form of dest & " && /usr/bin/ditto " & quoted form of src & " " & quoted form of dest & " && /usr/bin/xattr -dr com.apple.quarantine " & quoted form of dest
          do shell script cmd with administrator privileges
        end run
        EOF
            fi
          fi
          relaunch "$BUNDLE"
        fi
        exit 1
        """;

    private static AppUpdateApplyResult StartWindows(string setupPath, int processId)
    {
        var exePath = Path.Combine(
            AppInstallDetector.WindowsInstallDirectory(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)),
            "CursorPace.exe");
        var scriptPath = Path.Combine(Path.GetDirectoryName(setupPath)!, "apply-update.ps1");
        File.WriteAllText(scriptPath, BuildWindowsHelperScript());

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-File");
        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add("-ProcessId");
        startInfo.ArgumentList.Add(processId.ToString());
        startInfo.ArgumentList.Add("-SetupPath");
        startInfo.ArgumentList.Add(setupPath);
        startInfo.ArgumentList.Add("-ExePath");
        startInfo.ArgumentList.Add(exePath);

        using var process = Process.Start(startInfo);
        return process == null
            ? AppUpdateApplyResult.Failed("Could not start the update installer.")
            : AppUpdateApplyResult.Ok();
    }

    private static AppUpdateApplyResult StartLinuxAppImage(string packagePath, string? appImagePath, int processId)
    {
        if (string.IsNullOrWhiteSpace(appImagePath))
            return AppUpdateApplyResult.Failed("Could not determine the AppImage path.");

        var target = Path.GetFullPath(appImagePath);
        var directory = Path.GetDirectoryName(target);
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
            return AppUpdateApplyResult.Failed("Could not determine the AppImage path.");

        try
        {
            var probe = Path.Combine(directory, ".cursorpace-update-write");
            File.WriteAllText(probe, "ok");
            File.Delete(probe);
        }
        catch
        {
            return AppUpdateApplyResult.Failed("Could not write the new AppImage next to the current file.");
        }

        return StartUnixHelper(packagePath, processId, "appimage", packagePath, target);
    }

    private static AppUpdateApplyResult StartLinuxDeb(string packagePath, int processId)
    {
        if (!File.Exists("/usr/bin/pkexec") && !File.Exists("/bin/pkexec"))
        {
            var pathPkexec = FindOnPath("pkexec");
            if (pathPkexec == null)
                return AppUpdateApplyResult.Failed("pkexec is required to install the Debian package.");
        }

        return StartUnixHelper(packagePath, processId, "deb", packagePath);
    }

    private static AppUpdateApplyResult StartMac(string packagePath, string? processPath, int processId)
    {
        if (!AppInstallDetector.TryGetMacAppBundlePath(processPath, out var bundle))
            return AppUpdateApplyResult.Failed("Could not determine the CursorPace.app path.");

        return StartUnixHelper(packagePath, processId, "mac", packagePath, bundle);
    }

    private static AppUpdateApplyResult StartUnixHelper(
        string packagePath,
        int processId,
        string action,
        params string[] args)
    {
        var scriptPath = Path.Combine(Path.GetDirectoryName(packagePath)!, "apply-update.sh");
        File.WriteAllText(scriptPath, BuildUnixHelperScript());
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(
                scriptPath,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
                | UnixFileMode.GroupRead | UnixFileMode.GroupExecute
                | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "/bin/bash",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add(processId.ToString());
        startInfo.ArgumentList.Add(action);
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);

        using var process = Process.Start(startInfo);
        return process == null
            ? AppUpdateApplyResult.Failed("Could not start the update installer.")
            : AppUpdateApplyResult.Ok();
    }

    private static string? FindOnPath(string fileName)
    {
        var path = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(path))
            return null;

        foreach (var directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = Path.Combine(directory, fileName);
            if (File.Exists(candidate))
                return candidate;
        }

        return null;
    }
}
