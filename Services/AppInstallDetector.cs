using CursorPace.Models;

namespace CursorPace.Services;

public static class AppInstallDetector
{
    public const string LinuxDebRoot = "/opt/CursorPace";
    public const string LinuxDebBinary = "/opt/CursorPace/CursorPace";
    public const string LinuxDebLauncher = "/usr/bin/CursorPace";
    public const string WindowsInstallFolderName = "CursorPace";

    public static AppInstallKind DetectCurrent() =>
        Detect(
            OperatingSystem.IsWindows(),
            OperatingSystem.IsLinux(),
            OperatingSystem.IsMacOS(),
            Environment.ProcessPath,
            Environment.GetEnvironmentVariable("APPIMAGE"),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));

    public static AppInstallKind Detect(
        bool isWindows,
        bool isLinux,
        bool isMacOS,
        string? processPath,
        string? appImagePath,
        string localAppData)
    {
        if (isLinux)
        {
            if (!string.IsNullOrWhiteSpace(appImagePath))
                return AppInstallKind.LinuxAppImage;

            if (IsLinuxDebPath(processPath))
                return AppInstallKind.LinuxDeb;

            return AppInstallKind.Unpackaged;
        }

        if (isWindows)
        {
            if (IsWindowsSetupPath(processPath, localAppData))
                return AppInstallKind.WindowsSetup;

            return AppInstallKind.Unpackaged;
        }

        if (isMacOS)
        {
            if (TryGetMacAppBundlePath(processPath, out _))
                return AppInstallKind.MacApp;

            return AppInstallKind.Unpackaged;
        }

        return AppInstallKind.Unpackaged;
    }

    public static bool CanInstall(AppInstallKind kind) =>
        kind switch
        {
            AppInstallKind.WindowsSetup => true,
            AppInstallKind.LinuxAppImage => true,
            AppInstallKind.LinuxDeb => true,
            AppInstallKind.MacApp => true,
            AppInstallKind.Unpackaged => false,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown install kind.")
        };

    public static string WindowsInstallDirectory(string localAppData) =>
        Path.Combine(localAppData, "Programs", WindowsInstallFolderName);

    public static bool TryGetMacAppBundlePath(string? processPath, out string bundlePath)
    {
        bundlePath = "";
        if (string.IsNullOrWhiteSpace(processPath))
            return false;

        var normalized = processPath.Replace('\\', '/');
        const string marker = ".app/Contents/MacOS/";
        var index = normalized.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
            return false;

        bundlePath = processPath[..(index + 4)];
        return bundlePath.EndsWith(".app", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLinuxDebPath(string? processPath)
    {
        if (string.IsNullOrWhiteSpace(processPath))
            return false;

        var full = Path.GetFullPath(processPath);
        if (full.Equals(LinuxDebLauncher, StringComparison.Ordinal))
            return true;

        var root = LinuxDebRoot.TrimEnd('/') + "/";
        return full.Equals(LinuxDebBinary, StringComparison.Ordinal)
            || full.StartsWith(root, StringComparison.Ordinal);
    }

    private static bool IsWindowsSetupPath(string? processPath, string localAppData)
    {
        if (string.IsNullOrWhiteSpace(processPath) || string.IsNullOrWhiteSpace(localAppData))
            return false;

        var directory = Path.GetDirectoryName(Path.GetFullPath(processPath));
        if (string.IsNullOrWhiteSpace(directory))
            return false;

        var expected = Path.GetFullPath(WindowsInstallDirectory(localAppData));
        return string.Equals(
            directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
            expected.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
            StringComparison.OrdinalIgnoreCase);
    }
}
