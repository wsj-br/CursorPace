using CursorPace.Models;
using CursorPace.Services;

namespace CursorPace.Tests;

public class SampleEstimationTests
{
    private readonly CycleCalculator _calculator = new();

    [Fact]
    public void RebuildDays_UsesLastSampleOfEachLocalDate()
    {
        var start = new DateTime(2026, 8, 2, 22, 19, 47);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddMonths(1));
        var day1 = new DateTime(2026, 8, 2);
        var day2 = new DateTime(2026, 8, 3);
        var samples = new List<UsageSample>
        {
            SampleAt(new DateTime(2026, 8, 2, 23, 0, 0), 4m, 5m),
            SampleAt(new DateTime(2026, 8, 2, 23, 50, 0), 6m, 7m),
            SampleAt(new DateTime(2026, 8, 3, 10, 0, 0), 10m, 12m)
        };

        _calculator.RebuildDays(cycle, samples, day2);

        var first = cycle.Days.Single(d => d.Date == day1);
        var second = cycle.Days.Single(d => d.Date == day2);
        var third = cycle.Days.Single(d => d.Date == day2.AddDays(1));

        Assert.Equal(6m, first.CursorModelsPercent);
        Assert.Equal(7m, first.OtherModelsPercent);
        Assert.True(first.CursorModelsIsActual);
        Assert.Equal(10m, second.CursorModelsPercent);
        Assert.True(second.CursorModelsIsActual);
        Assert.False(third.CursorModelsIsActual);
        Assert.Equal(
            _calculator.ExpectedPercent(cycle, QuotaKind.CursorModels, third.DayNumber, samples),
            third.CursorModelsPercent);
    }

    [Fact]
    public void RebuildDays_IgnoresSamplesBeforeCycleStart()
    {
        var start = new DateTime(2026, 8, 2, 22, 19, 47);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddMonths(1));
        var samples = new List<UsageSample>
        {
            SampleAt(new DateTime(2026, 8, 2, 10, 0, 0), 4m, 5m)
        };

        _calculator.RebuildDays(cycle, samples, start.Date);

        Assert.False(cycle.Days[0].CursorModelsIsActual);
        Assert.Equal(0m, cycle.Days[0].CursorModelsPercent);
    }

    [Fact]
    public void EstimateDailyUsage_OnlySampleAtCycleStart_ReturnsNull()
    {
        var start = new DateTime(2026, 1, 1);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddDays(31));
        var samples = new List<UsageSample>
        {
            SampleAt(start, 20m, 20m)
        };

        Assert.Null(_calculator.EstimateDailyUsage(cycle, QuotaKind.CursorModels, samples));
        Assert.Null(_calculator.EstimateRunOutDayNumber(cycle, QuotaKind.CursorModels, samples));
    }

    [Fact]
    public void EstimateDailyUsage_SingleSampleAfterStart_BlendsAveragePaceWithExpectedPace()
    {
        var start = new DateTime(2026, 8, 2, 22, 19, 47);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddMonths(1));
        var lastLocal = new DateTime(2026, 8, 18, 13, 1, 24);
        var samples = new List<UsageSample>
        {
            SampleAt(lastLocal, 34.0425m, 52.5636m)
        };

        Assert.Equal(
            BlendedDailyRate(cycle, lastLocal, 34.0425m),
            _calculator.EstimateDailyUsage(cycle, QuotaKind.CursorModels, samples)!.Value,
            precision: 10);
        Assert.Equal(
            BlendedDailyRate(cycle, lastLocal, 52.5636m),
            _calculator.EstimateDailyUsage(cycle, QuotaKind.OtherModels, samples)!.Value,
            precision: 10);
    }

    [Fact]
    public void EstimateDailyUsage_UsesOnlyTheNewestSample()
    {
        var start = new DateTime(2026, 8, 2, 22, 0, 0);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddMonths(1));
        var noon = new DateTime(2026, 8, 18, 12, 0, 0);
        var evening = noon.AddHours(6);
        var samples = new List<UsageSample>
        {
            SampleAt(start.AddDays(2), 30m, 40m),
            SampleAt(noon, 30m, 40m),
            SampleAt(evening, 36m, 40m)
        };

        var rate = _calculator.EstimateDailyUsage(cycle, QuotaKind.CursorModels, samples);
        Assert.NotNull(rate);
        Assert.Equal(BlendedDailyRate(cycle, evening, 36m), rate.Value, precision: 10);
        Assert.Equal(
            36m,
            _calculator.ProjectedPercentAt(cycle, QuotaKind.CursorModels, evening, samples)!.Value,
            precision: 10);
    }

    [Fact]
    public void EstimateDailyUsage_BurstRightAfterCycleStart_IsDampedTowardExpectedPace()
    {
        var start = new DateTime(2026, 8, 2, 22, 19, 47);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddMonths(1));
        var samples = new List<UsageSample>
        {
            SampleAt(start.AddMinutes(40), 5m, 5m)
        };

        var rate = _calculator.EstimateDailyUsage(cycle, QuotaKind.CursorModels, samples);
        var expectedPacePerDay = 100m / ((decimal)(cycle.NextRenewal - cycle.CycleStart).TotalDays);
        Assert.NotNull(rate);
        Assert.Equal(BlendedDailyRate(cycle, start.AddMinutes(40), 5m), rate.Value, precision: 10);
        Assert.True(rate.Value > expectedPacePerDay);
        Assert.True(rate.Value < expectedPacePerDay + 1m);
    }

    [Fact]
    public void EstimateRunOutDayNumber_WithSamples_ProjectsFromLastTimestamp()
    {
        var start = new DateTime(2026, 2, 1);
        var cycle = _calculator.GenerateCycleFromBounds(start, start.AddDays(28));
        var samples = new List<UsageSample>
        {
            SampleAt(start, 0m, 0m),
            SampleAt(start.AddDays(3), 15m, 15m)
        };

        Assert.Equal(4m, _calculator.EstimateDailyUsage(cycle, QuotaKind.CursorModels, samples)!.Value, precision: 10);
        Assert.Equal(start.AddDays(24.25), _calculator.EstimateRunOutInstant(cycle, QuotaKind.CursorModels, samples));
        Assert.Equal(25, _calculator.EstimateRunOutDayNumber(cycle, QuotaKind.CursorModels, samples));
    }

    private static decimal BlendedDailyRate(QuotaCycle cycle, DateTime last, decimal percent)
    {
        var elapsedDays = (decimal)(last - cycle.CycleStart).TotalDays;
        var cycleDays = (decimal)(cycle.NextRenewal - cycle.CycleStart).TotalDays;
        var prior = CycleCalculator.EstimatePriorDays;
        return (percent + 100m * prior / cycleDays) / (elapsedDays + prior);
    }

    private static UsageSample SampleAt(DateTime local, decimal cursor, decimal other)
    {
        var offset = TimeZoneInfo.Local.GetUtcOffset(local);
        return new UsageSample
        {
            TimestampUtc = new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), offset),
            CursorModelsPercent = cursor,
            OtherModelsPercent = other
        };
    }
}
