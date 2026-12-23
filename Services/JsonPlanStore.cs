using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using CursorPace.Models;

namespace CursorPace.Services;

public sealed class JsonPlanStore : IPlanStore
{
    private static readonly string DefaultAppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CursorPace");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _appDataPath;
    private readonly string _settingsPath;
    private readonly string _corruptBackupPath;

    public JsonPlanStore()
        : this(DefaultAppDataPath)
    {
    }

    public JsonPlanStore(string appDataPath)
    {
        _appDataPath = appDataPath;
        _settingsPath = Path.Combine(appDataPath, "settings.json");
        _corruptBackupPath = Path.Combine(appDataPath, "settings.corrupt.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_settingsPath))
            {
                var blank = AssignDetectedLocale(new AppSettings());
                Save(blank);
                return blank;
            }

            var json = File.ReadAllText(_settingsPath);
            var stored = JsonSerializer.Deserialize<StoredSettings>(json, Options);
            return PersistDetectedLocale(stored == null ? new AppSettings() : ToAppSettings(stored));
        }
        catch (JsonException)
        {
            return ResetCorruptFile();
        }
        catch (IOException)
        {
            return new AppSettings();
        }
        catch (UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    private AppSettings ResetCorruptFile()
    {
        try
        {
            if (File.Exists(_settingsPath))
                File.Copy(_settingsPath, _corruptBackupPath, overwrite: true);
        }
        catch
        {
        }

        var blank = AssignDetectedLocale(new AppSettings());
        try { Save(blank); } catch { }
        return blank;
    }

    private static AppSettings AssignDetectedLocale(AppSettings settings)
    {
        settings.UiLocale ??= UiLocales.DetectFromOs();
        return settings;
    }

    private AppSettings PersistDetectedLocale(AppSettings settings)
    {
        if (settings.UiLocale != null)
            return settings;

        AssignDetectedLocale(settings);
        try
        {
            Save(settings);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }

        return settings;
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(_appDataPath);

        var json = Serialize(settings);
        var tempPath = _settingsPath + ".tmp";

        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _settingsPath, overwrite: true);
    }

    public static string Serialize(AppSettings settings) =>
        JsonSerializer.Serialize(ToStoredSettings(settings), Options);

    public static bool TryDeserialize(string json, out AppSettings settings)
    {
        try
        {
            var stored = JsonSerializer.Deserialize<StoredSettings>(json, Options);
            if (stored == null)
            {
                settings = new AppSettings();
                return false;
            }

            settings = ToAppSettings(stored);
            return true;
        }
        catch (Exception)
        {
            settings = new AppSettings();
            return false;
        }
    }

    private static AppSettings ToAppSettings(StoredSettings stored)
    {
        return new AppSettings
        {
            Version = 2,
            ActiveCycle = ToQuotaCycle(stored.ActiveCycle),
            CycleHistory = ToQuotaCycles(stored.CycleHistory),
            RunAtStartup = stored.RunAtStartup,
            StartInNotificationTray = stored.StartInNotificationTray,
            ThemeMode = UiTheme.Clamp(stored.ThemeMode),
            UiLocale = UiLocales.CanonicalOrNull(stored.UiLocale),
            SettingsTab = SettingsTabIds.Parse(stored.SettingsTab),
            RawSampleMaxDays = SampleDetail.Clamp(stored.RawSampleMaxDays),
            AutoSyncEnabled = stored.AutoSyncEnabled,
            SyncIntervalHours = SyncInterval.Clamp(stored.SyncIntervalHours),
            CursorAccountConnected = stored.CursorAccountConnected,
            LastUsageSyncUtc = stored.LastUsageSyncUtc,
            WindowX = stored.WindowX,
            WindowY = stored.WindowY,
            WindowWidth = stored.WindowWidth,
            WindowHeight = stored.WindowHeight,
            WindowMaximized = stored.WindowMaximized,
            RemoteSyncEnabled = stored.RemoteSyncEnabled,
            RemoteSyncUrl = stored.RemoteSyncUrl,
            RemoteSyncApiKey = stored.RemoteSyncApiKey,
            RemoteSyncMachineName = stored.RemoteSyncMachineName,
            LastRemoteSyncUtc = stored.LastRemoteSyncUtc
        };
    }

    private static StoredSettings ToStoredSettings(AppSettings settings)
    {
        return new StoredSettings
        {
            Version = 2,
            ActiveCycle = ToStoredCycle(settings.ActiveCycle),
            CycleHistory = ToStoredCycles(settings.CycleHistory),
            RunAtStartup = settings.RunAtStartup,
            StartInNotificationTray = settings.StartInNotificationTray,
            ThemeMode = UiTheme.Clamp(settings.ThemeMode),
            UiLocale = UiLocales.CanonicalOrNull(settings.UiLocale),
            SettingsTab = SettingsTabIds.ToStored(settings.SettingsTab),
            RawSampleMaxDays = SampleDetail.Clamp(settings.RawSampleMaxDays),
            AutoSyncEnabled = settings.AutoSyncEnabled,
            SyncIntervalHours = SyncInterval.Clamp(settings.SyncIntervalHours),
            CursorAccountConnected = settings.CursorAccountConnected,
            LastUsageSyncUtc = settings.LastUsageSyncUtc,
            WindowX = settings.WindowX,
            WindowY = settings.WindowY,
            WindowWidth = settings.WindowWidth,
            WindowHeight = settings.WindowHeight,
            WindowMaximized = settings.WindowMaximized,
            RemoteSyncEnabled = settings.RemoteSyncEnabled,
            RemoteSyncUrl = settings.RemoteSyncUrl,
            RemoteSyncApiKey = settings.RemoteSyncApiKey,
            RemoteSyncMachineName = settings.RemoteSyncMachineName,
            LastRemoteSyncUtc = settings.LastRemoteSyncUtc
        };
    }

    private static List<QuotaCycle> ToQuotaCycles(List<StoredCycle>? stored)
    {
        var cycles = new List<QuotaCycle>();
        if (stored == null)
            return cycles;

        foreach (var item in stored)
        {
            var cycle = ToQuotaCycle(item);
            if (cycle != null)
                cycles.Add(cycle);
        }

        return cycles;
    }

    private static QuotaCycle? ToQuotaCycle(StoredCycle? stored)
    {
        if (stored == null || stored.NextRenewal <= stored.CycleStart)
            return null;

        return new QuotaCycle
        {
            RenewalDay = stored.CycleStart.Day,
            CycleStart = stored.CycleStart,
            NextRenewal = stored.NextRenewal
        };
    }

    private static List<StoredCycle>? ToStoredCycles(List<QuotaCycle>? cycles)
    {
        if (cycles == null || cycles.Count == 0)
            return null;

        var stored = new List<StoredCycle>(cycles.Count);
        foreach (var cycle in cycles)
        {
            var item = ToStoredCycle(cycle);
            if (item != null)
                stored.Add(item);
        }

        return stored.Count == 0 ? null : stored;
    }

    private static StoredCycle? ToStoredCycle(QuotaCycle? cycle)
    {
        if (cycle == null)
            return null;

        return new StoredCycle
        {
            RenewalDay = cycle.RenewalDay,
            CycleStart = cycle.CycleStart,
            NextRenewal = cycle.NextRenewal
        };
    }

    private sealed class StoredSettings
    {
        public int Version { get; set; } = 2;
        public StoredCycle? ActiveCycle { get; set; }
        public List<StoredCycle>? CycleHistory { get; set; }
        public bool RunAtStartup { get; set; }
        public bool StartInNotificationTray { get; set; } = true;
        public UiThemeMode ThemeMode { get; set; } = UiThemeMode.System;
        public string? UiLocale { get; set; }
        public string? SettingsTab { get; set; }
        public int RawSampleMaxDays { get; set; } = SampleDetail.DefaultDays;
        public bool AutoSyncEnabled { get; set; } = true;
        public int SyncIntervalHours { get; set; } = 1;
        public bool CursorAccountConnected { get; set; }
        public DateTimeOffset? LastUsageSyncUtc { get; set; }
        public int? WindowX { get; set; }
        public int? WindowY { get; set; }
        public int? WindowWidth { get; set; }
        public int? WindowHeight { get; set; }
        public bool WindowMaximized { get; set; }
        public bool RemoteSyncEnabled { get; set; }
        public string? RemoteSyncUrl { get; set; }
        public string? RemoteSyncApiKey { get; set; }
        public string? RemoteSyncMachineName { get; set; }
        public DateTimeOffset? LastRemoteSyncUtc { get; set; }
    }

    private sealed class StoredCycle
    {
        public int RenewalDay { get; set; }
        public DateTime CycleStart { get; set; }
        public DateTime NextRenewal { get; set; }
    }
}
