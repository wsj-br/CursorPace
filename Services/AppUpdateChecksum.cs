using System.Security.Cryptography;

namespace CursorPace.Services;

public static class AppUpdateChecksum
{
    public static bool TryReadExpectedHash(string sha256FileText, out string hash)
    {
        hash = "";
        if (string.IsNullOrWhiteSpace(sha256FileText))
            return false;

        var line = sha256FileText.Trim();
        var newline = line.IndexOfAny(['\r', '\n']);
        if (newline >= 0)
            line = line[..newline].Trim();

        var space = line.IndexOfAny([' ', '\t']);
        var token = space >= 0 ? line[..space] : line;
        if (token.Length != 64)
            return false;

        foreach (var c in token)
        {
            if (!Uri.IsHexDigit(c))
                return false;
        }

        hash = token.ToUpperInvariant();
        return true;
    }

    public static string ComputeFileHash(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        var hash = SHA256.HashData(stream);
        return Convert.ToHexString(hash);
    }

    public static bool Matches(string filePath, string sha256FileText)
    {
        if (!TryReadExpectedHash(sha256FileText, out var expected))
            return false;

        var actual = ComputeFileHash(filePath);
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }
}
