using Cai.Pages.Publishing;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// How precise one figure on the corpus sheet is, read off its own population (decision 0029).
/// </summary>
/// <remarks>
/// ★★ THE THRESHOLDS ARE THE STANDARD'S, so they are pinned here number by number: a median is green within ±2 CAI points and red
/// wider than ±5, a share is green within ±5 percentage points and red wider than ±10, and a row is as precise as its least precise
/// figure. The median's half-width is 28/√n, measured by bootstrap on real scores; the share's is the 95 % interval of a proportion.
/// </remarks>
public sealed class PrecisionLightTests
{
    [Theory]
    [InlineData(196, 2.0)]
    [InlineData(100, 2.8)]
    [InlineData(49, 4.0)]
    public void A_median_is_known_to_within_28_over_the_root_of_its_population(int n, double halfWidth) =>
        Assert.Equal(halfWidth, PrecisionLight.MedianHalfWidth(n), 1);

    [Theory]
    [InlineData(196, PrecisionLevel.Green)]
    [InlineData(1000, PrecisionLevel.Green)]
    [InlineData(195, PrecisionLevel.Yellow)]
    [InlineData(32, PrecisionLevel.Yellow)]
    [InlineData(31, PrecisionLevel.Red)]
    [InlineData(1, PrecisionLevel.Red)]
    [InlineData(0, PrecisionLevel.Red)]
    public void A_median_is_green_within_2_points_and_red_wider_than_5(int n, PrecisionLevel level) =>
        Assert.Equal(level, PrecisionLight.OfMedian(n));

    [Theory]
    [InlineData(200, 400, PrecisionLevel.Green)]
    [InlineData(185, 370, PrecisionLevel.Yellow)]
    [InlineData(47, 94, PrecisionLevel.Yellow)]
    [InlineData(45, 90, PrecisionLevel.Red)]
    [InlineData(950, 1000, PrecisionLevel.Green)]
    public void A_share_is_green_within_5_points_and_red_wider_than_10(int k, int n, PrecisionLevel level) =>
        Assert.Equal(level, PrecisionLight.OfShare(k, n));

    /// <summary>
    /// ★★ NONE OF THREE IS NOT KNOWN TO WITHIN ±0. The plain interval p ± 1.96·√(p(1−p)/n) is zero wide at p = 0 and p = 1 however small
    /// n is, which would light "0 of 3 affected" green. Two successes and two failures are added before the width is taken
    /// (Agresti and Coull), which changes nothing that matters at a few hundred codebases and everything at three.
    /// </summary>
    [Theory]
    [InlineData(0, 3)]
    [InlineData(3, 3)]
    [InlineData(0, 20)]
    public void A_share_at_none_or_all_of_a_few_is_too_few_to_read(int k, int n) =>
        Assert.Equal(PrecisionLevel.Red, PrecisionLight.OfShare(k, n));

    [Fact]
    public void A_row_is_as_precise_as_its_least_precise_figure()
    {
        Assert.Equal(PrecisionLevel.Yellow, PrecisionLight.Of(1000, 185, 370).Level);
        Assert.Equal(PrecisionLevel.Red, PrecisionLight.Of(20, 200, 400).Level);
        Assert.Equal(PrecisionLevel.Green, PrecisionLight.Of(1000, 200, 400).Level);
        Assert.Equal(PrecisionLevel.Green, PrecisionLight.Of(1000).Level);
    }

    /// <summary>
    /// ★★ THE COUNT STAYS ONE HOVER AWAY. The page promises that every share can be checked against the counts it was taken from; the
    /// light replaced the count column, so its tip carries the counts and the interval each one gives.
    /// </summary>
    [Fact]
    public void The_light_says_its_counts_and_its_interval()
    {
        var light = PrecisionLight.Of(1204, 702, 1020);

        Assert.Contains("1,204 codebases", light.Tip, StringComparison.Ordinal);
        Assert.Contains("±0.8 CAI points", light.Tip, StringComparison.Ordinal);
        Assert.Contains("702 of 1,020", light.Tip, StringComparison.Ordinal);
        Assert.Contains("±2.8 percentage points", light.Tip, StringComparison.Ordinal);
        Assert.Contains("95 %", light.Tip, StringComparison.Ordinal);
    }

    /// <summary>★ Three shapes, so the level is never told by colour alone; the word, the legend line's, is for a screen reader and the tip.</summary>
    [Fact]
    public void Each_level_has_its_own_word()
    {
        Assert.Equal("green", PrecisionLight.Of(1000).Key);
        Assert.Equal("yellow", PrecisionLight.Of(100).Key);
        Assert.Equal("red", PrecisionLight.Of(10).Key);
        Assert.Equal(3, new[] { PrecisionLight.Of(1000).Label, PrecisionLight.Of(100).Label, PrecisionLight.Of(10).Label }.Distinct().Count());
        Assert.Equal("Sure", PrecisionLight.Of(1000).Label);
        Assert.Equal("Too few to read", PrecisionLight.Of(10).Label);
    }
}
