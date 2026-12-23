using System.Runtime.InteropServices;
using CursorPace.Models;

namespace CursorPace.Services;

public static class AppUpdateAssets
{
    public static string RuntimeRid(
        bool isWindows,
        bool isLinux,
        bool isMacOS,
        Architecture architecture)
    {
        var arch = architecture switch
        {
            Architecture.Arm64 => "arm64",
            Architecture.X64 => "x64",
            _ => ""
        };

        if (string.IsNullOrEmpty(arch))
            return "";

        if (isWindows)
            return arch == "x64" ? "win-x64" : "";

        if (isLinux)
            return "linux-" + arch;

        if (isMacOS)
            return "osx-" + arch;

        return "";
    }

    public static string? AssetFileName(string version, AppInstallKind kind, string rid)
    {
        if (string.IsNullOrWhiteSpace(version) || string.IsNullOrWhiteSpace(rid))
            return null;

        return kind switch
        {
            AppInstallKind.WindowsSetup => rid == "win-x64"
                ? $"CursorPace-{version}-win-x64-setup.exe"
                : null,
            AppInstallKind.LinuxAppImage => rid.StartsWith("linux-", StringComparison.Ordinal)
                ? $"CursorPace-{version}-{rid}.AppImage"
                : null,
            AppInstallKind.LinuxDeb => rid.StartsWith("linux-", StringComparison.Ordinal)
                ? $"CursorPace-{version}-{rid}.deb"
                : null,
            AppInstallKind.MacApp => rid.StartsWith("osx-", StringComparison.Ordinal)
                ? $"CursorPace-{version}-{rid}.dmg"
                : null,
            AppInstallKind.Unpackaged => null,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown install kind.")
        };
    }

    public static AppUpdateAsset? FindAsset(AppUpdateRelease release, string assetFileName)
    {
        ArgumentNullException.ThrowIfNull(release);
        ArgumentException.ThrowIfNullOrWhiteSpace(assetFileName);

        foreach (var asset in release.Assets)
        {
            if (string.Equals(asset.Name, assetFileName, StringComparison.Ordinal))
                return asset;
        }

        return null;
    }
}
