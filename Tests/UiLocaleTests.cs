using System.Globalization;
using CursorPace.Models;
using CursorPace.Services;
using CursorPace.ViewModels;

namespace CursorPace.Tests;

public sealed class UiLocaleTests : IDisposable
{
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
    private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "cursorpace-ui-locale-" + Guid.NewGuid().ToString("N"));

    public UiLocaleTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void TargetLocale_TranslatesCaptionAndValidation_AndKeepsStoredTheme()
    {
        var store = new JsonPlanStore(_directory);
        store.Save(new AppSettings { ThemeMode = UiThemeMode.Light });

        File.WriteAllText(Path.Combine(_directory, "es.json"), """
            {
              "Could not write the backup file.": "No se pudo escribir el archivo de copia de seguridad.",
              "Light": "Claro",
              "Saved to {0}": "Guardado en {0}",
              "This sentence is not in the catalog.": ""
            }
            """);
        I18n.Configure(new I18nOptions
        {
            SourceLocale = "en",
            FlatDirectory = _directory,
            Strict = false
        });
        var spanish = CultureInfo.GetCultureInfo("es");
        CultureInfo.CurrentCulture = spanish;
        CultureInfo.CurrentUICulture = spanish;
        I18n.SetLocale("es");

        Assert.Equal("Claro", new ThemeModeChoice(UiThemeMode.Light).ToString());
        Assert.Equal(
            "No se pudo escribir el archivo de copia de seguridad.",
            UiText.Translate("Could not write the backup file."));
        Assert.Equal("Guardado en /tmp/notes.zip", I18n.T("Saved to {0}", "/tmp/notes.zip"));
        Assert.Equal("This sentence is not in the catalog.", I18n.T("This sentence is not in the catalog."));

        var vm = new MainViewModel(
            new FixedClock(new DateTime(2026, 8, 18, 12, 0, 0)),
            new CycleCalculator(),
            store,
            new NoOpStartup(),
            new IdleSync(),
            new DataBackupService(store, new EmptySampleStore()),
            new IdleRemoteSync(),
            new IdleAppUpdate(),
            new InlineDispatcher());
        Assert.False(vm.TryWriteBackup(new ThrowOnWriteStream(), out var error));
        Assert.Equal("No se pudo escribir el archivo de copia de seguridad.", error);

        vm.UiLocale = "es";
        Assert.Equal(UiThemeMode.Light, vm.ThemeMode);
        Assert.Equal("es", vm.UiLocale);
        var json = JsonPlanStore.Serialize(store.Load());
        Assert.Contains("\"themeMode\": \"Light\"", json, StringComparison.Ordinal);
        Assert.Contains("\"uiLocale\": \"es\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Claro", json, StringComparison.Ordinal);
    }

    [Fact]
    public void EnglishUk_KeepsEnglishStrings_AndUsesUkDateAndHourFormats()
    {
        var store = new JsonPlanStore(_directory);
        var before = I18n.SupportedLocales.ToArray();
        try
        {
            Assert.True(UiLocales.TryApplyManifest(null));
            var vm = new MainViewModel(
                new FixedClock(new DateTime(2026, 8, 18, 12, 0, 0)),
                new CycleCalculator(),
                store,
                new NoOpStartup(),
                new IdleSync(),
                new DataBackupService(store, new EmptySampleStore()),
                new IdleRemoteSync(),
                new IdleAppUpdate(),
                new InlineDispatcher());

            vm.UiLocale = "en-GB";
            Assert.Equal("en-GB", vm.UiLocale);
            Assert.Equal("en-GB", CultureInfo.CurrentCulture.Name);
            Assert.Equal("Light", new ThemeModeChoice(UiThemeMode.Light).ToString());
            var sample = new DateTime(2026, 12, 23, 15, 4, 0);
            var uk = CultureInfo.GetCultureInfo("en-GB");
            Assert.Equal(sample.ToString("t", uk), sample.ToString("t", CultureInfo.CurrentCulture));
            Assert.Equal(sample.ToString("d", uk), sample.ToString("d", CultureInfo.CurrentCulture));
            Assert.DoesNotContain("PM", sample.ToString("t", CultureInfo.CurrentCulture), StringComparison.OrdinalIgnoreCase);

            vm.UiLocale = "en";
            Assert.Equal("en", vm.UiLocale);
            Assert.Equal("en", CultureInfo.CurrentCulture.Name);
            var us = CultureInfo.GetCultureInfo("en");
            Assert.Equal(sample.ToString("t", us), sample.ToString("t", CultureInfo.CurrentCulture));
            Assert.Contains("PM", sample.ToString("t", CultureInfo.CurrentCulture), StringComparison.OrdinalIgnoreCase);
            Assert.Contains(vm.LanguageOptions, choice => choice.Code == "en" && choice.ToString() == "English (US)");
            Assert.Contains(vm.LanguageOptions, choice => choice.Code == "en-GB" && choice.ToString() == "English (UK)");
        }
        finally
        {
            I18n.Configure(new I18nOptions { Locales = before });
        }
    }

    [Fact]
    public void InstallLayout_FindsManifestBesideTheApp()
    {
        var root = Path.Combine(Path.GetTempPath(), "cursorpace-locales-" + Guid.NewGuid().ToString("N"));
        var locales = Path.Combine(root, "locales");
        Directory.CreateDirectory(locales);
        var manifest = Path.Combine(locales, "ui-languages.json");
        File.WriteAllText(manifest, """
            [
              {"code":"en","label":"English","englishName":"English"},
              {"code":"ja","label":"日本語","englishName":"Japanese"}
            ]
            """);
        try
        {
            Assert.Equal(manifest, UiLocales.FindManifest(root));
            var before = I18n.SupportedLocales.ToArray();
            try
            {
                Assert.True(UiLocales.TryApplyManifest(manifest));
                Assert.Equal(["en", "en-GB", "ja"], I18n.SupportedLocales.Select(locale => locale.Code).ToArray());
                Assert.Equal("English (US)", I18n.SupportedLocales[0].NativeName);
                Assert.Equal("English (UK)", I18n.SupportedLocales[1].NativeName);
            }
            finally
            {
                I18n.Configure(new I18nOptions { Locales = before });
            }
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Theory]
    [InlineData("en-GB", "en-GB")]
    [InlineData("en-US", "en")]
    [InlineData("en-AU", "en-GB")]
    [InlineData("de-DE", "de")]
    [InlineData("pt-PT", "pt-BR")]
    [InlineData("zh-CN", "zh-Hans")]
    [InlineData("zh-TW", "zh-Hant")]
    [InlineData("ja-JP", "ja")]
    public void MatchCulture_MapsOsCultureToSupportedLocale(string osCulture, string expected)
    {
        var before = I18n.SupportedLocales.ToArray();
        try
        {
            Assert.True(UiLocales.TryApplyManifest(null));
            Assert.Equal(expected, UiLocales.MatchCulture(CultureInfo.GetCultureInfo(osCulture)));
        }
        finally
        {
            I18n.Configure(new I18nOptions { Locales = before });
        }
    }

    [Fact]
    public void Load_MissingSettings_PersistsDetectedLocale()
    {
        var before = I18n.SupportedLocales.ToArray();
        try
        {
            Assert.True(UiLocales.TryApplyManifest(null));
            var store = new JsonPlanStore(_directory);
            var loaded = store.Load();
            var detected = UiLocales.DetectFromOs();
            Assert.Equal(detected, loaded.UiLocale);
            Assert.Contains($"\"uiLocale\": \"{detected}\"", File.ReadAllText(Path.Combine(_directory, "settings.json")), StringComparison.Ordinal);
        }
        finally
        {
            I18n.Configure(new I18nOptions { Locales = before });
        }
    }

    [Fact]
    public void Load_SavedLocale_IsKept()
    {
        var store = new JsonPlanStore(_directory);
        store.Save(new AppSettings { UiLocale = "en" });
        Assert.Equal("en", store.Load().UiLocale);
    }

    [Fact]
    public void MissingLooseManifest_UsesEmbeddedLanguageList()
    {
        var root = Path.Combine(Path.GetTempPath(), "cursorpace-empty-" + Guid.NewGuid().ToString("N"), "app");
        Directory.CreateDirectory(root);
        try
        {
            Assert.Null(UiLocales.FindManifest(root));
            var before = I18n.SupportedLocales.ToArray();
            try
            {
                Assert.True(UiLocales.TryApplyManifest(null));
                var codes = I18n.SupportedLocales.Select(locale => locale.Code).ToArray();
                Assert.Equal(
                    ["en", "en-GB", "pt-BR", "de", "es", "fr", "hi", "ja", "ko", "zh-Hans", "zh-Hant"],
                    codes);
                Assert.Equal("English (US)", I18n.SupportedLocales[0].NativeName);
                Assert.Equal("English (UK)", I18n.SupportedLocales[1].NativeName);
            }
            finally
            {
                I18n.Configure(new I18nOptions { Locales = before });
            }
        }
        finally
        {
            Directory.Delete(Directory.GetParent(root)!.FullName, recursive: true);
        }
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _culture;
        CultureInfo.CurrentUICulture = _uiCulture;
        I18n.Configure(new I18nOptions
        {
            SourceLocale = "en",
            FlatDirectory = null,
            OpenLocale = null,
            Strict = false
        });
        I18n.SetLocale(I18n.SourceLocale);
        try
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, recursive: true);
        }
        catch (IOException)
        {
        }
    }

    private sealed class ThrowOnWriteStream : MemoryStream
    {
        public override void Write(byte[] buffer, int offset, int count) => throw new IOException("");

        public override void Write(ReadOnlySpan<byte> buffer) => throw new IOException("");

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) =>
            throw new IOException("");
    }

    private sealed class FixedClock(DateTime now) : IClock
    {
        public DateTime Now { get; } = now;
        public DateTime Today => Now.Date;
    }

    private sealed class NoOpStartup : IStartupRegistration
    {
        public bool IsRegistered => false;
        public void Register(bool startInTray) { }
        public void Unregister() { }
    }

    private sealed class EmptySampleStore : IUsageSampleStore
    {
        public UsageSampleDocument Load() => new();
        public void Save(UsageSampleDocument document) { }
    }

    private sealed class IdleSync : IUsageSyncService
    {
        public SyncStatus Status => SyncStatus.SignedOut;
        public bool IsSignedIn => false;
        public string StatusText => "Not signed in";
        public DateTimeOffset? LastSuccessUtc => null;
        public IReadOnlyList<UsageSample> Samples => [];
        public DateTimeOffset? SamplesCycleStartUtc => null;
        public event EventHandler? StateChanged { add { } remove { } }
        public event EventHandler<UsageSnapshot>? SnapshotReceived { add { } remove { } }
        public event EventHandler<UsageSnapshot>? SampleAppended { add { } remove { } }
        public Task StartAsync(bool autoSyncEnabled, int intervalHours) => Task.CompletedTask;
        public Task RefreshNowAsync(bool allowInteractiveLogin) => Task.CompletedTask;
        public Task SignInAsync() => Task.CompletedTask;
        public Task DisconnectAsync() => Task.CompletedTask;
        public void SetIntervalHours(int hours) { }
        public void SetAutoSyncEnabled(bool enabled) { }
        public void ReloadPersistedUsage(DateTimeOffset? lastSuccessUtc) { }
        public int MergeRemoteSamples(IReadOnlyList<UsageSample> remoteSamples, DateTimeOffset? remoteCycleStartUtc) => 0;
        public void Dispose() { }
    }

    private sealed class IdleRemoteSync : IRemoteSyncService
    {
        public Task<RemoteSyncResult> SyncAsync(RemoteSyncLocalState local, CancellationToken cancellationToken = default) =>
            Task.FromResult(new RemoteSyncResult(false, null, null, 0, 0));
    }

    private sealed class IdleAppUpdate : IAppUpdateService
    {
        public AppInstallKind InstallKind => AppInstallKind.Unpackaged;
        public bool CanInstall => false;
        public Task<AppUpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(AppUpdateCheckResult.Failed("Could not check for updates."));
        public Task<AppUpdateDownloadResult> DownloadAndVerifyAsync(
            AppUpdateRelease release,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(AppUpdateDownloadResult.Failed("Could not download the update."));
        public AppUpdateApplyResult StartApply(string verifiedPackagePath) =>
            AppUpdateApplyResult.Failed("This copy of CursorPace cannot install updates automatically.");
    }

    private sealed class InlineDispatcher : IUiDispatcher
    {
        public bool CheckAccess() => true;
        public void Post(Action action) => action();
        public IUiTimer CreateTimer() => new IdleTimer();
    }

    private sealed class IdleTimer : IUiTimer
    {
        public TimeSpan Interval { get; set; }
        public bool IsRepeating { get; set; }
        public event EventHandler? Tick { add { } remove { } }
        public void Start() { }
        public void Stop() { }
    }
}
