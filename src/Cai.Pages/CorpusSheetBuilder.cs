using System.Text.Json;
using Cai.Pages.Publishing;

namespace Cai.Pages;

/// <summary>
/// The corpus read as one document, on a stated instant: what was measured, then what was found in it.
/// </summary>
/// <remarks>
/// <para>★★ ONE SHEET FOR EVERY PRODUCER, exactly as the portrait and the field guide are. The corpus is
/// the union of every published delivery, whoever measured it — so the page about it is composed here,
/// from the standard's own fold, and a producer contributes measurements rather than sections.</para>
///
/// <para>★★ §1 COMES BEFORE §2 BECAUSE EVERY SHARE IN §2 IS TAKEN OVER IT. A reader who meets "1,161 carry
/// a known-vulnerable component" and learns the denominator afterwards has already done the wrong
/// arithmetic — and the arithmetic they did is the corpus-wide claim this whole shape exists to
/// prevent.</para>
///
/// <para>★★ AND NOT ONE SHARE HERE IS INKED WITH THE ASSURANCE BAND SCALE. That vocabulary is a judgement
/// about assurance and is defined on a CAI score; borrowing it would colour a share good or bad in a
/// direction the corpus never claimed, and on the vulnerability share it would have to be INVERTED to read
/// the right way round. The band scale is used exactly where it is defined: on scores.</para>
/// </remarks>
public static class CorpusSheetBuilder
{
    /// <summary>What the corpus count is a count of. ★ "Published", for the reason the index states.</summary>
    private static readonly Basis CodebasesBasis = Basis.Of(
        "published measured codebase",
        "published measured codebases");

    /// <summary>The first path segment every corpus page lives under.</summary>
    /// <remarks>
    /// ★★ DELIBERATELY OUTSIDE <see cref="SurveyPageBuilder.Root"/>. <c>surveys</c> is the catalogue of
    /// individual codebases; this is one reading of all of them at once, which is a different kind of
    /// document and belongs at a different address. The separation is also what keeps a survey sweep's
    /// reconciliation — which withdraws every path under its own root that it did not claim — from deleting
    /// these pages an hour after they appear.
    /// </remarks>
    public const string Root = "state-of-the-corpus";

    /// <summary>The address of the corpus sheet.</summary>
    public static string PathForIndex() => Root;

    /// <summary>The sheet for one reading of the corpus.</summary>
    /// <param name="records">One record per measured codebase — the corpus itself.</param>
    /// <param name="takenAt">The instant the corpus was read. ★ Not the instant the page was built.</param>
    /// <param name="history">Every reading recorded before now, in any order. Empty draws no line.</param>
    /// <remarks>
    /// ★ IT TAKES THE CORPUS, NOT A READING AND ITS CUTS. The totals and the per-group rows are folded here,
    /// from one set of records, so a row cannot be drawn over a population the headline above it would not
    /// recognise — which is exactly what happens when a caller assembles the two separately.
    /// </remarks>
    public static SurveyPage Build(
        IReadOnlyList<SurveyRecord> records,
        DateTimeOffset takenAt,
        IReadOnlyList<DatedReading>? history = null)
    {
        ArgumentNullException.ThrowIfNull(records);

        var reading = CorpusReading.From(records, takenAt);
        var languages = CorpusCuts.ByLanguage(records, takenAt);
        var countries = CorpusCuts.ByCountry(records, takenAt);
        var kinds = CorpusKinds.From(records);
        var corpusMedian = records.Count == 0 ? (double?)null : SurveyCorpus.Median(SurveyCorpus.Scores(records));

        var children = new List<object?>
        {
            PageNodes.Section(
                // ★ THE READING'S DAY, AND ONLY THAT, above the title (owner, 19 December 2026). The counts the old masthead
                //   stated are each in the section they belong to; the exact instant is in the note at the foot.
                PageNodes.Eyebrow($"Updated {PageProse.Day(reading.TakenAt)}"),
                PageNodes.Heading(1, "The state of the corpus"),
                PageNodes.RichText(PageProse.Paragraph(
                    $"Every codebase measured against the Code Assurance Index, read together on "
                    + $"{PageProse.Day(reading.TakenAt)}. Each figure below carries the population it "
                    + "was taken over, because the populations are not the same."))),
            Overview(reading, languages, countries, kinds, records, history ?? []),
            Population(reading),
            Findings(reading),
            Languages(reading, languages, corpusMedian),
            Countries(reading, countries, records, corpusMedian),
            Kinds(reading, kinds),
            Series(history ?? []),
            Elsewhere(records, takenAt),
            About(reading),
        };

        return new SurveyPage(
            PathForIndex(),
            "The state of the corpus",
            MetaDescription(reading),
            PageNodes.Section([.. children]));
    }

    // ── §1, the population, stated before any share ──────────────────────────────────────────────────────────

    /// <summary>
    /// How much of the reading a dependency scanner could resolve, drawn to scale — or nothing at all.
    /// </summary>
    /// <remarks>
    /// ★ NULL, NOT AN EMPTY SECTION. A heading over nothing is a blank where a reader expects a measurement.
    /// </remarks>
    private static Dictionary<string, object?>? Population(CorpusReading reading)
    {
        if (reading.ResolvedShare is not { } resolvable)
        {
            return null;
        }

        // ★★ THE COUNT ON ITS OWN TERMS. "2,014 surveys nobody could scan" is a fact about the corpus that
        // survives being quoted, and it is the part of the gap a share can never state.
        var unscanned = reading.VulnUnmeasured == 0
            ? null
            : Figure.Count(
                reading.VulnUnmeasured,
                Basis.Of(
                    "survey whose dependencies no scanner could resolve",
                    "surveys whose dependencies no scanner could resolve"),
                reading.TakenAt);

        // ★ The register is impersonal standards prose. This page is served under the standard's own name,
        //   and a first person here would claim the standard ran the scan — the defect belongs to whoever
        //   ran it, named as a role rather than as a voice.
        var tip =
            "Every share in §2 is taken over the resolved part, never over the corpus."
            + "\n\nThe rest ship no lockfile a scanner can read. They are **unmeasured, not clean**. Each "
            + "share leaves them out rather than counting them as passing, because nobody looked at them."
            + Beside(unscanned, "ship nothing a dependency scanner could resolve into a graph")
            + Beside(
                reading.ScanFailedShare,
                "is the part of that gap where a scanner ran and failed. That is a defect in the measuring, "
                + "and it belongs to whoever ran the scan. The codebase's own condition is untouched by it, "
                + "and the remainder ship no lockfile for a scanner to resolve");

        return PageNodes.ShareBars(
            "population",
            "wide",
            "§1 Population",
            null,
            null,
            "A survey with no dependency graph is absent from every share below rather than counted as clean.",
            null,
            null,
            null,
            [
                PageNodes.BarRow(
                    "Surveys with a dependency graph a scanner could resolve",
                    null,
                    tip,
                    resolvable,
                    "resolved",
                    "unmeasured",
                    null),
            ]);
    }

    // ── §2, the findings, each leading with its share ────────────────────────────────────────────────────────

    /// <summary>The four quantities, or nothing at all when the reading can state none of them.</summary>
    /// <remarks>
    /// ★★ EACH LEADS WITH ITS SHARE, and the share never travels alone: the line directly beneath it is
    /// "1,161 of 1,511 surveys whose dependencies a scanner could resolve", so the denominator and the basis
    /// are one line away and cannot be left behind by anyone copying the cell.
    /// <para>★ THE FOUR POPULATIONS ARE FOUR DIFFERENT POPULATIONS, which is the one thing a row of four
    /// cells invites a reader to forget. Each states its own beneath itself, and the footnote says they are
    /// not the same.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Findings(CorpusReading reading)
    {
        return PageNodes.FigureBand(
            "findings",
            "lead",
            "§2 Findings",
            null,
            "Each is taken over its own population, named beneath it. The four populations are not the same.",
            reading.VulnAffectedShare is not { } vulnerable
                ? null
                : PageNodes.Reading(
                    vulnerable,
                    "carry a known-vulnerable component",
                    "A component with an advisory published against it, matched from the lockfile the "
                    + "codebase ships. Counted once per survey however many findings it carries."
                    + Beside(reading.VulnHighOrCriticalShare, "carry at least one High or Critical")
                    + Beside(reading.VulnCriticalShare, "carry at least one Critical")
                    + BesideTotal(
                        reading.FindingsTotal,
                        "findings were found",
                        "More than one scanner can contribute, so a component two of them see counts as one "
                        + "finding each, while the survey counts above never double-count.")),
            reading.DisclosureWithoutPolicyShare is not { } noPolicy
                ? null
                : PageNodes.Reading(
                    noPolicy,
                    "publish no disclosure policy",
                    "No SECURITY.md or security.txt **in the repository itself**. An organisation can "
                    + "publish one policy in its .github repository covering everything it owns, and a "
                    + "codebase covered that way is reportable while having no file of its own. This share "
                    + "counts only a policy published in the repository itself."
                    + Beside(
                        reading.DisclosureContactShare,
                        "of the policies that do exist name someone to contact")
                    + Beside(
                        Absent(
                            reading.SecurityReadings - reading.DisclosureMeasured,
                            Basis.Of(
                                "survey taken before a disclosure policy was ever looked for",
                                "surveys taken before a disclosure policy was ever looked for"),
                            reading.TakenAt),
                        "were never asked, and are excluded from the population above rather than counted "
                        + "as codebases without a policy")),
            reading.SecretsInHistoryShare is not { } secrets
                ? null
                : PageNodes.Reading(
                    secrets,
                    "committed a secret at some point",
                    "Found anywhere in the full git history, not only at the current commit. Deleting the "
                    + "file does not remove it from history; only rotating the credential does."
                    + BesideTotal(
                        reading.SecretsHistoryFindings == 0 || reading.SecretsHistoryMeasured == 0
                            ? null
                            : Figure.Scalar(
                                reading.SecretsHistoryFindings,
                                reading.SecretsHistoryMeasured,
                                CorpusReading.SecretsScannedBasis,
                                reading.TakenAt),
                        "secrets were found")),
            reading.SbomShare is not { } sbom
                ? null
                : PageNodes.Reading(
                    sbom,
                    "publish an SBOM",
                    "Taken over the codebases with a release pipeline there was something to judge. A "
                    + "codebase that publishes no releases is outside this population rather than counted "
                    + "as failing it."
                    + Beside(reading.NoneOfFourShare, "do none of the four supply-chain controls")));
    }

    // ── the overview, one card per section ───────────────────────────────────────────────────────────────────

    /// <summary>
    /// One card per section that this reading publishes, its headline figure on it and nothing else, linking down to it; then the key
    /// to the precision lights every section below uses.
    /// </summary>
    /// <remarks>
    /// <para>★★ A CARD IS OFFERED ONLY FOR A SECTION THE SHEET BELOW HOLDS, for the reason §7's cards are: a card that links to a
    /// section that was not composed is a jump to nothing. Each card is gated on the same reading as its section.</para>
    /// <para>★ THE CARD IS THE HEADLINE AND NOTHING MORE (owner, 19 December 2026). The counts each figure was taken from are one line
    /// further down, in the section the card links to.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Overview(
        CorpusReading reading,
        IReadOnlyList<CorpusSlice> languages,
        IReadOnlyList<CorpusSlice> countries,
        CorpusKinds kinds,
        IReadOnlyList<SurveyRecord> records,
        IReadOnlyList<DatedReading> history)
    {
        var cards = new List<object>();

        if (reading.ResolvedShare is not null)
        {
            var unresolved = Figure.Ratio(
                reading.SecurityReadings - reading.VulnMeasurable, reading.SecurityReadings, CorpusReading.SurveyedBasis, reading.TakenAt);
            cards.Add(Card("§1 Population", "population", (unresolved.Split().Lead, "had no readable dependency graph")));
        }

        var findings = new List<(string, string)>();
        if (reading.VulnAffectedShare is { } affected)
        {
            findings.Add((affected.Split().Lead, "have known-vulnerable dependencies"));
        }

        if (reading.DisclosureWithoutPolicyShare is { } noPolicy)
        {
            findings.Add((noPolicy.Split().Lead, "have no disclosure policy"));
        }

        if (findings.Count > 0)
        {
            cards.Add(Card("§2 Findings", "findings", [.. findings]));
        }

        var read = Readable(languages).ToList();
        if (read.Count > 0)
        {
            cards.Add(Card("§3 By language", LanguagesAnchor, (
                read.Count == 1
                    ? Score(read[0].MedianHeadline)
                    : $"{Score(read[0].MedianHeadline)} – {Score(read[^1].MedianHeadline)}",
                "median CAI")));
        }

        var published = countries.Count(c => c.Path is not null);
        if (published > 0)
        {
            cards.Add(Card("§4 By country", CountriesAnchor, (PageProse.Count(published), "countries")));
        }

        // ★ CLASSIFIED IS TAKEN OVER THE CODEBASES THAT COULD HAVE BEEN: those whose newest delivery is a package of MINOR 1.4 or
        //   later, the first that can carry tags. A codebase last measured before tags existed is not unclassified, it was never asked.
        var askable = records.Count(r => CanCarryTags(r.Latest.SchemaVersion));
        if (kinds.All is { } all && askable > 0 && all.Codebases <= askable)
        {
            cards.Add(Card("§5 By kind of software", KindsAnchor, (
                Figure.Ratio(all.Codebases, askable, CodebasesBasis, reading.TakenAt).Split().Lead, "classified")));
        }

        if (CorpusSeries.Medians(history) is { } medians)
        {
            var weekly = medians.Weekly();
            cards.Add(Card("§6 Series", "trend", ($"{Score(weekly.First.Value)} → {Score(weekly.Last.Value)}", "median CAI")));
        }

        return cards.Count == 0
            ? null
            : PageNodes.Section(
                null,
                "overview",
                PageNodes.Widget(
                    "cai-overview",
                    ("cards", JsonSerializer.Serialize(cards, IslandJson)),
                    ("legend-heading", "How sure each figure is:"),
                    ("legend", JsonSerializer.Serialize(Legend, IslandJson)),
                    ("legend-note", "Hover a light for its counts.")));

        static object Card(string label, string anchor, params (string Value, string Text)[] figures) => new
        {
            label,
            href = $"#{anchor}",
            figures = figures.Select(f => new { value = f.Value, text = f.Text }).ToList(),
        };
    }

    /// <summary>Whether a package of this <c>MAJOR.MINOR</c> can carry subject tags: 1.4 or later (decision 0027).</summary>
    internal static bool CanCarryTags(string? schemaVersion)
    {
        var parts = (schemaVersion ?? string.Empty).Split('.');
        return parts.Length >= 2
            && int.TryParse(parts[0], System.Globalization.CultureInfo.InvariantCulture, out var major)
            && int.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out var minor)
            && (major > 1 || (major == 1 && minor >= 4));
    }

    // ── §3 and §4, each a compact board ──────────────────────────────────────────────────────────────────────

    /// <summary>The anchor of §3.</summary>
    private const string LanguagesAnchor = "by-language";

    /// <summary>The anchor of §4.</summary>
    private const string CountriesAnchor = "by-country";

    /// <summary>The anchor of §5.</summary>
    private const string KindsAnchor = "by-kind-of-software";

    /// <summary>The row of §4 for the codebases whose owner could not be placed in a country.</summary>
    internal const string UnknownCountry = "Unknown";

    /// <summary>
    /// §3: every language with a page of its own, as a compact board — per row a precision light, the median against the median of
    /// the whole corpus, and the share of measurable codebases carrying a known-vulnerable component.
    /// </summary>
    /// <remarks>
    /// <para>★★ A LIGHT IN PLACE OF THE COUNT, AND THE COUNT ONE HOVER AWAY. The rows used to state how many codebases each was taken
    /// over; the light states what that number means for the figures beside it (decision 0029), and its tip states the counts and the
    /// interval each one gives, so every share can still be checked against the counts it came from. Each row's own page holds the
    /// full figures.</para>
    /// <para>★ THE MEDIAN IS NOT INKED WITH A BAND: these codebases were scored under many rubric versions and no single one backs a
    /// band word for their median. The dot is placed against the median of the whole corpus.</para>
    /// <para>★ A LANGUAGE UNDER THE PAGE GATE IS NO ROW, exactly as before: below <see cref="CorpusCuts.MinimumLanguageSurveys"/> it has
    /// no page for the row to open.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Languages(
        CorpusReading reading, IReadOnlyList<CorpusSlice> languages, double? corpusMedian)
    {
        var rows = Ranked(languages.Where(c => c.Path is not null)).ToList();
        if (rows.Count == 0 || corpusMedian is not { } reference)
        {
            return null;
        }

        var coverage = CorpusCuts.Coverage(
            languages, reading.Codebases, Basis.Of("survey in this reading", "surveys in this reading"), reading.TakenAt);

        return Board(
            "§3 By language",
            LanguagesAnchor,
            LightTip
            + "\n\nA language is read off the code, so nothing here rests on anybody declaring anything."
            + (coverage is null
                ? string.Empty
                : "\n\n" + coverage.Headline() + " could be placed in a language at all."
                    + (coverage.Remainder is > 0
                        ? " The rest carry no primary language this reading could read, which is a limit of the indexing behind "
                          + "this reading and never a fact about the codebases themselves."
                        : string.Empty)),
            "Per language: where its median CAI lies against the whole corpus (dashed line), and the share of measurable codebases "
            + "with a known-vulnerable dependency.",
            2,
            "Language",
            reading,
            reference,
            [.. rows.Select(c => Row(reading, c.Name, c.Href, c.Reading, c.MedianHeadline))]);
    }

    /// <summary>
    /// §4: every country with a page of its own, ranked by light and then by median as §3 is; and last, the codebases whose owner
    /// could not be placed, as one row of their own.
    /// </summary>
    /// <remarks>
    /// <para>★★ THE UNKNOWN ROW IS THE REST OF THE CORPUS, read like any row. A country table without it reads as a map of the corpus;
    /// with it, a reader sees how much of the corpus no country speaks for. It is folded here from the same records, so it needs no
    /// fact the reading does not hold.</para>
    /// <para>★ THE CAVEAT IS KEPT, behind the section's (i): a country is what an account writes about itself, it places an owner and
    /// never a project, and most owners cannot be placed at all.</para>
    /// <para>★ A COUNTRY UNDER THE GATE IS NO ROW, and its codebases are in neither a country nor Unknown: their owner was placed, in a
    /// country too small to read.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Countries(
        CorpusReading reading,
        IReadOnlyList<CorpusSlice> countries,
        IReadOnlyList<SurveyRecord> records,
        double? corpusMedian)
    {
        var published = Ranked(countries.Where(c => c.Path is not null)).ToList();
        if (published.Count == 0 || corpusMedian is not { } reference)
        {
            return null;
        }

        var rows = published.Select(c => Row(reading, c.Name, c.Href, c.Reading, c.MedianHeadline)).ToList();
        var unplaced = records.Where(r => r.Latest.Subject.Origin?.Country is not { Length: > 0 }).ToList();
        if (unplaced.Count > 0)
        {
            rows.Add(Row(
                reading,
                UnknownCountry,
                null,
                CorpusReading.From(unplaced, reading.TakenAt),
                SurveyCorpus.Median(SurveyCorpus.Scores(unplaced)),
                unplaced: true));
        }

        return Board(
            "§4 By country",
            CountriesAnchor,
            LightTip + "\n\n" + Census(reading, countries, published.Count)
            + $"\n\n**Unknown** is the {PageProse.Count(unplaced.Count)} codebases whose owner could not be placed in a country.",
            "The same, per country the owners say they are in.",
            // ★ Two columns, as §3: three left each row too narrow to read (owner, 19 December 2026).
            2,
            "Country",
            reading,
            reference,
            rows);
    }

    /// <summary>
    /// The rows of a board in the order a reader can trust them: every sure row first, then the indicative ones, then those too few to
    /// read, each group by median, highest first (owner, 19 December 2026).
    /// </summary>
    /// <remarks>★ A median known to ±6 points ranked above one known to ±0.5 would be a ranking by noise; the light orders first.</remarks>
    private static IEnumerable<CorpusSlice> Ranked(IEnumerable<CorpusSlice> cuts) =>
        cuts.OrderBy(c => RowLight(c.Reading).Level)
            .ThenByDescending(c => c.MedianHeadline)
            .ThenBy(c => c.Key, StringComparer.Ordinal);

    /// <summary>A row's light: its median over its codebases and, when it has one, its share over its measurable ones.</summary>
    private static Light RowLight(CorpusReading cut) =>
        cut.VulnMeasurable > 0
            ? PrecisionLight.Of(cut.Codebases, cut.VulnAffected, cut.VulnMeasurable)
            : PrecisionLight.Of(cut.Codebases);

    /// <summary>One board island: the rail, a lede, and the rows in <paramref name="columns"/> columns.</summary>
    private static Dictionary<string, object?> Board(
        string kicker,
        string anchor,
        string tip,
        string lede,
        int columns,
        string labelHeading,
        CorpusReading reading,
        double reference,
        IReadOnlyList<object> rows)
    {
        return PageNodes.Section(
            null,
            anchor,
            PageNodes.Widget(
                "cai-cut-board",
                ("kicker", kicker),
                ("tip", tip),
                ("lede", lede),
                ("columns", columns.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                ("board", JsonSerializer.Serialize(
                    new
                    {
                        labelHeading,
                        medianHeading = "Median CAI",
                        shareHeading = "Vulnerable",
                        axis = new
                        {
                            lo = CutAxisLo,
                            hi = CutAxisHi,
                            reference = Math.Round(reference, 1),
                            referenceText = $"{Score(reference)}, the median of all {PageProse.Count(reading.Codebases)} "
                                + "published measured codebases",
                        },
                        rows,
                    },
                    IslandJson))));
    }

    /// <summary>The ends of the median axis on §3 and §4: one axis for both, so a dot in one can be held against a dot in the other.</summary>
    /// <remarks>★ Fixed rather than fitted to the rows, so the axis does not move from one reading to the next under the same dots.</remarks>
    private const double CutAxisLo = 30;

    private const double CutAxisHi = 70;

    /// <summary>One row of a board: its light, its median and its share, each with the counts behind it.</summary>
    private static object Row(
        CorpusReading reading, string name, string? href, CorpusReading cut, double median, bool unplaced = false)
    {
        var measured = cut.VulnMeasurable > 0;
        var share = measured ? Figure.Ratio(cut.VulnAffected, cut.VulnMeasurable, Resolvable, reading.TakenAt) : null;
        var light = RowLight(cut);

        return new
        {
            label = name,
            href,
            unplaced = unplaced ? true : (bool?)null,
            light = LightJson(light),
            median = cut.Codebases == 0 ? (double?)null : Math.Round(median, 1),
            medianText = cut.Codebases == 0
                ? null
                : $"{name}: median CAI {Score(median)} across {PageProse.Count(cut.Codebases)} codebases",
            share = share?.Value,
            shareText = share?.Split().Lead,
            shareTip = share?.Headline(),
            unmeasured = measured ? null : "nothing a scanner could resolve",
        };
    }

    /// <summary>The cuts whose median can be read: not red on their own population. Highest median first.</summary>
    private static IEnumerable<CorpusSlice> Readable(IReadOnlyList<CorpusSlice> cuts) =>
        cuts.Where(c => c.Codebases > 0 && PrecisionLight.OfMedian(c.Codebases) is not PrecisionLevel.Red)
            .OrderByDescending(c => c.MedianHeadline)
            .ThenBy(c => c.Key, StringComparer.Ordinal);

    /// <summary>The denominator every share on the boards is drawn over.</summary>
    private static readonly Basis Resolvable = Basis.Of(
        "survey here whose dependencies a scanner could resolve",
        "surveys here whose dependencies a scanner could resolve");

    /// <summary>What the light means, stated once for the boards and the panels: the rule of decision 0029 and its derivation.</summary>
    private const string LightTip =
        "**How precise a row is**, read off its own counts. A median of n codebases is known to within about ±28/√n CAI points, "
        + "measured by resampling real scores; a share to within the 95 % interval of a proportion."
        + "\n\nFilled: a median within ±2 points and a share within ±5. Half: within ±5 and ±10. Ring: wider than that, too few to "
        + "read. A row is as precise as its least precise figure; hover a light for its counts.";

    /// <summary>The key to the three lights, in the order a reader meets them.</summary>
    private static readonly object[] Legend =
    [
        new { key = "green", text = "Sure: median within ±2 points, a share within ±5" },
        new { key = "yellow", text = "Indicative: within ±5 and ±10" },
        new { key = "red", text = "Too few to read: wider than that" },
    ];

    private static object LightJson(Light light) => new { key = light.Key, label = light.Label, tip = light.Tip };

    // ── §5, by kind of software ──────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// What the codebases of each kind score, against every codebase in the same reading that says what kind it is: four panels, one
    /// per facet of subject-tags.md §3, and every industry by band.
    /// </summary>
    /// <remarks>
    /// <para>★★ THE ROWS ARE THE DATA'S, so a panel grows by itself as more codebases carry tags, and a value nobody carries is named
    /// under its panel rather than drawn as an empty row.</para>
    /// <para>★★ THE POPULATION IS SMALLER THAN §1 TO §4'S AND SAYS SO: the codebases whose newest delivery carries a tag. A value that
    /// is not listed says nothing (subject-tags.md §1), so nothing here is a share of the corpus.</para>
    /// <para>★ A ROW TOO FEW TO READ IS DRAWN FADED and is never in the band chart, which lists it by name instead.</para>
    /// <para>★ THE DOT IS NOT INKED WITH A BAND: above or below the median of all in this reading is said by its place against the
    /// dashed line and by its fill. Only the band chart uses the band colours, on the bands themselves, which is where they are
    /// defined.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Kinds(CorpusReading reading, CorpusKinds kinds)
    {
        if (kinds.All is not { } all)
        {
            return null;
        }

        var shown = kinds.Values.SelectMany(v => new[] { v.LowerQuartile, v.UpperQuartile })
            .Append(all.LowerQuartile).Append(all.UpperQuartile).ToList();
        var reference = new
        {
            median = Math.Round(all.Median, 1),
            q1 = Math.Round(all.LowerQuartile, 1),
            q3 = Math.Round(all.UpperQuartile, 1),
            lo = Math.Max(0, Math.Floor(shown.Min() / 10) * 10),
            hi = Math.Min(100, Math.Ceiling(shown.Max() / 10) * 10),
            text = $"All {PageProse.Count(all.Codebases)} in this reading: median {Score(all.Median)}, middle half "
                + $"{Score(all.LowerQuartile)} to {Score(all.UpperQuartile)}",
        };

        var panels = SubjectTagWords.Facets.Select(facet =>
        {
            var rows = kinds.Values.Where(v => v.Facet == facet.Key)
                .OrderByDescending(v => v.Median)
                .ThenBy(v => v.Value, StringComparer.Ordinal)
                .Select(v =>
                {
                    var light = PrecisionLight.Of(v.Codebases);
                    var difference = v.Median - all.Median;
                    return new
                    {
                        label = SubjectTagWords.Labels[v.Value],
                        light = LightJson(light),
                        median = Math.Round(v.Median, 1),
                        q1 = Math.Round(v.LowerQuartile, 1),
                        q3 = Math.Round(v.UpperQuartile, 1),
                        above = v.Median >= all.Median,
                        faded = light.Level is PrecisionLevel.Red,
                        tip = $"{SubjectTagWords.Labels[v.Value]}: median {Score(v.Median)} across {PageProse.Count(v.Codebases)} "
                            + $"{(v.Codebases == 1 ? "codebase" : "codebases")}, middle half {Score(v.LowerQuartile)} to "
                            + $"{Score(v.UpperQuartile)}; {Score(Math.Abs(difference))} points {(difference >= 0 ? "above" : "below")} "
                            + "the median of all in this reading.",
                    };
                })
                .ToList();
            var uncarried = kinds.Uncarried(facet.Key);

            return new
            {
                heading = facet.Heading,
                rows,
                none = uncarried.Count == 0
                    ? null
                    : "Defined by the standard, none in this reading yet: "
                      + string.Join(", ", uncarried.Select(v => SubjectTagWords.Labels[v])) + ".",
            };
        }).ToList();

        var industries = kinds.Values.Where(v => v.Facet == "industry").ToList();
        var readable = industries.Where(v => PrecisionLight.OfMedian(v.Codebases) is not PrecisionLevel.Red)
            .OrderByDescending(v => v.Codebases).ThenBy(v => v.Value, StringComparer.Ordinal).ToList();
        var few = industries.Except(readable).OrderByDescending(v => v.Codebases).ThenBy(v => v.Value, StringComparer.Ordinal).ToList();
        var bands = new
        {
            heading = "Each industry, by band",
            lede = "How the codebases of each industry fall into the bands, each by the band its own newest delivery states, against "
                + "all in this reading. An industry joins the chart once it is no longer too few to read.",
            rows = new[] { BandRow("All in this reading", all, true) }
                .Concat(readable.Select(v => BandRow(SubjectTagWords.Labels[v.Value], v, false)))
                .ToList(),
            after = few.Count == 0
                ? null
                : "Too few to read yet: " + string.Join(", ", few.Select(v => SubjectTagWords.Labels[v.Value])) + ".",
        };

        return PageNodes.Section(
            null,
            KindsAnchor,
            PageNodes.Widget(
                "cai-kind-panels",
                ("kicker", "§5 By kind of software"),
                ("tip", LightTip),
                ("lede", $"What the codebases of one kind score, against all {PageProse.Count(all.Codebases)} in this reading that "
                    + "say what kind of software they are (dashed line: their median; shaded: their middle half). A kind is stated by "
                    + "the producer that measured the codebase, and only for a value it has checked on a random draw of its own "
                    + "carriers. A tag describes the code and never moves its score."),
                ("key", JsonSerializer.Serialize(
                    new { above = "Median above all in this reading", below = "Below", half = "Bar: the middle half", faded = "Faded: too few to read" },
                    IslandJson)),
                ("reference", JsonSerializer.Serialize(reference, IslandJson)),
                ("panels", JsonSerializer.Serialize(panels, IslandJson)),
                ("bands", JsonSerializer.Serialize(bands, IslandJson)),
                ("footnote", $"§5 is taken over a smaller population than §1 to §4: the {PageProse.Count(all.Codebases)} codebases "
                    + "whose newest delivery says what kind of software it is. It grows as codebases are measured again, and every "
                    + "panel and row grows with it.")));

        object BandRow(string label, KindStat stat, bool isReference) => new
        {
            label,
            reference = isReference,
            light = LightJson(PrecisionLight.Of(stat.Codebases)),
            parts = CorpusKinds.BandOrder.Where(b => stat.Bands[b] > 0).Select(b => new
            {
                band = b,
                count = stat.Bands[b],
                text = Figure.Ratio(stat.Bands[b], stat.Codebases, CodebasesBasis, reading.TakenAt).Split().Lead,
                tip = $"{label}: {b}, {PageProse.Count(stat.Bands[b])} of {PageProse.Count(stat.Codebases)}",
            }).ToList(),
        };
    }

    /// <summary>A median as the sheet writes one: one decimal.</summary>
    private static string Score(double value) => value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The islands' JSON: absent, never null.</summary>
    private static readonly JsonSerializerOptions IslandJson =
        new() { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull };

    /// <summary>
    /// What a country table is a table OF — stated where a reader meets the rows.
    /// </summary>
    /// <remarks>
    /// ★★ THE TWO UNITS ARE STATED AS THIS READING'S OWN FIGURES. The sentence could argue that a codebase
    /// count is not a headcount by asserting "one account can hold forty codebases" — a concrete-sounding
    /// number nobody measured, on a page whose entire argument is that a figure without its population cannot
    /// be checked. Two figures this reading already holds make the same point and can be checked against the
    /// table above.
    /// </remarks>
    private static string Census(CorpusReading reading, IReadOnlyList<CorpusSlice> cuts, int published)
    {
        var origins = reading.Origins;
        var placedOwners = Share(
            origins.OwnersResolved,
            origins.OwnersConsidered,
            Basis.Of("owner behind the whole corpus", "owners behind the whole corpus"),
            reading.TakenAt);
        var reach = Share(
            origins.CodebasesResolved,
            origins.Codebases,
            Basis.Of("measured codebase", "measured codebases"),
            reading.TakenAt);
        var held = Share(
            cuts.Count - published,
            cuts.Count,
            Basis.Of("country the corpus could place at all", "countries the corpus could place at all"),
            reading.TakenAt);

        var codebases = Figure.Count(
            origins.Codebases, Basis.Of("measured codebase", "measured codebases"), reading.TakenAt);
        var owners = Figure.Count(
            origins.OwnersConsidered,
            Basis.Of("account that owns one of them", "accounts that own them"),
            reading.TakenAt);

        return "A country is normalised from what an account writes about itself in its own profile line, so "
            + "it places an owner. It never places a project, and never a legal entity."
            + (placedOwners is null
                ? string.Empty
                : "\n\n**" + placedOwners.Headline() + "** could be placed in a country at all. This is a "
                    + "reading of the codebases whose owners said where they are, and of nothing wider.")
            + (reach is null
                ? string.Empty
                : "\n\n**" + reach.Headline() + "** is how much of the corpus that reaches.")
            + (held is null
                ? string.Empty
                : "\n\n**" + held.Headline() + "** have no page, because they hold fewer than "
                    + CorpusCuts.MinimumCountryCodebases + " measured codebases. Below that, a national figure "
                    + "describes a few account holders and not a country. They are absent from the rows above "
                    + "rather than folded into them.")
            + "\n\nCodebases and accounts are counted separately because neither converts into the other: the "
            + codebases.Headline() + " in this reading sit behind " + owners.Headline() + ".";
    }

    /// <summary>A share for one of §4's three sentences, or null when the sentence should not be written.</summary>
    /// <remarks>
    /// ★★ NULL ON A ZERO NUMERATOR TOO, WHICH IS NOT WHAT <see cref="CorpusReading"/>'S SHARE DOES — and the
    /// difference is deliberate. Each of the three readings taken through here introduces a SENTENCE that
    /// only exists when it has something to say: how many owners could be placed, how much of the corpus the
    /// rows reach, how many countries were held back. "0 countries have no page, because they hold fewer
    /// than ten measured codebases" is a sentence about nobody. A measured share is the opposite case: "0.0%
    /// carry a known-vulnerable component (0 of 34)" is the most valuable thing §2 can say, so
    /// <see cref="CorpusReading"/> refuses a share only when its DENOMINATOR is empty. Do not reuse this
    /// helper for a figure where zero is a result.
    /// </remarks>
    private static Figure? Share(int numerator, int denominator, Basis basis, DateTimeOffset takenAt) =>
        denominator == 0 || numerator == 0 ? null : Figure.Ratio(numerator, denominator, basis, takenAt);

    // ── §6, the one quantity this axis is defined over ───────────────────────────────────────────────────────

    /// <summary>
    /// The median drawn, and both of its ends stated beneath it — or nothing at all when too few dated
    /// readings are held to draw a line.
    /// </summary>
    /// <remarks>
    /// <para>★★ ONLY A MEDIAN IS DRAWN, WHICH IS THE WHOLE POINT OF STATING THE OTHER. The site ships one
    /// chart and its axis is the fixed assurance band scale; a count of codebases plotted on it lands
    /// thousands of units above the box, and a share lands inside it and looks right while being inked good
    /// or bad in a direction the corpus never claimed. So the corpus's own growth is a figure and never a
    /// line, and the note says so where a reader will ask.</para>
    ///
    /// <para>★★ EVERY POINT IS A READING KEPT AS IT WAS TAKEN. A correction is a new reading on a new day,
    /// never an edit to an old one, so this line is read out of what was recorded at the time and is never
    /// recomputed from today's corpus — which the standard COULD do, and which would draw a line that never
    /// happened the first time a publication was withdrawn.</para>
    ///
    /// <para>★ §6 SINCE DECISION 0029, which put §5 By kind of software before it and stated the renumbering once, in the decision,
    /// rather than letting it happen by the store's contents. What follows is the rule it renumbered under.</para>
    ///
    /// <para>★★ AND WHEN IT IS ABSENT, §7 KEEPS ITS NUMBER — the sheet reads §1 … §5, §7. That gap
    /// is deliberate and must not be closed by renumbering: this page is "a citable observation of a single
    /// reading and is never edited", so a citation of "§4 By country" has to mean the same section on every
    /// reading ever published. Renumbering would make a section number depend on how many dated readings
    /// the store happened to hold that day. Rendered and looked at with a single dated reading
    /// (<c>CORPUS_E2E_WEEKS=1</c>): six islands rather than seven, no heading over a blank gap, and the
    /// published HTML contains no §5 at all.</para>
    ///
    /// <para>★ THE SECOND PAIR IS THE FIRST PAIR'S POPULATION, which is why neither restates it: "580 →
    /// 3,545 published measured codebases" IS what "across 580" and "across 3,545" say under the medians.
    /// Saying it twice is the redundancy; moving it behind a disclosure would be worse, because behind a
    /// disclosure a population is separated from its figure.</para>
    /// </remarks>
    private static Dictionary<string, object?>? Series(IReadOnlyList<DatedReading> history)
    {
        if (CorpusSeries.Medians(history) is not { } medians)
        {
            return null;
        }

        var weekly = medians.Weekly();
        var sizes = CorpusSeries.Sizes(history);

        // ★ THE SECOND PAIR IS THE FIRST PAIR'S POPULATION, so neither restates it: "6 → 10 published
        //   measured codebases" IS what "across 6" and "across 10" say under the medians. The label spells
        //   the basis, which is the condition for dropping the sub-lines at all.
        var statesItsOwn = sizes is null;
        var figures = new List<object?>
        {
            PageNodes.Movement(medians.First, medians.Last, "Median", statesItsOwn),
            sizes is null ? null : PageNodes.Movement(sizes.First, sizes.Last, "Published measured codebases", false),
        };

        var tip =
            "The median CAI of the whole measured corpus. Every point is one reading taken on the day it is "
            + "dated, kept as it was taken and never rewritten: a correction is a later reading on a later day, "
            + "never an edit to an earlier one. So this line is read out of what was recorded at the time and is "
            + "never recomputed from today's corpus."
            + "\n\nOnly a median is drawn. The chart's axis is the fixed band scale a CAI is defined on, "
            + "which fits a median and leaves a share or a count to be stated as its own dated figure instead."
            + "\n\nThe line is sampled to one point a week, and each point is the newest reading on or "
            + "before its own date. The corpus is read nightly and its median sits still for weeks, so a mark "
            + "per reading put a mark wherever the median happened to change. The spacing of the marks then "
            + "drew the data's volatility rather than the passage of time.";

        return PageNodes.Section(
            null,
            "trend",
            PageNodes.Widget(
                "cai-trend",
                ("kicker", "\u00a76 Series"),
                ("tip", tip),
                ("figures", JsonSerializer.Serialize(figures.Where(f => f is not null).ToList())),
                ("series", weekly.Points()),
                // ★ The dates are the SAMPLED series' own ends, so resampling cannot desynchronise them from
                //   the points they label.
                ("first-date", PageProse.Day(weekly.First.TakenAt)),
                ("last-date", PageProse.Day(weekly.Last.TakenAt)),
                // ★ The claim travels WITH the points: only Weekly sets it, so no call site can promise a
                //   sampling it did not do.
                ("sampled", weekly.Sampling)));
    }

    // ── §7 and the provenance ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// §7. Where a reader goes from the sheet — and only to pages this build produced.
    /// </summary>
    /// <remarks>
    /// ★★ A CARD IS OFFERED BECAUSE A PAGE WAS BUILT, NOT BECAUSE ONE PROBABLY WAS. The cards are counted
    /// out of the same call that produces the pages, so the index and the set cannot disagree. They did
    /// once, in the producer: the cards were gated on a sub-reading merely EXISTING while the pages were
    /// gated on it having something to say, and at a zero population a reader was offered four links to
    /// pages nobody built — which is a 404, or worse, the page the last sweep left behind.
    /// </remarks>
    private static Dictionary<string, object?>? Elsewhere(IReadOnlyList<SurveyRecord> records, DateTimeOffset takenAt)
    {
        var built = CorpusGroupPages.Build(records, takenAt)
            .Concat(CorpusAdvisoryPages.Build(CorpusReading.From(records, takenAt), takenAt))
            .Select(p => p.Path)
            .ToHashSet(StringComparer.Ordinal);

        var cards = new List<object?>();
        foreach (var (path, label, note) in new[]
        {
            (CorpusGroupPages.PathForLanguageIndex(), "By language", "Every language with enough measured codebases to read as a group"),
            (CorpusGroupPages.PathForCountryIndex(), "By country", "Where the codebases' owners say they are, with the denominators that make it readable"),
            (CorpusAdvisoryPages.PathForAdvisoryIndex(), "Advisories seen", "Every advisory seen across the corpus — each count a floor"),
            (CorpusAdvisoryPages.PathForPackageIndex(), "Vulnerable packages", "Every package seen carrying an advisory — each count a floor"),
        })
        {
            if (built.Contains(path))
            {
                cards.Add(PageNodes.LinkCard("cai", label, note, $"/{path}/"));
            }
        }

        return PageNodes.LinkCards("elsewhere", "§7 Elsewhere in this reading", null, cards);
    }

    /// <summary>What this reading is, and the one thing a reader must know before quoting it.</summary>
    private static Dictionary<string, object?> About(CorpusReading reading) =>
        PageNodes.Section(
            PageNodes.Note,
            "about",
            PageNodes.RichText(PageProse.Paragraph(
                $"Taken over {PageProse.Count(reading.Codebases)} published measured codebases, measured "
                + $"{PageProse.DayAndTime(reading.TakenAt)}. Corpus readings are append-only: this one is a "
                + "citable observation of a single reading and is never edited. Every share on this page "
                + "states the counts it was derived from, so any of them can be checked against the reading "
                + "rather than taken on faith.")));

    // ── the sentences a figure is stated inside ──────────────────────────────────────────────────────────────

    /// <summary>A reading beside its figures, or nothing when it was not taken.</summary>
    /// <remarks>
    /// ★ Assumes the headline ends in a noun phrase the caller's clause can take as its subject, which is
    /// true of a share and of a count. It is NOT true of a scalar — see <see cref="BesideTotal"/>.
    /// </remarks>
    private static string Beside(Figure? figure, string rest) =>
        figure is null ? string.Empty : "\n\n" + figure.Headline() + " " + rest + ".";

    /// <summary>
    /// A TOTAL beside its figures — the count, what it counts, and what the count is not.
    /// </summary>
    /// <remarks>
    /// ★★ WHY THIS IS NOT <see cref="Beside"/>. A scalar's headline reads "63,266 across 1,888 surveys whose
    /// dependencies a scanner could resolve" — value first, population last — so a clause appended to it
    /// lands after the population and describes the wrong noun. What that produced was "…surveys whose
    /// dependencies a scanner could resolve were found across them": "across" twice, and no statement
    /// anywhere in it of what 63,266 counts. The noun belongs BETWEEN the number and its population, which
    /// is a position only something writing both can reach.
    /// </remarks>
    private static string BesideTotal(Figure? figure, string counting, string? rest = null) =>
        figure is null
            ? string.Empty
            : "\n\n" + figure.Total(counting) + "." + (rest is null ? string.Empty : " " + rest);

    /// <summary>A count that exists only as an absence — null when there is nothing to count.</summary>
    private static Figure? Absent(int count, Basis basis, DateTimeOffset takenAt) =>
        count <= 0 ? null : Figure.Count(count, basis, takenAt);

    private static string MetaDescription(CorpusReading reading) =>
        $"{PageProse.Count(reading.Codebases)} codebases measured against the Code Assurance Index, read "
        + $"together on {PageProse.Day(reading.TakenAt)} — what was measured, and what was found in it.";
}
