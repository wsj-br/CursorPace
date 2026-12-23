using System.Text.Json;
using CursorPace.Models;

namespace CursorPace.Services;

public static class GitHubReleaseParser
{
    public static bool TryParse(string json, out AppUpdateRelease? release, out string? error)
    {
        release = null;
        error = null;

        if (string.IsNullOrWhiteSpace(json))
        {
            error = "The GitHub release response was empty.";
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                error = "The GitHub release response was unreadable.";
                return false;
            }

            var tag = root.TryGetProperty("tag_name", out var tagElement)
                ? tagElement.GetString()
                : null;
            if (string.IsNullOrWhiteSpace(tag) || !AppUpdateVersion.TryParse(tag, out _))
            {
                error = "The GitHub release is missing a version tag.";
                return false;
            }

            var html = root.TryGetProperty("html_url", out var htmlElement)
                ? htmlElement.GetString()
                : null;
            if (string.IsNullOrWhiteSpace(html) || !Uri.TryCreate(html, UriKind.Absolute, out var htmlUri))
                htmlUri = AppInfo.ReleasesUri;

            var assets = new List<AppUpdateAsset>();
            if (root.TryGetProperty("assets", out var assetsElement) && assetsElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var asset in assetsElement.EnumerateArray())
                {
                    var name = asset.TryGetProperty("name", out var nameElement) ? nameElement.GetString() : null;
                    var url = asset.TryGetProperty("browser_download_url", out var urlElement)
                        ? urlElement.GetString()
                        : null;
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(url))
                        continue;
                    if (!Uri.TryCreate(url, UriKind.Absolute, out var downloadUri))
                        continue;
                    assets.Add(new AppUpdateAsset(name, downloadUri));
                }
            }

            var version = tag.StartsWith('v') || tag.StartsWith('V') ? tag[1..] : tag;
            release = new AppUpdateRelease(version, tag, htmlUri, assets);
            return true;
        }
        catch (JsonException)
        {
            error = "The GitHub release response was unreadable.";
            return false;
        }
    }
}
