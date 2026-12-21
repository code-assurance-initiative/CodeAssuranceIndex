using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cai.Scoring;

/// <summary>One dimension in a rubric catalog — a definition, not a score. Mirrors the
/// rubric-catalog.json contract so a catalog produced by an analyzer round-trips through the standard unchanged.</summary>
public sealed record CatalogDimension
{
    /// <summary>The dimension's stable id (e.g. "D#"), matching the id an evidence bundle reports.</summary>
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    /// <summary>The human-readable display name.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = "";
    /// <summary>The lens key this dimension feeds.</summary>
    [JsonPropertyName("lens")] public string Lens { get; init; } = "";
    /// <summary>
    /// The scoring CATEGORY this dimension folds into ("code-quality", "explicit-debt", "git-mining",
    /// "security-compliance", …) — the intermediate roll-up between the dimension and its <see cref="Lens"/>.
    /// <para>This is part of the fold, not decoration: dimensions in the same category average together (confidence
    /// weighted) before the lens's worst-first OWA sees them, so RE-HOMING a dimension from one category to another
    /// moves the score for unchanged evidence. Publishing it here is what makes that a visible, versioned change to the
    /// standard rather than an invisible edit to a producer's internal map (ADR-0004).</para>
    /// <para>Null for a meta-family dimension (a meta feeds its lens directly, with no category), and null on every
    /// catalog published before the category joined the schema — for those, the scorer falls back to the category the
    /// evidence bundle declares, so previously-published rubric versions keep verifying unchanged.</para>
    /// </summary>
    [JsonPropertyName("category")] public string? Category { get; init; }
    /// <summary>"tool" (deterministic) or "llm" (advisory).</summary>
    [JsonPropertyName("evaluator")] public string Evaluator { get; init; } = "";
    /// <summary>A short description of what the dimension assesses.</summary>
    [JsonPropertyName("whatItMeasures")] public string WhatItMeasures { get; init; } = "";
    /// <summary>"dimension" or "meta".</summary>
    [JsonPropertyName("family")] public string Family { get; init; } = "dimension";
    /// <summary>The strongest enforcement rung this dimension can reach (Documented / Verified / Prevented).</summary>
    [JsonPropertyName("ceilingRung")] public string? CeilingRung { get; init; }
    /// <summary>
    /// True when the dimension is only measured under a deep scan (off in a standard run); null when the catalog does
    /// not say.
    ///
    /// <para>NULLABLE deliberately. As a plain <c>bool</c> this asserted <c>false</c> — "not deep-scan-only" — for
    /// every dimension of every catalog, a claim no publisher has ever made: no published catalog carries the field
    /// and nothing in this repository writes it. Worse, because a non-nullable bool always serializes, parsing a
    /// published catalog and re-serializing it GAINED a field, so the model did not round-trip and
    /// <see cref="RubricCatalog.ToJson"/> produced a document nobody published — which a content digest then describes. An absent
    /// measurement must read as absent, not as the benign value.</para>
    /// </summary>
    [JsonPropertyName("deepScan")] public bool? DeepScan { get; init; }
    /// <summary>How the dimension's 0–10 score is arrived at — "deduction" (start at 10, deduct for findings) or
    /// "credit". Descriptive metadata the engine emits; modelled so serving a catalog round-trips it instead of
    /// silently dropping it.</summary>
    [JsonPropertyName("scoringPolarity")] public string? ScoringPolarity { get; init; }

    /// <summary>
    /// Whether this dimension is ADVISORY — shown, never folded into the number. Null when the catalog does not say.
    /// <para>When a catalog declares it, the catalog is the authority: a dimension it declares advisory stays out of the
    /// fold whatever the evidence bundle says, and a bundle that marks advisory a dimension the catalog scores is
    /// refused. Otherwise the producer would choose its own number, by folding a language-model reading or by hiding a
    /// deterministic one. A catalog that does not declare it (every catalog published before the field) leaves the
    /// decision to the bundle's own flag, exactly as those versions were computed (ADR-0004).</para>
    /// <para>Nullable for the reason <see cref="DeepScan"/> is: an absent declaration must read as absent, and must not
    /// appear when a catalog that never carried it is re-serialized.</para>
    /// </summary>
    [JsonPropertyName("advisory")] public bool? Advisory { get; init; }
}

/// <summary>One lens in a rubric catalog.</summary>
public sealed record CatalogLens(
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("label")] string Label)
{
    /// <summary>
    /// The quality-bar GROUP this lens follows — "foundational", "operational", "safety" or "default" — which decides how
    /// far the quality bar moves the lens's band lines (<see cref="ScoringParameters.QualityBar"/>). Null when the
    /// catalog does not say; the scorer then uses the groups it has always used, so earlier versions band as they did.
    /// </summary>
    [JsonPropertyName("group")] public string? Group { get; init; }

    /// <summary>
    /// True when this lens folds its dimensions as ITEMS: each scored dimension of the lens enters the lens's worst-first
    /// fold on its own, at <c>score × coverage × 10</c>, as the lens's meta-dimensions do, instead of being averaged into a
    /// category first (decision 0035, for <c>codeHealth</c>). A dimension of such a lens has no category, and a catalog
    /// that files one under a category is refused. Null on every catalog published before the field: those lenses fold
    /// through their categories, exactly as they were computed (ADR-0004).
    /// <para>The category average is a mean, and only the mean reached the lens's worst-first fold, so one dimension at its
    /// floor was averaged away by its good neighbours: the opposite of what the worst-first fold exists for.</para>
    /// </summary>
    [JsonPropertyName("foldsDimensionsAsItems")] public bool? FoldsDimensionsAsItems { get; init; }
}

/// <summary>A whole rubric catalog at one version — every lens and dimension that version defines. This is the
/// versioned, archived definition of the standard: what is measured, by what kind of evaluator, in which lens.</summary>
public sealed record RubricCatalog
{
    /// <summary>The version this catalog defines (e.g. "rubric-2026.08.15") — the frozen identity of the standard.</summary>
    [JsonPropertyName("rubricVersion")] public string RubricVersion { get; init; } = "";
    /// <summary>Every lens this version defines.</summary>
    [JsonPropertyName("lenses")] public IReadOnlyList<CatalogLens> Lenses { get; init; } = [];
    /// <summary>Every dimension this version defines, across all lenses.</summary>
    [JsonPropertyName("dimensions")] public IReadOnlyList<CatalogDimension> Dimensions { get; init; } = [];

    /// <summary>
    /// The score-moving constants this rubric version was computed under — the OWA decays, the critical gate, the
    /// architecture surface floor, the band cutlines and the quality-bar shift. Null on catalogs published before the
    /// block existed, which resolve to <see cref="ScoringParameters.Default"/>: exactly the values the scorer has
    /// always used, so those versions keep verifying to the same number.
    /// <para>Publishing them here is what makes ADR-0004's rule — "a catalog must pin every input that can move a
    /// score" — true of the cutlines and the fold constants, and it is what lets a rubric version SELECT its scorer
    /// semantics without the scorer carrying a switch over every historical version.</para>
    /// </summary>
    [JsonPropertyName("scoring")] public ScoringParameters? Scoring { get; init; }

    /// <summary>
    /// True when this catalog is CLOSED: it lists every contributor a bundle may carry under it. The scorer then refuses
    /// a dimension id the catalog does not define, a meta-dimension sent as a dimension, a meta-dimension id the catalog
    /// does not define, and a meta-dimension reported in another lens than the catalog gives it. Null or false for every
    /// catalog published before the field, which keeps folding unknown ids as it did.
    /// </summary>
    [JsonPropertyName("rejectUnknownContributors")] public bool? RejectUnknownContributors { get; init; }

    /// <summary>
    /// The least share of a repository's production lines the producing engine must read for a CAI to exist (decision
    /// 0024 §5.4: 0.95). When set, the scorer refuses a bundle that states no <c>productionLineShare</c>, one outside
    /// 0–1, and one under this value. Null for every catalog published before the field, which keeps folding as it did.
    /// </summary>
    [JsonPropertyName("minProductionLineShare")] public double? MinProductionLineShare { get; init; }

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Parse a catalog from its JSON wire form (case-insensitive, comments tolerated). Throws
    /// <see cref="JsonException"/> on malformed input or a null result. Round-trips with <see cref="ToJson"/>.</summary>
    public static RubricCatalog Parse(string json) =>
        JsonSerializer.Deserialize<RubricCatalog>(json, Options)
        ?? throw new JsonException("Rubric catalog deserialized to null.");

    /// <summary>Serialize this catalog to its indented JSON wire form (null fields omitted) — the inverse of
    /// <see cref="Parse"/>.</summary>
    public string ToJson() => JsonSerializer.Serialize(this, Options);

    /// <summary>The lenses this catalog declares <see cref="CatalogLens.FoldsDimensionsAsItems"/> for. Empty on every
    /// catalog published before the field.</summary>
    internal IReadOnlySet<string> ItemFoldLenses() =>
        Lenses.Where(l => l.FoldsDimensionsAsItems == true).Select(l => l.Key).ToHashSet(StringComparer.Ordinal);

    /// <summary>Dimensions in a lens.</summary>
    public IEnumerable<CatalogDimension> InLens(string lensKey) =>
        Dimensions.Where(d => string.Equals(d.Lens, lensKey, StringComparison.Ordinal));

    /// <summary>
    /// The FROZEN dimension→category map this rubric version publishes, keyed by dimension id. Only entries that
    /// declare a <see cref="CatalogDimension.Category"/> appear; a catalog published before the category joined the
    /// schema yields an empty map, and the scorer then falls back to the category each bundle declares.
    /// </summary>
    /// <exception cref="ArgumentException">A catalog declares a category this scorer does not implement. That fails
    /// CLOSED and loudly: the rubric describes a fold this build cannot perform, and guessing would produce a number
    /// under criteria nobody published.</exception>
    internal IReadOnlyDictionary<string, DimensionCategory> CategoryMap()
    {
        var itemLenses = ItemFoldLenses();
        foreach (var d in Dimensions.Where(d =>
                     string.Equals(d.Family, "dimension", StringComparison.Ordinal)
                     && itemLenses.Contains(d.Lens)
                     && !string.IsNullOrWhiteSpace(d.Category)))
        {
            throw new ArgumentException(
                $"Rubric catalog '{RubricVersion}' files dimension '{d.Id}' under category '{d.Category}', but its lens " +
                $"'{d.Lens}' folds dimensions as items (decision 0035). Refusing to score: the category would be a " +
                "roll-up the fold does not perform.");
        }

        var map = new Dictionary<string, DimensionCategory>(StringComparer.Ordinal);
        foreach (var d in Dimensions.Where(d => !string.IsNullOrWhiteSpace(d.Category)))
        {
            try
            {
                map[d.Id] = Categories.Parse(d.Category!);
            }
            catch (ArgumentException e)
            {
                throw new ArgumentException(
                    $"Rubric catalog '{RubricVersion}' assigns dimension '{d.Id}' to category '{d.Category}', which " +
                    "this scorer does not implement. Refusing to score: the published rubric describes a fold this " +
                    "build cannot perform.", e);
            }
        }

        return map;
    }
}
