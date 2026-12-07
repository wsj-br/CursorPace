using System.Diagnostics;

namespace CursorPace.Services;

public static class LinuxDesktopIntegration
{
    public const string StartupWmClass = "CursorPace";
    public const string DesktopFileName = "CursorPace.desktop";
    public const string LegacyDesktopFileName = "cursor-pace.desktop";
    public const string IconName = "cursor-pace";

    public static void EnsureUserEntry()
    {
        if (!OperatingSystem.IsLinux())
            return;

        try
        {
            var exePath = LinuxStartupRegistration.ResolveExecutablePath(
                Environment.GetEnvironmentVariable("APPIMAGE"),
                Environment.ProcessPath,
                File.Exists);
            var localShare = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var hicolor = Path.Combine(localShare, "icons", "hicolor");
            Install(
                applicationsDirectory: Path.Combine(localShare, "applications"),
                iconDestinationPath: Path.Combine(hicolor, "256x256", "apps", IconName + ".png"),
                execPath: exePath,
                iconSourcePath: ResolveBundledIconPath());
            TryUpdateIconCache(hicolor);
        }
        catch
        {
        }
    }

    public static void Install(
        string applicationsDirectory,
        string iconDestinationPath,
        string execPath,
        string? iconSourcePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationsDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(iconDestinationPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(execPath);

        var desktopPath = Path.Combine(applicationsDirectory, DesktopFileName);
        var legacyPath = Path.Combine(applicationsDirectory, LegacyDesktopFileName);
        // Older AppImages were integrated under the lowercase ID. A launcher
        // installed by an AppImage manager may also contain user customizations.
        if (File.Exists(legacyPath))
            return;

        var replacing = File.Exists(desktopPath);
        if (replacing && !IsGeneratedEntry(File.ReadAllText(desktopPath), iconDestinationPath))
            return;

        var installedIcon = false;
        if (!string.IsNullOrWhiteSpace(iconSourcePath) && File.Exists(iconSourcePath))
        {
            var iconDirectory = Path.GetDirectoryName(iconDestinationPath);
            if (!string.IsNullOrEmpty(iconDirectory))
                Directory.CreateDirectory(iconDirectory);

            File.Copy(iconSourcePath, iconDestinationPath, overwrite: true);
            installedIcon = true;
        }

        Directory.CreateDirectory(applicationsDirectory);
        var contents = BuildDesktopEntry(execPath, installedIcon ? iconDestinationPath : IconName);
        var temporaryPath = Path.Combine(applicationsDirectory, $".{DesktopFileName}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporaryPath, contents);
            File.Move(temporaryPath, desktopPath, overwrite: replacing);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static bool IsGeneratedEntry(string contents, string iconDestinationPath)
    {
        var registeredPath = LinuxStartupRegistration.TryGetRegisteredExecutable(contents);
        if (string.IsNullOrEmpty(registeredPath))
            return false;

        // Compare the entire template so edited entries are left alone.
        // Older CursorPace-generated launchers had no --show argument.
        return MatchesTemplate(iconDestinationPath) || MatchesTemplate(IconName);

        bool MatchesTemplate(string iconPath) =>
            contents == BuildDesktopEntry(registeredPath, iconPath) ||
            contents == BuildDesktopEntry(registeredPath, iconPath, legacyFormat: true);
    }

    public static string BuildDesktopEntry(string execPath, string iconPath) =>
        BuildDesktopEntry(execPath, iconPath, legacyFormat: false);

    private static string BuildDesktopEntry(string execPath, string iconPath, bool legacyFormat)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(execPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(iconPath);
        var args = legacyFormat ? string.Empty : $" {LaunchMode.ShowArgument}";
        return $"""
            [Desktop Entry]
            Type=Application
            Name=CursorPace
            Comment=Track Cursor quota across a billing cycle
            Exec="{execPath}"{args}
            TryExec={execPath}
            Icon={iconPath}
            StartupWMClass={StartupWmClass}
            Categories=Utility;
            Terminal=false

            """;
    }

    internal static string? ResolveBundledIconPath()
    {
        var candidate = Path.Combine(AppContext.BaseDirectory, "Assets", "cursor_pace.png");
        return File.Exists(candidate) ? candidate : null;
    }

    internal static void TryUpdateIconCache(string hicolorDirectory)
    {
        if (string.IsNullOrWhiteSpace(hicolorDirectory) || !Directory.Exists(hicolorDirectory))
            return;

        foreach (var tool in new[] { "gtk-update-icon-cache", "gtk-update-icon-cache-3.0" })
        {
            try
            {
                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = tool,
                    ArgumentList = { "-f", "-t", hicolorDirectory },
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                process?.WaitForExit(2000);
                return;
            }
            catch
            {
            }
        }
    }
}
