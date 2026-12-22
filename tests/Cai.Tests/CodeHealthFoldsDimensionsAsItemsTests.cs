using Cai.Scoring;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// Decision 0035: in a lens whose catalog entry declares <c>foldsDimensionsAsItems</c>, each scored dimension is its own
/// item of the lens's worst-first fold, at <c>score × coverage × 10</c>, instead of being averaged into a category first.
/// </summary>
/// <remarks>
/// <para>★★ THE WORST-FIRST FOLD EXISTS SO ONE BAD PROPERTY IS NOT AVERAGED AWAY; THE CATEGORY AVERAGED IT AWAY. D1, D2,
/// D3, D4 and D18 sat in <c>code-quality</c>, which is a confidence-weighted MEAN, and only that mean reached the
/// code-health lens's worst-first fold. On one public application measured on 21 December 2026, D1 and D2 were at their
/// floor of 2.0 while D3 read 8.4 and D4 9.2: the category averaged them to 5.55 and the lens read 72.6. Folded as items,
/// as the lens's meta-dimensions (R1, R2, X1 …) always were, the same readings give 52.2.</para>
/// <para>Opt-in per catalog, like every catalog declaration before it: no published rubric version declares the field,
/// so every one of them keeps folding to the number it was published with (ADR-0004). The fold changes only from the
/// rubric version whose catalog declares it.</para>
/// </remarks>
public sealed class CodeHealthFoldsDimensionsAsItemsTests
{
    private const string Version = "rubric-test";

    private static CatalogDimension Dim(string id, string lens, string? category, bool? advisory = false) =>
        new() { Id = id, Lens = lens, Category = category, Family = "dimension", Evaluator = "tool", Advisory = advisory };

    private static CatalogDimension Meta(string id, string lens) =>
        new() { Id = id, Lens = lens, Family = "meta", Evaluator = "tool", Advisory = false };

    private static readonly string[] Metas = ["R1", "R2", "R3", "R7", "R10", "X1", "X2", "X3", "X4", "X5"];

    /// <summary>The catalog of the next rubric version's shape: code health folds dimensions as items, and its
    /// dimensions carry no category; every other lens is unchanged.</summary>
    private static RubricCatalog ItemFold(params CatalogDimension[] extra) => new()
    {
        RubricVersion = Version,
        RejectUnknownContributors = true,
        Lenses =
        [
            new CatalogLens("codeHealth", "Code Health") { FoldsDimensionsAsItems = true },
            new CatalogLens("architecture", "Architecture"),
            new CatalogLens("productionReadiness", "Production Readiness"),
            new CatalogLens("maturity", "Maturity"),
        ],
        Dimensions =
        [
            Dim("D1", "codeHealth", null),
            Dim("D2", "codeHealth", null),
            Dim("D3", "codeHealth", null),
            Dim("D4", "codeHealth", null),
            Dim("D17", "codeHealth", null),
            Dim("D18", "codeHealth", null),
            Dim("D5", "architecture", "architecture"),
            Dim("D6", "architecture", "architecture"),
            Dim("D9", "productionReadiness", "testing"),
            Dim("D20", "maturity", "docs"),
            .. Metas.Select(m => Meta(m, "codeHealth")),
            .. extra,
        ],
    };

    /// <summary>The same catalog as every rubric version published so far shapes it: categories, no item fold.</summary>
    private static RubricCatalog CategoryFold() => new()
    {
        RubricVersion = Version,
        RejectUnknownContributors = true,
        Lenses =
        [
            new CatalogLens("codeHealth", "Code Health"),
            new CatalogLens("architecture", "Architecture"),
            new CatalogLens("productionReadiness", "Production Readiness"),
        ],
        Dimensions =
        [
            Dim("D1", "codeHealth", "code-quality"),
            Dim("D2", "codeHealth", "code-quality"),
            Dim("D3", "codeHealth", "code-quality"),
            Dim("D4", "codeHealth", "code-quality"),
            Dim("D17", "codeHealth", "explicit-debt"),
            Dim("D18", "codeHealth", "code-quality"),
            Dim("D5", "architecture", "architecture"),
            Dim("D6", "architecture", "architecture"),
            Dim("D9", "productionReadiness", "testing"),
            .. Metas.Select(m => Meta(m, "codeHealth")),
        ],
    };

    /// <summary>The proposal's readings: complexity at its floor, duplication good. Bundles state the categories a
    /// producer sends today, which the delivery schema 1.0 requires on every dimension.</summary>
    private static EvidenceBundle Bundle(params DimensionScore[] codeHealth) => new()
    {
        RubricVersion = Version,
        QualityBar = "production",
        AnalyzableProjects = 3,
        ProductionLoc = 4000,
        Dimensions =
        [
            .. codeHealth.Length > 0
                ? codeHealth
                :
                [
                    new DimensionScore("D1", "code-quality", 2.0, 1.0),
                    new DimensionScore("D2", "code-quality", 2.0, 1.0),
                    new DimensionScore("D3", "code-quality", 8.4, 1.0),
                    new DimensionScore("D4", "code-quality", 9.2, 1.0),
                ],
            new DimensionScore("D5", "architecture", 9.0, 1.0),
            new DimensionScore("D6", "architecture", 5.0, 1.0),
            new DimensionScore("D9", "testing", 8.0, 1.0),
        ],
    };

    private static LensResult CodeHealth(CaiScore score) => score.Lenses.Single(l => l.Lens == "codeHealth");

    // ── The fold ────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Each_code_health_dimension_is_its_own_item_of_the_worst_first_fold()
    {
        var lens = CodeHealth(CaiScorer.Score(Bundle(), ItemFold()));

        Assert.Equal(CaiScorer.RankWeightedOwa([20.0, 20.0, 84.0, 92.0], CaiScorer.WithinLensQ), lens.Score, 10);
        Assert.Equal(4, lens.ItemCount);
    }

    [Fact]
    public void A_catalog_that_does_not_declare_it_still_averages_the_category_first()
    {
        // Every published rubric version: the four readings average to 5.4 before the lens sees them.
        var lens = CodeHealth(CaiScorer.Score(Bundle(), CategoryFold()));

        Assert.Equal(54.0, lens.Score, 10);
        Assert.Equal(1, lens.ItemCount);
    }

    [Fact]
    public void The_item_fold_reads_lower_than_the_category_average_when_one_dimension_is_much_worse()
    {
        var items = CodeHealth(CaiScorer.Score(Bundle(), ItemFold())).Score;
        var category = CodeHealth(CaiScorer.Score(Bundle(), CategoryFold())).Score;

        Assert.True(items < category, $"item fold {items} should read below the category average {category}");
    }

    [Fact]
    public void An_item_is_score_times_coverage_times_ten_and_confidence_zero_is_not_measured()
    {
        var bundle = Bundle(
            new DimensionScore("D1", "code-quality", 8.0, 0.6) { Coverage = 0.5 },
            new DimensionScore("D2", "code-quality", 0.0, 0.0),
            new DimensionScore("D3", "code-quality", 9.0, 0.3));

        var lens = CodeHealth(CaiScorer.Score(bundle, ItemFold()));

        Assert.Equal(2, lens.ItemCount);
        Assert.Equal(CaiScorer.RankWeightedOwa([40.0, 90.0], CaiScorer.WithinLensQ), lens.Score, 10);
    }

    [Fact]
    public void Items_fold_beside_the_lens_meta_dimensions()
    {
        var bundle = Bundle() with { MetaDimensions = [new MetaDimensionScore("R1", "codeHealth", 6.0)] };

        var lens = CodeHealth(CaiScorer.Score(bundle, ItemFold()));

        Assert.Equal(5, lens.ItemCount);
        Assert.Equal(CaiScorer.RankWeightedOwa([20.0, 20.0, 84.0, 92.0, 60.0], CaiScorer.WithinLensQ), lens.Score, 10);
    }

    [Fact]
    public void An_advisory_dimension_stays_out_of_the_item_fold()
    {
        var catalog = ItemFold() with
        {
            Dimensions = [.. ItemFold().Dimensions.Where(d => d.Id != "D18"), Dim("D18", "codeHealth", null, advisory: true)],
        };
        var bundle = Bundle() with { Dimensions = [.. Bundle().Dimensions, new DimensionScore("D18", "code-quality", 0.5, 1.0)] };

        Assert.Equal(CodeHealth(CaiScorer.Score(Bundle(), catalog)).Score, CodeHealth(CaiScorer.Score(bundle, catalog)).Score, 10);
    }

    [Fact]
    public void An_item_below_the_critical_gate_still_gates_the_lens_band_by_name()
    {
        var lens = CodeHealth(CaiScorer.Score(Bundle(), ItemFold()));

        Assert.True(lens.CriticalGated);
        Assert.Equal(["D1", "D2"], lens.CriticalContributors);
    }

    [Fact]
    public void Other_lenses_still_fold_through_their_categories()
    {
        var score = CaiScorer.Score(Bundle(), ItemFold());

        var architecture = score.Lenses.Single(l => l.Lens == "architecture");
        Assert.Equal(70.0, architecture.Score, 10);
        Assert.Equal(1, architecture.ItemCount);
        Assert.Contains(score.Categories, c => c.Category == "Architecture");
    }

    [Fact]
    public void A_dimension_folded_as_an_item_reports_no_category()
    {
        var score = CaiScorer.Score(Bundle(), ItemFold());

        Assert.DoesNotContain(score.Categories, c => c.Lens == "codeHealth");
    }

    [Fact]
    public void The_headline_band_never_out_promises_the_weakest_item()
    {
        // The coherence cap read the code-quality category; it now reads each dimension that category held. One weak
        // dimension among ten strong meta-dimensions leaves a high headline, banded at most one band above that dimension.
        var bundle = new EvidenceBundle
        {
            RubricVersion = Version,
            QualityBar = "production",
            AnalyzableProjects = 3,
            ProductionLoc = 4000,
            Dimensions =
            [
                new DimensionScore("D1", "code-quality", 3.5, 1.0),
                new DimensionScore("D5", "architecture", 10.0, 1.0),
                new DimensionScore("D9", "testing", 10.0, 1.0),
                new DimensionScore("D20", "docs", 10.0, 1.0),
            ],
            MetaDimensions = [.. Metas.Select(m => new MetaDimensionScore(m, "codeHealth", 10.0))],
        };

        var score = CaiScorer.Score(bundle, ItemFold());

        Assert.True(score.Headline >= 90, $"headline {score.Headline} should band Exemplary before the cap");
        Assert.Equal(Band.Fair, score.Band);
        Assert.Contains("35%", score.CoherenceNote, StringComparison.Ordinal);
    }

    // ── What a bundle and a catalog may say ─────────────────────────────────────────────────────────────────────

    [Fact]
    public void A_bundle_stating_no_category_folds_the_same_as_one_stating_its_old_category()
    {
        var unstated = Bundle(
            new DimensionScore("D1", "", 2.0, 1.0),
            new DimensionScore("D2", "", 2.0, 1.0),
            new DimensionScore("D3", "", 8.4, 1.0),
            new DimensionScore("D4", "", 9.2, 1.0));

        Assert.Equal(CaiScorer.Score(Bundle(), ItemFold()).Headline, CaiScorer.Score(unstated, ItemFold()).Headline, 10);
    }

    [Fact]
    public void A_bundle_stating_a_category_of_another_lens_is_refused()
    {
        // The rule that refuses a category the catalog contradicts, held for the item fold: the catalog files D1 under
        // code health; a bundle that puts it in a category of another lens has drifted from the rubric it names.
        var drifted = Bundle(new DimensionScore("D1", "security-compliance", 2.0, 1.0));

        var e = Assert.Throws<ArgumentException>(() => CaiScorer.Score(drifted, ItemFold()));
        Assert.Contains("D1", e.Message, StringComparison.Ordinal);
        Assert.Contains("security-compliance", e.Message, StringComparison.Ordinal);
        Assert.Contains("codeHealth", e.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_catalog_that_files_a_category_in_a_lens_that_folds_dimensions_as_items_is_refused()
    {
        // A catalog cannot say both: the category would be a roll-up the fold does not perform.
        var incoherent = ItemFold() with
        {
            Dimensions = [.. ItemFold().Dimensions.Where(d => d.Id != "D3"), Dim("D3", "codeHealth", "code-quality")],
        };

        var e = Assert.Throws<ArgumentException>(() => CaiScorer.Score(Bundle(), incoherent));
        Assert.Contains("D3", e.Message, StringComparison.Ordinal);
        Assert.Contains("code-quality", e.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void In_an_open_catalog_an_undefined_dimension_takes_its_lens_from_the_category_it_states()
    {
        var open = ItemFold() with { RejectUnknownContributors = null };
        var bundle = Bundle() with { Dimensions = [.. Bundle().Dimensions, new DimensionScore("D999", "code-quality", 5.0, 1.0)] };

        var lens = CodeHealth(CaiScorer.Score(bundle, open));

        Assert.Equal(5, lens.ItemCount);
        Assert.Equal(CaiScorer.RankWeightedOwa([20.0, 20.0, 84.0, 92.0, 50.0], CaiScorer.WithinLensQ), lens.Score, 10);
    }

    // ── Published versions ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Only_rubric_2026_12_1_on_declares_it_so_no_earlier_version_folds_differently()
    {
        // Published versions never change (ADR-0004). The fold changes only from the version whose catalog declares
        // the field: rubric-2026.12.1, the first version that applies decision 0035, declares it for codeHealth alone,
        // and every version before it stays undeclared.
        const string first = "rubric-2026.12.1";
        var store = new RubricCatalogStore(Path.Combine(RepoRoot, "rubrics"));
        var declaring = store.Versions()
            .Where(v => store.Get(v)?.Lenses.Any(l => l.FoldsDimensionsAsItems == true) == true)
            .ToList();

        Assert.Contains(first, declaring);
        Assert.All(declaring, v => Assert.True(RubricVersionOrder.Compare(v, first) >= 0, $"{v} is older than {first}"));
        Assert.All(declaring, v => Assert.Equal(
            ["codeHealth"],
            store.Get(v)!.Lenses.Where(l => l.FoldsDimensionsAsItems == true).Select(l => l.Key)));
    }

    [Fact]
    public void The_field_round_trips_and_a_catalog_without_it_gains_none()
    {
        var declared = ItemFold();
        Assert.Equal(declared.ToJson(), RubricCatalog.Parse(declared.ToJson()).ToJson());
        Assert.Contains("\"foldsDimensionsAsItems\": true", declared.ToJson(), StringComparison.Ordinal);

        Assert.DoesNotContain("foldsDimensionsAsItems", CategoryFold().ToJson(), StringComparison.Ordinal);
    }

    private static string RepoRoot
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Cai.slnx")))
            {
                dir = dir.Parent;
            }

            return dir?.FullName ?? throw new DirectoryNotFoundException("could not locate repo root (Cai.slnx)");
        }
    }
}
