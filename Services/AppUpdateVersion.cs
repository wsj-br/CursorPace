namespace CursorPace.Services;

public static class AppUpdateVersion
{
    public static bool TryParse(string? text, out Version version)
    {
        version = new Version(0, 0);
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var value = text.Trim();
        if (value.StartsWith('v') || value.StartsWith('V'))
            value = value[1..];

        var plus = value.IndexOf('+', StringComparison.Ordinal);
        if (plus >= 0)
            value = value[..plus];

        var dash = value.IndexOf('-', StringComparison.Ordinal);
        if (dash >= 0)
            value = value[..dash];

        if (!Version.TryParse(value, out var parsed) || parsed == null)
            return false;

        version = parsed;
        return true;
    }

    public static bool IsNewer(string latest, string current)
    {
        if (!TryParse(latest, out var latestVersion) || !TryParse(current, out var currentVersion))
            return false;

        return latestVersion > currentVersion;
    }
}
