namespace CursorPace.Models;

public enum UsageChartRange
{
    OneDay,
    TwoDays,
    FiveDays,
    OneWeek,
    TwoWeeks,
    OneMonth
}

/// <summary>
/// Right-edge gap for each chart range. Edit <see cref="TrailingLeads"/> to change it.
/// </summary>
public static class UsageChartScale
{
    public static readonly (UsageChartRange Range, TimeSpan Lead)[] TrailingLeads =
    [
        (UsageChartRange.OneDay, TimeSpan.FromHours(2)),
        (UsageChartRange.TwoDays, TimeSpan.FromHours(4)),
        (UsageChartRange.FiveDays, TimeSpan.FromHours(12)),
        (UsageChartRange.OneWeek, TimeSpan.FromHours(16)),
        (UsageChartRange.TwoWeeks, TimeSpan.FromHours(24)),
        (UsageChartRange.OneMonth, TimeSpan.Zero)
    ];
}
