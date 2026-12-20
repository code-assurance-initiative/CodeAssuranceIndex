namespace Cai.Web.Noise;

/// <summary>The funnel from what a tool reported to what the published figures were computed on.</summary>
/// <param name="Shortfall">
/// ★ Positive when findings went missing, negative when more were judged than ever entered. Named rather
/// than absorbed: the findings that fall out of a funnel are exactly the ones a reader wants to see.
/// </param>
internal sealed record CensusCheck(
    int Reported, int Adjudicated, int Excluded, int Unrated, int Shortfall)
{
    public bool Balances => Shortfall == 0;
}

/// <summary>The census and the judged split that travel with a publication.</summary>
/// <remarks>
/// ★★ Deliberately offers no combined figure. "Valid but not actionable" is not noise: a finding that is
/// true and that nobody can act on is a real cost and a DIFFERENT one, and adding the two together hides
/// which problem the tool actually has.
/// </remarks>
internal sealed record PublicationSummary(
    CensusCheck Census,
    int ValidAndActionable, int ValidNotActionable, int Noise,
    double? ActionabilityRate);

/// <summary>
/// The census and the actionability split.
/// </summary>
internal static class PublicationSurface
{
    public static CensusCheck CheckCensus(int reported, int adjudicated, int excluded, int unrated) =>
        new(reported, adjudicated, excluded, unrated, reported - (adjudicated + excluded + unrated));

    /// <summary>
    /// The share of VALID findings a person could act on.
    /// </summary>
    /// <remarks>
    /// ★ Over valid findings, never over everything reported. Dividing by the whole set mixes false alarms
    /// into it, and a tool could then improve its actionability by producing more of them.
    /// </remarks>
    public static double? ActionabilityRate(int validAndActionable, int validNotActionable, int noise)
    {
        _ = noise;
        var valid = validAndActionable + validNotActionable;
        return valid > 0 ? (double)validAndActionable / valid : null;
    }

    public static PublicationSummary Summarise(
        int reported, int adjudicated, int excluded, int unrated,
        int validAndActionable, int validNotActionable, int noise) =>
        new(
            Census: CheckCensus(reported, adjudicated, excluded, unrated),
            ValidAndActionable: validAndActionable,
            ValidNotActionable: validNotActionable,
            Noise: noise,
            ActionabilityRate: ActionabilityRate(validAndActionable, validNotActionable, noise));
}
