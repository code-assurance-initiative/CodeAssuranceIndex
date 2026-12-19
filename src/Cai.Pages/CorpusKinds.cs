namespace Cai.Pages;

/// <summary>
/// The corpus read by kind of software (decision 0029): for each value of subject-tags.md §3, the codebases whose newest delivery
/// carries it.
/// </summary>
/// <remarks>
/// <para>★★ THE POPULATION IS THE CODEBASES WHOSE NEWEST DELIVERY CARRIES A TAG, AND NO WIDER. A value that is not listed says nothing
/// (subject-tags.md §1), so an untagged codebase is not "none of these": it is outside the population. Every value is compared with
/// the whole of that population, never with the corpus, because the corpus holds codebases nobody said anything about.</para>
///
/// <para>★ THE NEWEST DELIVERY IS THE READING, as everywhere on the sheet. A codebase tagged once and untagged since is not counted on
/// the strength of an older delivery.</para>
///
/// <para>★ THE ROWS ARE THE DATA'S. A value nobody carries is no row; it is listed by <see cref="Uncarried"/>, so a reader can tell a
/// value with no carrier from a value the standard does not define.</para>
/// </remarks>
public sealed record CorpusKinds
{
    /// <summary>The five bands, lowest first, in the words a delivery's verdict carries them.</summary>
    public static readonly IReadOnlyList<string> BandOrder = ["Critical", "Weak", "Adequate", "Strong", "Exemplary"];

    private CorpusKinds(KindStat? all, IReadOnlyList<KindStat> values)
    {
        All = all;
        Values = values;
    }

    /// <summary>Every codebase in the population together, or null when no newest delivery carries a tag this build knows.</summary>
    public KindStat? All { get; }

    /// <summary>One entry per value with at least one carrier, facet by facet in the order of <see cref="SubjectTagWords.Facets"/>.</summary>
    public IReadOnlyList<KindStat> Values { get; }

    /// <summary>The values of a facet that the standard defines and no codebase in the population carries, in the standard's order.</summary>
    public IReadOnlyList<string> Uncarried(string facet) =>
        [.. SubjectTagWords.Facets.Single(f => f.Key == facet).Values
            .Where(v => !Values.Any(s => s.Facet == facet && s.Value == v))];

    /// <summary>Fold the corpus by kind of software.</summary>
    /// <param name="records">One record per measured codebase.</param>
    public static CorpusKinds From(IEnumerable<SurveyRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);

        var carriers = records
            .Select(r => (Record: r, Values: SubjectTagWords.Facets
                .SelectMany(f => SubjectTagWords.ValuesOf(r.Latest.Subject.Tags, f.Key).Select(v => (Facet: f.Key, Value: v)))
                .ToList()))
            .Where(x => x.Values.Count > 0)
            .ToList();

        if (carriers.Count == 0)
        {
            return new CorpusKinds(null, []);
        }

        var values = new List<KindStat>();
        foreach (var facet in SubjectTagWords.Facets)
        {
            foreach (var value in facet.Values)
            {
                var carrying = carriers.Where(c => c.Values.Contains((facet.Key, value))).Select(c => c.Record).ToList();
                if (carrying.Count > 0)
                {
                    values.Add(KindStat.Of(facet.Key, value, carrying));
                }
            }
        }

        return new CorpusKinds(KindStat.Of("all", "all", [.. carriers.Select(c => c.Record)]), values);
    }
}

/// <summary>What the codebases carrying one value score: how many, their median, their middle half and how many fall in each band.</summary>
/// <param name="Facet">The facet's key in the package, or <c>all</c> for the whole population.</param>
/// <param name="Value">The value, or <c>all</c>.</param>
/// <param name="Codebases">How many codebases carry it.</param>
/// <param name="Median">Their median CAI.</param>
/// <param name="LowerQuartile">The CAI a quarter of them are at or below.</param>
/// <param name="UpperQuartile">The CAI three quarters of them are at or below.</param>
/// <param name="Bands">How many fall in each band, by the band their own newest delivery states. Every band is present, zero included.</param>
public sealed record KindStat(
    string Facet,
    string Value,
    int Codebases,
    double Median,
    double LowerQuartile,
    double UpperQuartile,
    IReadOnlyDictionary<string, int> Bands)
{
    internal static KindStat Of(string facet, string value, IReadOnlyList<SurveyRecord> records)
    {
        var scores = SurveyCorpus.Scores(records);

        // ★ EACH CODEBASE IN THE BAND ITS OWN VERDICT STATES, never a band read off a median: a band is a rubric's word for one
        //   score, and these codebases were scored under several rubric versions (see CorpusSheetBuilder's §3 remarks).
        var bands = CorpusKinds.BandOrder.ToDictionary(
            b => b,
            b => records.Count(r => string.Equals(r.Latest.Verdict.Band, b, StringComparison.OrdinalIgnoreCase)),
            StringComparer.Ordinal);

        return new KindStat(
            facet,
            value,
            records.Count,
            SurveyCorpus.Quantile([.. scores], 0.5),
            SurveyCorpus.Quantile([.. scores], 0.25),
            SurveyCorpus.Quantile([.. scores], 0.75),
            bands);
    }
}
