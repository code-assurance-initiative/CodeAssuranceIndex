using static Cai.Web.Noise.NoiseStandardEndpoints;

namespace Cai.Web.Noise;

/// <summary>Everything a publication's payload is built from, once the request has passed the contract.</summary>
internal sealed record PublicationInputs(
    PublicationRequest Request,
    List<ClaimClassTally> Claims,
    List<RecencyTally> Recency,
    List<RepositoryUnit> Repositories,
    RollingSummary Rolling,
    RejudgeOutcome? RejudgeOutcome,
    FixRateSummary? Anchor);

/// <summary>
/// The published result for a period, as <c>/api/noise/publication</c> returns and stores it.
/// </summary>
internal static class NoisePublicationPayload
{
    internal static object Build(PublicationInputs x)
    {
        var request = x.Request;
        var summary = PublicationSurface.Summarise(
            request.Reported, request.Adjudicated, request.Excluded, request.Unrated,
            request.ValidAndActionable, request.ValidNotActionable, request.Noise);

        // ★★ THE PUBLISHED FIGURE: false alarms per 1,000 production lines, with its interval. No share of
        // findings publishes: a share moves with the code, and a tool that reports less looks cleaner.
        var figure = FalseAlarmsPerThousandLines.Compute(x.Repositories);
        var leaveOneOut = FalseAlarmsPerThousandLines.LeaveOneOutRange(x.Repositories);

        return new
        {
            period = request.Period,

            // ★★ THE VERSION IN FORCE FOR THIS PERIOD, not the newest. A period judged under one version publishes
            // as judged under it for ever, which is what stops a later change reaching back and reinterpreting a
            // number somebody disliked.
            methodVersion = MethodVersions.InForceFor(request.Period)?.Version ?? MethodVersion,
            methodVersionRationale = MethodVersions.InForceFor(request.Period)?.Rationale,

            census = Census(summary.Census),

            // ★ The judged sample, as counts. The judged-noise share is an intermediate quantity: the estimate
            // below applies it to every reported finding, and it is not published as a figure.
            validAndActionable = summary.ValidAndActionable,
            validNotActionable = summary.ValidNotActionable,
            noise = summary.Noise,

            // ★★ THE TWO PUBLISHED FIGURES, side by side: false alarms per 1,000 lines, and recall. Neither is
            // published without the other: false alarms per 1,000 lines alone rewards silence, and recall is what
            // makes silence visible.
            falseAlarmsPer1000Lines = figure.Per1000Lines,
            falseAlarmsPer1000LinesInterval = new
            {
                low = figure.IntervalLow,
                high = figure.IntervalHigh,
                method = FalseAlarmsPerThousandLines.IntervalMethod,
                replicates = FalseAlarmsPerThousandLines.Replicates,
                seed = FalseAlarmsPerThousandLines.Seed,
                note = figure.IntervalLow is null
                    ? "fewer than two repositories, so no interval: any interval drawn from one repository is a "
                    + "fact about that repository."
                    : null,
            },
            estimatedFalseAlarms = figure.EstimatedFalseAlarms,
            linesScanned = figure.Lines,
            lineCounting = LineCounting,

            recall = new
            {
                estimate = request.RecallEstimate,
                method = request.RecallMethod,
                note = request.RecallNote,
            },

            // ★ Context, never a figure about the detector: what a reader of this code would have to read.
            findingsPer1000Lines = FalseAlarmsPerThousandLines.FindingsPer1000Lines(request.Reported, figure.Lines),

            // ★★ Every repository's lines and counts, so the arithmetic can be replayed and no repository can
            // dominate the figure unseen.
            repositories = x.Repositories.Select(r => new
            {
                repoId = r.RepoId,
                linesScanned = r.Lines,
                reported = r.Reported,
                judged = r.Judged,
                noise = r.Noise,
            }),

            // ★★ THE FIGURE WITH EACH REPOSITORY LEFT OUT, and the one that moves it most. The defence against one
            // repository dominating is to show it, never to drop it: removing a repository for having an extreme
            // figure is selecting on the outcome.
            leaveOneOut = new
            {
                low = leaveOneOut.Low,
                high = leaveOneOut.High,
                mostInfluentialRepository = leaveOneOut.MostInfluentialRepository,
            },

            // ★★ Over VALID findings only. Divided by everything reported it would mix false alarms in, and a
            // tool could improve its actionability by producing more of them.
            actionabilityRate = summary.ActionabilityRate,

            // ★★ Per class, never only pooled, as counts. The statistical class has no false-alarm state:
            // "not measurable under this method" is a stated cell, and a blank that reads as clean is not.
            claimClasses = ClaimClasses(x.Claims),

            // ★★ The ceiling, APPLIED.
            exclusionRate = PublicationContract.ExclusionRate(request.Adjudicated, request.Excluded),
            maxExclusionRate = PublicationContract.MaxExclusionRate,

            // ★★ Which judged findings fell on code the tool had been developed against, and which on code it had
            // never seen, as counts.
            recency = RecencyBlock(x.Recency),

            // ★★ WHETHER THE JUDGING BEHIND THIS NUMBER REPRODUCES, published with the number.
            rejudge = RejudgeBlock(x.RejudgeOutcome, request.RejudgeUnavailable),

            // ★★ THE ROLLING FIGURE, with its interval and its SPAN. A three-period pool quoted as the annual
            // number is the natural failure, because the two look identical and only `spansTheFullWindow`
            // separates them.
            twelveMonth = TwelveMonth(x.Rolling),

            // ★★ THE SPOT-CHECK, and the contested tail BESIDE it rather than merged.
            spotCheck = CrowdSlice(request.Period, CrowdReason.SpotCheck),
            contestedTail = CrowdSlice(request.Period, CrowdReason.Contested),

            // ★ 04 fix #1: the gap backlog IS a recall signal, and it costs a query. Published as a standing
            // figure so falling false alarms beside a rising gap count are visible as what they are.
            gapsFoundSinceLastPeriod = request.GapsFoundSinceLastPeriod,

            // ★★ The configuration travels WITH the number.
            configuration = ConfigurationBlock(request.Configuration),

            provenance = new
            {
                toolVersion = request.ToolVersion,
                holdoutSeed = request.HoldoutSeed,
                modelSet = request.ModelSet,
                gitMiningVerified = request.GitMiningVerified,
            },

            // ★★ Beside the judged numbers, not in a side endpoint. It is the only figure here that
            // no amount of shared bias among raters can move.
            fixRate = FixRateBlock(x.Anchor, request.FixRateUnavailable),

            fixRateNote =
                "An anchor beside the false alarms, never derived from them. Valid findings go unfixed for want of time, "
              + "and worthless ones are 'fixed' by a refactor that touched the line. Read side by side; a sharp "
              + "disagreement means one of them is wrong.",
        };
    }

    /// <summary>What a line is, as every publication states it.</summary>
    internal const string LineCounting =
        "production lines: lines of the repository's production code, at the measured revision, that are neither "
      + "blank nor only a comment, as spec/production-code.md defines them. Each repository counts once, and a "
      + "repository with no finding still counts.";

    private static object Census(CensusCheck census) => new
    {
        reported = census.Reported,
        adjudicated = census.Adjudicated,
        excluded = census.Excluded,
        unrated = census.Unrated,
        balances = census.Balances,
    };

    private static object Interval((double Low, double High)? interval) =>
        interval is { } ci
            ? new { low = (double?)ci.Low, high = (double?)ci.High, method = "wilson-95" }
            : new { low = (double?)null, high = (double?)null, method = "wilson-95" };

    private static object ClaimClasses(List<ClaimClassTally> claims) =>
        claims.Select(c => new
        {
            claimClass = ClaimSpecificity.Wire(c.Class),
            describes = ClaimSpecificity.Describes(c.Class),
            judged = c.Judged,
            noise = c.Noise,
            measurable = c.Measurable,
            notMeasurableReason = c.Measurable
                ? null
                : "a statistical claim has no false-alarm state, so a count of them would measure the raters' "
                + "opinions rather than the tool.",
        });

    private static object RecencyBlock(List<RecencyTally> recency) => new
    {
        declared = recency.Count > 0,
        hasPristineSlice = Noise.RecencyStrata.HasPristineSlice(recency),
        strata = recency.Select(t => new
        {
            stratum = Noise.RecencyStrata.Wire(t.Stratum),
            means = Noise.RecencyStrata.Means(t.Stratum),
            judged = t.Judged,
            noise = t.Noise,
        }),
        // ★★ HOW BIG THE PRISTINE SLICE IS: what tells a reader whether the never-trained counts rest on three
        // repositories or thirty.
        reservedRepositories = CorpusManifest.Load().Candidates.Count(c => c.Reserved),
        reservedNote = "The reserved repositories are never used for development by any participant, "
                     + "and are in every draw. Declaring one as trained is refused — without a "
                     + "never-trained endpoint the decay curve measures nothing.",

        // ★ A missing gap and a gap of zero are OPPOSITE claims and look identical when one of
        // them is a blank, so the absence is stated rather than left as null.
        note = recency.Count == 0
            ? "no recency strata declared: this run says nothing about whether its figures describe "
            + "the instrument or the vendor's familiarity with the sample."
            : Noise.RecencyStrata.HasPristineSlice(recency)
                ? null
                : "no pristine slice in this holdout. Without a never-trained endpoint the decay curve "
                + "measures nothing, and 'one cycle of cooling off is enough' stays an assertion.",
    };

    private static object RejudgeBlock(RejudgeOutcome? rejudgeOutcome, string? rejudgeUnavailable) =>
        rejudgeOutcome is { } ro
            ? new
            {
                declared = true,
                unavailableReason = (string?)null,
                sampleSize = (int?)ro.SampleSize,
                compared = (int?)ro.Compared,
                disagreements = (int?)ro.Disagreements,
                disagreementRate = ro.DisagreementRate,
                tolerance = (double?)Rejudge.Tolerance,
                withinTolerance = ro.WithinTolerance,
                fold = Rejudge.Fold,
            }
            : new
            {
                declared = false,
                unavailableReason = rejudgeUnavailable,
                sampleSize = (int?)null,
                compared = (int?)null,
                disagreements = (int?)null,
                disagreementRate = (double?)null,
                tolerance = (double?)Rejudge.Tolerance,
                withinTolerance = false,
                fold = Rejudge.Fold,
            };

    private static object TwelveMonth(RollingSummary rolling) => new
    {
        windowMonths = RollingFigure.WindowMonths,
        periods = rolling.Periods,
        spansTheFullWindow = rolling.SpansTheFullWindow,
        firstPeriod = rolling.FirstPeriod,
        lastPeriod = rolling.LastPeriod,
        linesScanned = rolling.Lines,
        estimatedFalseAlarms = rolling.EstimatedFalseAlarms,
        falseAlarmsPer1000Lines = rolling.Per1000Lines,
        intervalLow = rolling.IntervalLow,
        intervalHigh = rolling.IntervalHigh,
        intervalMethod = FalseAlarmsPerThousandLines.IntervalMethod,
        note = rolling.Note,
    };

    private static object? ConfigurationBlock(RunConfiguration? configuration) =>
        configuration is { } cfg ? new
        {
            rulesetId = cfg.RulesetId,
            isProductDefault = cfg.IsProductDefault,
            divergenceExplanation = cfg.DivergenceExplanation,
            rulesDisabled = cfg.RulesDisabled ?? [],
            thresholdsAltered = (cfg.ThresholdsAltered ?? []).Select(t => new
            {
                ruleId = t.RuleId, shipped = t.Shipped, used = t.Used,
            }),
        } : null;

    private static object FixRateBlock(FixRateSummary? anchor, string? fixRateUnavailable) =>
        anchor is null
            ? new
            {
                declared = false,
                unavailableReason = fixRateUnavailable,
                windowDays = (int?)null,
                observed = (int?)null,
                fixedFindings = (int?)null,
                rate = (double?)null,
                excludedFileDeleted = (int?)null,
                unobservable = (int?)null,
                calledNoiseThenFixed = Array.Empty<string>(),
            }
            : new
            {
                declared = true,
                unavailableReason = (string?)null,
                windowDays = (int?)anchor.WindowDays,
                observed = (int?)anchor.Observed,
                fixedFindings = (int?)anchor.Fixed,
                rate = anchor.Rate,
                excludedFileDeleted = (int?)anchor.ExcludedFileDeleted,
                unobservable = (int?)anchor.Unobservable,

                // ★★ Promoted with it: a finding the crowd called noise that the maintainer then
                // fixed is evidence the crowd was wrong, from a source independent of every rater.
                // In a side endpoint it is a curiosity; here it is a check on the false alarms above it.
                calledNoiseThenFixed = anchor.CalledNoiseThenFixed.ToArray(),
            };

    /// <summary>
    /// One crowd slice for a period, as the publication carries it.
    /// </summary>
    /// <remarks>
    /// ★★ THE SAME ARITHMETIC AS <c>/api/noise/crowd/results/{period}</c>, and deliberately the same shape: a
    /// spot-check figure that disagreed with the crowd endpoint's would leave a reader unable to tell which was
    /// the standard's answer. Honeypots leave the count here too — their answer was known before it was asked.
    /// </remarks>
    private static object CrowdSlice(string? period, CrowdReason reason)
    {
        if (period is not { Length: > 0 } || CrowdQueues.Find(period) is not { } round)
        {
            // ★ An absence, never a blank. "No spot-check was run" and "the spot-check found no
            // contradictions" are opposite claims and look identical when one of them is a missing field.
            return new
            {
                run = false,
                queued = (int?)null,
                answered = (int?)null,
                contradicted = (int?)null,
                notComparable = (int?)null,
                note = "no crowd round is registered for this period, so this check was not run. That is an "
                     + "absence and not a clean result.",
            };
        }

        var byFinding = round.Queue.ToDictionary(
            i => i.FindingId, i => i.Reason, StringComparer.OrdinalIgnoreCase);
        var measured = RaterCalibration.ExcludeHoneypots([.. round.Answers], [.. round.Honeypots.Values]);
        var answers = measured
            .Where(a => byFinding.TryGetValue(a.FindingId, out var r) && r == reason)
            .ToList();

        return new
        {
            run = true,
            queued = (int?)round.Queue.Count(i =>
                i.Reason == reason && !round.Honeypots.ContainsKey(i.FindingId)),
            answered = (int?)answers.Count,

            // ★ A contradiction is the whole point of the spot-check: the judges agreed, and a person outside
            // the model family says otherwise.
            contradicted = (int?)answers.Count(a =>
                a.MachineVerdict is { } m && a.Verdict.IsNoise() != m.IsNoise()),

            // ★ Answers with nothing to compare against are counted HERE and never as agreement, or omitting
            // one field would hide every disagreement.
            notComparable = (int?)answers.Count(a => a.MachineVerdict is null),
            note = (string?)null,
        };
    }
}
