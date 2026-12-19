using System.Globalization;

namespace Cai.Pages.Publishing;

/// <summary>How precise a figure is: within the standard's narrow bound, within its wide one, or wider than that.</summary>
public enum PrecisionLevel
{
    /// <summary>A median within ±2 CAI points and a share within ±5 percentage points.</summary>
    Green,

    /// <summary>Within ±5 and ±10.</summary>
    Yellow,

    /// <summary>Wider than that: too few to read.</summary>
    Red,
}

/// <summary>The light one row of the corpus sheet carries: its level, its word, and the counts and intervals it was read from.</summary>
/// <param name="Level">The level.</param>
/// <param name="Tip">The counts and the 95 % interval of each figure, in words.</param>
public sealed record Light(PrecisionLevel Level, string Tip)
{
    /// <summary>The key a page draws the light by: green, yellow or red.</summary>
    public string Key => Level switch
    {
        PrecisionLevel.Green => "green",
        PrecisionLevel.Yellow => "yellow",
        _ => "red",
    };

    /// <summary>The level in words, as the legend line names it: for a screen reader and the head of the tip. ★ Never printed beside the light.</summary>
    public string Label => Level switch
    {
        PrecisionLevel.Green => "Sure",
        PrecisionLevel.Yellow => "Indicative",
        _ => "Too few to read",
    };
}

/// <summary>
/// The precision traffic light of decision 0029: how precise a median or a share on the corpus sheet is, read off its own population.
/// </summary>
/// <remarks>
/// <para>★★ PER FIGURE, FROM ITS OWN N. A row of the language board states a median over the codebases written in that language and a
/// share over the ones whose dependencies a scanner could resolve, two populations of different sizes; each is judged on its own, and
/// the row is as precise as its least precise figure.</para>
///
/// <para>★★ THE MEDIAN'S WIDTH IS 28/√n CAI POINTS, MEASURED, NOT ASSUMED. Resampling the 1,028 scores of the codebases that carried
/// subject tags in the reading of 19 December 2026 (4,000 draws for each n, with replacement) gave a 95 % half-width times √n of 27.7
/// at n = 30, 28.0 at 100, 27.9 at 200 and 28.0 at 500. The constant is the spread of real CAI scores around their median, and the
/// proposal says when it is measured again.</para>
///
/// <para>★★ THE SHARE'S WIDTH IS THE 95 % INTERVAL OF A PROPORTION, 1.96·√(p(1−p)/n), in percentage points, with two successes and two
/// failures added first (Agresti and Coull). Without them the interval is zero wide at none and at all, and "0 of 3 affected" would
/// light green.</para>
/// </remarks>
public static class PrecisionLight
{
    /// <summary>The 95 % half-width of a median of one codebase, in CAI points: the median of n is known to ±<c>28/√n</c>.</summary>
    public const double MedianSpread = 28.0;

    /// <summary>The narrow bound on a median, in CAI points.</summary>
    public const double MedianGreen = 2.0;

    /// <summary>The wide bound on a median, in CAI points.</summary>
    public const double MedianYellow = 5.0;

    /// <summary>The narrow bound on a share, in percentage points.</summary>
    public const double ShareGreen = 5.0;

    /// <summary>The wide bound on a share, in percentage points.</summary>
    public const double ShareYellow = 10.0;

    /// <summary>The 95 % half-width of a median of <paramref name="n"/> scores, in CAI points.</summary>
    public static double MedianHalfWidth(long n) => n <= 0 ? double.PositiveInfinity : MedianSpread / Math.Sqrt(n);

    /// <summary>The 95 % half-width of <paramref name="numerator"/> of <paramref name="denominator"/>, in percentage points.</summary>
    public static double ShareHalfWidth(long numerator, long denominator)
    {
        if (denominator <= 0)
        {
            return double.PositiveInfinity;
        }

        var n = denominator + 4.0;
        var p = (numerator + 2.0) / n;
        return 196.0 * Math.Sqrt(p * (1 - p) / n);
    }

    /// <summary>How precise a median of <paramref name="n"/> scores is.</summary>
    public static PrecisionLevel OfMedian(long n) => Level(MedianHalfWidth(n), MedianGreen, MedianYellow);

    /// <summary>How precise <paramref name="numerator"/> of <paramref name="denominator"/> is.</summary>
    public static PrecisionLevel OfShare(long numerator, long denominator) =>
        Level(ShareHalfWidth(numerator, denominator), ShareGreen, ShareYellow);

    /// <summary>
    /// The light of a row that states a median of <paramref name="codebases"/> scores and, when it states one, a share of
    /// <paramref name="shareNumerator"/> of <paramref name="shareDenominator"/>.
    /// </summary>
    public static Light Of(long codebases, long? shareNumerator = null, long? shareDenominator = null)
    {
        var median = OfMedian(codebases);
        var tip = codebases <= 0
            ? "No codebases."
            : string.Create(
                CultureInfo.InvariantCulture,
                $"The median of {Count(codebases)} {Plural(codebases, "codebase", "codebases")} is known to within "
                + $"±{MedianHalfWidth(codebases):0.0} CAI points (95 %).");

        var level = median;
        if (shareNumerator is { } k && shareDenominator is { } m && m > 0)
        {
            var share = OfShare(k, m);
            level = (PrecisionLevel)Math.Max((int)level, (int)share);
            tip += string.Create(
                CultureInfo.InvariantCulture,
                $" The share, {Count(k)} of {Count(m)}, to within ±{ShareHalfWidth(k, m):0.0} percentage points (95 %).");
        }

        var light = new Light(level, string.Empty);
        return light with { Tip = $"{light.Label}. {tip}" };
    }

    private static PrecisionLevel Level(double halfWidth, double green, double yellow) =>
        halfWidth <= green ? PrecisionLevel.Green
        : halfWidth <= yellow ? PrecisionLevel.Yellow
        : PrecisionLevel.Red;

    private static string Count(long n) => n.ToString("#,0", CultureInfo.InvariantCulture);

    private static string Plural(long n, string one, string many) => n == 1 ? one : many;
}
