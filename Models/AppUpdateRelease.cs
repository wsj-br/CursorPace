namespace CursorPace.Models;

public sealed record AppUpdateAsset(string Name, Uri DownloadUri);

public sealed record AppUpdateRelease(
    string Version,
    string TagName,
    Uri HtmlUri,
    IReadOnlyList<AppUpdateAsset> Assets);

public sealed record AppUpdateCheckResult(
    bool Success,
    bool UpdateAvailable,
    AppUpdateRelease? Release,
    string? ErrorMessage)
{
    public static AppUpdateCheckResult Failed(string error) =>
        new(false, false, null, error);

    public static AppUpdateCheckResult UpToDate(AppUpdateRelease release) =>
        new(true, false, release, null);

    public static AppUpdateCheckResult Available(AppUpdateRelease release) =>
        new(true, true, release, null);
}

public sealed record AppUpdateDownloadResult(
    bool Success,
    string? FilePath,
    string? ErrorMessage)
{
    public static AppUpdateDownloadResult Failed(string error) =>
        new(false, null, error);

    public static AppUpdateDownloadResult Ok(string filePath) =>
        new(true, filePath, null);
}

public sealed record AppUpdateApplyResult(bool Success, string? ErrorMessage)
{
    public static AppUpdateApplyResult Failed(string error) => new(false, error);

    public static AppUpdateApplyResult Ok() => new(true, null);
}

public sealed record AppUpdateUserMessage(string Title, string Body);
