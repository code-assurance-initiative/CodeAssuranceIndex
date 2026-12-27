using System.Globalization;
using Cai.Delivery;

namespace Cai.Pages;

/// <summary>
/// What a survey is compared with: the measured projects in its language, as they stood when the week began.
/// </summary>
/// <remarks>
/// <para>★★ A WEEK OLD ON PURPOSE. The corpus is measured round the clock, and a comparison with "right now" would change every page in a
/// language each time one project in it is measured: thousands of pages rewritten every hour to move a rank by one. Each project counts
/// with its newest delivery from before Monday (UTC), and the page says which day that is. The survey itself always shows its newest.</para>
/// <para>★ Nothing is stored: the week's start and the deliveries decide it, so two sweeps in one week compose the same page.</para>
/// </remarks>
internal sealed class SurveyPeers
{
    /// <summary>How many projects a comparison needs before "the middle of them" says something.</summary>
    internal const int Fewest = 20;

    /// <summary>How many ranges the score axis is cut into when a project is shown among its peers.</summary>
    private const int Ranges = 20;

    private readonly Dictionary<string, LanguagePeers> _byLanguage;

    private SurveyPeers(DateTimeOffset asOf, Dictionary<string, LanguagePeers> byLanguage)
    {
        AsOf = asOf;
        _byLanguage = byLanguage;
    }

    /// <summary>The Monday the comparison was taken.</summary>
    public DateTimeOffset AsOf { get; }

    /// <summary>The projects a delivery's subject is compared with, or null when its language is unknown or has too few.</summary>
    public LanguagePeers? For(DeliveryPayload delivery) =>
        Language(delivery) is { } language ? _byLanguage.GetValueOrDefault(language) : null;

    public static SurveyPeers Of(IReadOnlyCollection<SurveyRecord> records, DateTimeOffset takenAt)
    {
        ArgumentNullException.ThrowIfNull(records);
        var today = takenAt.UtcDateTime.Date;
        var asOf = new DateTimeOffset(today.AddDays(-(((int)today.DayOfWeek + 6) % 7)), TimeSpan.Zero);

        var fields = records
            .Select(r => r.Deliveries.LastOrDefault(d => IssuedBefore(d, asOf)))
            .OfType<DeliveryPayload>()
            .Select(d => (Delivery: d, Language: Language(d), Path: SurveyAddress.For(d.Subject.Host, d.Subject.Repository)))
            .Where(x => x.Language is not null && x.Path is not null)
            .GroupBy(x => x.Language!, StringComparer.Ordinal)
            .Where(g => g.Count() >= Fewest)
            .ToDictionary(g => g.Key, g => new LanguagePeers(g.Key, [.. g.Select(x => (x.Path!, x.Delivery))]), StringComparer.Ordinal);

        return new SurveyPeers(asOf, fields);
    }

    private static bool IssuedBefore(DeliveryPayload delivery, DateTimeOffset when) =>
        DateTimeOffset.TryParse(delivery.IssuedAt, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var issued) && issued < when;

    private static string? Language(DeliveryPayload delivery) =>
        delivery.Subject.Languages?.Primary is { } primary && !string.IsNullOrWhiteSpace(primary) ? primary.Trim().ToLowerInvariant() : null;

    /// <summary>The measured projects in one language.</summary>
    internal sealed class LanguagePeers
    {
        private readonly Dictionary<string, double> _scores;
        private readonly List<double> _sorted;
        private readonly Dictionary<string, double> _middles;
        private readonly int[] _counts = new int[Ranges];

        internal LanguagePeers(string language, List<(string Path, DeliveryPayload Delivery)> projects)
        {
            Name = PageProse.LanguageName(language);
            GuidePath = SurveyCorpus.GuidePathFor(language, projects.Count);
            _scores = projects.GroupBy(p => p.Path, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Last().Delivery.Verdict.Cai, StringComparer.Ordinal);
            _sorted = [.. _scores.Values.Order()];
            (Low, Middle, High) = (SurveyCorpus.Quantile(_sorted, 0.25), SurveyCorpus.Quantile(_sorted, 0.5), SurveyCorpus.Quantile(_sorted, 0.75));
            foreach (var score in _sorted)
            {
                _counts[RangeOf(score)]++;
            }

            _middles = projects.SelectMany(p => p.Delivery.Verdict.Lenses)
                .GroupBy(l => l.Lens, StringComparer.Ordinal)
                .Where(g => g.Count() >= Fewest)
                .ToDictionary(g => g.Key, g => SurveyCorpus.Median([.. g.Select(l => l.Score)]), StringComparer.Ordinal);

            var names = projects.GroupBy(p => p.Path, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Last().Delivery.Subject.Repository, StringComparer.Ordinal);
            Known = [.. WellKnownSurveys.InOrder.Where(names.ContainsKey).Select(path => (names[path], path, _scores[path]))];
        }

        /// <summary>The language as a reader writes it.</summary>
        public string Name { get; }

        /// <summary>The page that lists them all, or null when the language has none.</summary>
        public string? GuidePath { get; }

        /// <summary>The well-known ones, best known first.</summary>
        public IReadOnlyList<(string Repository, string Path, double Score)> Known { get; }

        /// <summary>The middle score of an area, or null when too few projects have it.</summary>
        public double? MiddleOf(string lens) => _middles.TryGetValue(lens, out var middle) ? middle : null;

        /// <summary>A quarter of them score lower than this, half lower than <see cref="Middle"/> and a quarter higher than <see cref="High"/>.</summary>
        public double Low { get; }

        public double Middle { get; }

        public double High { get; }

        /// <summary>Where a survey stands among the others, with its own newest score in place of the one it had on Monday.</summary>
        public Place PlaceOf(string path, double score)
        {
            var had = _scores.TryGetValue(path, out var before);
            var counts = (int[])_counts.Clone();
            if (had)
            {
                counts[RangeOf(before)]--;
            }

            counts[RangeOf(score)]++;
            var lower = FirstAt(s => s >= score) - (had && before < score ? 1 : 0);
            var higher = _sorted.Count - FirstAt(s => s > score) - (had && before > score ? 1 : 0);
            return new Place(lower, higher, _sorted.Count - (had ? 1 : 0), counts);
        }

        private int FirstAt(Func<double, bool> reached)
        {
            var (from, to) = (0, _sorted.Count);
            while (from < to)
            {
                var middle = (from + to) / 2;
                (from, to) = reached(_sorted[middle]) ? (from, middle) : (middle + 1, to);
            }

            return from;
        }

        private static int RangeOf(double score) => Math.Clamp((int)(score / (100.0 / Ranges)), 0, Ranges - 1);
    }

    /// <summary>A survey among its peers: how many of the <paramref name="Others"/> score lower and higher, and how many, the survey with
    /// them, score in each range from 0 to 100.</summary>
    internal sealed record Place(int Lower, int Higher, int Others, IReadOnlyList<int> Counts)
    {
        public int Rank => Higher + 1;

        public int All => Others + 1;
    }
}
