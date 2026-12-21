using System.Globalization;
using System.Buffers;

namespace Cai.Scoring;

/// <summary>One category's roll-up: its confidence-weighted 0–100 score (null when nothing deterministic measured it),
/// the lens it feeds, and how many dimensions folded into it.</summary>
public sealed record CategoryResult(string Category, string Lens, double? Score, int DimensionCount);

/// <summary>One lens's result in a CAI: the rolled-up 0–100 score, its band (quality-bar-adjusted, capped at Fair when
/// critical-gated), whether a critical contributor gated it, how many items folded into it, and its share of the
/// headline (worst-first OWA weight, and weight×score contribution).</summary>
public sealed record LensResult(string Lens, double Score, Band Band, bool CriticalGated, int ItemCount, double Weight, double Contribution)
{
    /// <summary>The ids of the measured, non-advisory contributors that scored Critical (&lt; <see cref="CaiScorer.CriticalGate"/>
    /// effective) and so capped this lens's band at Fair — e.g. <c>["C1", "D15"]</c>. Empty when the lens is ungated.
    /// Carried so a consumer can name WHY the band was capped ("gated by C1") rather than show an anonymous flag; the
    /// gate changes the band, never the score.</summary>
    public IReadOnlyList<string> CriticalContributors { get; init; } = [];
}

/// <summary>A computed CAI: the 0–100 headline, its (coherence-capped) band, the rubric version, the per-lens roll-up,
/// the per-category breakdown, the legacy equal-weight aggregate, the unweighted category mean, and the coherence note
/// (non-empty when the headline band was capped to not out-promise the weakest category).</summary>
public sealed record CaiScore(
    double Headline,
    Band Band,
    string RubricVersion,
    IReadOnlyList<LensResult> Lenses,
    IReadOnlyList<CategoryResult> Categories,
    double Aggregate,
    double? CategoryMean,
    string CoherenceNote)
{
    /// <summary>Back-compat view: the across-lens contributions (lens, score, weight, contribution).</summary>
    public IReadOnlyList<LensContribution> Contributions =>
        Lenses.Select(l => new LensContribution(l.Lens, l.Score, l.Weight, l.Contribution)).ToList();
}

/// <summary>One lens's across-lens contribution to the headline.</summary>
public sealed record LensContribution(string Lens, double Score, double Weight, double Contribution);

/// <summary>The outcome of reproducing a published headline from its evidence.</summary>
public sealed record VerifyResult(bool Reproduced, double Computed, double Claimed, double Delta, double Tolerance);

/// <summary>
/// The CAI reference scorer — the open, reproducible rubric fold. Measuring a codebase (producing an
/// <see cref="EvidenceBundle"/>) is the analyzer's job; turning that evidence into the headline + ten lens scores is
/// this library's, and it is the SINGLE authority: anyone with the same bundle and rubric gets the same number.
///
/// The fold is three stages, worst-first throughout (a weak area drags the result instead of being averaged away):
/// <list type="number">
/// <item>Each deterministic dimension's <c>effective = score × coverage</c> rolls into its CATEGORY as a
///   confidence-weighted mean (0–100); LLM-advisory dimensions are excluded from the number.</item>
/// <item>Each LENS is the worst-first OWA (<c>q = 0.75</c>) of its category scores plus its meta-dimensions (score×10).
///   The Architecture lens is then floored by analyzable surface (dropped on a 0-project repo). A measured,
///   non-advisory contributor below <c>4.0/10</c> critical-gates the lens — its band caps at Fair, never its number.</item>
/// <item>The HEADLINE is the sharper worst-first OWA (<c>q = 0.55</c>) of the measured lens scores. Its band is capped
///   so it never out-promises the weakest category (<see cref="BandCoherence"/>); lens bands follow the quality bar
///   (<see cref="QualityBarBands"/>).</item>
/// </list>
/// </summary>
public static class CaiScorer
{
    /// <summary>Geometric decay of the WITHIN-lens worst-first OWA: a lens carries many items (15+), so a sharp decay
    /// would let the best ten weigh almost nothing. q = 0.75 keeps the worst item dominant while the rest still count.
    /// <para>This is the DEFAULT — the value used when the rubric catalog publishes no <c>scoring</c> block. A catalog
    /// that publishes one governs the fold instead (<see cref="ScoringParameters"/>).</para></summary>
    public const double WithinLensQ = 0.75;

    /// <summary>Geometric decay of the ACROSS-lens worst-first OWA: the headline folds only 4–8 lenses, so a sharper
    /// q = 0.55 (≈46% on the worst of six) makes the weakest area dominate without the min()-degeneracy. The DEFAULT;
    /// a catalog's <c>scoring</c> block governs when it publishes one.</summary>
    public const double AcrossLensQ = 0.55;

    /// <summary>A measured, non-advisory contributor below this (0–10) is Critical and gates its lens's displayed band
    /// at Fair — the gate changes the band, never the number. The DEFAULT; a catalog's <c>scoring</c> block governs
    /// when it publishes one.</summary>
    public const double CriticalGate = 4.0;

    private const double ShippedWeightTolerance = 0.02;

    /// <summary>
    /// Score an evidence bundle against a PUBLISHED rubric catalog — the version-pinned form of the fold.
    /// <para>The catalog is the authority on which category each dimension folds into, because that assignment moves
    /// the number: dimensions in a category average together before the lens sees them. A bundle also names the
    /// category it believes each dimension belongs to; when the frozen catalog for the version the bundle claims says
    /// otherwise, the bundle is REJECTED rather than scored under either map — the producer's map has drifted from the
    /// rubric it says it measured under, and a number folded under an unpublished map would be unverifiable by anyone
    /// holding the catalog.</para>
    /// <para>The catalog is REQUIRED. There is no overload that folds without one, because there is no honest answer
    /// to "what did this score mean" that does not name the rules it was computed under; a scorer that substitutes its
    /// own build's constants produces a number nobody can reproduce from the archive, and contradicts the standard the
    /// moment a rubric version pins its own. A catalog that PREDATES a pinned input is a different thing entirely and
    /// stays fully supported: no <c>scoring</c> block resolves to <see cref="ScoringParameters.Default"/> and no
    /// <c>category</c> folds on the bundle's own, exactly as those versions were computed — which is what keeps every
    /// already-published rubric verifying.</para>
    /// </summary>
    /// <param name="bundle">The evidence to fold.</param>
    /// <param name="catalog">The published catalog for <see cref="EvidenceBundle.RubricVersion"/>.</param>
    /// <exception cref="ArgumentException">The bundle contradicts the catalog's frozen dimension→category map, or the
    /// catalog names a category this scorer does not implement.</exception>
    public static CaiScore Score(EvidenceBundle bundle, RubricCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(catalog);
        RequireProductionLineShare(bundle, catalog);
        if (bundle.Dimensions.Count > 0 || bundle.MetaDimensions.Count > 0)
        {
            return ScoreFromEvidence(bundle, catalog);
        }

        if (bundle.Lenses.Count > 0)
        {
            return ScoreFromLensScores(bundle, catalog.Scoring ?? ScoringParameters.Default);
        }

        throw new ArgumentException("Evidence bundle carries no dimensions, meta-dimensions or lens scores.", nameof(bundle));
    }

    /// <summary>Decision 0024 §5.4, under a rubric that declares <see cref="RubricCatalog.MinProductionLineShare"/>: no CAI
    /// exists for a repository whose production lines the engine reads below the minimum, so the fold is refused rather
    /// than scored. A catalog without the field leaves the bundle's share unread.</summary>
    /// <summary>How far a stated share may differ from the one its own lines give: rounding to three decimals.</summary>
    internal const double ShareTolerance = 0.0005;

    private static void RequireProductionLineShare(EvidenceBundle bundle, RubricCatalog catalog)
    {
        if (catalog.MinProductionLineShare is not { } minimum)
        {
            return;
        }

        if (bundle.ProductionLineShare is not { } stated)
        {
            throw Refused(
                $"Rubric '{catalog.RubricVersion}' requires \"productionLineShare\": the share (0-1) of the repository's production lines in languages the engine reads, the lines per language and the list version (decision 0024 §5.4). The bundle states none.");
        }

        var share = stated.Share;
        if (double.IsNaN(share) || share < 0 || share > 1)
        {
            throw Refused($"\"productionLineShare.share\" is {share}; it must be a share between 0 and 1.");
        }

        if (string.IsNullOrWhiteSpace(stated.ListVersion) || stated.LinesByLanguage.Count == 0 ||
            stated.LinesByLanguage.Values.Any(n => n < 0))
        {
            throw Refused(
                $"\"productionLineShare\" must name the production-lines list version it counted under (\"listVersion\") and give the repository's production lines per language (\"linesByLanguage\", none negative).");
        }

        var unknown = stated.ReadLanguages.Where(l => !stated.LinesByLanguage.ContainsKey(l)).ToList();
        if (unknown.Count > 0)
        {
            throw Refused(
                $"\"productionLineShare.readLanguages\" names {string.Join(", ", unknown)}, which \"linesByLanguage\" does not list.");
        }

        var total = stated.LinesByLanguage.Values.Sum();
        var read = stated.ReadLanguages.Distinct(StringComparer.Ordinal).Sum(l => stated.LinesByLanguage[l]);
        var computed = total == 0 ? 0.0 : (double)read / total;
        if (Math.Abs(computed - share) > ShareTolerance)
        {
            throw Refused(
                $"\"productionLineShare.share\" is {share}, but the lines it states give {computed:0.####} ({read} of {total} production lines in the languages read).");
        }

        if (computed < minimum)
        {
            throw Refused(
                $"The engine reads {computed * 100:0.##} % of this repository's production lines; rubric '{catalog.RubricVersion}' requires at least {minimum * 100:0.##} % (decision 0024 §5.4). No CAI is published for this repository.");
        }

        static ArgumentException Refused(FormattableString message) =>
            new(message.ToString(CultureInfo.InvariantCulture), nameof(bundle));
    }

    /// <summary>The category a dimension folds into: the published catalog's assignment when this rubric version
    /// freezes one, else the bundle's own. A disagreement is fatal — see <see cref="Score(EvidenceBundle, RubricCatalog)"/>.
    /// <para>
    /// The category is OPTIONAL on the wire when the named rubric publishes one for the dimension. It is derivable —
    /// the catalog is the authority and already froze the answer — so requiring the producer to restate it made every
    /// hand-written bundle fail, including the sample this project ships. Producers that state it are still checked
    /// against the catalog; the check is the point, and it is unaffected.
    /// </para></summary>
    private static DimensionCategory CategoryOf(
        DimensionScore dimension, IReadOnlyDictionary<string, DimensionCategory> frozen, string rubricVersion)
    {
        var stated = !string.IsNullOrWhiteSpace(dimension.Category);
        if (!frozen.TryGetValue(dimension.Id, out var published))
        {
            // No published assignment: the bundle is the only source, so it must carry one. Say which dimension and
            // what to do about it — this used to surface as "Value cannot be null. (Parameter 'wire')".
            return stated
                ? Categories.Parse(dimension.Category)
                : throw new ArgumentException(
                    $"Dimension '{dimension.Id}' states no category, and rubric '{rubricVersion}' publishes none for " +
                    "it either — so there is nothing to fold it into. Either add \"category\" to the dimension, or " +
                    "name a rubric version whose catalog assigns one.",
                    "bundle");
        }

        if (!stated)
        {
            return published;
        }

        var declared = Categories.Parse(dimension.Category);
        return published == declared
            ? published
            : throw new ArgumentException(
                $"Dimension '{dimension.Id}' is declared in category '{dimension.Category}', but rubric " +
                $"'{rubricVersion}' publishes it in '{Categories.WireName(published)}'. A dimension's category decides " +
                "which other dimensions it averages with, so this changes the score: the producer must either measure " +
                "under the rubric it names, or the re-homing must mint a new rubric version (ADR-0004).",
                "bundle");
    }

    /// <summary>The full fold: dimensions → categories → lenses (with the architecture surface floor) → headline.</summary>
    private static CaiScore ScoreFromEvidence(EvidenceBundle bundle, RubricCatalog catalog)
    {
        Validate(bundle);
        var frozen = catalog.CategoryMap();
        var rules = new ContributorRules(catalog);
        rules.RequireKnown(bundle);

        // The rubric's own score-moving constants when it publishes them; otherwise the values the scorer has always
        // used — so a catalog minted before the block existed folds exactly as it did (ADR-0004).
        var p = catalog.Scoring ?? ScoringParameters.Default;

        // ── Stage 1: per-category confidence-weighted roll-up (0–100). Advisory dimensions are kept out of the number.
        // gatedDimsByLens records the critical (<4.0 effective) contributors so a lens with one can cap its band.
        var categories = new List<CategoryResult>();
        var categoryScoresByLens = new Dictionary<string, List<double>>(StringComparer.Ordinal);
        var gatedByLens = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var asItems = bundle.Dimensions.ToLookup(d => rules.ItemLensOf(d));
        RollUpCategories(bundle, asItems[null], frozen, rules, p, categories, categoryScoresByLens, gatedByLens);

        // Decision 0035: in a lens the catalog declares foldsDimensionsAsItems, each dimension is its own item at
        // score × coverage × 10. No published catalog declares it, so this is empty for every published version.
        var itemScores = RollUpItems(asItems, rules, p, gatedByLens);

        // Meta-dimensions feed their lens directly at score×10 (measured, non-advisory only).
        var metaScoresByLens = RollUpMetaDimensions(bundle, rules, p, gatedByLens);

        // ── Stage 2: fold each lens (worst-first OWA q=0.75 over its categories + meta), then floor Architecture.
        var folded = FoldLenses(bundle, p, categoryScoresByLens, itemScores.ByLens, metaScoresByLens, gatedByLens);

        // ── Stage 3: headline = across-lens worst-first OWA (q=0.55) over the measured lenses.
        var lensResults = WeighLenses(bundle, rules, p, folded);

        var headline = lensResults.Sum(r => r.Contribution);

        // Bands + transparency from the measured category scores. The coherence gate's reference set also holds every
        // dimension folded as an item: it is a category of one, and the cap read it inside its category before.
        var measuredCategoryScores = categories.Where(c => c.Score is not null).Select(c => c.Score!.Value).ToList();
        var (headlineBand, coherenceNote) = BandCoherence.Cap(
            p.Bands.For(headline), [.. measuredCategoryScores, .. itemScores.All], p);
        var aggregate = measuredCategoryScores.Count > 0 ? measuredCategoryScores.Average() : 0.0;

        return new CaiScore(
            headline, headlineBand, bundle.RubricVersion,
            lensResults.OrderBy(r => LensCatalog.Order(r.Lens)).ToList(),
            categories.OrderBy(c => c.Category, StringComparer.Ordinal).ToList(),
            aggregate, BandCoherence.CategoryMean(measuredCategoryScores), coherenceNote);
    }

    /// <summary>Stage 1 of <see cref="ScoreFromEvidence"/>: each category's confidence-weighted roll-up, its score
    /// bucketed under its lens, and its critical contributors recorded against that lens.</summary>
    private static void RollUpCategories(
        EvidenceBundle bundle,
        IEnumerable<DimensionScore> dimensions,
        IReadOnlyDictionary<string, DimensionCategory> frozen,
        ContributorRules rules,
        ScoringParameters p,
        List<CategoryResult> categories,
        Dictionary<string, List<double>> categoryScoresByLens,
        Dictionary<string, List<string>> gatedByLens)
    {
        foreach (var group in dimensions.GroupBy(d => CategoryOf(d, frozen, bundle.RubricVersion)))
        {
            var lens = Categories.LensOf(group.Key);
            var measured = group.Where(d => !rules.IsAdvisory(d.Id, d.Advisory)).ToList();
            var confidenceSum = measured.Sum(d => d.Confidence);
            double? score = confidenceSum <= 0
                ? null
                : measured.Sum(d => Effective(d) * d.Confidence) / confidenceSum * 10.0;

            categories.Add(new CategoryResult(group.Key.ToString(), lens, score, group.Count()));

            if (score is { } s)
            {
                Bucket(categoryScoresByLens, lens).Add(s);
            }

            foreach (var d in measured.Where(d => d.Confidence > 0 && Effective(d) < p.CriticalGate))
            {
                Bucket(gatedByLens, lens).Add(d.Id);
            }
        }
    }

    /// <summary>The item half of Stage 1 (decision 0035): every measured (confidence &gt; 0), non-advisory dimension of a
    /// lens that folds dimensions as items, at <c>score × coverage × 10</c> under that lens, in bundle order, with the
    /// critical ones recorded in <paramref name="gatedByLens"/>. <c>All</c> is the same scores in one list, for the
    /// coherence cap.</summary>
    private static (Dictionary<string, List<double>> ByLens, List<double> All) RollUpItems(
        ILookup<string?, DimensionScore> asItems, ContributorRules rules, ScoringParameters p,
        Dictionary<string, List<string>> gatedByLens)
    {
        var byLens = new Dictionary<string, List<double>>(StringComparer.Ordinal);
        var all = new List<double>();
        foreach (var lensItems in asItems.Where(g => g.Key is not null))
        {
            var lens = lensItems.Key!;
            foreach (var d in lensItems.Where(d => !rules.IsAdvisory(d.Id, d.Advisory) && d.Confidence > 0))
            {
                var item = Effective(d) * 10.0;
                Bucket(byLens, lens).Add(item);
                all.Add(item);
                if (Effective(d) < p.CriticalGate)
                {
                    Bucket(gatedByLens, lens).Add(d.Id);
                }
            }
        }

        return (byLens, all);
    }

    /// <summary>The meta-dimension half of Stage 1: each measured, non-advisory meta-dimension at score×10 under its
    /// lens, with the critical ones recorded in <paramref name="gatedByLens"/>.</summary>
    private static Dictionary<string, List<double>> RollUpMetaDimensions(
        EvidenceBundle bundle, ContributorRules rules, ScoringParameters p, Dictionary<string, List<string>> gatedByLens)
    {
        var metaScoresByLens = new Dictionary<string, List<double>>(StringComparer.Ordinal);
        foreach (var meta in bundle.MetaDimensions.Where(m => m.ScoreZeroToTen is not null && !rules.IsAdvisory(m.Id, m.Advisory)))
        {
            Bucket(metaScoresByLens, meta.Lens).Add(meta.ScoreZeroToTen!.Value * 10.0);
            if (meta.ScoreZeroToTen.Value < p.CriticalGate)
            {
                Bucket(gatedByLens, meta.Lens).Add(meta.Id);
            }
        }

        return metaScoresByLens;
    }

    /// <summary>Stage 2 of <see cref="ScoreFromEvidence"/>: every lens in catalog order, folded over its category
    /// scores, then its dimensions folded as items, then its meta-dimension scores, with the architecture surface floor
    /// applied.</summary>
    private static List<(string Lens, double? Score, int Items, IReadOnlyList<string> Gated)> FoldLenses(
        EvidenceBundle bundle,
        ScoringParameters p,
        Dictionary<string, List<double>> categoryScoresByLens,
        Dictionary<string, List<double>> itemScoresByLens,
        Dictionary<string, List<double>> metaScoresByLens,
        Dictionary<string, List<string>> gatedByLens)
    {
        var folded = new List<(string Lens, double? Score, int Items, IReadOnlyList<string> Gated)>();
        foreach (var lens in LensCatalog.All.Select(l => l.Key))
        {
            var items = new List<double>();
            if (categoryScoresByLens.TryGetValue(lens, out var cats))
            {
                items.AddRange(cats);
            }

            if (itemScoresByLens.TryGetValue(lens, out var dims))
            {
                items.AddRange(dims);
            }

            if (metaScoresByLens.TryGetValue(lens, out var metas))
            {
                items.AddRange(metas);
            }

            double? lensScore = items.Count > 0 ? RankWeightedOwa(items, p.WithinLensQ) : null;
            if (string.Equals(lens, "architecture", StringComparison.Ordinal))
            {
                lensScore = ArchitectureSurfaceFloor.Apply(lensScore, bundle.AnalyzableProjects, bundle.ProductionLoc, p);
            }

            // The critical contributors gate the band only while the lens still HAS a score (a dropped lens has no band
            // to cap). Their ids ride through so a consumer can name the gate ("gated by C1").
            var gated = lensScore is not null && gatedByLens.TryGetValue(lens, out var ids) ? ids : [];
            folded.Add((lens, lensScore, items.Count, gated));
        }

        return folded;
    }

    /// <summary>Stage 3 of <see cref="ScoreFromEvidence"/>: the across-lens weights over the measured lenses, each
    /// lens's band capped by its gate. The headline is the sum of the contributions returned.</summary>
    private static List<LensResult> WeighLenses(
        EvidenceBundle bundle,
        ContributorRules rules,
        ScoringParameters p,
        List<(string Lens, double? Score, int Items, IReadOnlyList<string> Gated)> folded)
    {
        var measuredLenses = folded.Where(f => f.Score is not null)
            .Select(f => (f.Lens, Score: f.Score!.Value, f.Items, f.Gated)).ToList();
        if (measuredLenses.Count == 0)
        {
            throw new ArgumentException("No measured lenses to score.", nameof(bundle));
        }

        var weights = OwaWeights(measuredLenses.Select(l => l.Score).ToList(), p.AcrossLensQ);
        return measuredLenses.Zip(weights, (l, w) =>
        {
            var band = QualityBarBands.For(l.Score, bundle.QualityBar, rules.GroupOf(l.Lens), p);
            var gated = l.Gated.Count > 0;
            return new LensResult(l.Lens, l.Score, CapBand(band, gated), gated, l.Items, w, l.Score * w)
            {
                CriticalContributors = l.Gated,
            };
        }).ToList();
    }

    /// <summary>Fallback: a bundle that carries pre-computed lens scores but no dimension evidence (a thin sidecar).
    /// Uses the shipped OWA weights when present (exact reproduction), else derives the across-lens worst-first
    /// weights. Carries no category layer, so the legacy aggregate and coherence note are empty.</summary>
    private static CaiScore ScoreFromLensScores(EvidenceBundle bundle, ScoringParameters p)
    {
        foreach (var l in bundle.Lenses.Where(l => l.Score is < 0 or > 100))
        {
            throw new ArgumentException($"Lens '{l.Lens}' score {l.Score} is outside 0–100.", nameof(bundle));
        }

        var ordered = bundle.Lenses.OrderBy(l => LensCatalog.Order(l.Lens)).ToList();
        var shippedSum = ordered.Sum(l => l.OwaWeight);
        var weights = Math.Abs(shippedSum - 1.0) <= ShippedWeightTolerance && ordered.All(l => l.OwaWeight > 0)
            ? ordered.Select(l => l.OwaWeight).ToList()
            : OwaWeights(ordered.Select(l => l.Score).ToList(), p.AcrossLensQ);
        var results = ordered.Zip(weights, (l, w) => new LensResult(
            l.Lens, l.Score, p.Bands.For(l.Score), CriticalGated: false, ItemCount: 0, w, l.Score * w)).ToList();
        var headline = results.Sum(r => r.Contribution);
        return new CaiScore(headline, p.Bands.For(headline), bundle.RubricVersion, results, [], 0.0, null, "");
    }

    /// <summary>Reproduce a published headline from its evidence against the PUBLISHED rubric catalog it names —
    /// recompute and compare to the claimed <see cref="EvidenceBundle.HeadlineScore"/> within
    /// <paramref name="tolerance"/> (default ±0.5). The catalog governs the fold; see
    /// <see cref="Score(EvidenceBundle, RubricCatalog)"/>.</summary>
    public static VerifyResult Verify(EvidenceBundle bundle, RubricCatalog catalog, double tolerance = 0.5)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(catalog);
        if (bundle.HeadlineScore is not { } claimed)
        {
            throw new ArgumentException("Evidence bundle carries no headlineScore to verify against.", nameof(bundle));
        }

        var computed = Score(bundle, catalog).Headline;
        var delta = Math.Abs(computed - claimed);
        return new VerifyResult(delta <= tolerance, computed, claimed, delta, tolerance);
    }

    /// <summary>A dimension's effective contribution to its category: <c>base × coverage</c> (the enforcement rung no
    /// longer penalises the score).</summary>
    private static double Effective(DimensionScore d) => d.ScoreZeroToTen * d.Coverage;

    /// <summary>Largest fold we keep entirely on the stack; a rare larger one rents from <see cref="ArrayPool{T}"/>
    /// rather than burdening the GC. Real lenses carry ~15 items and the headline ~6–8, so the stack path is the norm.</summary>
    private const int OwaStackMax = 64;

    /// <summary>The worst-first OWA value of <paramref name="scores"/> with decay <paramref name="q"/>. The hot path of
    /// the fold (one call per lens, one for the headline): computes the weights into a stack/pooled scratch buffer and
    /// folds in a single pass, allocating nothing on the heap for the common small case.</summary>
    public static double RankWeightedOwa(IReadOnlyList<double> scores, double q)
    {
        ArgumentNullException.ThrowIfNull(scores);
        var n = scores.Count;
        if (n == 0)
        {
            return 0.0;
        }

        if (n <= OwaStackMax)
        {
            Span<double> s = stackalloc double[n];
            Span<double> w = stackalloc double[n];
            CopyTo(scores, s);
            ComputeOwaWeights(s, q, w);
            return Fold(s, w);
        }

        var rented = ArrayPool<double>.Shared.Rent(n * 2);
        try
        {
            Span<double> s = rented.AsSpan(0, n);
            Span<double> w = rented.AsSpan(n, n);
            CopyTo(scores, s);
            ComputeOwaWeights(s, q, w);
            return Fold(s, w);
        }
        finally
        {
            ArrayPool<double>.Shared.Return(rented);
        }
    }

    /// <summary>The worst-first OWA weight vector for <paramref name="scores"/>: rank worst→best, the rank-r item weighs
    /// <c>q^r</c>, normalized to sum to 1. Returned aligned to the INPUT order. Stable: equal scores keep input order.</summary>
    public static IReadOnlyList<double> OwaWeights(IReadOnlyList<double> scores, double q)
    {
        ArgumentNullException.ThrowIfNull(scores);
        var n = scores.Count;
        if (n == 0)
        {
            return [];
        }

        var weights = new double[n];
        if (n <= OwaStackMax)
        {
            Span<double> s = stackalloc double[n];
            CopyTo(scores, s);
            ComputeOwaWeights(s, q, weights);
            return weights;
        }

        var rented = ArrayPool<double>.Shared.Rent(n);
        try
        {
            Span<double> s = rented.AsSpan(0, n);
            CopyTo(scores, s);
            ComputeOwaWeights(s, q, weights);
            return weights;
        }
        finally
        {
            ArrayPool<double>.Shared.Return(rented);
        }
    }

    /// <summary>Write the worst-first OWA weights of <paramref name="scores"/> into <paramref name="weights"/> (aligned
    /// to input order). Ranks worst→best with a stable insertion sort (equal scores keep input order — matching the old
    /// LINQ <c>OrderBy().ThenBy(i)</c>), assigns <c>q^rank</c>, and normalizes in input order so the result is identical
    /// to the previous list-based fold to the last bit.</summary>
    private static void ComputeOwaWeights(ReadOnlySpan<double> scores, double q, Span<double> weights)
    {
        var n = scores.Length;
        int[]? rentedOrder = n > OwaStackMax ? ArrayPool<int>.Shared.Rent(n) : null;
        Span<int> order = rentedOrder is null ? stackalloc int[n] : rentedOrder.AsSpan(0, n);
        try
        {
            for (var i = 0; i < n; i++)
            {
                order[i] = i;
            }

            // Stable insertion sort, worst (lowest score) first; a strict '>' leaves equal scores in input order.
            for (var i = 1; i < n; i++)
            {
                var cur = order[i];
                var key = scores[cur];
                var j = i - 1;
                while (j >= 0 && scores[order[j]] > key)
                {
                    order[j + 1] = order[j];
                    j--;
                }

                order[j + 1] = cur;
            }

            for (var rank = 0; rank < n; rank++)
            {
                weights[order[rank]] = Math.Pow(q, rank);
            }

            var total = 0.0;
            for (var i = 0; i < n; i++)
            {
                total += weights[i]; // index order — identical sum to the old raw.Sum()
            }

            for (var i = 0; i < n; i++)
            {
                weights[i] /= total;
            }
        }
        finally
        {
            if (rentedOrder is not null)
            {
                ArrayPool<int>.Shared.Return(rentedOrder);
            }
        }
    }

    /// <summary>Σ scores[i] × weights[i] in input order — the same accumulation order as the old <c>Zip().Sum()</c>.</summary>
    private static double Fold(ReadOnlySpan<double> scores, ReadOnlySpan<double> weights)
    {
        var sum = 0.0;
        for (var i = 0; i < scores.Length; i++)
        {
            sum += scores[i] * weights[i];
        }

        return sum;
    }

    private static void CopyTo(IReadOnlyList<double> scores, Span<double> destination)
    {
        for (var i = 0; i < destination.Length; i++)
        {
            destination[i] = scores[i];
        }
    }

    /// <summary>The critical gate: a gated lens's displayed band is capped at Fair.</summary>
    private static Band CapBand(Band band, bool gated) => gated && band > Band.Fair ? Band.Fair : band;

    private static List<double> Bucket(Dictionary<string, List<double>> map, string key) =>
        map.TryGetValue(key, out var list) ? list : map[key] = [];

    private static List<string> Bucket(Dictionary<string, List<string>> map, string key) =>
        map.TryGetValue(key, out var list) ? list : map[key] = [];

    /// <summary>
    /// What the rubric catalog decides about the fold's contributors — whether each one counts, whether it may appear
    /// at all, and which quality-bar group each lens follows. Every rule applies only where the catalog declares it, so
    /// a catalog published before the declarations folds exactly as it was computed (ADR-0004).
    /// </summary>
    private sealed class ContributorRules
    {
        private readonly RubricCatalog _catalog;
        private readonly Dictionary<string, CatalogDimension> _defined;
        private readonly Dictionary<string, LensGroup> _groups;
        private readonly IReadOnlySet<string> _itemLenses;

        public ContributorRules(RubricCatalog catalog)
        {
            _catalog = catalog;
            _itemLenses = catalog.ItemFoldLenses();
            _defined = new Dictionary<string, CatalogDimension>(StringComparer.Ordinal);
            foreach (var d in catalog.Dimensions)
            {
                _defined.TryAdd(d.Id, d);
            }

            // Parsed up front so an unimplemented group fails the fold whether or not its lens was measured.
            _groups = new Dictionary<string, LensGroup>(StringComparer.Ordinal);
            foreach (var lens in catalog.Lenses.Where(l => l.Group is not null))
            {
                _groups[lens.Key] = LensGroups.Parse(lens.Key, lens.Group!, catalog.RubricVersion);
            }
        }

        /// <summary>Whether a contributor is advisory. The catalog's declaration governs when it makes one; a bundle may
        /// not call advisory a contributor the catalog scores, because that is a producer removing a measurement it did
        /// not like. With no declaration the bundle's own flag stands, as it always did.</summary>
        public bool IsAdvisory(string id, bool claimedAdvisory)
        {
            if (!_defined.TryGetValue(id, out var definition) || definition.Advisory is not { } declared)
            {
                return claimedAdvisory;
            }

            if (claimedAdvisory && !declared)
            {
                throw new ArgumentException(
                    $"'{id}' is marked advisory in the evidence, but rubric '{_catalog.RubricVersion}' declares it " +
                    "scored. Whether a measurement counts is the rubric's to say: an advisory flag on a scored " +
                    "contributor would remove it from the number.",
                    "bundle");
            }

            return declared;
        }

        /// <summary>
        /// The lens a dimension folds into as an ITEM (decision 0035), or null when it folds through a category as it
        /// always has. Null for every dimension under a catalog that declares no lens <c>foldsDimensionsAsItems</c>, so
        /// every published version folds as it was published.
        /// <para>The lens is the catalog's for a dimension it defines; for one it does not (an open catalog), the lens of
        /// the category the bundle states. A bundle may still state a category for an item (the delivery schema 1.0
        /// requires one on every dimension, and producers send the one they always sent), but only one of the lens the
        /// catalog files the dimension in: a category of another lens is the producer's map drifting from the rubric it
        /// names, refused as a contradicted category always was. The stated category never enters the fold.</para>
        /// </summary>
        public string? ItemLensOf(DimensionScore d)
        {
            if (_itemLenses.Count == 0)
            {
                return null;
            }

            var stated = string.IsNullOrWhiteSpace(d.Category) ? (DimensionCategory?)null : Categories.Parse(d.Category);
            if (_defined.TryGetValue(d.Id, out var definition)
                && string.Equals(definition.Family, "dimension", StringComparison.Ordinal))
            {
                if (!_itemLenses.Contains(definition.Lens))
                {
                    return null;
                }

                if (stated is { } category && !string.Equals(Categories.LensOf(category), definition.Lens, StringComparison.Ordinal))
                {
                    throw new ArgumentException(
                        $"Dimension '{d.Id}' is declared in category '{d.Category}', which folds into lens " +
                        $"'{Categories.LensOf(category)}', but rubric '{_catalog.RubricVersion}' files it in lens " +
                        $"'{definition.Lens}', which folds its dimensions as items. The producer must measure under the " +
                        "rubric it names.",
                        "bundle");
                }

                return definition.Lens;
            }

            return stated is { } own && _itemLenses.Contains(Categories.LensOf(own)) ? Categories.LensOf(own) : null;
        }

        /// <summary>The quality-bar group a lens follows: the catalog's when it declares one, else the scorer's own.</summary>
        public LensGroup GroupOf(string lens) =>
            _groups.TryGetValue(lens, out var declared) ? declared : LensCatalog.GroupOf(lens);

        /// <summary>A closed catalog lists every contributor a bundle may carry; anything else is refused.</summary>
        public void RequireKnown(EvidenceBundle bundle)
        {
            if (_catalog.RejectUnknownContributors != true)
            {
                return;
            }

            foreach (var d in bundle.Dimensions)
            {
                if (!_defined.TryGetValue(d.Id, out var definition))
                {
                    throw Unknown($"Dimension '{d.Id}' is not defined by rubric '{_catalog.RubricVersion}'.");
                }

                if (string.Equals(definition.Family, "meta", StringComparison.Ordinal))
                {
                    throw Unknown(
                        $"'{d.Id}' is a meta-dimension in rubric '{_catalog.RubricVersion}' and was sent as a dimension. " +
                        "A meta-dimension feeds its lens directly; folding it through a category changes the number.");
                }
            }

            foreach (var m in bundle.MetaDimensions)
            {
                if (!_defined.TryGetValue(m.Id, out var definition)
                    || !string.Equals(definition.Family, "meta", StringComparison.Ordinal))
                {
                    throw Unknown($"Meta-dimension '{m.Id}' is not defined by rubric '{_catalog.RubricVersion}'.");
                }

                if (!string.Equals(definition.Lens, m.Lens, StringComparison.Ordinal))
                {
                    throw Unknown(
                        $"Meta-dimension '{m.Id}' is reported in lens '{m.Lens}', but rubric '{_catalog.RubricVersion}' " +
                        $"defines it in '{definition.Lens}'.");
                }
            }
        }

        private static ArgumentException Unknown(string what) => new(
            what + " This rubric version is closed: it lists every contributor a bundle may carry, so an unlisted one " +
            "would be folded under rules nobody published.", "bundle");
    }

    private static void Validate(EvidenceBundle bundle)
    {
        foreach (var d in bundle.Dimensions.Where(d => d.ScoreZeroToTen is < 0 or > 10))
        {
            throw new ArgumentException($"Dimension '{d.Id}' score {d.ScoreZeroToTen} is outside 0–10.", nameof(bundle));
        }

        foreach (var d in bundle.Dimensions.Where(d => d.Coverage is < 0 or > 1))
        {
            throw new ArgumentException($"Dimension '{d.Id}' coverage {d.Coverage} is outside 0–1.", nameof(bundle));
        }

        foreach (var m in bundle.MetaDimensions.Where(m => m.ScoreZeroToTen is < 0 or > 10))
        {
            throw new ArgumentException($"Meta-dimension '{m.Id}' score {m.ScoreZeroToTen} is outside 0–10.", nameof(bundle));
        }
    }
}
