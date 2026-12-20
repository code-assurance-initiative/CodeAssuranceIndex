namespace Cai.Web.Noise;

/// <summary>One repository's judged findings, as the run tallies them.</summary>
/// <param name="ClusterId">The repository.</param>
/// <param name="Judged">Findings the judging concluded on in this repository.</param>
/// <param name="Noise">Of those, how many were noise.</param>
/// <param name="ClaimClass">Optional. ★ A repository may arrive as one row per claim class; it is still one
/// repository.</param>
internal sealed record ClusterTally(string ClusterId, int Judged, int Noise, string? ClaimClass = null);

/// <summary>One repository of a published run, as the false-alarm figure needs it.</summary>
/// <param name="RepoId">The repository, as the holdout names it.</param>
/// <param name="Lines">Its production lines (spec/production-code.md, "Production lines").</param>
/// <param name="Reported">Every finding the tool reported on it.</param>
/// <param name="Judged">Of those, how many the judging reached a verdict on.</param>
/// <param name="Noise">Of the judged, how many were judged noise.</param>
internal sealed record RepositoryUnit(string RepoId, long Lines, int Reported, int Judged, int Noise);

/// <summary>False alarms per 1,000 lines, with its interval and how it was drawn.</summary>
/// <param name="EstimatedFalseAlarms">
/// The false alarms in everything reported: each stratum's reported findings times its judged-noise share.
/// </param>
/// <param name="Lines">The production lines of every repository in the run.</param>
/// <param name="Per1000Lines">The figure. Null when no line was counted or nothing was judged.</param>
/// <param name="IntervalLow">The 2.5th percentile of the repository bootstrap. Null below two repositories.</param>
/// <param name="IntervalHigh">The 97.5th percentile.</param>
/// <param name="Repositories">How many repositories the figure rests on.</param>
internal sealed record FalseAlarmFigure(
    double? EstimatedFalseAlarms,
    long Lines,
    double? Per1000Lines,
    double? IntervalLow,
    double? IntervalHigh,
    int Repositories);

/// <summary>The figure with each repository left out in turn, and the one that moves it most.</summary>
internal sealed record LeaveOneOut(double? Low, double? High, string? MostInfluentialRepository);

/// <summary>
/// The published figure: false alarms per 1,000 production lines, from the judged sample of a run.
/// </summary>
/// <remarks>
/// <para>A share of findings answers "a share of what?" with the code: a codebase with no real problems makes every
/// finding noise, and a tool that reports less looks cleaner. False alarms per 1,000 lines belong to the detector: how
/// often it says something untrue, per amount of code it read. Published beside recall, which makes silence visible.</para>
///
/// <para>The estimate applies each stratum's judged-noise share to every finding reported in that stratum, so a run
/// that judged a sample is not counted as if the unjudged findings were all correct. A stratum is one period; within a
/// period every repository is one cluster.</para>
///
/// <para>The interval resamples repositories, because findings cluster by repository: one repository with an unusual
/// convention contributes many correlated false alarms, and an interval that treats them as independent is too
/// narrow. The seed and the number of replicates are fixed and published, so anyone can recompute it.</para>
/// </remarks>
internal static class FalseAlarmsPerThousandLines
{
    /// <summary>Bootstrap replicates.</summary>
    public const int Replicates = 2000;

    /// <summary>The bootstrap's seed, fixed and published so the interval reproduces.</summary>
    public const int Seed = 31;

    /// <summary>The interval's name on the wire.</summary>
    public const string IntervalMethod = "repository-bootstrap-95";

    /// <summary>The figure over one or more strata (periods), each a list of repositories.</summary>
    public static FalseAlarmFigure Compute(IReadOnlyList<IReadOnlyList<RepositoryUnit>> strata)
    {
        ArgumentNullException.ThrowIfNull(strata);

        var lines = strata.Sum(s => s.Sum(u => u.Lines));
        var estimate = Estimate(strata, fallbackShares: null);
        var repositories = strata.Sum(s => s.Count);
        var per1000 = Per1000(estimate, lines);

        if (per1000 is null || strata.All(s => s.Count < 2))
        {
            // One repository is not a sample: any interval drawn from it is a fact about that repository.
            return new FalseAlarmFigure(estimate, lines, per1000, null, null, repositories);
        }

        var shares = strata.Select(Share).ToList();
        var random = new Random(Seed);
        var draws = new double[Replicates];
        for (var r = 0; r < Replicates; r++)
        {
            var resampled = strata
                .Select(s => (IReadOnlyList<RepositoryUnit>)[.. Enumerable.Range(0, s.Count).Select(_ => s[random.Next(s.Count)])])
                .ToList();
            draws[r] = Per1000(Estimate(resampled, shares), resampled.Sum(s => s.Sum(u => u.Lines))) ?? 0;
        }

        Array.Sort(draws);
        return new FalseAlarmFigure(
            estimate, lines, per1000, Percentile(draws, 0.025), Percentile(draws, 0.975), repositories);
    }

    /// <summary>The figure over one period's repositories.</summary>
    public static FalseAlarmFigure Compute(IReadOnlyList<RepositoryUnit> repositories) => Compute([repositories]);

    /// <summary>
    /// The figure with each repository removed in turn: the lowest, the highest, and the repository whose removal moves
    /// it furthest. Null below two repositories.
    /// </summary>
    /// <remarks>Named, because "the range is wide" without saying which repository did it is a fact nobody can act on.
    /// Dropping the repository is never the remedy: removing one for having an extreme figure is selecting on the
    /// outcome.</remarks>
    public static LeaveOneOut LeaveOneOutRange(IReadOnlyList<RepositoryUnit> repositories)
    {
        ArgumentNullException.ThrowIfNull(repositories);
        var whole = Compute(repositories).Per1000Lines;
        if (repositories.Count < 2 || whole is null)
        {
            return new LeaveOneOut(null, null, null);
        }

        var share = Share(repositories);
        var without = repositories
            .Select((u, i) =>
            {
                IReadOnlyList<RepositoryUnit> rest = [.. repositories.Where((_, j) => j != i)];
                return (u.RepoId, Figure: Per1000(Estimate([rest], [share]), rest.Sum(x => x.Lines)));
            })
            .Where(x => x.Figure is not null)
            .ToList();

        if (without.Count == 0)
        {
            return new LeaveOneOut(null, null, null);
        }

        return new LeaveOneOut(
            without.Min(x => x.Figure),
            without.Max(x => x.Figure),
            without.OrderByDescending(x => Math.Abs(x.Figure!.Value - whole.Value))
                .ThenBy(x => x.RepoId, StringComparer.Ordinal)
                .First().RepoId);
    }

    /// <summary>Findings reported per 1,000 lines: what a reader of the code would have to read. Context, not a figure
    /// about the detector.</summary>
    public static double? FindingsPer1000Lines(int reported, long lines) =>
        lines > 0 ? reported * 1000d / lines : null;

    private static double? Per1000(double? falseAlarms, long lines) =>
        falseAlarms is { } fa && lines > 0 ? fa * 1000d / lines : null;

    private static double? Estimate(
        IReadOnlyList<IReadOnlyList<RepositoryUnit>> strata, IReadOnlyList<double?>? fallbackShares)
    {
        double total = 0;
        for (var i = 0; i < strata.Count; i++)
        {
            // A replicate that drew no judged finding in a stratum uses that stratum's full-sample share.
            var share = Share(strata[i]) ?? fallbackShares?[i];
            if (share is null)
            {
                return null;
            }

            total += strata[i].Sum(u => u.Reported) * share.Value;
        }

        return total;
    }

    private static double? Share(IReadOnlyList<RepositoryUnit> stratum)
    {
        var judged = stratum.Sum(u => u.Judged);
        return judged > 0 ? (double)stratum.Sum(u => u.Noise) / judged : null;
    }

    private static double Percentile(double[] sorted, double p)
    {
        var position = p * (sorted.Length - 1);
        var lower = (int)Math.Floor(position);
        var upper = (int)Math.Ceiling(position);
        return sorted[lower] + ((sorted[upper] - sorted[lower]) * (position - lower));
    }
}
