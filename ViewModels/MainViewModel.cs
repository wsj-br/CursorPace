using System.Globalization;
using System.Windows.Input;
using CursorPace.Models;
using CursorPace.Services;

namespace CursorPace.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly IClock _clock;
    private readonly ICycleCalculator _calculator;
    private readonly IPlanStore _store;
    private readonly IStartupRegistration _startupReg;
    private readonly IUsageSyncService _sync;
    private readonly IDataBackupService _backup;
    private readonly IRemoteSyncService _remoteSync;
    private readonly IAppUpdateService _updates;
    private readonly IUiDispatcher _dispatcher;

    private const string InfoCardDateTimeFormat = "dd-MMM HH:mm";
    private const string ExportFileTimestampFormat = "yyyy-MM-dd-HH_mm_ss";
    private static readonly TimeSpan RemoteSyncIdleInterval = TimeSpan.FromMinutes(10);

    private AppSettings _settings;
    private QuotaCycle? _displayedCycle;
    private int _liveTodayDayNumber;
    private bool _isSettingsView;
    private bool _remoteSyncRunning;
    private bool _isRemoteSyncing;
    private bool _lastRemoteSyncFailed;
    private RemoteSyncPhrase _remotePhrase;
    private DateTime? _remoteSyncedLocal;
    private int _remoteSampleCount;
    private string? _remoteFailure;
    private readonly IUiTimer _remoteSyncTimer;
    private bool _updateCheckRunning;
    private bool _updatePromptOpen;

    public MainViewModel(
        IClock clock,
        ICycleCalculator calculator,
        IPlanStore store,
        IStartupRegistration startupReg,
        IUsageSyncService sync,
        IDataBackupService backup,
        IRemoteSyncService remoteSync,
        IAppUpdateService updates,
        IUiDispatcher dispatcher)
    {
        _clock = clock;
        _calculator = calculator;
        _store = store;
        _startupReg = startupReg;
        _sync = sync;
        _backup = backup;
        _remoteSync = remoteSync;
        _updates = updates;
        _dispatcher = dispatcher;
        _remoteSyncTimer = dispatcher.CreateTimer();
        _remoteSyncTimer.IsRepeating = false;
        _remoteSyncTimer.Tick += OnRemoteSyncTimerTick;

        _settings = _store.Load();
        _displayedCycle = _settings.ActiveCycle;

        Chart = new UsageChartViewModel();
        Chart.RangeChanged += (_, _) => RefreshChart();
        Chart.ViewportChanged += (_, _) => RefreshChart();

        ShowSettingsCommand = new RelayCommand(() => IsSettingsView = true);
        ShowAccountSettingsCommand = new RelayCommand(() => OpenSettings(SettingsTab.Account));
        ShowSyncServerSettingsCommand = new RelayCommand(() => OpenSettings(SettingsTab.SyncServer));
        HideSettingsCommand = new RelayCommand(() => IsSettingsView = false);
        GoToPreviousCycleCommand = new RelayCommand(GoToPreviousCycle, () => CanGoToPreviousCycle);
        GoToNextCycleCommand = new RelayCommand(GoToNextCycle, () => CanGoToNextCycle);
        RefreshNowCommand = new AsyncRelayCommand(() => _sync.RefreshNowAsync(false), () => !IsSyncing);
        SignInCommand = new AsyncRelayCommand(
            () => _sync.SignInAsync(),
            () => !IsSyncing && (!IsCursorConnected || _sync.Status == SyncStatus.AuthRequired));
        DisconnectCommand = new AsyncRelayCommand(() => _sync.DisconnectAsync(), () => !IsSyncing && _sync.Status != SyncStatus.SignedOut);
        ResyncNowCommand = new AsyncRelayCommand(RunRemoteSyncAsync, () => !IsRemoteSyncing);
        CheckForUpdatesCommand = new AsyncRelayCommand(CheckForUpdatesFromAboutAsync, () => !_updateCheckRunning);

        _sync.StateChanged += OnSyncStateChanged;
        _sync.SnapshotReceived += OnSnapshotReceived;
        _sync.SampleAppended += OnSampleAppended;
        LocaleChanged += OnLocaleChanged;
        ShowIdleRemoteSyncStatus();
        PersistCursorAccountConnected();
        PersistLastUsageSync();
        ScheduleRemoteSyncTimer();

        if (_displayedCycle != null)
            RefreshDisplayedCycle();

        ApplyStartupRegistration(_settings.RunAtStartup);
    }

    public bool IsInitialized => _displayedCycle != null;

    public bool IsSettingsView
    {
        get => _isSettingsView;
        private set
        {
            if (!SetProperty(ref _isSettingsView, value))
                return;
            OnPropertyChanged(nameof(IsMainView));
        }
    }

    public bool IsMainView => !_isSettingsView;

    private void OpenSettings(SettingsTab tab)
    {
        SettingsTab = tab;
        IsSettingsView = true;
    }

    public UsageChartViewModel Chart { get; }

    public string CycleHeading => _displayedCycle == null
        ? string.Empty
        : _displayedCycle.CycleStart.ToString("MMMM yyyy", CultureInfo.CurrentCulture);

    public string CycleStartText => _displayedCycle != null
        ? _displayedCycle.CycleStart.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture)
        : string.Empty;

    public string NextRenewalText => _displayedCycle != null
        ? _displayedCycle.NextRenewal.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture)
        : string.Empty;

    public string NextRenewalWait =>
        _displayedCycle != null && IsViewingLiveCycle
            ? FormatReturnWait(_displayedCycle.NextRenewal - _clock.Now)
            : string.Empty;

    public bool NextRenewalHasWait => NextRenewalWait.Length > 0;

    public string CursorForecastLabel => Forecast(QuotaKind.CursorModels).Label;

    public string OtherForecastLabel => Forecast(QuotaKind.OtherModels).Label;

    public string CursorForecastText => Forecast(QuotaKind.CursorModels).Value;

    public string OtherForecastText => Forecast(QuotaKind.OtherModels).Value;

    public string CursorForecastWait => Forecast(QuotaKind.CursorModels).Wait;

    public string OtherForecastWait => Forecast(QuotaKind.OtherModels).Wait;

    public bool CursorForecastHasWait => CursorForecastWait.Length > 0;

    public bool OtherForecastHasWait => OtherForecastWait.Length > 0;

    public string CursorForecastHint => Forecast(QuotaKind.CursorModels).Hint;

    public string OtherForecastHint => Forecast(QuotaKind.OtherModels).Hint;

    public string CursorForecastPaceText => Forecast(QuotaKind.CursorModels).PaceText;

    public string OtherForecastPaceText => Forecast(QuotaKind.OtherModels).PaceText;

    public string CursorForecastPaceWait => Forecast(QuotaKind.CursorModels).PaceWait;

    public string OtherForecastPaceWait => Forecast(QuotaKind.OtherModels).PaceWait;

    public bool CursorForecastHasPace => CursorForecastPaceText.Length > 0;

    public bool OtherForecastHasPace => OtherForecastPaceText.Length > 0;

    public bool CursorForecastHasPaceWait => CursorForecastPaceWait.Length > 0;

    public bool OtherForecastHasPaceWait => OtherForecastPaceWait.Length > 0;

    public bool CursorForecastIsRunOut => Forecast(QuotaKind.CursorModels).Kind == QuotaForecastKind.RunOut;

    public bool OtherForecastIsRunOut => Forecast(QuotaKind.OtherModels).Kind == QuotaForecastKind.RunOut;

    public bool CursorForecastIsBackOnPace => Forecast(QuotaKind.CursorModels).Kind == QuotaForecastKind.BackOnPace;

    public bool OtherForecastIsBackOnPace => Forecast(QuotaKind.OtherModels).Kind == QuotaForecastKind.BackOnPace;

    public bool CursorForecastIsAtRenewal => Forecast(QuotaKind.CursorModels).Kind == QuotaForecastKind.AtRenewal;

    public bool OtherForecastIsAtRenewal => Forecast(QuotaKind.OtherModels).Kind == QuotaForecastKind.AtRenewal;

    public bool CursorForecastIsUnknown => Forecast(QuotaKind.CursorModels).Kind == QuotaForecastKind.Unknown;

    public bool OtherForecastIsUnknown => Forecast(QuotaKind.OtherModels).Kind == QuotaForecastKind.Unknown;

    public string LastMeasureTimeText => FormatLastMeasure(sample =>
        sample.TimestampUtc.LocalDateTime.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture));

    public string LastMeasureCursorText => FormatLastMeasure(sample =>
        UsageChartSeriesBuilder.FormatEndpointPercent(sample.CursorModelsPercent));

    public string LastMeasureOtherText => FormatLastMeasure(sample =>
        UsageChartSeriesBuilder.FormatEndpointPercent(sample.OtherModelsPercent));

    public string LastMeasureExpectedText =>
        GetLastMeasure() is { } measure
            ? UsageChartSeriesBuilder.FormatEndpointPercent(measure.Expected)
            : "—";

    public string LastMeasureCursorLine => T("Cursor {0}", LastMeasureCursorText);

    public string LastMeasureOtherLine => T("Other {0}", LastMeasureOtherText);

    public string LastMeasureExpectedLine => T("Expected usage {0}", LastMeasureExpectedText);

    public bool LastMeasureHasSample => GetLastMeasure() != null;

    public string LastMeasureCursorDeltaText => FormatLastMeasureDelta(sample => sample.CursorModelsPercent);

    public string LastMeasureOtherDeltaText => FormatLastMeasureDelta(sample => sample.OtherModelsPercent);

    public UsagePace? LastMeasureCursorPace => ClassifyLastMeasure(sample => sample.CursorModelsPercent);

    public UsagePace? LastMeasureOtherPace => ClassifyLastMeasure(sample => sample.OtherModelsPercent);

    public bool LastMeasureCursorIsUnder => LastMeasureCursorPace == UsagePace.Under;

    public bool LastMeasureCursorIsOver => LastMeasureCursorPace == UsagePace.Over;

    public bool LastMeasureCursorIsOnPace => LastMeasureCursorPace == UsagePace.OnPace;

    public bool LastMeasureOtherIsUnder => LastMeasureOtherPace == UsagePace.Under;

    public bool LastMeasureOtherIsOver => LastMeasureOtherPace == UsagePace.Over;

    public bool LastMeasureOtherIsOnPace => LastMeasureOtherPace == UsagePace.OnPace;

    public string LastMeasureCursorPaceHint => FormatLastMeasureHint(sample => sample.CursorModelsPercent);

    public string LastMeasureOtherPaceHint => FormatLastMeasureHint(sample => sample.OtherModelsPercent);

    public string TrayToolTipText
    {
        get
        {
            var live = _settings.ActiveCycle;
            if (live == null || !TryGetLiveTodayDay(out var day))
                return T("CursorPace");

            var samples = _sync.Samples;
            var cursorEop = _calculator.ProjectedPercentAt(live, QuotaKind.CursorModels, live.NextRenewal, samples);
            var otherEop = _calculator.ProjectedPercentAt(live, QuotaKind.OtherModels, live.NextRenewal, samples);
            return T("CursorPace")
                + "\n"
                + FormatCursorTrayLine(day.CursorModelsPercent, cursorEop)
                + "\n"
                + FormatOtherTrayLine(day.OtherModelsPercent, otherEop);
        }
    }

    private static string FormatCursorTrayLine(decimal percent, decimal? atRenewal)
    {
        var shown = FormatPercent(percent);
        return atRenewal.HasValue
            ? T("Cursor: {0} - projected at renewal {1}", shown, FormatPercent(atRenewal.Value))
            : T("Cursor: {0}", shown);
    }

    private static string FormatOtherTrayLine(decimal percent, decimal? atRenewal)
    {
        var shown = FormatPercent(percent);
        return atRenewal.HasValue
            ? T("Other models: {0} - projected at renewal {1}", shown, FormatPercent(atRenewal.Value))
            : T("Other models: {0}", shown);
    }

    public bool RunAtStartup
    {
        get => _settings.RunAtStartup;
        set
        {
            var oldValue = _settings.RunAtStartup;
            if (oldValue == value) return;

            _settings.RunAtStartup = value;
            OnPropertyChanged();

            ApplyStartupRegistration(value);

            _store.Save(_settings);
        }
    }

    public bool StartInNotificationTray
    {
        get => _settings.StartInNotificationTray;
        set
        {
            if (_settings.StartInNotificationTray == value) return;

            _settings.StartInNotificationTray = value;
            OnPropertyChanged();

            if (_settings.RunAtStartup)
                ApplyStartupRegistration(true);

            _store.Save(_settings);
        }
    }

    public UiThemeMode ThemeMode
    {
        get => UiTheme.Clamp(_settings.ThemeMode);
        set
        {
            var mode = UiTheme.Clamp(value);
            if (_settings.ThemeMode == mode) return;
            _settings.ThemeMode = mode;
            OnPropertyChanged();
            _store.Save(_settings);
        }
    }

    public IReadOnlyList<ThemeModeChoice> ThemeModeOptions =>
        UiTheme.AllowedModes.Select(mode => new ThemeModeChoice(mode)).ToArray();

    public string UiLocale
    {
        get => UiLocales.Resolve(_settings.UiLocale);
        set
        {
            var code = UiLocales.Normalize(value);
            if (string.Equals(_settings.UiLocale, code, StringComparison.OrdinalIgnoreCase)
                && string.Equals(UiLocales.Resolve(_settings.UiLocale), code, StringComparison.Ordinal))
                return;

            _settings.UiLocale = code;
            ApplyUiLocale(code);
            OnPropertyChanged();
            _store.Save(_settings);
        }
    }

    public IReadOnlyList<LanguageChoice> LanguageOptions =>
        SupportedLocales.Select(locale => new LanguageChoice(locale)).ToArray();

    public SettingsTab SettingsTab
    {
        get => SettingsTabIds.Clamp(_settings.SettingsTab);
        set
        {
            var tab = SettingsTabIds.Clamp(value);
            if (_settings.SettingsTab == tab) return;
            _settings.SettingsTab = tab;
            OnPropertyChanged();
            _store.Save(_settings);
        }
    }

    public int RawSampleMaxDays
    {
        get => SampleDetail.Clamp(_settings.RawSampleMaxDays);
        set
        {
            var days = SampleDetail.Clamp(value);
            if (_settings.RawSampleMaxDays == days) return;
            _settings.RawSampleMaxDays = days;
            OnPropertyChanged();
            _store.Save(_settings);
            RefreshChart();
        }
    }

    public IReadOnlyList<SampleDetailOption> SampleDetailOptions =>
        SampleDetail.Options.Select(option => new SampleDetailOption(option)).ToArray();

    public bool AutoSyncEnabled
    {
        get => _settings.AutoSyncEnabled;
        set
        {
            if (_settings.AutoSyncEnabled == value) return;
            _settings.AutoSyncEnabled = value;
            OnPropertyChanged();
            _store.Save(_settings);
            _sync.SetAutoSyncEnabled(value);
        }
    }

    public int SyncIntervalHours
    {
        get => SyncInterval.Clamp(_settings.SyncIntervalHours);
        set
        {
            var hours = SyncInterval.Clamp(value);
            if (_settings.SyncIntervalHours == hours) return;
            _settings.SyncIntervalHours = hours;
            OnPropertyChanged();
            _store.Save(_settings);
            _sync.SetIntervalHours(hours);
        }
    }

    public IReadOnlyList<int> SyncIntervalOptions => SyncInterval.AllowedHours;

    public bool RemoteSyncEnabled
    {
        get => _settings.RemoteSyncEnabled;
        set
        {
            if (_settings.RemoteSyncEnabled == value) return;
            _settings.RemoteSyncEnabled = value;
            OnPropertyChanged();
            _store.Save(_settings);
            ShowIdleRemoteSyncStatus();
            RaiseRemoteSyncIndicatorChanged();
            if (value)
                _ = RunRemoteSyncAsync();
            else
                ScheduleRemoteSyncTimer();
        }
    }

    public string RemoteSyncUrl
    {
        get => _settings.RemoteSyncUrl ?? string.Empty;
        set
        {
            var url = value?.Trim();
            if (string.IsNullOrEmpty(url))
                url = null;
            if (_settings.RemoteSyncUrl == url) return;
            _settings.RemoteSyncUrl = url;
            OnPropertyChanged();
            _store.Save(_settings);
            ShowIdleRemoteSyncStatus();
            RaiseRemoteSyncIndicatorChanged();
            ScheduleRemoteSyncTimer();
        }
    }

    public string RemoteSyncApiKey
    {
        get => _settings.RemoteSyncApiKey ?? string.Empty;
        set
        {
            var key = value?.Trim();
            if (string.IsNullOrEmpty(key))
                key = null;
            if (_settings.RemoteSyncApiKey == key) return;
            _settings.RemoteSyncApiKey = key;
            OnPropertyChanged();
            _store.Save(_settings);
            ShowIdleRemoteSyncStatus();
            RaiseRemoteSyncIndicatorChanged();
            ScheduleRemoteSyncTimer();
        }
    }

    public string RemoteSyncMachineName
    {
        get => string.IsNullOrWhiteSpace(_settings.RemoteSyncMachineName)
            ? Environment.MachineName
            : _settings.RemoteSyncMachineName;
        set
        {
            var name = value?.Trim();
            if (string.IsNullOrEmpty(name) || name == Environment.MachineName)
                name = null;
            if (_settings.RemoteSyncMachineName == name) return;
            _settings.RemoteSyncMachineName = name;
            OnPropertyChanged();
            _store.Save(_settings);
        }
    }

    public bool IsRemoteSyncing
    {
        get => _isRemoteSyncing;
        private set
        {
            if (!SetProperty(ref _isRemoteSyncing, value))
                return;
            ((AsyncRelayCommand)ResyncNowCommand).RaiseCanExecuteChanged();
        }
    }

    public string RemoteSyncStatusText => _remotePhrase switch
    {
        RemoteSyncPhrase.Off => T("Sync server is off."),
        RemoteSyncPhrase.NeedsCredentials => T("Set the server URL and API token to sync."),
        RemoteSyncPhrase.NeverSynced => T("Not synced yet."),
        RemoteSyncPhrase.Syncing => T("Syncing with the server…"),
        RemoteSyncPhrase.Failed => UiText.Translate(_remoteFailure),
        RemoteSyncPhrase.LastSynced => T("Last synced {0}", FormatRemoteStamp(_remoteSyncedLocal)),
        RemoteSyncPhrase.LastSyncedWithSamples => Tn(
            "Last synced {1} · 1 sample",
            "Last synced {1} · {0} samples",
            _remoteSampleCount,
            FormatRemoteStamp(_remoteSyncedLocal)),
        _ => throw new ArgumentOutOfRangeException(nameof(_remotePhrase), _remotePhrase, null)
    };

    public bool IsRemoteSyncConfigured =>
        !string.IsNullOrWhiteSpace(_settings.RemoteSyncUrl)
        && !string.IsNullOrWhiteSpace(_settings.RemoteSyncApiKey);

    public bool IsRemoteSyncUnconfigured => !IsRemoteSyncConfigured;

    public string SyncServerRepositoryUrl => AppInfo.SyncServerRepositoryUrl;

    public Uri SyncServerRepositoryUri => AppInfo.SyncServerRepositoryUri;

    public bool RemoteSyncIndicatorVisible => CanRemoteSync;

    public bool RemoteSyncIndicatorNeverSynced => _settings.LastRemoteSyncUtc == null;

    public bool RemoteSyncIndicatorOk =>
        _settings.LastRemoteSyncUtc != null && !_lastRemoteSyncFailed;

    public bool RemoteSyncIndicatorFailed =>
        _settings.LastRemoteSyncUtc != null && _lastRemoteSyncFailed;

    public string RemoteSyncIndicatorText =>
        _settings.LastRemoteSyncUtc is { } last
            ? last.ToLocalTime().DateTime.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture)
            : T("Not synced yet");

    public string SyncStatusText => _sync.StatusText;

    public string LastSyncText => _sync.StatusText;

    public bool CursorAccountIndicatorFailed =>
        !IsCursorConnected
        || _sync.Status is SyncStatus.SignedOut or SyncStatus.AuthRequired or SyncStatus.Error or SyncStatus.RateLimited;

    public bool IsSyncing => _sync.Status == SyncStatus.Syncing;

    public bool HasSyncAlert =>
        _sync.Status is SyncStatus.Error or SyncStatus.AuthRequired or SyncStatus.RateLimited;

    public bool ShowSyncAlertSignInActions =>
        _sync.Status == SyncStatus.AuthRequired && !IsSyncing;

    public bool ShowSignInButton =>
        !IsSyncing && (!IsCursorConnected || _sync.Status == SyncStatus.AuthRequired);

    public string EmptyStateText =>
        IsSyncing && IsCursorConnected
            ? T("Connected — loading usage…")
            : IsSyncing
                ? T("Signing in…")
                : T("Sign in to Cursor to load your billing cycle and usage.");

    public bool ShowEmptySignIn => !IsInitialized && !IsSyncing && !IsCursorConnected;

    public bool IsCursorConnected => _sync.IsSignedIn;

    public string CursorAccountTitle =>
        IsCursorConnected ? T("Cursor account (connected)") : T("Cursor account (disconnected)");

    public string AboutVersion => AppInfo.Current.Version;

    public string AboutBuildDate
    {
        get
        {
            var formatted = AppInfo.Current.FormatBuildDate(CultureInfo.CurrentCulture);
            const string suffix = " UTC";
            if (!formatted.EndsWith(suffix, StringComparison.Ordinal))
                return formatted;
            return T("{0} UTC", formatted[..^suffix.Length]);
        }
    }

    public string AboutCopyright => T("Copyright © 2026 Waldemar Scudeller Jr.");

    public string AboutLicense => T("MIT License");

    public string AboutRepositoryUrl => AppInfo.RepositoryUrl;

    public Uri AboutRepositoryUri => AppInfo.RepositoryUri;

    public ICommand ShowSettingsCommand { get; }
    public ICommand ShowAccountSettingsCommand { get; }
    public ICommand ShowSyncServerSettingsCommand { get; }
    public ICommand HideSettingsCommand { get; }
    public ICommand GoToPreviousCycleCommand { get; }
    public ICommand GoToNextCycleCommand { get; }
    public ICommand RefreshNowCommand { get; }
    public ICommand SignInCommand { get; }
    public ICommand DisconnectCommand { get; }
    public ICommand ResyncNowCommand { get; }
    public ICommand CheckForUpdatesCommand { get; }

    public event EventHandler<AppUpdateRelease>? UpgradeAvailable;
    public event EventHandler<AppUpdateUserMessage>? UpdateUserMessage;

    public bool CanGoToPreviousCycle => DisplayedCycleIndex > 0;

    public bool CanGoToNextCycle
    {
        get
        {
            var index = DisplayedCycleIndex;
            return index >= 0 && index < StoredCycles.Count - 1;
        }
    }

    public string SuggestedCycleFileName =>
        $"cursor-pace-{_clock.Now.ToString(ExportFileTimestampFormat, CultureInfo.InvariantCulture)}";

    public string SuggestedUsageSamplesFileName =>
        $"usage-samples-{_clock.Now.ToString(ExportFileTimestampFormat, CultureInfo.InvariantCulture)}";

    public string SuggestedBackupFileName =>
        $"cursor-pace-backup-{_clock.Now.ToString(ExportFileTimestampFormat, CultureInfo.InvariantCulture)}";

    public void CheckForNewDay()
    {
        var live = _settings.ActiveCycle;
        if (live == null) return;

        if (_clock.Today >= live.NextRenewal)
            _ = _sync.RefreshNowAsync(false);
        else if (IsViewingLiveCycle)
        {
            UpdateLiveTodayDayNumber();
            if (Chart.SelectedRange != UsageChartRange.OneMonth)
                RefreshChart();
            NotifyTodayQuotaTexts();
        }
        else
        {
            RebuildLiveDays();
            NotifyTodayQuotaTexts();
        }
    }

    private void RefreshDisplayedCycle()
    {
        if (_displayedCycle == null) return;

        Chart.NotifyDisplayedCycle(_displayedCycle.CycleStart, _displayedCycle.NextRenewal);
        var samples = _sync.Samples;
        _calculator.RebuildDays(_displayedCycle, samples, _clock.Today);
        if (IsViewingLiveCycle)
            UpdateLiveTodayDayNumber();

        RefreshChart();
        OnPropertyChanged(nameof(IsInitialized));
        OnPropertyChanged(nameof(CycleStartText));
        OnPropertyChanged(nameof(NextRenewalText));
        OnPropertyChanged(nameof(CycleHeading));
        NotifyTodayQuotaTexts();
        RaiseCycleNavChanged();
    }

    private void RefreshChart()
    {
        if (_displayedCycle == null)
        {
            Chart.NotifyDisplayedCycle(null, null);
            Chart.Replace(null);
            return;
        }

        Chart.Replace(new UsageChartSeriesBuilder().Build(
            _displayedCycle,
            _calculator,
            _sync.Samples,
            Chart.SelectedRange,
            _clock.Now,
            IsViewingLiveCycle,
            Chart.CustomViewport,
            RawSampleMaxDays));
    }

    private void RebuildLiveDays()
    {
        var live = _settings.ActiveCycle;
        if (live == null) return;

        _calculator.RebuildDays(live, _sync.Samples, _clock.Today);
        UpdateLiveTodayDayNumber();
    }

    private void UpdateLiveTodayDayNumber()
    {
        _liveTodayDayNumber = 0;
        var live = _settings.ActiveCycle;
        if (live == null) return;

        var today = _clock.Today;
        for (int i = 0; i < live.Days.Count; i++)
        {
            if (live.Days[i].Date.Date == today)
            {
                _liveTodayDayNumber = i + 1;
                break;
            }
        }
    }

    private void PersistSettings()
    {
        _store.Save(_settings);
        NotifyTodayQuotaTexts();
    }

    private void NotifyTodayQuotaTexts()
    {
        OnPropertyChanged(nameof(NextRenewalWait));
        OnPropertyChanged(nameof(NextRenewalHasWait));
        OnPropertyChanged(nameof(CursorForecastLabel));
        OnPropertyChanged(nameof(OtherForecastLabel));
        OnPropertyChanged(nameof(CursorForecastText));
        OnPropertyChanged(nameof(OtherForecastText));
        OnPropertyChanged(nameof(CursorForecastWait));
        OnPropertyChanged(nameof(OtherForecastWait));
        OnPropertyChanged(nameof(CursorForecastHasWait));
        OnPropertyChanged(nameof(OtherForecastHasWait));
        OnPropertyChanged(nameof(CursorForecastHint));
        OnPropertyChanged(nameof(OtherForecastHint));
        OnPropertyChanged(nameof(CursorForecastPaceText));
        OnPropertyChanged(nameof(OtherForecastPaceText));
        OnPropertyChanged(nameof(CursorForecastPaceWait));
        OnPropertyChanged(nameof(OtherForecastPaceWait));
        OnPropertyChanged(nameof(CursorForecastHasPace));
        OnPropertyChanged(nameof(OtherForecastHasPace));
        OnPropertyChanged(nameof(CursorForecastHasPaceWait));
        OnPropertyChanged(nameof(OtherForecastHasPaceWait));
        OnPropertyChanged(nameof(CursorForecastIsRunOut));
        OnPropertyChanged(nameof(OtherForecastIsRunOut));
        OnPropertyChanged(nameof(CursorForecastIsBackOnPace));
        OnPropertyChanged(nameof(OtherForecastIsBackOnPace));
        OnPropertyChanged(nameof(CursorForecastIsAtRenewal));
        OnPropertyChanged(nameof(OtherForecastIsAtRenewal));
        OnPropertyChanged(nameof(CursorForecastIsUnknown));
        OnPropertyChanged(nameof(OtherForecastIsUnknown));
        OnPropertyChanged(nameof(LastMeasureTimeText));
        OnPropertyChanged(nameof(LastMeasureCursorText));
        OnPropertyChanged(nameof(LastMeasureOtherText));
        OnPropertyChanged(nameof(LastMeasureExpectedText));
        OnPropertyChanged(nameof(LastMeasureHasSample));
        OnPropertyChanged(nameof(LastMeasureCursorDeltaText));
        OnPropertyChanged(nameof(LastMeasureOtherDeltaText));
        OnPropertyChanged(nameof(LastMeasureCursorPace));
        OnPropertyChanged(nameof(LastMeasureOtherPace));
        OnPropertyChanged(nameof(LastMeasureCursorIsUnder));
        OnPropertyChanged(nameof(LastMeasureCursorIsOver));
        OnPropertyChanged(nameof(LastMeasureCursorIsOnPace));
        OnPropertyChanged(nameof(LastMeasureOtherIsUnder));
        OnPropertyChanged(nameof(LastMeasureOtherIsOver));
        OnPropertyChanged(nameof(LastMeasureOtherIsOnPace));
        OnPropertyChanged(nameof(LastMeasureCursorPaceHint));
        OnPropertyChanged(nameof(LastMeasureOtherPaceHint));
        OnPropertyChanged(nameof(LastMeasureCursorLine));
        OnPropertyChanged(nameof(LastMeasureOtherLine));
        OnPropertyChanged(nameof(LastMeasureExpectedLine));
        OnPropertyChanged(nameof(TrayToolTipText));
    }

    private void OnLocaleChanged()
    {
        OnPropertyChanged(nameof(CycleHeading));
        OnPropertyChanged(nameof(CycleStartText));
        OnPropertyChanged(nameof(NextRenewalText));
        OnPropertyChanged(nameof(EmptyStateText));
        OnPropertyChanged(nameof(CursorAccountTitle));
        OnPropertyChanged(nameof(SyncStatusText));
        OnPropertyChanged(nameof(LastSyncText));
        OnPropertyChanged(nameof(RemoteSyncStatusText));
        OnPropertyChanged(nameof(RemoteSyncIndicatorText));
        OnPropertyChanged(nameof(AboutBuildDate));
        OnPropertyChanged(nameof(AboutCopyright));
        OnPropertyChanged(nameof(AboutLicense));
        OnPropertyChanged(nameof(ThemeModeOptions));
        OnPropertyChanged(nameof(SampleDetailOptions));
        OnPropertyChanged(nameof(LanguageOptions));
        NotifyTodayQuotaTexts();
    }

    private static void ApplyUiLocale(string code)
    {
        var culture = CultureInfo.GetCultureInfo(code);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        SetLocale(code);
    }

    private enum RemoteSyncPhrase
    {
        Off,
        NeedsCredentials,
        NeverSynced,
        LastSynced,
        Syncing,
        Failed,
        LastSyncedWithSamples
    }

    private string FormatLastMeasure(Func<UsageSample, string> format)
    {
        var sample = LatestDisplayedSample();
        return sample == null ? "—" : format(sample);
    }

    private string FormatLastMeasureDelta(Func<UsageSample, decimal> percent) =>
        GetLastMeasure() is { } measure
            ? UsageChartSeriesBuilder.FormatPaceDelta(percent(measure.Sample) - measure.Expected)
            : string.Empty;

    private UsagePace? ClassifyLastMeasure(Func<UsageSample, decimal> percent) =>
        GetLastMeasure() is { } measure
            ? UsageChartSeriesBuilder.ClassifyUsagePace(percent(measure.Sample) - measure.Expected)
            : null;

    private string FormatLastMeasureHint(Func<UsageSample, decimal> percent) =>
        GetLastMeasure() is { } measure
            ? UsageChartSeriesBuilder.FormatPaceHint(percent(measure.Sample) - measure.Expected)
            : string.Empty;

    private (UsageSample Sample, decimal Expected)? GetLastMeasure()
    {
        if (_displayedCycle == null || LatestDisplayedSample() is not { } sample)
            return null;

        var elapsed = CycleCalculator.AxisSeconds(_displayedCycle, sample.TimestampUtc.LocalDateTime);
        var expected = UsageChartSeriesBuilder.LinearExpectedPercent(
            CycleCalculator.CycleSeconds(_displayedCycle), elapsed);
        return (sample, expected);
    }

    private UsageSample? LatestDisplayedSample()
    {
        if (_displayedCycle == null)
            return null;

        UsageSample? latest = null;
        foreach (var sample in _sync.Samples)
        {
            var local = sample.TimestampUtc.LocalDateTime;
            if (local < _displayedCycle.CycleStart || local >= _displayedCycle.NextRenewal)
                continue;
            if (latest == null || sample.TimestampUtc > latest.TimestampUtc)
                latest = sample;
        }

        return latest;
    }

    private readonly record struct QuotaForecast(
        QuotaForecastKind Kind,
        string Label,
        string Value,
        string Wait,
        string Hint,
        string PaceText = "",
        string PaceWait = "");

    private readonly record struct CatchUp(string Value, string Wait, string Hint);

    private QuotaForecast Forecast(QuotaKind kind)
    {
        if (_displayedCycle == null)
            return new QuotaForecast(QuotaForecastKind.Unknown, RunOutLabel(kind), "—", string.Empty, string.Empty);

        var catchUp = ForecastCatchUp(kind);
        var runOut = _calculator.EstimateRunOutInstant(_displayedCycle, kind, _sync.Samples);
        if (runOut.HasValue)
        {
            var wait = IsViewingLiveCycle
                ? FormatReturnWait(runOut.Value - _clock.Now)
                : string.Empty;
            return new QuotaForecast(
                QuotaForecastKind.RunOut,
                RunOutLabel(kind),
                runOut.Value.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture),
                wait,
                catchUp?.Hint ?? string.Empty,
                catchUp is { } pace ? T("If usage stops, back on pace {0}", pace.Value) : string.Empty,
                catchUp?.Wait ?? string.Empty);
        }

        if (catchUp is { } back)
        {
            return new QuotaForecast(
                QuotaForecastKind.BackOnPace,
                BackOnPaceLabel(kind),
                back.Value,
                back.Wait,
                back.Hint);
        }

        if (GetLastMeasure() is null)
            return new QuotaForecast(QuotaForecastKind.Unknown, RunOutLabel(kind), "—", string.Empty, string.Empty);

        var projected = _calculator.ProjectedPercentAt(
            _displayedCycle,
            kind,
            _displayedCycle.NextRenewal,
            _sync.Samples);
        return new QuotaForecast(
            QuotaForecastKind.AtRenewal,
            AtRenewalLabel(kind),
            projected.HasValue
                ? UsageChartSeriesBuilder.FormatEndpointPercent(projected.Value)
                : "—",
            string.Empty,
            string.Empty);
    }

    private CatchUp? ForecastCatchUp(QuotaKind kind)
    {
        if (_displayedCycle == null || GetLastMeasure() is not { } measure)
            return null;

        var percent = measure.Sample.GetPercent(kind);
        if (UsageChartSeriesBuilder.ClassifyUsagePace(percent - measure.Expected) != UsagePace.Over)
            return null;

        var instant = UsageChartSeriesBuilder.InstantAtLinearExpectedPercent(_displayedCycle, percent);
        var shown = UsageChartSeriesBuilder.FormatEndpointPercent(percent);
        var wait = IsViewingLiveCycle
            ? FormatReturnWait(instant - _clock.Now)
            : string.Empty;
        return new CatchUp(
            instant.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture),
            wait,
            T("Expected usage reaches {0} then, if this reading stays at {0}.", shown));
    }

    private static string FormatReturnWait(TimeSpan wait)
    {
        var duration = UsageChartSeriesBuilder.FormatPaceWait(wait);
        return duration == "now" ? T("now") : T("in {0}", duration);
    }

    private static string RunOutLabel(QuotaKind kind) =>
        kind switch
        {
            QuotaKind.CursorModels => T("Cursor Models run out"),
            QuotaKind.OtherModels => T("Other Models run out"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

    private static string BackOnPaceLabel(QuotaKind kind) =>
        kind switch
        {
            QuotaKind.CursorModels => T("Cursor back on pace"),
            QuotaKind.OtherModels => T("Other back on pace"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

    private static string AtRenewalLabel(QuotaKind kind) =>
        kind switch
        {
            QuotaKind.CursorModels => T("Cursor Models at renewal"),
            QuotaKind.OtherModels => T("Other Models at renewal"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

    private bool TryGetLiveTodayDay(out QuotaDayEntry day)
    {
        day = null!;
        var live = _settings.ActiveCycle;
        if (live == null || _liveTodayDayNumber <= 0 || _liveTodayDayNumber > live.Days.Count)
            return false;

        day = live.Days[_liveTodayDayNumber - 1];
        return true;
    }

    private bool IsViewingLiveCycle =>
        _displayedCycle != null
        && _settings.ActiveCycle != null
        && _displayedCycle.CycleStart.Date == _settings.ActiveCycle.CycleStart.Date;

    private List<QuotaCycle> StoredCycles
    {
        get
        {
            var cycles = new List<QuotaCycle>(_settings.CycleHistory.Count + 1);
            cycles.AddRange(_settings.CycleHistory);
            if (_settings.ActiveCycle != null)
                cycles.Add(_settings.ActiveCycle);
            return cycles;
        }
    }

    private int DisplayedCycleIndex
    {
        get
        {
            if (_displayedCycle == null)
                return -1;

            var cycles = StoredCycles;
            for (int i = 0; i < cycles.Count; i++)
            {
                if (cycles[i].CycleStart.Date == _displayedCycle.CycleStart.Date)
                    return i;
            }

            return cycles.Count - 1;
        }
    }

    private void GoToPreviousCycle()
    {
        var index = DisplayedCycleIndex;
        if (index <= 0)
            return;

        _displayedCycle = StoredCycles[index - 1];
        RefreshDisplayedCycle();
    }

    private void GoToNextCycle()
    {
        var cycles = StoredCycles;
        var index = DisplayedCycleIndex;
        if (index < 0 || index >= cycles.Count - 1)
            return;

        _displayedCycle = cycles[index + 1];
        RefreshDisplayedCycle();
    }

    private void RaiseCycleNavChanged()
    {
        OnPropertyChanged(nameof(CanGoToPreviousCycle));
        OnPropertyChanged(nameof(CanGoToNextCycle));
        ((RelayCommand)GoToPreviousCycleCommand).RaiseCanExecuteChanged();
        ((RelayCommand)GoToNextCycleCommand).RaiseCanExecuteChanged();
    }

    public async Task StartSyncAsync()
    {
        await _sync.StartAsync(_settings.AutoSyncEnabled, _settings.SyncIntervalHours).ConfigureAwait(false);
        await RunRemoteSyncAsync().ConfigureAwait(false);
    }

    public Task CheckForUpdatesOnStartupAsync() =>
        CheckForUpdatesAsync(reportWhenCurrent: false, reportErrors: false);

    public bool CanInstallUpdates => _updates.CanInstall;

    public Task<AppUpdateDownloadResult> DownloadUpdateAsync(
        AppUpdateRelease release,
        IProgress<double>? progress,
        CancellationToken cancellationToken = default) =>
        _updates.DownloadAndVerifyAsync(release, progress, cancellationToken);

    public AppUpdateApplyResult StartApplyUpdate(string verifiedPackagePath) =>
        _updates.StartApply(verifiedPackagePath);

    public void NotifyUpgradePromptClosed() => _updatePromptOpen = false;

    private Task CheckForUpdatesFromAboutAsync() =>
        CheckForUpdatesAsync(reportWhenCurrent: true, reportErrors: true);

    private async Task CheckForUpdatesAsync(bool reportWhenCurrent, bool reportErrors)
    {
        if (_updateCheckRunning || _updatePromptOpen)
            return;

        _updateCheckRunning = true;
        RaiseCheckForUpdatesCanExecute();
        try
        {
            var result = await _updates.CheckAsync().ConfigureAwait(false);
            await InvokeOnUiAsync(() => ApplyUpdateCheckResult(result, reportWhenCurrent, reportErrors))
                .ConfigureAwait(false);
        }
        catch
        {
            if (reportErrors)
            {
                await InvokeOnUiAsync(() => RaiseUpdateUserMessage(
                    T("Could not check for updates"),
                    T("Could not check for updates."))).ConfigureAwait(false);
            }
        }
        finally
        {
            _updateCheckRunning = false;
            try
            {
                await InvokeOnUiAsync(RaiseCheckForUpdatesCanExecute).ConfigureAwait(false);
            }
            catch
            {
            }
        }
    }

    private void ApplyUpdateCheckResult(AppUpdateCheckResult result, bool reportWhenCurrent, bool reportErrors)
    {
        if (!result.Success)
        {
            if (reportErrors)
            {
                RaiseUpdateUserMessage(
                    T("Could not check for updates"),
                    UiText.Translate(result.ErrorMessage ?? "Could not check for updates."));
            }

            return;
        }

        if (result.UpdateAvailable && result.Release != null)
        {
            if (_updatePromptOpen)
                return;

            _updatePromptOpen = true;
            UpgradeAvailable?.Invoke(this, result.Release);
            return;
        }

        if (reportWhenCurrent)
        {
            RaiseUpdateUserMessage(
                T("No updates available"),
                T("CursorPace {0} is up to date.", AppInfo.Current.Version));
        }
    }

    private void RaiseUpdateUserMessage(string title, string body) =>
        UpdateUserMessage?.Invoke(this, new AppUpdateUserMessage(title, body));

    private void RaiseCheckForUpdatesCanExecute() =>
        ((AsyncRelayCommand)CheckForUpdatesCommand).RaiseCanExecuteChanged();

    public async Task RunRemoteSyncAsync()
    {
        RemoteSyncLocalState? snapshot;
        try
        {
            snapshot = await InvokeOnUiAsync(TryBeginRemoteSync).ConfigureAwait(false);
        }
        catch
        {
            return;
        }

        if (snapshot == null)
        {
            try
            {
                await InvokeOnUiAsync(() =>
                {
                    if (!_remoteSyncRunning)
                        ScheduleRemoteSyncTimer();
                }).ConfigureAwait(false);
            }
            catch
            {
            }

            return;
        }

        RemoteSyncResult result;
        try
        {
            result = await _remoteSync.SyncAsync(snapshot).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            result = new RemoteSyncResult(false, ex.Message, null, 0, 0);
        }

        try
        {
            await InvokeOnUiAsync(() => ApplyRemoteSyncResult(result)).ConfigureAwait(false);
        }
        catch
        {
            try
            {
                await InvokeOnUiAsync(EndRemoteSync).ConfigureAwait(false);
            }
            catch
            {
            }
        }
    }

    private Task InvokeOnUiAsync(Action action) =>
        InvokeOnUiAsync(() =>
        {
            action();
            return true;
        });

    private Task<T> InvokeOnUiAsync<T>(Func<T> func)
    {
        if (_dispatcher.CheckAccess())
            return Task.FromResult(func());

        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        _dispatcher.Post(() =>
        {
            try
            {
                completion.SetResult(func());
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        });
        return completion.Task;
    }

    private RemoteSyncLocalState? TryBeginRemoteSync()
    {
        if (_remoteSyncRunning || !_settings.RemoteSyncEnabled)
            return null;
        if (string.IsNullOrWhiteSpace(_settings.RemoteSyncUrl)
            || string.IsNullOrWhiteSpace(_settings.RemoteSyncApiKey))
            return null;

        _remoteSyncRunning = true;
        IsRemoteSyncing = true;
        SetRemotePhrase(RemoteSyncPhrase.Syncing);

        var machineName = RemoteSyncMachineName;

        return new RemoteSyncLocalState(
            _settings.RemoteSyncUrl.Trim(),
            _settings.RemoteSyncApiKey.Trim(),
            machineName.Trim(),
            _sync.SamplesCycleStartUtc,
            _settings.ActiveCycle,
            _settings.CycleHistory.ToList(),
            _sync.Samples.ToList());
    }

    private void ApplyRemoteSyncResult(RemoteSyncResult result)
    {
        try
        {
            if (!result.Success || result.Canonical == null)
            {
                _lastRemoteSyncFailed = true;
                SetRemotePhrase(
                    RemoteSyncPhrase.Failed,
                    failure: string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "Could not sync with the server."
                        : result.ErrorMessage);
                RaiseRemoteSyncIndicatorChanged();
                return;
            }

            var canonical = result.Canonical;
            var viewingLive = _displayedCycle == null || IsViewingLiveCycle;
            var added = _sync.MergeRemoteSamples(canonical.Samples, canonical.CycleStartUtc);

            var (active, history) = RemoteSyncMerge.MergeCycles(
                _settings.ActiveCycle,
                _settings.CycleHistory,
                canonical.ActiveCycle,
                canonical.CycleHistory);
            _settings.CycleHistory = history;

            var boundsChanged = !SameCycleBounds(_settings.ActiveCycle, active);
            if (boundsChanged)
            {
                _settings.ActiveCycle = active == null
                    ? null
                    : _calculator.GenerateCycleFromBounds(active.CycleStart, active.NextRenewal);
            }

            if (viewingLive && (boundsChanged || added > 0))
            {
                _displayedCycle = _settings.ActiveCycle;
                if (_displayedCycle != null)
                    RefreshDisplayedCycle();
                else
                {
                    Chart.NotifyDisplayedCycle(null, null);
                    Chart.Replace(null);
                    _liveTodayDayNumber = 0;
                    OnPropertyChanged(nameof(IsInitialized));
                    OnPropertyChanged(nameof(CycleStartText));
                    OnPropertyChanged(nameof(NextRenewalText));
                    OnPropertyChanged(nameof(CycleHeading));
                    NotifyTodayQuotaTexts();
                }
            }
            else if (!viewingLive && (boundsChanged || added > 0))
            {
                RebuildLiveDays();
                NotifyTodayQuotaTexts();
            }

            RaiseCycleNavChanged();
            _settings.LastRemoteSyncUtc = new DateTimeOffset(_clock.Now);
            _store.Save(_settings);
            NotifyTodayQuotaTexts();

            _lastRemoteSyncFailed = false;
            var syncedLocal = _settings.LastRemoteSyncUtc.Value.ToLocalTime().DateTime;
            SetRemotePhrase(RemoteSyncPhrase.LastSyncedWithSamples, syncedLocal, canonical.Samples.Count);
            RaiseRemoteSyncIndicatorChanged();
        }
        finally
        {
            EndRemoteSync();
        }
    }

    private void EndRemoteSync()
    {
        _remoteSyncRunning = false;
        IsRemoteSyncing = false;
        ScheduleRemoteSyncTimer();
    }

    private void ScheduleRemoteSyncTimer()
    {
        _remoteSyncTimer.Stop();
        if (!CanRemoteSync)
            return;

        _remoteSyncTimer.Interval = RemoteSyncIdleInterval;
        _remoteSyncTimer.Start();
    }

    private bool CanRemoteSync =>
        _settings.RemoteSyncEnabled
        && !string.IsNullOrWhiteSpace(_settings.RemoteSyncUrl)
        && !string.IsNullOrWhiteSpace(_settings.RemoteSyncApiKey);

    private async void OnRemoteSyncTimerTick(object? sender, EventArgs e)
    {
        try
        {
            await RunRemoteSyncAsync().ConfigureAwait(false);
        }
        catch
        {
        }
    }

    private static bool SameCycleBounds(QuotaCycle? left, QuotaCycle? right)
    {
        if (left == null || right == null)
            return left == null && right == null;
        return left.CycleStart == right.CycleStart && left.NextRenewal == right.NextRenewal;
    }

    private void ShowIdleRemoteSyncStatus()
    {
        if (!_settings.RemoteSyncEnabled)
            SetRemotePhrase(RemoteSyncPhrase.Off);
        else if (string.IsNullOrWhiteSpace(_settings.RemoteSyncUrl)
            || string.IsNullOrWhiteSpace(_settings.RemoteSyncApiKey))
            SetRemotePhrase(RemoteSyncPhrase.NeedsCredentials);
        else if (_settings.LastRemoteSyncUtc is { } last)
            SetRemotePhrase(RemoteSyncPhrase.LastSynced, last.ToLocalTime().DateTime);
        else
            SetRemotePhrase(RemoteSyncPhrase.NeverSynced);
    }

    private void SetRemotePhrase(
        RemoteSyncPhrase phrase,
        DateTime? syncedLocal = null,
        int sampleCount = 0,
        string? failure = null)
    {
        _remotePhrase = phrase;
        _remoteSyncedLocal = syncedLocal;
        _remoteSampleCount = sampleCount;
        _remoteFailure = failure;
        OnPropertyChanged(nameof(RemoteSyncStatusText));
    }

    private static string FormatRemoteStamp(DateTime? local) =>
        local?.ToString(InfoCardDateTimeFormat, CultureInfo.CurrentCulture) ?? "";

    private void RaiseRemoteSyncIndicatorChanged()
    {
        OnPropertyChanged(nameof(IsRemoteSyncConfigured));
        OnPropertyChanged(nameof(IsRemoteSyncUnconfigured));
        OnPropertyChanged(nameof(RemoteSyncIndicatorVisible));
        OnPropertyChanged(nameof(RemoteSyncIndicatorNeverSynced));
        OnPropertyChanged(nameof(RemoteSyncIndicatorOk));
        OnPropertyChanged(nameof(RemoteSyncIndicatorFailed));
        OnPropertyChanged(nameof(RemoteSyncIndicatorText));
    }

    private void OnSampleAppended(object? sender, UsageSnapshot snapshot) =>
        _ = RunRemoteSyncAsync();

    private void OnSyncStateChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(SyncStatusText));
        OnPropertyChanged(nameof(LastSyncText));
        OnPropertyChanged(nameof(CursorAccountIndicatorFailed));
        OnPropertyChanged(nameof(IsSyncing));
        OnPropertyChanged(nameof(HasSyncAlert));
        OnPropertyChanged(nameof(ShowSyncAlertSignInActions));
        OnPropertyChanged(nameof(ShowSignInButton));
        OnPropertyChanged(nameof(EmptyStateText));
        OnPropertyChanged(nameof(ShowEmptySignIn));
        OnPropertyChanged(nameof(IsCursorConnected));
        OnPropertyChanged(nameof(CursorAccountTitle));
        OnPropertyChanged(nameof(TrayToolTipText));
        ((AsyncRelayCommand)RefreshNowCommand).RaiseCanExecuteChanged();
        ((AsyncRelayCommand)SignInCommand).RaiseCanExecuteChanged();
        ((AsyncRelayCommand)DisconnectCommand).RaiseCanExecuteChanged();
        PersistCursorAccountConnected();
        PersistLastUsageSync();
    }

    private void PersistCursorAccountConnected()
    {
        if (_settings.CursorAccountConnected == IsCursorConnected)
            return;

        _settings.CursorAccountConnected = IsCursorConnected;
        _store.Save(_settings);
    }

    private void PersistLastUsageSync()
    {
        if (_sync.LastSuccessUtc is not { } last)
            return;
        if (_settings.LastUsageSyncUtc == last)
            return;

        _settings.LastUsageSyncUtc = last;
        _store.Save(_settings);
    }

    private void OnSnapshotReceived(object? sender, UsageSnapshot snapshot)
    {
        var startLocal = snapshot.BillingCycleStartUtc.LocalDateTime;
        var endLocal = snapshot.BillingCycleEndUtc.LocalDateTime;
        var live = _settings.ActiveCycle;
        var viewingLive = _displayedCycle == null || IsViewingLiveCycle;

        if (live == null || live.CycleStart.Date != startLocal.Date)
        {
            CycleHistory.ArchiveIfNewStartDate(_settings, startLocal);
            var created = _calculator.GenerateCycleFromBounds(startLocal, endLocal);
            _settings.ActiveCycle = created;
            if (viewingLive)
                _displayedCycle = created;
        }
        else if (live.CycleStart != startLocal || live.NextRenewal != endLocal)
        {
            var updated = new QuotaCycle
            {
                RenewalDay = startLocal.Day,
                CycleStart = startLocal,
                NextRenewal = endLocal
            };
            _settings.ActiveCycle = updated;
            if (viewingLive)
                _displayedCycle = updated;
        }

        PersistSettings();
        if (viewingLive)
        {
            _displayedCycle = _settings.ActiveCycle;
            RefreshDisplayedCycle();
        }
        else
        {
            RebuildLiveDays();
            NotifyTodayQuotaTexts();
            RaiseCycleNavChanged();
        }
    }

    private static string FormatPercent(decimal value) =>
        $"{(int)Math.Round(value, MidpointRounding.AwayFromZero)}%";

    public void SaveWindowPlacement(int x, int y, int width, int height, bool maximized)
    {
        if (_settings.WindowX == x
            && _settings.WindowY == y
            && _settings.WindowWidth == width
            && _settings.WindowHeight == height
            && _settings.WindowMaximized == maximized)
            return;

        _settings.WindowX = x;
        _settings.WindowY = y;
        _settings.WindowWidth = width;
        _settings.WindowHeight = height;
        _settings.WindowMaximized = maximized;
        _store.Save(_settings);
    }

    public bool TryGetSavedWindowPlacement(
        out int? x,
        out int? y,
        out int? width,
        out int? height,
        out bool maximized)
    {
        x = _settings.WindowX;
        y = _settings.WindowY;
        width = _settings.WindowWidth is int savedWidth && savedWidth > 0 ? savedWidth : null;
        height = _settings.WindowHeight is int savedHeight && savedHeight > 0 ? savedHeight : null;
        maximized = _settings.WindowMaximized;
        return x is not null || y is not null || width is not null || height is not null || maximized;
    }

    public bool TryBuildCycleCsv(out string csv)
    {
        csv = string.Empty;
        if (_displayedCycle == null || _displayedCycle.Days.Count == 0)
            return false;

        csv = CycleCsvBuilder.Build(_displayedCycle, _calculator, _sync.Samples);
        return true;
    }

    public bool TryBuildUsageSamplesCsv(out string csv)
    {
        csv = string.Empty;
        if (_sync.Samples.Count == 0)
            return false;

        csv = UsageSamplesCsvBuilder.Build(_sync.Samples);
        return true;
    }

    public bool TryWriteBackup(Stream destination, out string? error)
    {
        try
        {
            _backup.WriteBackup(destination, new DateTimeOffset(_clock.Now));
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = UiText.Translate(string.IsNullOrWhiteSpace(ex.Message)
                ? "Could not write the backup file."
                : ex.Message);
            return false;
        }
    }

    public bool TryRestoreBackup(Stream source, out string? error)
    {
        try
        {
            var result = _backup.RestoreBackup(source);
            if (!result.Success)
            {
                error = UiText.Translate(result.ErrorMessage ?? "Could not restore the backup file.");
                return false;
            }

            ReloadAfterRestore();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = UiText.Translate(string.IsNullOrWhiteSpace(ex.Message)
                ? "Could not restore the backup file."
                : ex.Message);
            return false;
        }
    }

    private void ApplyStartupRegistration(bool enabled)
    {
        try
        {
            if (enabled)
                _startupReg.Register(_settings.StartInNotificationTray);
            else
                _startupReg.Unregister();
        }
        catch
        {
        }
    }

    private void ReloadAfterRestore()
    {
        _settings = _store.Load();
        _sync.ReloadPersistedUsage(_settings.LastUsageSyncUtc);
        _sync.SetAutoSyncEnabled(_settings.AutoSyncEnabled);
        _sync.SetIntervalHours(_settings.SyncIntervalHours);

        ApplyStartupRegistration(_settings.RunAtStartup);

        _displayedCycle = _settings.ActiveCycle;
        if (_displayedCycle != null)
        {
            RefreshDisplayedCycle();
        }
        else
        {
            Chart.NotifyDisplayedCycle(null, null);
            Chart.Replace(null);
            _liveTodayDayNumber = 0;
            OnPropertyChanged(nameof(IsInitialized));
            OnPropertyChanged(nameof(CycleStartText));
            OnPropertyChanged(nameof(NextRenewalText));
            OnPropertyChanged(nameof(CycleHeading));
            NotifyTodayQuotaTexts();
            RaiseCycleNavChanged();
        }

        OnPropertyChanged(nameof(RunAtStartup));
        OnPropertyChanged(nameof(StartInNotificationTray));
        OnPropertyChanged(nameof(ThemeMode));
        OnPropertyChanged(nameof(SettingsTab));
        OnPropertyChanged(nameof(RawSampleMaxDays));
        OnPropertyChanged(nameof(AutoSyncEnabled));
        OnPropertyChanged(nameof(SyncIntervalHours));
        OnPropertyChanged(nameof(RemoteSyncEnabled));
        OnPropertyChanged(nameof(RemoteSyncUrl));
        OnPropertyChanged(nameof(RemoteSyncApiKey));
        OnPropertyChanged(nameof(RemoteSyncMachineName));
        _lastRemoteSyncFailed = false;
        ApplyUiLocale(UiLocales.Resolve(_settings.UiLocale));
        OnPropertyChanged(nameof(UiLocale));
        ShowIdleRemoteSyncStatus();
        RaiseRemoteSyncIndicatorChanged();
        ScheduleRemoteSyncTimer();
        PersistCursorAccountConnected();
        PersistLastUsageSync();
    }
}
