using CursorPace.Services;

namespace CursorPace.Tests;

public class LinuxDesktopIntegrationTests
{
    [Fact]
    public void BuildDesktopEntry_UsesAbsoluteIconAndStartupWmClass()
    {
        var text = LinuxDesktopIntegration.BuildDesktopEntry(
            "/home/user/Apps/CursorPace.AppImage",
            "/home/user/.local/share/icons/hicolor/256x256/apps/cursor-pace.png");

        Assert.Contains("StartupWMClass=CursorPace", text);
        Assert.Contains("Icon=/home/user/.local/share/icons/hicolor/256x256/apps/cursor-pace.png", text);
        Assert.Contains("Exec=\"/home/user/Apps/CursorPace.AppImage\" --show\n", text);
        Assert.Contains("TryExec=/home/user/Apps/CursorPace.AppImage", text);
        Assert.DoesNotContain("NoDisplay", text);
    }

    [Fact]
    public void Install_WritesDesktopFileMatchingWmClassAndCopiesIcon()
    {
        var root = Path.Combine(Path.GetTempPath(), "CursorPaceDesktop-" + Guid.NewGuid().ToString("N"));
        var applications = Path.Combine(root, "applications");
        var iconDestination = Path.Combine(root, "icons", "cursor-pace.png");
        var iconSource = Path.Combine(root, "source.png");
        Directory.CreateDirectory(root);
        Directory.CreateDirectory(applications);
        File.WriteAllBytes(iconSource, [1, 2, 3, 4]);

        try
        {
            LinuxDesktopIntegration.Install(
                applications,
                iconDestination,
                "/opt/CursorPace/CursorPace",
                iconSource);

            var desktopPath = Path.Combine(applications, LinuxDesktopIntegration.DesktopFileName);
            var text = File.ReadAllText(desktopPath);
            Assert.Equal("CursorPace.desktop", LinuxDesktopIntegration.DesktopFileName);
            Assert.Contains("StartupWMClass=CursorPace", text);
            Assert.Contains($"Icon={iconDestination}", text);
            Assert.Contains("Exec=\"/opt/CursorPace/CursorPace\" --show\n", text);
            Assert.True(File.Exists(iconDestination));
            Assert.Equal(File.ReadAllBytes(iconSource), File.ReadAllBytes(iconDestination));
            Assert.False(File.Exists(Path.Combine(applications, LinuxDesktopIntegration.LegacyDesktopFileName)));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Theory]
    [InlineData(LinuxDesktopIntegration.LegacyDesktopFileName)]
    [InlineData(LinuxDesktopIntegration.DesktopFileName)]
    public void Install_LeavesManagerLauncherIntactWithoutCreatingAnother(string fileName)
    {
        var root = Directory.CreateTempSubdirectory("CursorPaceDesktop-");
        try
        {
            var path = Path.Combine(root.FullName, fileName);
            const string contents = """
                [Desktop Entry]
                Type=Application
                Name=CursorPace (managed)
                Exec="/home/user/Applications/CursorPace"
                Icon=/home/user/.local/share/icons/cursor-pace.png
                StartupWMClass=CursorPace
                Actions=Uninstall;

                [Desktop Action Uninstall]
                Name=Move to Trash
                Exec=app-manager --uninstall CursorPace
                """;
            File.WriteAllText(path, contents);

            LinuxDesktopIntegration.Install(root.FullName, "/unused/icon.png", "/opt/CursorPace/CursorPace", null);

            Assert.Equal(path, Assert.Single(Directory.GetFiles(root.FullName)));
            Assert.Equal(contents, File.ReadAllText(path));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Install_RefreshesUnmodifiedGeneratedLauncher(bool legacyFormat)
    {
        var root = Directory.CreateTempSubdirectory("CursorPaceDesktop-");
        try
        {
            var path = Path.Combine(root.FullName, LinuxDesktopIntegration.DesktopFileName);
            var iconPath = Path.Combine(root.FullName, "cursor-pace.png");
            var original = LinuxDesktopIntegration.BuildDesktopEntry("/old/CursorPace.AppImage", LinuxDesktopIntegration.IconName);
            File.WriteAllText(path, legacyFormat ? original.Replace(" --show\n", "\n") : original);

            LinuxDesktopIntegration.Install(root.FullName, iconPath, "/new/CursorPace.AppImage", null);

            Assert.Equal(LinuxDesktopIntegration.BuildDesktopEntry("/new/CursorPace.AppImage", LinuxDesktopIntegration.IconName), File.ReadAllText(path));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public void Install_WhenIconSourceMissing_FallsBackToThemedIconName()
    {
        var root = Path.Combine(Path.GetTempPath(), "CursorPaceDesktop-" + Guid.NewGuid().ToString("N"));
        var applications = Path.Combine(root, "applications");
        var iconDestination = Path.Combine(root, "icons", "cursor-pace.png");

        try
        {
            LinuxDesktopIntegration.Install(
                applications,
                iconDestination,
                "/usr/bin/CursorPace",
                iconSourcePath: Path.Combine(root, "missing.png"));

            var text = File.ReadAllText(Path.Combine(applications, LinuxDesktopIntegration.DesktopFileName));
            Assert.Contains("Icon=cursor-pace", text);
            Assert.False(File.Exists(iconDestination));
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }
}
