using System.Diagnostics;

namespace CursorPace.Services;

public static class UrlOpener
{
    public static bool TryOpen(Uri uri, out string? error)
    {
        ArgumentNullException.ThrowIfNull(uri);

        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = uri.AbsoluteUri,
                UseShellExecute = true
            };
            Process.Start(startInfo);
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = string.IsNullOrWhiteSpace(ex.Message)
                ? "Could not open the download page."
                : ex.Message;
            return false;
        }
    }
}
