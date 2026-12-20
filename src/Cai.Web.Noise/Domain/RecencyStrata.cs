namespace Cai.Web.Noise;

/// <summary>
/// How recently a vendor developed against a holdout repository — declared by the vendor, published by CAI.
/// </summary>
/// <remarks>
/// ★★ "Has this tool seen this code before?" is a property of the TOOL, not of the holdout, so it cannot be
/// derived from the draw and has to be declared. The declaration is published, which is what makes it costly
/// to get wrong.
/// </remarks>
internal enum RecencyStratum
{
    /// <summary>Never used by this vendor for development. The pristine anchor.</summary>
    NeverTrained,

    /// <summary>Used one cycle ago.</summary>
    TrainedOneCycleAgo,

    /// <summary>Used two or more cycles ago.</summary>
    TrainedTwoPlusCyclesAgo,
}

/// <summary>One stratum's judged findings within a run.</summary>
/// <param name="Stratum">Which stratum.</param>
/// <param name="Judged">Findings from repositories in it that reached a verdict.</param>
/// <param name="Noise">Of those, how many were noise.</param>
internal sealed record RecencyTally(RecencyStratum Stratum, int Judged, int Noise);

/// <summary>
/// The recency declaration: which judged findings fell on code the tool had been developed against.
/// </summary>
/// <remarks>
/// <para>★★ IT NEEDS A PERMANENTLY PRISTINE SLICE. Without a never-trained endpoint the decay curve measures nothing,
/// and "one cycle of cooling off is enough" stays an assertion rather than a result. A run whose holdout contains no
/// never-trained repositories can still publish, and must say so rather than let the absence read as "no
/// overfitting".</para>
///
/// <para>★ Published as judged and noise counts per stratum. A share per stratum moves with the code in each stratum
/// as any share of findings does, so none is published.</para>
/// </remarks>
internal static class RecencyStrata
{
    /// <summary>Parse a wire value, or null when the vocabulary does not know it.</summary>
    public static RecencyStratum? ParseOrNull(string? value) =>
        (value ?? "").Trim().ToLowerInvariant().Replace("-", "").Replace("_", "") switch
        {
            "nevertrained" or "pristine" => RecencyStratum.NeverTrained,
            "trainedonecycleago" or "onecycleago" => RecencyStratum.TrainedOneCycleAgo,
            "trainedtwopluscyclesago" or "twopluscyclesago" or "older" =>
                RecencyStratum.TrainedTwoPlusCyclesAgo,
            _ => null,
        };

    /// <summary>The wire value.</summary>
    public static string Wire(RecencyStratum value) => value switch
    {
        RecencyStratum.NeverTrained => "never-trained",
        RecencyStratum.TrainedOneCycleAgo => "trained-one-cycle-ago",
        _ => "trained-two-plus-cycles-ago",
    };

    /// <summary>What the stratum means, published beside the declaration.</summary>
    public static string Means(RecencyStratum value) => value switch
    {
        RecencyStratum.NeverTrained =>
            "Never used by this vendor for development: the pristine anchor.",
        RecencyStratum.TrainedOneCycleAgo => "Used for development one cycle ago.",
        _ => "Used for development two or more cycles ago.",
    };

    /// <summary>
    /// Whether the run carries a pristine slice at all.
    /// </summary>
    /// <remarks>
    /// ★ Published as its own field. A run without one is not disqualified — the first period on a new
    /// holdout genuinely has none — but the absence has to be visible, because a missing gap and a gap of
    /// zero are opposite claims and look identical when one of them is a blank.
    /// </remarks>
    public static bool HasPristineSlice(IReadOnlyCollection<RecencyTally> tallies)
    {
        ArgumentNullException.ThrowIfNull(tallies);
        return tallies.Any(t => t.Stratum == RecencyStratum.NeverTrained && t.Judged > 0);
    }
}
