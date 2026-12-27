using System.Globalization;
using System.Text.Json;
using Cai.Delivery;
using Cai.Pages.Publishing;
using Cai.Scoring;

namespace Cai.Pages;

/// <summary>
/// Composes the page the standard publishes about a measured subject.
/// </summary>
/// <remarks>
/// <para>★★ ONE BUILDER FOR EVERY PRODUCER. That is the whole reason it lives here: whoever measured the
/// code, the page about it has the same address, the same structure and the same words, and differs only
/// in the numbers and in who is credited with taking them. Until this existed a producer sent a NODE TREE
/// and the CMS only styled it, so a second producer would have published a structurally different page
/// under one standard — and the shared theme would have made them look like one site while they were
/// never one page.</para>
/// <para>★★ NO WIDGET ON THIS PAGE IS GIVEN AN API BASE. Every island is handed its numbers as props. A
/// widget that CAN fetch will fetch, and what it fetches is whichever card the gallery hands back — the
/// hero — which is how another project's figures came to be printed under a thousand repositories' names.
/// Carried over from the producer's implementation together with the reason, because the reason is the
/// part that stops it happening again.</para>
/// </remarks>
public static class SurveyPageBuilder
{
    /// <summary>How many times this codebase has been measured.</summary>
    private static readonly Basis MeasurementsBasis = Basis.Of("measurement", "measurements");

    /// <summary>The first path segment every survey page lives under.</summary>
    /// <remarks>
    /// NOT <c>registry</c>: the registry stores and distributes signed deliveries. These pages are the
    /// public catalogue of subjects that have been measured and whose owners chose to publish.
    /// </remarks>
    public const string Root = "surveys";

    /// <summary>
    /// Whether <paramref name="path"/> addresses ONE subject's portrait, rather than a page about many.
    /// </summary>
    /// <remarks>
    /// ★★ THE LINE A MIGRATION HAS TO DRAW. A portrait describes its own subject and is right the
    /// moment it arrives; every other page under this root — the index, the field guides — describes
    /// the WHOLE corpus and is wrong until the whole corpus is there. A publisher refilling the
    /// registry one scan at a time needs to tell them apart, or it republishes "6,276 measured
    /// codebases" as a reading over the three that happen to have been rescanned.
    /// <para>★ Shape, not a list: <c>surveys/{forge}/{owner}/{name}</c> is three segments under the
    /// root and <c>surveys/lang/{language}</c> is two, so the guide family can never be mistaken for a
    /// subject however many languages appear.</para>
    /// </remarks>
    public static bool IsPortrait(string? path)
    {
        var trimmed = (path ?? string.Empty).Trim('/');
        if (!trimmed.StartsWith(Root + "/", StringComparison.Ordinal))
        {
            return false;
        }

        var segments = trimmed.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segments.Length >= 4 && !string.Equals(segments[1], "lang", StringComparison.Ordinal);
    }

    /// <summary>The page for one measured subject, or null when the subject cannot be addressed.</summary>
    public static SurveyPage? Build(SurveyRecord record) => Build(record, ProducerListing.Published);

    /// <summary>The page for one measured subject, linking reports by the producers <paramref name="listing"/> names.</summary>
    public static SurveyPage? Build(SurveyRecord record, ProducerListing listing) => Build(record, listing, null, null);

    /// <summary>The page for one measured subject, compared with <paramref name="peers"/> and with its checks named by the rules
    /// (<paramref name="catalog"/>) it was scored under. Without either, the parts that need it are left out.</summary>
    internal static SurveyPage? Build(SurveyRecord record, ProducerListing listing, SurveyPeers? peers, RubricCatalog? catalog)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(listing);

        var latest = record.Latest;
        var subject = latest.Subject;
        if (SurveyAddress.For(subject.Host, subject.Repository) is not { } path)
        {
            return null;
        }

        var verdict = latest.Verdict;
        var bands = (catalog?.Scoring ?? ScoringParameters.Default).Bands;
        var checks = SurveyChecks.Of(latest, catalog);
        var field = peers?.For(latest);
        var place = field?.PlaceOf(path, verdict.Cai);

        var sections = new List<object?>
        {
            Lead(record, bands, field, place),
            MissingPoints(verdict, checks),
            Areas(latest, checks, field, catalog, bands),
            History(record),
            Among(subject.Repository, path, verdict.Cai, field, place, peers?.AsOf),
        };

        // What kind of software it is, in the standard's words (docs/spec/subject-tags.md); no tags, no section.
        if (SubjectTagWords.Sentences(subject.Tags, latest.Producer.Name) is { } kind)
        {
            sections.Add(PageNodes.Section(null, "kind-of-software",
                PageNodes.Heading(2, "What kind of software this is"),
                PageNodes.RichText(PageProse.Paragraph(kind))));
        }

        sections.Add(About(record, listing));

        // And where to go from here, as cards with a mark on each. No producer chooses these: they are
        // the standard's own routes out of its own page.
        sections.Add(PageNodes.Section(null, "elsewhere",
            PageNodes.Widget("cai-link-cards", ("links", Destinations(record, listing)))));

        return new SurveyPage(
            path,
            $"{subject.Repository}: code quality score {Number(verdict.Cai)} ({verdict.Band})",
            MetaDescription(record, field, place),
            PageNodes.Section([.. sections]))
        {
            Listed = WellKnownSurveys.Published.Contains(path),
        };
    }

    // ── what the page leads with ─────────────────────────────────────────────────────────────────────────────

    private static object Lead(SurveyRecord record, BandCutlines bands, SurveyPeers.LanguagePeers? field, SurveyPeers.Place? place)
    {
        var latest = record.Latest;
        var verdict = latest.Verdict;
        var name = PageProse.Escape(latest.Subject.Repository);
        var trail = PageProse.Link($"/{Root}/", "Surveys")
            + (field?.GuidePath is { } guide ? $" / {PageProse.Link($"/{guide}/", field.Name)}" : "");

        return PageNodes.Section(null, "measurement",
            PageNodes.RichText(PageProse.ParagraphOf(trail)),
            PageNodes.Heading(1, latest.Subject.Repository),
            PageNodes.RichText(PageProse.ParagraphOf(
                $"{name} scores <strong>{Number(verdict.Cai)} out of 100</strong> on the Code Assurance Index: {PageProse.Escape(verdict.Band)}."
                + (field is not null && place is not null ? $" That is {Standing(place)} the {PageProse.Count(place.All)} {PageProse.Escape(field.Name)} projects measured here." : "")
                + PageProse.Escape(HeldHeadline(verdict, bands)))),
            PageNodes.Widget("cai-figure-scale", ("data", JsonSerializer.Serialize(new
            {
                score = verdict.Cai,
                word = verdict.Band,
                bands = Scale(bands),
            }))),
            PageNodes.Widget("cai-figure-facts", ("data", JsonSerializer.Serialize(Facts(record, field, place)))));
    }

    /// <summary>The five bands, worst first, by the lines this score was read through.</summary>
    private static object[] Scale(BandCutlines lines) =>
    [
        new { label = Band.Critical.Label(), key = "critical", floor = 0.0 },
        new { label = Band.Poor.Label(), key = "poor", floor = lines.Poor },
        new { label = Band.Fair.Label(), key = "fair", floor = lines.Fair },
        new { label = Band.Healthy.Label(), key = "healthy", floor = lines.Healthy },
        new { label = Band.Exemplary.Label(), key = "exemplary", floor = lines.Exemplary },
    ];

    private static string KeyOf(string band) => band switch
    {
        "Critical" => "critical",
        "Weak" => "poor",
        "Strong" => "healthy",
        "Exemplary" => "exemplary",
        _ => "fair",
    };

    /// <summary>How a survey stands among the others, as the words before "the 3,056 Python projects measured here".</summary>
    private static string Standing(SurveyPeers.Place place) =>
        place.Higher == 0 ? "the highest of"
        : place.Lower == 0 ? "the lowest of"
        : 2 * place.Lower >= place.Others ? $"higher than {100 * place.Lower / place.Others}% of"
        : $"lower than {100 * place.Higher / place.Others}% of";

    /// <summary>
    /// Why the word is lower than the number's own, when it is.
    /// </summary>
    /// <remarks>★ The standard holds the headline's word one band above its weakest part. A page that says 53.5 and "Weak" beside a scale where
    /// 53.5 stands in "Adequate" looks wrong unless it says so. The part is named unless it is a security part (<see cref="SurveyChecks"/>).</remarks>
    private static string HeldHeadline(DeliveryVerdict verdict, BandCutlines bands)
    {
        var own = bands.For(verdict.Cai).Label();
        if (verdict.CoherenceNote.Length == 0 || own == verdict.Band)
        {
            return "";
        }

        var weakest = verdict.Categories.Where(c => c.Score is not null).MinBy(c => c.Score);
        return weakest is { Score: { } score } && score < 50 && !SurveyChecks.IsSecurity(weakest.Category, weakest.Lens)
            ? $" The number alone would read {own}, but {PartName(weakest.Category)} scored {Math.Round(score):0} of 100, and a weak part holds the word down."
            : $" The number alone would read {own}, but one of its parts is much weaker, and a weak part holds the word down.";
    }

    /// <summary>The facts under the scale, only the ones this record can support.</summary>
    /// <remarks>★ A fact the record cannot support is not printed as a zero: an absent line count is "not measured", and a zero in its place
    /// reads as a measurement of an empty repository.</remarks>
    private static IEnumerable<object> Facts(SurveyRecord record, SurveyPeers.LanguagePeers? field, SurveyPeers.Place? place)
    {
        var latest = record.Latest;
        yield return new { label = "Measured", value = MeasuredOn(latest) };
        if (latest.Evidence.ProductionLoc > 0)
        {
            yield return new { label = "Production code", value = $"{PageProse.Count(latest.Evidence.ProductionLoc)} {(latest.Evidence.ProductionLoc == 1 ? "line" : "lines")}" };
        }

        if (latest.Subject.Languages?.Primary is { Length: > 0 } primary)
        {
            var others = (latest.Subject.Languages.Secondary ?? []).Select(PageProse.LanguageName).ToList();
            yield return new { label = "Language", value = PageProse.LanguageName(primary) + (others.Count > 0 ? $", with {string.Join(", ", others)}" : "") };
        }

        if (field is not null && place is not null)
        {
            yield return new { label = $"Rank among {field.Name} projects", value = $"{PageProse.Count(place.Rank)} of {PageProse.Count(place.All)}" };
        }

        yield return new { label = "Published so far", value = $"{record.Deliveries.Count} {MeasurementsBasis.For(record.Deliveries.Count)}" };
    }

    // ── what the number is made of ───────────────────────────────────────────────────────────────────────────

    /// <summary>What each area took from the hundred, and the checks behind it.</summary>
    /// <remarks>★ The headline is the areas' weighted sum, worst first, so what an area took is its weight less what it gave. A delivery whose
    /// parts do not add up to its number gets no such account.</remarks>
    private static object? MissingPoints(DeliveryVerdict verdict, List<SurveyCheck> checks)
    {
        var lost = verdict.Lenses.Select(l => (l.Lens, Points: l.Weight * 100 - l.Contribution)).Where(l => l.Points >= 0.05)
            .OrderByDescending(l => l.Points).ThenBy(l => l.Lens, StringComparer.Ordinal).ToList();
        if (lost.Count == 0 || Math.Abs(verdict.Lenses.Sum(l => l.Contribution) - verdict.Cai) > 0.5 || Math.Abs(verdict.Lenses.Sum(l => l.Weight) - 1) > 0.01)
        {
            return null;
        }

        var order = lost.Select(l => l.Lens).ToList();
        var low = checks.Where(c => c.Score < SurveyChecks.Critical && order.Contains(c.Lens)).OrderBy(c => order.IndexOf(c.Lens)).ThenBy(c => c.Score).ToList();
        var rest = low.Count - ChecksNamed;

        return PageNodes.Section(null, "missing-points",
            PageNodes.Heading(2, $"Where the missing {Number(100 - verdict.Cai)} points went"),
            PageNodes.RichText(PageProse.Paragraph(
                $"{LensName(order[0])} costs {Number(lost[0].Points)} of them. The weakest area counts the most in the score, so one weak area cannot hide behind the strong ones.")),
            PageNodes.Widget("cai-figure-bars", ("data", JsonSerializer.Serialize(lost.Select(l => new { label = LensName(l.Lens), value = Math.Round(l.Points, 1) })))),
            low.Count == 0 ? null : PageNodes.Heading(3, "The checks that pulled it down"),
            low.Count == 0 ? null : PageNodes.Widget("cai-figure-checks", ("data", JsonSerializer.Serialize(
                low.Take(ChecksNamed).Select(c => new { name = c.Name, where = LensName(c.Lens), note = c.Says, score = c.Score })))),
            rest <= 0 ? null : PageNodes.RichText(PageProse.Paragraph(
                $"{(rest == 1 ? "1 more check" : $"{rest} more checks")} scored under {SurveyChecks.Critical:0} of 10, listed under the areas below.")));
    }

    /// <summary>How many of the checks that pulled a score down are named before the rest are left to their areas.</summary>
    private const int ChecksNamed = 5;

    /// <summary>Each area with its score, the middle of its peers, its parts and the checks in it.</summary>
    private static object? Areas(DeliveryPayload latest, List<SurveyCheck> checks, SurveyPeers.LanguagePeers? field, RubricCatalog? catalog, BandCutlines bands)
    {
        var verdict = latest.Verdict;
        if (verdict.Lenses.Count == 0)
        {
            return null;
        }

        var areas = verdict.Lenses.Select(l => new
        {
            label = LensName(l.Lens),
            score = l.Score,
            word = l.Band,
            key = KeyOf(l.Band),
            middle = field?.MiddleOf(l.Lens),
            note = AreaNote(l, verdict, field?.MiddleOf(l.Lens), catalog, bands),
            checks = checks.Where(c => c.Lens == l.Lens).Select(c => new { name = c.Name, note = c.Says, score = c.Score }),
        });

        var bar = $"The bar is {latest.Subject.Repository}.";
        var mark = field is null ? "" : $" The mark is the middle of the {field.Name} projects measured here.";
        var open = checks.Count == 0 ? "" : " Open an area to see the checks in it.";
        return PageNodes.Section(null, "areas",
            PageNodes.Heading(2, "Area by area"),
            PageNodes.RichText(PageProse.Paragraph(bar + mark + open)),
            PageNodes.Widget("cai-figure-areas", ("data", JsonSerializer.Serialize(areas))),
            DarkLensNote(verdict) is { } dark ? PageNodes.RichText(PageProse.Paragraph(dark)) : null);
    }

    private static string AreaNote(DeliveryLens lens, DeliveryVerdict verdict, double? middle, RubricCatalog? catalog, BandCutlines bands)
    {
        var said = new List<string>();
        if (middle is { } at)
        {
            var apart = (int)Math.Round(Math.Abs(lens.Score - at), MidpointRounding.AwayFromZero);
            said.Add(apart == 0
                ? $"Level with the middle ({at:0})."
                : $"{apart} {(apart == 1 ? "point" : "points")} {(lens.Score > at ? "above" : "below")} the middle ({at.ToString("0", CultureInfo.InvariantCulture)}).");
        }

        // A single part that is the area's own number says it twice.
        var parts = verdict.Categories.Where(c => c.Lens == lens.Lens && c.Score is not null && !SurveyChecks.IsSecurity(c.Category, c.Lens)).ToList();
        if (parts.Count > 1 || (parts.Count == 1 && Math.Abs(parts[0].Score!.Value - lens.Score) >= 0.6))
        {
            said.Add(string.Join(" · ", parts.Select(c => $"{PartName(c.Category)} {c.Score!.Value.ToString("0", CultureInfo.InvariantCulture)}")) + ".");
        }

        if (lens.CriticalGated && bands.For(lens.Score) > Band.Fair)
        {
            var ids = lens.CriticalContributors.ToHashSet(StringComparer.Ordinal);
            var named = (catalog?.Dimensions ?? []).Where(d => ids.Contains(d.Id)).ToList();
            said.Add(named.Count == ids.Count && named.Count > 0 && !named.Any(d => SurveyChecks.IsSecurity(d.Category, d.Lens))
                ? $"Held at {lens.Band} by {string.Join(" and ", named.Select(d => d.Name))}, which scored under {SurveyChecks.Critical:0} of 10."
                : $"Held at {lens.Band} by a check that scored under {SurveyChecks.Critical:0} of 10.");
        }

        if (SurveyChecks.IsSecurity(null, lens.Lens))
        {
            said.Add("The checks in this area are not shown one by one: a low one would point to an open problem in someone else's project.");
        }

        return string.Join(" ", said);
    }

    /// <summary>A part of an area in words; the delivery names it by an identifier.</summary>
    private static string PartName(string category) => category.Replace("-", "", StringComparison.Ordinal).ToLowerInvariant() switch
    {
        "architecture" => "Structure",
        "codequality" => "Code quality",
        "docs" => "Documentation",
        "explicitdebt" => "Marked debt",
        "gitmining" => "History",
        "testing" => "Tests",
        _ => category,
    };

    // ── over time, and among others ──────────────────────────────────────────────────────────────────────────

    /// <summary>Every published measurement as a line, derived from the sequence this record holds and never supplied: two producers each
    /// computing "the climb" their own way would put two different lines under one standard.</summary>
    private static object? History(SurveyRecord record)
    {
        if (record.Deliveries.Count < 2)
        {
            return null;
        }

        var rules = record.Deliveries.Select(d => d.RubricVersion).Distinct(StringComparer.Ordinal).Count();
        return PageNodes.Section(null, "history",
            PageNodes.Heading(2, "Over time"),
            PageNodes.RichText(PageProse.Paragraph(
                (record.Deliveries.Count == 2 ? "Both published measurements." : $"All {record.Deliveries.Count} published measurements, also the ones that went down.")
                + (rules > 1 ? $" The rules changed between some of them ({rules} versions), so a step is not always the code." : ""))),
            PageNodes.Widget("cai-figure-history", ("data", JsonSerializer.Serialize(record.Deliveries.Select(d => new
            {
                date = MeasuredAt(d) is { } at ? at.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "",
                score = d.Verdict.Cai,
            })))));
    }

    private static object? Among(
        string repository, string path, double score, SurveyPeers.LanguagePeers? field, SurveyPeers.Place? place, DateTimeOffset? asOf)
    {
        if (field is null || place is null || asOf is not { } day)
        {
            return null;
        }

        var known = field.Known.Where(k => k.Path != path).Take(KnownNamed)
            .Select(k => new { label = k.Repository, href = $"/{k.Path}/", score = k.Score }).ToList();

        return PageNodes.Section(null, "among",
            PageNodes.Heading(2, $"Among {PageProse.Count(place.All)} {field.Name} projects"),
            PageNodes.RichText(PageProse.Paragraph(
                $"Half of them score between {field.Low.ToString("0", CultureInfo.InvariantCulture)} and {field.High.ToString("0", CultureInfo.InvariantCulture)}. "
                + $"The middle one scores {field.Middle.ToString("0", CultureInfo.InvariantCulture)}. The others as they stood on {PageProse.Day(day)}.")),
            PageNodes.Widget("cai-figure-place", ("data", JsonSerializer.Serialize(new
            {
                counts = place.Counts,
                mark = score,
                name = repository.Split('/')[^1],
                of = $"{field.Name} projects",
            }))),
            known.Count == 0 ? null : PageNodes.Heading(3, $"Other well-known {field.Name} projects"),
            known.Count == 0 ? null : PageNodes.Widget("cai-figure-scores", ("data", JsonSerializer.Serialize(known))),
            field.GuidePath is null ? null : PageNodes.RichText(PageProse.ParagraphOf(PageProse.Link($"/{field.GuidePath}/", $"All {field.Name} projects"))));
    }

    /// <summary>How many other well-known projects are named beside this one.</summary>
    private const int KnownNamed = 6;

    /// <summary>
    /// The model-aware lenses this survey did not light up, said in the page's own words.
    /// </summary>
    /// <remarks>
    /// ★★ A LENS THAT DID NOT APPLY IS NOT A ZERO, AND NOT A GAP EITHER. A reader who sees five lenses
    /// on one page and six on another is owed the difference between "this codebase's architecture does
    /// not call for it" and "the survey could not read it". Scoring an inapplicable lens zero would mark
    /// a CRUD service down for having no aggregates, which is the measurement saying something false
    /// about the code rather than about itself.
    /// </remarks>
    private static string? DarkLensNote(DeliveryVerdict verdict)
    {
        var lit = verdict.Lenses.Select(l => l.Lens).ToHashSet(StringComparer.Ordinal);
        var dark = LensCatalog.All
            .Where(l => !l.Core && !lit.Contains(l.Key))
            .Select(l => l.DisplayName)
            .ToList();

        if (dark.Count == 0)
        {
            return null;
        }

        var names = dark.Count == 1
            ? $"The {dark[0]} lens"
            : $"The {string.Join(", ", dark.Take(dark.Count - 1))} and {dark[^1]} lenses";
        var verb = dark.Count == 1 ? "stayed dark" : "stayed dark";
        return $"{names} {verb}: this codebase's architecture does not call for them. A lens that does not "
             + "apply is a result, not a gap.";
    }

    /// <summary>Where a reader goes from here.</summary>
    /// <remarks>
    /// ★ THE STANDARD'S OWN ROUTES OUT OF ITS OWN PAGE, chosen here rather than supplied. A producer
    /// that could choose them could point the standard's readers wherever it liked.
    /// </remarks>
    private static string Destinations(SurveyRecord record, ProducerListing listing)
    {
        var subject = record.Latest.Subject;
        var links = new List<object>();

        if (SourceUrl(subject) is { } source)
        {
            links.Add(new
            {
                icon = "",
                label = "The project's source repository",
                note = $"{subject.Host}/{subject.Repository}",
                href = source,
            });
        }

        links.AddRange(Reports(record, listing));

        links.AddRange(new object[]
        {
            new
            {
                icon = "cai",
                label = "How this project compares",
                note = "Every measured codebase read together — the same rubric, the same instrument",
                href = "/state-of-the-corpus/",
            },
            new
            {
                icon = "cai",
                label = "Verify this score yourself",
                note = "Reproduce the number from the published evidence",
                href = "/verify/",
            },
            new
            {
                icon = "cai",
                label = "Measure your own project",
                note = "The software that measures by this standard",
                href = "/implementations/",
            },
        });

        return JsonSerializer.Serialize(links);
    }

    /// <summary>
    /// The public reports written about this subject, and who measured it, as cards (decision 0003).
    /// </summary>
    /// <remarks>
    /// <para>★★ EACH PRODUCER SPEAKS THROUGH ITS OWN NEWEST DELIVERY. One engine measures, several systems on it
    /// may each write a report, and a second engine may measure the same code. The page's number is the latest
    /// reading; a reader who wants another engine's findings can still reach them, dated so the two are not
    /// mistaken for one measurement. A producer whose newest delivery carries no report has withdrawn it.</para>
    /// <para>★★ ONLY THE LATEST READING'S PRODUCER IS "BEHIND THIS SCORE". Another producer's card is dated by its own
    /// report. Until 2026-12-18 every card said "behind this score", so when the current producer's newest delivery
    /// carried no report, a retired engine's older report was left naming itself as the engine behind a number it did
    /// not produce (kennel.canine.dev: 53.8 by cca.canine.dev, "Measured by Watchdog").</para>
    /// <para>★★ A RETIRED PRODUCER SPEAKS ONLY FOR THE NUMBER IT PRODUCED (decision 0007). Once a current producer has measured
    /// the subject, a retired one's report and "Measured by" card are dropped: on kennel.canine.dev (22 December 2026) they named
    /// Watchdog, retired seven weeks earlier, beside the engine's score. Its deliveries stay as signed, in the history.</para>
    /// <para>★★ THE WORDS AND THE MARK ARE THE LISTING'S. The delivery contributes a signed URL and a system id;
    /// <see cref="ProducerListing.Resolve"/> decides whether the producer may name that system and whether the
    /// URL lives where the system does. Anything it refuses is simply not linked.</para>
    /// <para>★ NO REPORT, NO CARD, AND NO WORD ABOUT A MISSING ONE. Not publishing is a legitimate choice, and a
    /// page that said "no report" would mark a producer down for it.</para>
    /// </remarks>
    private static IEnumerable<object> Reports(SurveyRecord record, ProducerListing listing)
    {
        // The latest reading's producer first, so the card beside the number is the one that measured it.
        var newestPerProducer = record.Deliveries
            .GroupBy(d => d.Producer.Name, StringComparer.Ordinal)
            .Select(g => g.Last())
            .OrderByDescending(d => ReferenceEquals(d, record.Latest))
            .ThenByDescending(d => d.IssuedAt, StringComparer.Ordinal);

        var reports = new List<object>();
        var measuredBy = new List<object>();

        foreach (var delivery in newestPerProducer)
        {
            var shown = (delivery.Reports ?? [])
                .Select(r => (Report: r, System: listing.Resolve(delivery.Producer.Name, r)))
                .Where(x => x.System is not null)
                .ToList();
            if (shown.Count == 0 || listing.Find(delivery.Producer.Name) is not { } producer)
            {
                continue;
            }

            // A retired producer speaks only for the number it produced: beside a current producer's reading its cards would
            // name a product that no longer exists next to a score it did not produce. Its deliveries stay in the history.
            var behindTheNumber = string.Equals(delivery.Producer.Name, record.Latest.Producer.Name, StringComparison.Ordinal);
            if (producer.Retired is not null && !behindTheNumber)
            {
                continue;
            }

            reports.AddRange(shown.Select(x => (object)new
            {
                icon = x.System!.Mark,
                label = $"The full report by {x.System.Name}",
                note = $"Every finding behind the {MeasuredOn(delivery)} measurement, as {x.System.Name} published it",
                href = x.Report.Url,
            }));

            // Only the latest reading's producer produced the evidence behind the page's number; another producer's
            // card stands beside its own dated report and says so.
            measuredBy.Add(MeasuredBy(producer, behind: behindTheNumber ? null : MeasuredOn(delivery)));
        }

        return reports.Concat(measuredBy);
    }

    /// <summary>A "Measured by" card: behind this score when <paramref name="behind"/> is null, else behind that
    /// day's measurement only.</summary>
    private static object MeasuredBy(ListedProducer producer, string? behind)
    {
        var evidence = behind is null
            ? "The engine that produced the evidence behind this score"
            : $"The engine that produced the evidence behind the {behind} measurement";
        return new
        {
            icon = producer.Mark,
            label = $"Measured by {producer.Name}",
            note = producer.Retired is { } retired
                ? $"{evidence}, a producer retired on {retired}; the record stays as it was signed"
                : evidence,
            href = producer.Homepage,
        };
    }

    /// <summary>The forge address a subject can be read back at, or null when there is none to link.</summary>
    /// <remarks>
    /// ★ NULL IS A REAL ANSWER. A closed repository and an uploaded project have no public page, and a
    /// card linking to a 404 is worse than a card that is not there.
    /// </remarks>
    private static string? SourceUrl(DeliverySubject subject) =>
        subject.Host is { Length: > 0 } host && subject.Repository is { Length: > 0 } repository
            ? $"https://{host}/{repository}"
            : null;

    /// <summary>What the run recorded, and who recorded it.</summary>
    /// <remarks>
    /// ★★ THE PRODUCER IS NAMED HERE, and this is the ONLY place a page differs between producers.
    /// Neutral does not mean anonymous: a reader is entitled to know who took the measurement, and the
    /// standard's claim is that the METHOD was the same, not that the measurer was.
    /// </remarks>
    private static object About(SurveyRecord record, ProducerListing listing)
    {
        var latest = record.Latest;
        var lines = new List<string>
        {
            $"The score is its most recent published measurement, taken on {MeasuredOn(latest)} at a "
            + "pinned commit. It is not a live figure and does not change until the project is measured again.",
        };

        if (latest.Subject.Commit is { Length: > 0 } commit)
        {
            lines.Add($"Measured at commit {PageProse.Escape(commit)}, the exact code this score is about.");
        }

        lines.Add($"Scored under {PageProse.Escape(latest.RubricVersion)}. The other projects were measured on other days, some under neighbouring versions of the rules.");
        lines.Add($"Measured by {PageProse.Escape(Attribution(latest.Producer, listing))}.");

        // ★ THE APPEARANCE IS THE VOCABULARY'S CONSTANT AND THE ANCHOR IS "about". Ported by hand as a
        //   lower-case literal with no anchor, which the theme does not style and no link can reach — caught
        //   by diffing this page against the producer's own golden rather than by reading it.
        return PageNodes.Section(PageNodes.Note, "about",
            PageNodes.Heading(2, "About this measurement"),
            PageNodes.RichText("<ul>" + string.Join("", lines.Select(l => $"<li>{l}</li>")) + "</ul>"));
    }

    /// <summary>Who measured it, and with what — the producer's own words for its scanner.</summary>
    /// <remarks>★ A LISTED, CURRENT producer is named by the name the standard lists for it, with the signed producer id beside it
    /// ("Canine Code Analyzer (cca.canine.dev)"), so a reader meets a product rather than a host. A retired producer keeps its signed
    /// id alone: the listing still knows its old name, and a page that has not changed in substance should not start advertising a
    /// product that no longer exists. Unlisted producers are named by their id, as before.</remarks>
    private static string Attribution(DeliveryProducer producer, ProducerListing listing)
    {
        var who = listing.Find(producer.Name) is { Retired: null or "" } listed && listed.Name is { Length: > 0 } name && name != producer.Name
            ? $"{name} ({producer.Name})"
            : producer.Name;
        return producer.Scanner is { Length: > 0 } scanner
            ? (producer.ScannerVersion is { Length: > 0 } version
                ? $"{who} using {scanner} {version}"
                : $"{who} using {scanner}")
            : who;
    }

    /// <summary>What a search engine shows under the title: the score, where it stands, and what it costs most.</summary>
    private static string MetaDescription(SurveyRecord record, SurveyPeers.LanguagePeers? field, SurveyPeers.Place? place)
    {
        var verdict = record.Latest.Verdict;
        var weakest = verdict.Lenses.MaxBy(l => l.Weight * 100 - l.Contribution);
        return $"{record.Latest.Subject.Repository} scores {Number(verdict.Cai)} of 100 on the Code Assurance Index: {verdict.Band}"
            + (field is not null && place is not null ? $", {Standing(place)} {PageProse.Count(place.All)} {field.Name} projects" : "") + "."
            + (weakest is not null && weakest.Weight * 100 - weakest.Contribution >= 0.05 && !SurveyChecks.IsSecurity(null, weakest.Lens) ? $" {LensName(weakest.Lens)} costs it the most points." : "")
            + " See every area and check.";
    }

    /// <summary>When the code was MEASURED — never when the delivery was signed.</summary>
    /// <remarks>
    /// ★★ THE TWO ARE DAYS APART AND THE PAGE MEANS THE FIRST. The standard signs when a delivery is
    /// pushed; the producer scanned whenever it scanned, and `measurement.scannedAt` says so. Dating a
    /// page by its signature tells a reader the code was looked at on a day nobody looked at it — and
    /// the whole claim of a survey page is that a number is attached to a moment. The fallback to the
    /// signature is honest only because it is the latest the measurement can possibly be.
    /// </remarks>
    private static string MeasuredOn(DeliveryPayload delivery) =>
        MeasuredAt(delivery) is { } at ? PageProse.Day(at) : Instant(delivery);

    private static DateTimeOffset? MeasuredAt(DeliveryPayload delivery) =>
        DateTimeOffset.TryParse(Instant(delivery), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at) ? at : null;

    private static string Instant(DeliveryPayload delivery) =>
        delivery.Measurement.ScannedAt is { Length: > 0 } scanned ? scanned : delivery.IssuedAt;

    /// <summary>The standard's own name for a lens — never the key, which is an identifier.</summary>
    /// <remarks>
    /// ★ An unknown key passes through rather than being dropped: a lens this catalogue has not met
    /// yet is still a lens that was measured, and a gauge missing from the page is worse than one
    /// labelled with its key.
    /// </remarks>
    private static string LensName(string key) =>
        LensCatalog.All.FirstOrDefault(l => string.Equals(l.Key, key, StringComparison.Ordinal))?.DisplayName
        ?? key;

    /// <summary>
    /// A CAI as this index publishes one: always to a decimal, even when it lands on a whole number.
    /// </summary>
    /// <remarks>
    /// ★★ THIS WAS "0.#" — one decimal AT MOST — so a codebase scoring exactly 54 published <c>54</c>
    /// in its headline, on its band-scale marker and in the "Where N sits on the scale" heading, while
    /// its own lens gauges two sections below, the field guide it belongs to and the index that lists
    /// it all said <c>54.0</c>. The score is the first thing a reader looks at and it was the one
    /// figure on the page not written the standard's way. It delegates rather than restating the
    /// format, so there is one place that decides what a score looks like.
    /// </remarks>
    private static string Number(double value) => PageProse.Score(value);
}
