using System.Globalization;
using System.Text.Json;

namespace CursorPace.Services;

public static class UiLocales
{
    internal const string EnglishUsLabel = "English (US)";
    internal const string EnglishUkCode = "en-GB";
    internal const string EnglishUkLabel = "English (UK)";
    internal const string EnglishUkEnglishName = "English (United Kingdom)";

    private static readonly JsonSerializerOptions ManifestOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static string Normalize(string? code)
    {
        var canonical = CanonicalOrNull(code);
        return canonical ?? SourceLocale;
    }

    public static string Resolve(string? code)
    {
        return CanonicalOrNull(code) ?? DetectFromOs();
    }

    public static string DetectFromOs()
    {
        return MatchCulture(CultureInfo.CurrentUICulture);
    }

    internal static string MatchCulture(CultureInfo culture)
    {
        if (string.Equals(culture.TwoLetterISOLanguageName, "en", StringComparison.OrdinalIgnoreCase))
            return MatchEnglish(culture);

        var current = culture;
        while (true)
        {
            var matched = CanonicalOrNull(current.Name);
            if (matched != null)
                return matched;

            var parent = current.Parent;
            if (string.IsNullOrEmpty(parent.Name) || parent.Name == current.Name)
                break;
            current = parent;
        }

        var language = culture.TwoLetterISOLanguageName;
        if (string.Equals(language, "pt", StringComparison.OrdinalIgnoreCase)
            && CanonicalOrNull("pt-BR") != null)
            return "pt-BR";

        if (string.Equals(language, "zh", StringComparison.OrdinalIgnoreCase))
        {
            var script = culture.Name.Contains("Hant", StringComparison.OrdinalIgnoreCase)
                || culture.Name.EndsWith("TW", StringComparison.OrdinalIgnoreCase)
                || culture.Name.EndsWith("HK", StringComparison.OrdinalIgnoreCase)
                || culture.Name.EndsWith("MO", StringComparison.OrdinalIgnoreCase)
                ? "zh-Hant"
                : "zh-Hans";
            var matched = CanonicalOrNull(script);
            if (matched != null)
                return matched;
        }

        return SourceLocale;
    }

    private static string MatchEnglish(CultureInfo culture)
    {
        var exact = CanonicalOrNull(culture.Name);
        if (exact != null && !string.Equals(exact, SourceLocale, StringComparison.OrdinalIgnoreCase))
            return exact;

        if (string.Equals(culture.Name, SourceLocale, StringComparison.OrdinalIgnoreCase)
            || string.Equals(culture.Name, "en-US", StringComparison.OrdinalIgnoreCase))
            return SourceLocale;

        var pattern = culture.DateTimeFormat.ShortDatePattern.TrimStart();
        if (pattern.StartsWith("d", StringComparison.OrdinalIgnoreCase)
            && CanonicalOrNull(EnglishUkCode) != null)
            return EnglishUkCode;

        return SourceLocale;
    }

    public static string? CanonicalOrNull(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        var trimmed = code.Trim().Replace('_', '-');
        foreach (var locale in SupportedLocales)
        {
            if (string.Equals(locale.Code, trimmed, StringComparison.OrdinalIgnoreCase))
                return locale.Code;
        }

        return null;
    }

    public static bool TryApplyFromDisk()
    {
        var path = FindManifest(AppContext.BaseDirectory)
            ?? FindManifest(Directory.GetCurrentDirectory());
        return TryApplyManifest(path);
    }

    internal static bool TryApplyManifest(string? path)
    {
        if (path != null)
        {
            try
            {
                var locales = Parse(File.ReadAllText(path));
                if (locales == null)
                    return false;

                Apply(locales);
                return true;
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        var embedded = ReadEmbeddedManifest();
        if (embedded != null)
        {
            var locales = Parse(embedded);
            if (locales != null)
            {
                Apply(locales);
                return true;
            }
        }

        Apply(new[] { SourceLanguage() });
        return false;
    }

    private static void Apply(LocaleInfo[] locales)
    {
        Configure(new I18nOptions
        {
            SourceLocale = SourceLocale,
            Locales = WithFormattingLocales(locales)
        });
    }

    // Translation catalogs stay on `en`. The Language menu labels that source
    // locale English (US) and adds English (UK) so date and hour formats can
    // follow en-GB while the UI strings stay English.
    private static LocaleInfo[] WithFormattingLocales(LocaleInfo[] locales)
    {
        var result = new List<LocaleInfo>(locales.Length + 1);
        var sawUk = false;
        foreach (var locale in locales)
        {
            if (string.Equals(locale.Code, EnglishUkCode, StringComparison.OrdinalIgnoreCase))
            {
                if (!sawUk)
                {
                    result.Add(EnglishUk());
                    sawUk = true;
                }
                continue;
            }

            if (string.Equals(locale.Code, SourceLocale, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(EnglishUs());
                if (!sawUk && !ContainsCode(locales, EnglishUkCode))
                {
                    result.Add(EnglishUk());
                    sawUk = true;
                }
                continue;
            }

            result.Add(locale);
        }

        return result.ToArray();
    }

    private static bool ContainsCode(LocaleInfo[] locales, string code)
    {
        foreach (var locale in locales)
        {
            if (string.Equals(locale.Code, code, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static LocaleInfo EnglishUs() => new(SourceLocale, EnglishUsLabel, EnglishUsLabel);

    private static LocaleInfo EnglishUk() => new(EnglishUkCode, EnglishUkLabel, EnglishUkEnglishName);

    private static LocaleInfo SourceLanguage()
    {
        foreach (var locale in SupportedLocales)
        {
            if (string.Equals(locale.Code, SourceLocale, StringComparison.OrdinalIgnoreCase))
                return locale;
        }

        return EnglishUs();
    }

    // bin/Debug/net10.0 is three levels down from the repo, and the test output is four.
    // A published install has no repo parent and reads the embedded manifest instead.
    internal static string? FindManifest(string? startDirectory)
    {
        if (string.IsNullOrWhiteSpace(startDirectory))
            return null;

        DirectoryInfo? dir;
        try
        {
            dir = new DirectoryInfo(startDirectory);
        }
        catch (ArgumentException)
        {
            return null;
        }

        for (var depth = 0; dir != null && depth < 8; depth++, dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "locales", "ui-languages.json");
            if (File.Exists(candidate))
                return candidate;
        }

        return null;
    }

    private static string? ReadEmbeddedManifest()
    {
        var assembly = typeof(UiLocales).Assembly;
        foreach (var name in assembly.GetManifestResourceNames())
        {
            if (!name.EndsWith("ui-languages.json", StringComparison.OrdinalIgnoreCase))
                continue;

            using var stream = assembly.GetManifestResourceStream(name);
            if (stream == null)
                return null;

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        return null;
    }

    private static LocaleInfo[]? Parse(string json)
    {
        ManifestEntry[]? entries;
        try
        {
            entries = JsonSerializer.Deserialize<ManifestEntry[]>(json, ManifestOptions);
        }
        catch (JsonException)
        {
            return null;
        }

        if (entries == null || entries.Length == 0)
            return null;

        var locales = new List<LocaleInfo>();
        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Code))
                continue;

            var code = entry.Code.Trim().Replace('_', '-');
            if (locales.Exists(locale => string.Equals(locale.Code, code, StringComparison.OrdinalIgnoreCase)))
                continue;

            var native = string.IsNullOrWhiteSpace(entry.Label) ? code : entry.Label.Trim();
            var english = string.IsNullOrWhiteSpace(entry.EnglishName) ? native : entry.EnglishName.Trim();
            locales.Add(new LocaleInfo(code, native, english));
        }

        return locales.Count == 0 ? null : locales.ToArray();
    }

    private sealed class ManifestEntry
    {
        public string? Code { get; set; }
        public string? Label { get; set; }
        public string? EnglishName { get; set; }
    }
}
