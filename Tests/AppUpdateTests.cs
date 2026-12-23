using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using CursorPace.Models;
using CursorPace.Services;

namespace CursorPace.Tests;

public class AppUpdateTests
{
    [Theory]
    [InlineData("v0.5.2", "0.5.1", true)]
    [InlineData("0.5.1", "0.5.1", false)]
    [InlineData("0.5.0", "0.5.1", false)]
    [InlineData("v1.0.0", "0.9.9", true)]
    public void IsNewer_ComparesNormalizedVersions(string latest, string current, bool expected)
    {
        Assert.Equal(expected, AppUpdateVersion.IsNewer(latest, current));
    }

    [Fact]
    public void TryParse_StripsTagPrefixAndSuffix()
    {
        Assert.True(AppUpdateVersion.TryParse("v0.5.2+abc", out var version));
        Assert.Equal(new Version(0, 5, 2), version);
    }

    [Fact]
    public void Parser_ReadsTagAndAssets()
    {
        const string json = """
            {
              "tag_name": "v0.6.0",
              "html_url": "https://github.com/wsj-br/CursorPace/releases/tag/v0.6.0",
              "assets": [
                {
                  "name": "CursorPace-0.6.0-linux-x64.AppImage",
                  "browser_download_url": "https://example.test/app.AppImage"
                },
                {
                  "name": "CursorPace-0.6.0-linux-x64.AppImage.sha256",
                  "browser_download_url": "https://example.test/app.AppImage.sha256"
                }
              ]
            }
            """;

        Assert.True(GitHubReleaseParser.TryParse(json, out var release, out var error));
        Assert.Null(error);
        Assert.NotNull(release);
        Assert.Equal("0.6.0", release.Version);
        Assert.Equal("v0.6.0", release.TagName);
        Assert.Equal(2, release.Assets.Count);
        Assert.Equal("CursorPace-0.6.0-linux-x64.AppImage", release.Assets[0].Name);
    }

    [Fact]
    public void Parser_RejectsMissingTag()
    {
        Assert.False(GitHubReleaseParser.TryParse("""{"assets":[]}""", out var release, out var error));
        Assert.Null(release);
        Assert.Equal("The GitHub release is missing a version tag.", error);
    }

    [Theory]
    [InlineData(AppInstallKind.WindowsSetup, "win-x64", "CursorPace-0.6.0-win-x64-setup.exe")]
    [InlineData(AppInstallKind.LinuxAppImage, "linux-x64", "CursorPace-0.6.0-linux-x64.AppImage")]
    [InlineData(AppInstallKind.LinuxDeb, "linux-arm64", "CursorPace-0.6.0-linux-arm64.deb")]
    [InlineData(AppInstallKind.MacApp, "osx-arm64", "CursorPace-0.6.0-osx-arm64.dmg")]
    [InlineData(AppInstallKind.Unpackaged, "linux-x64", null)]
    public void AssetFileName_MatchesReleasePattern(AppInstallKind kind, string rid, string? expected)
    {
        Assert.Equal(expected, AppUpdateAssets.AssetFileName("0.6.0", kind, rid));
    }

    [Fact]
    public void RuntimeRid_UsesOsAndArchitecture()
    {
        Assert.Equal("win-x64", AppUpdateAssets.RuntimeRid(true, false, false, Architecture.X64));
        Assert.Equal("", AppUpdateAssets.RuntimeRid(true, false, false, Architecture.Arm64));
        Assert.Equal("linux-arm64", AppUpdateAssets.RuntimeRid(false, true, false, Architecture.Arm64));
        Assert.Equal("osx-x64", AppUpdateAssets.RuntimeRid(false, false, true, Architecture.X64));
    }

    [Fact]
    public void Detect_LinuxAppImageWinsOverDebPath()
    {
        var kind = AppInstallDetector.Detect(
            isWindows: false,
            isLinux: true,
            isMacOS: false,
            processPath: "/tmp/.mount_Cursor/usr/bin/CursorPace",
            appImagePath: "/home/user/CursorPace.AppImage",
            localAppData: "/home/user/.local/share");
        Assert.Equal(AppInstallKind.LinuxAppImage, kind);
    }

    [Fact]
    public void Detect_LinuxDebFromOptPath()
    {
        var kind = AppInstallDetector.Detect(
            false, true, false, "/opt/CursorPace/CursorPace", null, "/home/user/.local/share");
        Assert.Equal(AppInstallKind.LinuxDeb, kind);
    }

    [Fact]
    public void Detect_WindowsSetupFromPerUserInstallDir()
    {
        var local = Path.Combine(Path.GetTempPath(), "cursorpace-local");
        var exe = Path.Combine(local, "Programs", "CursorPace", "CursorPace.exe");
        var kind = AppInstallDetector.Detect(true, false, false, exe, null, local);
        Assert.Equal(AppInstallKind.WindowsSetup, kind);
    }

    [Fact]
    public void Detect_MacAppFromBundlePath()
    {
        var kind = AppInstallDetector.Detect(
            false,
            false,
            true,
            "/Applications/CursorPace.app/Contents/MacOS/CursorPace",
            null,
            "/Users/user/Library/Application Support");
        Assert.Equal(AppInstallKind.MacApp, kind);
        Assert.True(AppInstallDetector.TryGetMacAppBundlePath(
            "/Applications/CursorPace.app/Contents/MacOS/CursorPace",
            out var bundle));
        Assert.Equal("/Applications/CursorPace.app", bundle);
    }

    [Fact]
    public void Detect_UnpackagedDotnetRun()
    {
        var kind = AppInstallDetector.Detect(
            false, true, false, "/home/user/src/CursorPace/bin/Debug/net10.0/CursorPace", null, "/tmp");
        Assert.Equal(AppInstallKind.Unpackaged, kind);
        Assert.False(AppInstallDetector.CanInstall(kind));
    }

    [Fact]
    public void Checksum_AcceptsUppercaseSidecarAndRejectsMismatch()
    {
        var directory = Path.Combine(Path.GetTempPath(), "cursorpace-update-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory, "pkg.bin");
            File.WriteAllText(path, "cursorpace");
            var hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            Assert.True(AppUpdateChecksum.Matches(path, hash + "  pkg.bin\n"));
            Assert.False(AppUpdateChecksum.Matches(path, new string('0', 64) + "  pkg.bin\n"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsync_ReportsNewerRelease()
    {
        var handler = new StubHandler(_ => JsonResponse("""
            {
              "tag_name": "v9.9.9",
              "html_url": "https://github.com/wsj-br/CursorPace/releases/tag/v9.9.9",
              "assets": []
            }
            """));
        var service = CreateService(handler, currentVersion: "0.5.1");

        var result = await service.CheckAsync();

        Assert.True(result.Success);
        Assert.True(result.UpdateAvailable);
        Assert.Equal("9.9.9", result.Release!.Version);
    }

    [Fact]
    public async Task DownloadAndVerifyAsync_RejectsChecksumMismatch()
    {
        var directory = Path.Combine(Path.GetTempPath(), "cursorpace-update-dl-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var payload = Encoding.UTF8.GetBytes("not-the-real-package");
            var handler = new StubHandler(request =>
            {
                var path = request.RequestUri!.AbsolutePath;
                if (path.EndsWith(".sha256", StringComparison.Ordinal))
                    return TextResponse(new string('A', 64) + "  pkg.AppImage\n");
                return BytesResponse(payload);
            });
            var service = CreateService(
                handler,
                currentVersion: "0.5.1",
                installKind: AppInstallKind.LinuxAppImage,
                rid: "linux-x64",
                updatesDirectory: directory);
            var release = new AppUpdateRelease(
                "9.9.9",
                "v9.9.9",
                AppInfo.ReleasesUri,
                [
                    new AppUpdateAsset("CursorPace-9.9.9-linux-x64.AppImage", new Uri("https://example.test/pkg.AppImage")),
                    new AppUpdateAsset("CursorPace-9.9.9-linux-x64.AppImage.sha256", new Uri("https://example.test/pkg.AppImage.sha256"))
                ]);

            var result = await service.DownloadAndVerifyAsync(release);

            Assert.False(result.Success);
            Assert.Equal("The downloaded update failed the checksum check.", result.ErrorMessage);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void HelperScripts_WaitForProcessThenRelaunch()
    {
        var windows = AppUpdateInstaller.BuildWindowsHelperScript();
        Assert.Contains("Wait-Process", windows, StringComparison.Ordinal);
        Assert.Contains("/VERYSILENT", windows, StringComparison.Ordinal);
        Assert.Contains("--show", windows, StringComparison.Ordinal);

        var unix = AppUpdateInstaller.BuildUnixHelperScript();
        Assert.Contains("pkexec", unix, StringComparison.Ordinal);
        Assert.Contains("hdiutil attach", unix, StringComparison.Ordinal);
        Assert.Contains("APPIMAGELAUNCHER_DISABLE=1", unix, StringComparison.Ordinal);
        Assert.Contains("--show", unix, StringComparison.Ordinal);
    }

    private static AppUpdateService CreateService(
        HttpMessageHandler handler,
        string currentVersion,
        AppInstallKind installKind = AppInstallKind.LinuxAppImage,
        string rid = "linux-x64",
        string? updatesDirectory = null) =>
        new(
            new HttpClient(handler),
            currentVersion,
            installKind,
            rid,
            updatesDirectory ?? Path.Combine(Path.GetTempPath(), "cursorpace-updates"),
            "/tmp/CursorPace.AppImage",
            "/tmp/CursorPace.AppImage",
            Environment.ProcessId);

    private static HttpResponseMessage JsonResponse(string json) =>
        new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private static HttpResponseMessage TextResponse(string text) =>
        new(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8, "text/plain") };

    private static HttpResponseMessage BytesResponse(byte[] bytes) =>
        new(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
