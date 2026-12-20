using Cai.Web.Noise;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// The published figure: false alarms per 1,000 production lines, estimated from the judged sample.
/// </summary>
public sealed class FalseAlarmsPerThousandLinesTests
{
    private static RepositoryUnit R(string id, long lines, int reported, int judged, int noise) =>
        new(id, lines, reported, judged, noise);

    [Fact]
    public void STAR_The_Judged_Share_Is_Applied_To_Every_Reported_Finding()
    {
        // ★★ 20 noise of 100 judged, over 1,000 reported: 200 estimated false alarms, not 20. A run that judged a
        // sample is not counted as if every unjudged finding were correct.
        var figure = FalseAlarmsPerThousandLines.Compute(
            [R("a", 50_000, 600, 60, 12), R("b", 50_000, 400, 40, 8)]);

        Assert.Equal(200, figure.EstimatedFalseAlarms!.Value, 9);
        Assert.Equal(100_000, figure.Lines);
        Assert.Equal(2.0, figure.Per1000Lines!.Value, 9);
    }

    [Fact]
    public void STAR_A_Repository_With_No_Finding_Still_Counts_In_The_Denominator()
    {
        // ★★ Dropping it would shrink the denominator exactly where the tool was quietest.
        var with = FalseAlarmsPerThousandLines.Compute(
            [R("a", 50_000, 100, 100, 10), R("quiet", 50_000, 0, 0, 0)]);
        var without = FalseAlarmsPerThousandLines.Compute([R("a", 50_000, 100, 100, 10)]);

        Assert.Equal(0.1, with.Per1000Lines!.Value, 9);
        Assert.Equal(0.2, without.Per1000Lines!.Value, 9);
    }

    [Fact]
    public void STAR_The_Interval_Is_Reproducible_And_Contains_The_Figure()
    {
        IReadOnlyList<RepositoryUnit> repos =
        [
            R("a", 40_000, 300, 30, 3), R("b", 10_000, 50, 50, 25), R("c", 25_000, 120, 60, 6),
            R("d", 60_000, 20, 20, 0), R("e", 5_000, 80, 40, 20),
        ];

        var once = FalseAlarmsPerThousandLines.Compute(repos);
        var again = FalseAlarmsPerThousandLines.Compute(repos);

        Assert.Equal(once, again);
        Assert.InRange(once.Per1000Lines!.Value, once.IntervalLow!.Value, once.IntervalHigh!.Value);
        Assert.True(once.IntervalHigh > once.IntervalLow, "five different repositories cannot give a zero-width interval");
    }

    [Fact]
    public void One_Repository_Gets_No_Interval()
    {
        // ★ Any interval drawn from one repository is a fact about that repository.
        var figure = FalseAlarmsPerThousandLines.Compute([R("only", 10_000, 10, 10, 2)]);

        Assert.NotNull(figure.Per1000Lines);
        Assert.Null(figure.IntervalLow);
        Assert.Null(figure.IntervalHigh);
    }

    [Fact]
    public void Nothing_Judged_Means_No_Figure_Rather_Than_Zero()
    {
        var figure = FalseAlarmsPerThousandLines.Compute([R("a", 10_000, 10, 0, 0), R("b", 10_000, 10, 0, 0)]);

        Assert.Null(figure.Per1000Lines);
        Assert.Null(figure.IntervalLow);
    }

    [Fact]
    public void STAR_Leave_One_Out_Names_The_Repository_That_Moves_The_Figure_Most()
    {
        // ★★ One noisy repository among quiet ones: the range is shown and the repository is named, never dropped.
        var loo = FalseAlarmsPerThousandLines.LeaveOneOutRange(
        [
            R("quiet-1", 100_000, 50, 50, 1), R("quiet-2", 100_000, 50, 50, 1), R("quiet-3", 100_000, 50, 50, 1),
            R("quiet-4", 100_000, 50, 50, 1), R("quiet-5", 100_000, 50, 50, 1), R("noisy", 10_000, 500, 50, 40),
        ]);

        Assert.Equal("noisy", loo.MostInfluentialRepository);
        Assert.True(loo.High > loo.Low);
    }

    [Fact]
    public void Findings_Per_Thousand_Lines_Is_Context_Over_The_Same_Lines()
    {
        Assert.Equal(2.5, FalseAlarmsPerThousandLines.FindingsPer1000Lines(250, 100_000)!.Value, 9);
        Assert.Null(FalseAlarmsPerThousandLines.FindingsPer1000Lines(250, 0));
    }
}
