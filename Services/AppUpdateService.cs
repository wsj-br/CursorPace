using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using CursorPace.Models;

namespace CursorPace.Services;

public sealed class AppUpdateService : IAppUpdateService
{
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan DownloadTimeout = TimeSpan.FromMinutes(10);

    private readonly HttpClient _http;
    private readonly string _currentVersion;
    private readonly AppInstallKind _installKind;
    private readonly string _rid;
    private readonly string _updatesDirectory;
    private readonly string? _processPath;
    private readonly string? _appImagePath;
    private readonly int _processId;

    public AppUpdateService()
        : this(
            CreateHttpClient(),
            AppInfo.Current.Version,
            AppInstallDetector.DetectCurrent(),
            AppUpdateAssets.RuntimeRid(
                OperatingSystem.IsWindows(),
                OperatingSystem.IsLinux(),
                OperatingSystem.IsMacOS(),
                RuntimeInformation.OSArchitecture),
            Path.Combine(WebViewProfilePaths.AppDataDirectory, "updates"),
            Environment.ProcessPath,
            Environment.GetEnvironmentVariable("APPIMAGE"),
            Environment.ProcessId)
    {
    }

    public AppUpdateService(
        HttpClient httpClient,
        string currentVersion,
        AppInstallKind installKind,
        string rid,
        string updatesDirectory,
        string? processPath,
        string? appImagePath,
        int processId)
    {
        _http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        ArgumentException.ThrowIfNullOrWhiteSpace(currentVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(updatesDirectory);
        _currentVersion = currentVersion;
        _installKind = installKind;
        _rid = rid ?? "";
        _updatesDirectory = updatesDirectory;
        _processPath = processPath;
        _appImagePath = appImagePath;
        _processId = processId;
    }

    public AppInstallKind InstallKind => _installKind;

    public bool CanInstall => AppInstallDetector.CanInstall(_installKind);

    public async Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = CreateRequest(HttpMethod.Get, new Uri(AppInfo.LatestReleaseApiUrl));
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(CheckTimeout);
            using var response = await _http.SendAsync(request, timeout.Token).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return AppUpdateCheckResult.Failed("Could not check for updates.");

            var json = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
            if (!GitHubReleaseParser.TryParse(json, out var release, out var error) || release == null)
                return AppUpdateCheckResult.Failed(error ?? "The GitHub release response was unreadable.");

            return AppUpdateVersion.IsNewer(release.Version, _currentVersion)
                ? AppUpdateCheckResult.Available(release)
                : AppUpdateCheckResult.UpToDate(release);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return AppUpdateCheckResult.Failed("The update check timed out.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return AppUpdateCheckResult.Failed("Could not check for updates.");
        }
    }

    public async Task<AppUpdateDownloadResult> DownloadAndVerifyAsync(
        AppUpdateRelease release,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(release);

        var assetName = AppUpdateAssets.AssetFileName(release.Version, _installKind, _rid);
        if (assetName == null)
            return AppUpdateDownloadResult.Failed("This release does not include a package for this install.");

        var asset = AppUpdateAssets.FindAsset(release, assetName);
        var hashAsset = AppUpdateAssets.FindAsset(release, assetName + ".sha256");
        if (asset == null || hashAsset == null)
            return AppUpdateDownloadResult.Failed("This release does not include a package for this install.");

        try
        {
            Directory.CreateDirectory(_updatesDirectory);
            var packagePath = Path.Combine(_updatesDirectory, asset.Name);
            var hashPath = packagePath + ".sha256";

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(DownloadTimeout);

            var hashText = await DownloadTextAsync(hashAsset.DownloadUri, timeout.Token).ConfigureAwait(false);
            await File.WriteAllTextAsync(hashPath, hashText, timeout.Token).ConfigureAwait(false);
            await DownloadFileAsync(asset.DownloadUri, packagePath, progress, timeout.Token).ConfigureAwait(false);

            if (!AppUpdateChecksum.Matches(packagePath, hashText))
            {
                TryDelete(packagePath);
                TryDelete(hashPath);
                return AppUpdateDownloadResult.Failed("The downloaded update failed the checksum check.");
            }

            progress?.Report(1);
            return AppUpdateDownloadResult.Ok(packagePath);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return AppUpdateDownloadResult.Failed("The update download timed out.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return AppUpdateDownloadResult.Failed("Could not download the update.");
        }
    }

    public AppUpdateApplyResult StartApply(string verifiedPackagePath) =>
        AppUpdateInstaller.StartApply(
            _installKind,
            verifiedPackagePath,
            _processPath,
            _appImagePath,
            _processId);

    private async Task<string> DownloadTextAsync(Uri uri, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, uri);
        using var response = await _http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DownloadFileAsync(
        Uri uri,
        string destinationPath,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, uri);
        using var response = await _http.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var total = response.Content.Headers.ContentLength;
        await using var input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var output = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
        var buffer = new byte[81920];
        long readTotal = 0;
        int read;
        while ((read = await input.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false)) > 0)
        {
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
            readTotal += read;
            if (total is > 0)
                progress?.Report(Math.Clamp(readTotal / (double)total.Value, 0, 0.99));
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, Uri uri)
    {
        var request = new HttpRequestMessage(method, uri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.UserAgent.ParseAdd("CursorPace/" + _currentVersion);
        return request;
    }

    private static HttpClient CreateHttpClient()
    {
        var http = new HttpClient { Timeout = DownloadTimeout };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("CursorPace/" + AppInfo.Current.Version);
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        return http;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
        }
    }
}
