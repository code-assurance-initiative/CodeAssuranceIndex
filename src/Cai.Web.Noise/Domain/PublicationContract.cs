using System.Globalization;

namespace Cai.Web.Noise;

/// <summary>Why a publication was refused, in the words a reader of the refusal needs.</summary>
/// <param name="Field">The wire field at fault, so a submitter can act without guessing.</param>
/// <param name="Error">What is wrong and why the standard cares.</param>
internal sealed record ContractBreach(string Field, string Error);

/// <summary>
/// The gate between "a number was computed" and "a number may publish".
/// </summary>
/// <remarks>
/// <para>★★ IT EXISTS BECAUSE <c>/api/noise/method</c> WAS PUBLISHING A CONTRACT NOTHING ENFORCED. The method
/// endpoint listed ten fields as <c>requiredWithEveryRate</c> — the LoC absolutes, a recall estimate with its
/// method named, the claim-class breakdown, the provenance — and the publication endpoint accepted a request
/// that had nowhere to put most of them and checked two. A rule published without enforcement is worse than an
/// absent rule: it is a promise a reader will assume was kept.</para>
///
/// <para>★★ AND THE EXCLUSION CEILING NOW FIRES. <c>MaxExclusionRate</c> was declared as a constant, echoed
/// at <c>/method</c> as though it governed something, and compared against nothing. The specification is
/// explicit that combined exclusions above the ceiling <b>void the run</b> — not a pass with a caveat, not a
/// verdict on the tool, but an instrument unfit to have been run. Exclusions concentrate where the evidence is
/// thin, which is where judging is worst, so a run that lost a tenth of its findings to "can't tell" is
/// flattered by exactly the items it dropped.</para>
///
/// <para>★ Every breach is returned at once. Told one at a time, a submitter fixes six things over six
/// round-trips and learns nothing about the shape of the contract.</para>
/// </remarks>
internal static class PublicationContract
{
    /// <summary>
    /// Combined exclusions above this share void the run.
    /// </summary>
    /// <remarks>★ The single definition. It used to live on the endpoint, where it was echoed to readers and
    /// applied to nothing.</remarks>
    public const double MaxExclusionRate = 0.05;

    /// <summary>The recall methods the standard recognises, in the order 04 recommends them.</summary>
    /// <remarks>
    /// ★★ A recall estimate must NAME its method, because the five available methods do not measure the same
    /// thing and are not interchangeable. "Recall: 80 %" with no method is a number a reader cannot weigh:
    /// against a multi-vendor union it is a strong claim, against a planted-defect corpus it is a regression
    /// floor, and against nothing at all it is a guess.
    /// </remarks>
    public static readonly IReadOnlyList<string> RecallMethods =
    [
        "pooled-union",       // 04 fix #2 — the union of what participating tools reported and a human validated
        "gap-backlog",        // 04 fix #1 — gaps discovered later, per unit of scanning effort
        "longitudinal",       // 04 fix #3 — a fix at HEAD for something never flagged
        "planted-corpus",     // 04 fix #4 — a regression floor, not a recall estimate
        "blind-human-first",  // 04 fix #5 — the only method that finds what nobody thought to look for
        "none",               // ★ Declared absence, with a reason. Honest, and it publishes as absent.
    ];

    /// <summary>True when the method is one the standard knows.</summary>
    public static bool IsKnownRecallMethod(string? method) =>
        method is { Length: > 0 } && RecallMethods.Contains(method, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The exclusion share of everything that reached the funnel, or null when nothing did.
    /// </summary>
    public static double? ExclusionRate(int adjudicated, int excluded)
    {
        var seen = adjudicated + excluded;
        return seen == 0 ? null : (double)excluded / seen;
    }

    /// <summary>Whether the run is void on exclusions alone.</summary>
    public static bool VoidOnExclusions(int adjudicated, int excluded) =>
        ExclusionRate(adjudicated, excluded) is { } rate && rate > MaxExclusionRate;

    /// <summary>
    /// Everything wrong with a submitted publication, in one pass.
    /// </summary>
    /// <param name="repositories">
    /// Every repository the run measured, with its production lines and the findings reported on it. ★★ Required,
    /// because the published figure is false alarms per 1,000 production lines, and a figure whose denominator is
    /// missing or partial is no figure.
    /// </param>
    /// <param name="reported">The census's reported count, which the repositories must add up to.</param>
    /// <param name="clusterTallies">The judged and noise counts per repository, which the interval resamples.</param>
    /// <param name="recallEstimate">The recall counterpart, or null when the method is "none".</param>
    /// <param name="recallMethod">Which of <see cref="RecallMethods"/> produced it.</param>
    /// <param name="recallNote">Required when the method is "none" — the absence publishes with its reason.</param>
    /// <param name="claims">The claim-class breakdown. Empty is a breach, not a default.</param>
    /// <param name="toolVersion">Provenance: what was run.</param>
    /// <param name="holdoutSeed">Provenance: which draw it was run against.</param>
    /// <param name="modelSet">Provenance: which judges, with versions.</param>
    /// <param name="gitMiningVerified">
    /// ★★ THE PRE-PUBLICATION GATE FROM 05. A contained scan without a readable <c>.git</c> makes the
    /// history-derived dimensions emit false verdicts. If a measured run was configured that way, its noise on
    /// exactly the dimensions that face behavioural-analysis competitors is an ENVIRONMENT ARTEFACT, and
    /// publishing it would be reporting our own harness bug as a product weakness. It is checkable against a
    /// run's configuration, so it is a gate rather than a caveat added afterwards. Null means "not declared",
    /// which fails: a run that cannot say is a run that did not check.
    /// </param>
    public static IReadOnlyList<ContractBreach> Check(
        IReadOnlyList<NoiseStandardEndpoints.RepositoryLinesEntry>? repositories,
        int reported,
        IReadOnlyCollection<ClusterTally> clusterTallies,
        double? recallEstimate, string? recallMethod, string? recallNote,
        IReadOnlyCollection<ClaimClassTally> claims,
        string? toolVersion, string? holdoutSeed, string? modelSet,
        bool? gitMiningVerified,
        int adjudicated, int excluded,
        bool hasFixRateObservations, string? fixRateUnavailable, int? fixRateWindowDays,
        RunConfiguration? configuration,
        string? period,
        RejudgeOutcome? rejudge = null, string? rejudgeUnavailable = null)
    {
        ArgumentNullException.ThrowIfNull(claims);
        var breaches = new List<ContractBreach>();

        CheckPeriod(period, breaches);
        CheckRepositories(repositories, reported, clusterTallies, breaches);
        CheckRecall(recallEstimate, recallMethod, recallNote, breaches);
        CheckComparability(claims, breaches);
        CheckGitMining(gitMiningVerified, breaches);
        CheckProvenance(toolVersion, holdoutSeed, modelSet, breaches);
        CheckFixRateAnchor(hasFixRateObservations, fixRateUnavailable, fixRateWindowDays, breaches);
        CheckRejudge(rejudge, rejudgeUnavailable, breaches);
        CheckConfiguration(configuration, breaches);
        CheckExclusionCeiling(adjudicated, excluded, breaches);

        return breaches;
    }

    // ── The period ────────────────────────────────────────────────────────────────────────────
    //
    // ★★ A RATE WITHOUT ITS PERIOD CANNOT BE CHECKED against the method that governed it, and #23-4 is
    // explicit that the number never appears without its interval and its period. The endpoint accepted
    // one with neither, so a published figure could not be tied to the version it was judged under —
    // which is the whole point of the change-control rule.
    private static void CheckPeriod(string? period, List<ContractBreach> breaches)
    {
        if (string.IsNullOrWhiteSpace(period))
        {
            breaches.Add(new ContractBreach("period",
                "the publication must name the period it measures (yyyy-MM). Without it the result cannot be "
              + "checked against the method version that governed it, and a later method change becomes "
              + "indistinguishable from a reinterpretation of an old number."));
        }
        else if (MethodVersions.InForceFor(period) is { } inForce
                 && !string.Equals(inForce.Version, NoiseStandardEndpoints.MethodVersion, StringComparison.Ordinal))
        {
            // ★★ A PERIOD IS JUDGED BY THE VERSION IN FORCE FOR IT, and this server publishes only the current
            // version's figures. A period governed by an earlier version cannot be published in a shape that version
            // did not define.
            breaches.Add(new ContractBreach("period",
                $"{period} is governed by {inForce.Version}, and this server publishes results under "
              + $"{NoiseStandardEndpoints.MethodVersion} only, from "
              + $"{MethodVersions.History[^1].EffectiveFromPeriod}. A period is never published under a version "
              + "that did not govern it."));
        }
        else if (MethodVersions.InForceFor(period) is null)
        {
            breaches.Add(new ContractBreach("period",
                $"no method version was in force for {period}. The first version takes effect from "
              + $"{MethodVersions.History[0].EffectiveFromPeriod}; a period before that was not measured "
              + "under this method and cannot publish as though it were."));
        }
    }

    // ── The repositories and their lines ─────────────────────────────────────────────────────
    //
    // ★★ THE DENOMINATOR OF THE PUBLISHED FIGURE. False alarms per 1,000 lines divides by the production lines of
    // every measured repository, so a repository left out shrinks it and a repository counted twice inflates it, and
    // the second is the flattering direction. Both are refused, by name.
    private static void CheckRepositories(
        IReadOnlyList<NoiseStandardEndpoints.RepositoryLinesEntry>? repositories,
        int reported,
        IReadOnlyCollection<ClusterTally> clusterTallies,
        List<ContractBreach> breaches)
    {
        if (repositories is not { Count: > 0 })
        {
            breaches.Add(new ContractBreach("repositories",
                "the run must list every repository it measured, each with its production lines (lines of "
              + "production code that are neither blank nor only a comment) and the findings reported on it. The "
              + "published figure is false alarms per 1,000 of those lines, and a repository with no finding "
              + "still counts in the denominator."));
            return;
        }

        var unnamed = repositories.Count(r => string.IsNullOrWhiteSpace(r.RepoId));
        if (unnamed > 0)
        {
            breaches.Add(new ContractBreach("repositories.repoId",
                $"{unnamed} repositor{(unnamed == 1 ? "y has" : "ies have")} no repoId. A line count that "
              + "names no repository cannot be checked against the draw."));
        }

        var repeated = repositories
            .Where(r => !string.IsNullOrWhiteSpace(r.RepoId))
            .GroupBy(r => r.RepoId!, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .OrderBy(id => id, StringComparer.Ordinal)
            .ToList();
        if (repeated.Count > 0)
        {
            breaches.Add(new ContractBreach("repositories.repoId",
                "these repositories are listed more than once, which would count their lines twice and lower "
              + "the figure: " + string.Join(", ", repeated) + "."));
        }

        var uncounted = repositories
            .Where(r => r.LinesScanned is not > 0)
            .Select(r => r.RepoId ?? "(unnamed)")
            .OrderBy(id => id, StringComparer.Ordinal)
            .ToList();
        if (uncounted.Count > 0)
        {
            breaches.Add(new ContractBreach("repositories.linesScanned",
                "every repository needs its production lines, counted above zero: "
              + string.Join(", ", uncounted.Take(10))
              + (uncounted.Count > 10 ? $" (+{uncounted.Count - 10} more)" : "") + "."));
        }

        if (repositories.Any(r => r.Reported is not >= 0))
        {
            breaches.Add(new ContractBreach("repositories.reported",
                "every repository needs the number of findings reported on it, zero or more."));
        }
        else if (repositories.Sum(r => r.Reported!.Value) != reported)
        {
            breaches.Add(new ContractBreach("repositories.reported",
                $"the repositories report {repositories.Sum(r => r.Reported!.Value)} findings between them and the "
              + $"census reports {reported}. The false alarms are estimated over every reported finding, so the "
              + "two must be the same findings."));
        }

        if (clusterTallies.Count == 0)
        {
            breaches.Add(new ContractBreach("clusterTallies",
                "the run must carry its judged and noise counts per repository. The interval on the published "
              + "figure resamples repositories, because findings cluster by repository."));
            return;
        }

        var listed = repositories
            .Where(r => !string.IsNullOrWhiteSpace(r.RepoId))
            .Select(r => r.RepoId!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var strays = clusterTallies
            .Select(t => t.ClusterId)
            .Where(id => !listed.Contains(id))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(id => id, StringComparer.Ordinal)
            .ToList();
        if (strays.Count > 0)
        {
            breaches.Add(new ContractBreach("clusterTallies",
                "these tallies name repositories the run does not list, so their lines are not in the "
              + "denominator: " + string.Join(", ", strays) + "."));
        }
    }

    // ── The recall counterpart ───────────────────────────────────────────────────────────────
    private static void CheckRecall(
        double? recallEstimate, string? recallMethod, string? recallNote, List<ContractBreach> breaches)
    {
        if (!IsKnownRecallMethod(recallMethod))
        {
            breaches.Add(new ContractBreach("recallMethod",
                "a recall estimate must NAME its method, and the five available methods do not measure the "
              + "same thing. Send one of: " + string.Join(", ", RecallMethods) + ". False alarms per 1,000 "
              + "lines published alone reward reporting less: a tool that reports nothing has none. Recall "
              + "is what makes silence visible."));
        }
        else if (string.Equals(recallMethod, "none", StringComparison.OrdinalIgnoreCase))
        {
            // ★ Absence is allowed and publishes AS absence — with a reason a reader can weigh. What is not
            // allowed is silence, which reads as "recall was fine".
            if (string.IsNullOrWhiteSpace(recallNote))
            {
                breaches.Add(new ContractBreach("recallNote",
                    "recallMethod 'none' must carry a reason, and the reason publishes. A false-alarm figure "
                  + "beside an unexplained silence about recall is the exact asymmetry this standard exists "
                  + "to remove."));
            }
        }
        else if (recallEstimate is not (>= 0 and <= 1))
        {
            breaches.Add(new ContractBreach("recallEstimate",
                "a recall estimate is a share between 0 and 1. Name the method 'none' with a reason if you "
              + "cannot produce one."));
        }
    }

    // ── Comparability ───────────────────────────────────────────────────────────────────────
    private static void CheckComparability(
        IReadOnlyCollection<ClaimClassTally> claims, List<ContractBreach> breaches)
    {
        if (claims.Count == 0)
        {
            breaches.Add(new ContractBreach("claimClasses",
                "declare how falsifiable this tool's output is, per class (pointwise / structural / "
              + "statistical / advisory). Without it the counts penalise specificity: the more checkable "
              + "your output, the more of it can be shown wrong, and the worse you look beside a tool whose "
              + "claims are softer. The counts publish per class and never only pooled."));
        }
        else if (claims.Sum(c => c.Judged) == 0)
        {
            breaches.Add(new ContractBreach("claimClasses",
                "the claim-class breakdown accounts for no findings at all."));
        }
    }

    // ── The 05 pre-publication gate ─────────────────────────────────────────────────────────
    private static void CheckGitMining(bool? gitMiningVerified, List<ContractBreach> breaches)
    {
        if (gitMiningVerified is not true)
        {
            breaches.Add(new ContractBreach("gitMiningVerified",
                gitMiningVerified is null
                    ? "declare whether the run had readable git history. A contained scan without a usable "
                    + ".git makes the history-derived dimensions emit false verdicts, so a run that cannot "
                    + "say whether it did is a run that did not check."
                    : "the run has declared that its git history was NOT readable. Its noise on the "
                    + "history-derived dimensions is then an environment artefact, not a capability gap, and "
                    + "publishing it would report a harness bug as a product weakness. Re-run with history "
                    + "available, or publish with those dimensions withdrawn."));
        }
    }

    // ── Provenance ──────────────────────────────────────────────────────────────────────────
    private static void CheckProvenance(
        string? toolVersion, string? holdoutSeed, string? modelSet, List<ContractBreach> breaches)
    {
        foreach (var (field, value, why) in new[]
                 {
                     ("toolVersion", toolVersion, "which build produced these findings"),
                     ("holdoutSeed", holdoutSeed, "which published draw the run was made against"),
                     ("modelSet", modelSet, "which judges, with versions, produced the verdicts"),
                 })
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                breaches.Add(new ContractBreach(field,
                    $"provenance is required: {why}. A result that cannot be re-derived is not a result "
                  + "under this method — it is an assertion with a number in it."));
            }
        }
    }

    // ── The anchor ──────────────────────────────────────────────────────────────────────────
    //
    // ★★ Checked HERE rather than separately, so a submitter missing the anchor AND the provenance AND
    // the claim classes is told all three at once. It was computable at /api/noise/fixrate from the
    // start, and that was the problem: a number nobody is obliged to fetch does not get fetched. The
    // noise rate has an audience and a marketing use; the fix rate has neither, so left optional the
    // published claim stays "our tool is quiet" rather than "our tool is acted upon".
    private static void CheckFixRateAnchor(
        bool hasFixRateObservations, string? fixRateUnavailable, int? fixRateWindowDays,
        List<ContractBreach> breaches)
    {
        if (!hasFixRateObservations && string.IsNullOrWhiteSpace(fixRateUnavailable))
        {
            breaches.Add(new ContractBreach("fixRateObservations",
                "a publication carries the fix-rate anchor, or says why it cannot. Every other number here "
              + "rests on a judgement; this one rests on commits, and publishing only the judged half is "
              + "publishing only the half that opinion can move. Send fixRateObservations with a "
              + "fixRateWindowDays, or fixRateUnavailable with a reason — the reason publishes, so the "
              + "absence is one a reader can weigh."));
        }
        else if (hasFixRateObservations && fixRateWindowDays is not > 0)
        {
            breaches.Add(new ContractBreach("fixRateWindowDays",
                "fixRateObservations need a fixRateWindowDays — a fix rate without a period is "
              + "unfalsifiable, because over a long enough window nearly all code changes."));
        }
    }

    // ── Does the judging reproduce? ──────────────────────────────────────────────────────────
    //
    // ★★ THE ONLY CHECK HERE THAT POINTS AT THE STANDARD RATHER THAN AT THE MEASURED PARTY, and the reason
    // it belongs on the publication and not only on an endpoint: a re-judge nobody has to run is a gate
    // that fires and tells nobody — the failure this codebase already documents about the rubric publish
    // gate, which checks presence and not contents.
    //
    // ★★ THE OUTCOME IS PASSED IN FROM THE STORE, never taken from the request. A body that could declare
    // its own reproducibility would be publishing the self-measured number the standard exists to replace.
    private static void CheckRejudge(
        RejudgeOutcome? rejudge, string? rejudgeUnavailable, List<ContractBreach> breaches)
    {
        if (rejudge is not { } outcome)
        {
            if (string.IsNullOrWhiteSpace(rejudgeUnavailable))
            {
                breaches.Add(new ContractBreach("rejudge",
                    "a publication rests on judging that has been shown to reproduce, or says why it has not "
                  + "been. Re-judge this period's seed-drawn sample at /api/noise/rejudge/{period}, or send "
                  + "rejudgeUnavailable with a reason — the reason publishes, so the absence is one a reader can "
                  + "weigh rather than one they cannot see."));
            }

            return;
        }

        if (outcome.WithinTolerance)
        {
            return;
        }

        // ★★ AND A DECLARED REASON DOES NOT RESCUE IT. `rejudgeUnavailable` covers "we did not run
        // one"; it must not cover "we ran one and it failed", or the honest path becomes the
        // expensive one.
        breaches.Add(new ContractBreach("rejudge",
            $"the re-judge for this period is outside the published tolerance of "
          + string.Create(
                System.Globalization.CultureInfo.InvariantCulture, $"{Rejudge.Tolerance:P0}") + ": "
          + RejudgeFailureDetail(outcome)
          + ". A figure read off a process that disagrees with itself by more than the moves "
          + "the figure is used to argue about is not a measurement. Fix the judging and re-run it. A "
          + "stated reason covers the absence of a second pass, not a failed one."));
    }

    private static string RejudgeFailureDetail(RejudgeOutcome outcome) =>
        outcome.Compared == 0
            ? "nothing in the sample could be compared"
            : outcome.Unjudged.Count > 0
                ? $"{outcome.Unjudged.Count} of {outcome.SampleSize} sampled findings were never "
                + "answered by the second pass"
                : string.Create(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"the two passes disagreed on {outcome.DisagreementRate:P1} of what they compared");

    // ── How the tool was configured ──────────────────────────────────────────────────────────
    //
    // ★★ REQUIRED ON THE PUBLICATION TOO, not only on the submission. #23-1 says deviations publish
    // "alongside the number", and the publication IS the number — a declaration that reaches only the
    // register leaves the figure a reader quotes with nothing attached to it. Found by submitting from
    // Watchdog and seeing the declaration derived, sent, and silently ignored.
    private static void CheckConfiguration(RunConfiguration? configuration, List<ContractBreach> breaches)
    {
        if (configuration is null)
        {
            breaches.Add(new ContractBreach("configuration",
                "the published number must carry the configuration it was measured under: the ruleset, "
              + "anything disabled or altered from the shipping default, and whether that configuration is "
              + "what customers get. Every other requirement here constrains the run; this one constrains "
              + "the tool, and without it the figure describes a setup nobody can identify."));

            return;
        }

        if (string.IsNullOrWhiteSpace(configuration.RulesetId))
        {
            breaches.Add(new ContractBreach("configuration.rulesetId",
                "the configuration must name its ruleset or profile."));
        }

        var disabled = configuration.RulesDisabled ?? [];
        var altered = configuration.ThresholdsAltered ?? [];

        if (configuration.IsProductDefault && (disabled.Count > 0 || altered.Count > 0))
        {
            breaches.Add(new ContractBreach("configuration.isProductDefault",
                "this cannot be the product default while also listing changes to it. Either it is what "
              + "customers get, or it diverges and says how."));
        }

        if (!configuration.IsProductDefault
            && string.IsNullOrWhiteSpace(configuration.DivergenceExplanation))
        {
            breaches.Add(new ContractBreach("configuration.divergenceExplanation",
                "a configuration declared as NOT the product default must say how it differs. The "
              + "explanation publishes with the number."));
        }
    }

    // ── The ceiling that voids the run ──────────────────────────────────────────────────────
    private static void CheckExclusionCeiling(int adjudicated, int excluded, List<ContractBreach> breaches)
    {
        if (VoidOnExclusions(adjudicated, excluded))
        {
            var rate = ExclusionRate(adjudicated, excluded)!.Value;

            // ★★ INVARIANT, not the box culture. This host runs da-DK and rendered "16,7 %" into a refusal
            // that a participant reads and quotes — a published figure with a comma decimal separator is a
            // figure somebody will mis-parse, and the message is part of the standard's public surface.
            var rateText = rate.ToString("P1", CultureInfo.InvariantCulture);
            var ceilingText = MaxExclusionRate.ToString("P0", CultureInfo.InvariantCulture);
            breaches.Add(new ContractBreach("excluded",
                $"VOID: {rateText} of judged findings were excluded, above the {ceilingText} ceiling. "
              + "This is not a verdict on the tool and not a pass with a caveat — it is an instrument unfit "
              + "to have been run. Exclusions are not randomly distributed: they concentrate where the "
              + "evidence is thin, which is where judging is worst, so the run is flattered by exactly the "
              + "findings it dropped. Fix the evidence the raters were shown and re-judge."));
        }
    }
}
