using CursorPace.Models;

namespace CursorPace.Services;

public interface IAppUpdateService
{
    AppInstallKind InstallKind { get; }

    bool CanInstall { get; }

    Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default);

    Task<AppUpdateDownloadResult> DownloadAndVerifyAsync(
        AppUpdateRelease release,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default);

    AppUpdateApplyResult StartApply(string verifiedPackagePath);
}
