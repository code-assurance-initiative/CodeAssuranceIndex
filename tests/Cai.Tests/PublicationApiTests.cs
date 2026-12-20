using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Cai.Tests;

/// <summary>The publication surface over HTTP: census, actionability, and false alarms per 1,000 lines.</summary>
public sealed class PublicationApiTests(RegistryUnconfiguredFixture fx) : IClassFixture<RegistryUnconfiguredFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(HttpStatusCode Status, JsonElement Body)> PublishAsync(object payload)
    {
        using var client = fx.Client();
        var response = await client.PostAsJsonAsync("/api/noise/publication", payload, Ct);
        var text = await response.Content.ReadAsStringAsync(Ct);
        return (response.StatusCode, JsonDocument.Parse(text).RootElement.Clone());
    }

    /// <remarks>
    /// ★ Every run here declares why it has no fix-rate anchor. The anchor is REQUIRED with each
    /// publication — see <see cref="FixRateHeadlineApiTests"/> — and these tests are about the census,
    /// the actionability split and the detectable difference, so they declare the absence rather than
    /// carry observations irrelevant to what they check.
    /// </remarks>
    private static object Run(
        // ★★ excluded was 5 of 85 judged = 5.9 %, ABOVE the 5 % ceiling the specification says VOIDS a run —
        // and nothing checked it, so this fixture published happily for as long as it existed. 3 of 83 is
        // 3.6 %. The tests below are about the census and the detectable difference; the exclusion ceiling
        // has its own tests, and a shared fixture that trips it teaches the wrong lesson everywhere.
        int reported = 100, int adjudicated = 80, int excluded = 3, int unrated = 17,
        int validAndActionable = 30, int validNotActionable = 20, int noise = 30) =>
        new
        {
            // ★ Required since #23-2: a rate that does not name its period cannot be checked against the
            // method version that governed it.
            period = "2027-09",
            reported, adjudicated, excluded, unrated, validAndActionable, validNotActionable, noise,
            configuration = new { rulesetId = "watchdog-default-2026.08", isProductDefault = true },
            fixRateUnavailable = "fixture — this test is about the census and the threshold",
            rejudgeUnavailable = "fixture: no second pass in this test — the re-judge has its own tests",

            // ★★ The rest of the contract /api/noise/method publishes. Omitting it does not make a shorter
            // test; it makes a test of a publication the standard refuses. See PublicationContract.
            repositories = PublicationFixture.Repositories(reported),
            clusterTallies = PublicationFixture.Tallies(validAndActionable + validNotActionable + noise, noise),
            recallEstimate = 0.62,
            recallMethod = "pooled-union",
            claimClasses = new object[]
            {
                new { claimClass = "pointwise", judged = validAndActionable + noise, noise },
                new { claimClass = "advisory", judged = validNotActionable, noise = 0 },
            },
            toolVersion = "fixture-tool 1.0",
            holdoutSeed = "fixture-seed",
            modelSet = "fixture-judge@1",
            gitMiningVerified = true,
        };

    /// <summary>
    /// ★★ A census that does not balance is REFUSED, not published with a note. Findings that fall out of
    /// a funnel are exactly the ones a reader would want, and a rate computed on a subset nobody can see
    /// is the easiest dishonest number there is — and the easiest to produce by accident.
    /// </summary>
    [Fact]
    public async Task STAR_a_census_that_does_not_balance_is_refused()
    {
        var (status, body) = await PublishAsync(Run(reported: 100, adjudicated: 60, excluded: 5, unrated: 15));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(20, body.GetProperty("shortfall").GetInt32());
    }

    [Fact]
    public async Task A_balanced_run_publishes()
    {
        var (status, body) = await PublishAsync(Run());

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(0.6, body.GetProperty("actionabilityRate").GetDouble(), 3);
    }

    /// <summary>
    /// ★★ The published figure is false alarms per 1,000 production lines: the judged-noise share applied to every
    /// reported finding, over the lines of every measured repository.
    /// </summary>
    [Fact]
    public async Task STAR_the_figure_is_false_alarms_per_thousand_lines_over_every_reported_finding()
    {
        var (status, body) = await PublishAsync(Run());

        Assert.Equal(HttpStatusCode.OK, status);

        // 30 noise of 80 judged, applied to 100 reported = 37.5 false alarms, over 4.2 M lines.
        Assert.Equal(37.5, body.GetProperty("estimatedFalseAlarms").GetDouble(), 6);
        Assert.Equal(2 * PublicationFixture.LinesEach, body.GetProperty("linesScanned").GetInt64());
        Assert.Equal(37.5 * 1000 / (2 * PublicationFixture.LinesEach),
            body.GetProperty("falseAlarmsPer1000Lines").GetDouble(), 9);
        Assert.Equal(100 * 1000d / (2 * PublicationFixture.LinesEach),
            body.GetProperty("findingsPer1000Lines").GetDouble(), 9);
    }

    /// <summary>★★ No share of findings publishes: not as a field, not under another name.</summary>
    [Fact]
    public async Task STAR_no_noise_share_is_published()
    {
        var (_, body) = await PublishAsync(Run());

        foreach (var gone in new[]
                 {
                     "noiseRate", "noiseRateInterval", "locCovered", "noisePer100kLoc", "validPer100kLoc",
                     "minimumDetectableDifference", "distinguishableFromPrevious", "clusterAverages",
                 })
        {
            Assert.False(body.TryGetProperty(gone, out _), $"{gone} is still published");
        }

        foreach (var c in body.GetProperty("claimClasses").EnumerateArray())
        {
            Assert.False(c.TryGetProperty("noiseRate", out _));
        }

        Assert.False(body.GetProperty("twelveMonth").TryGetProperty("rate", out _));
    }

    /// <summary>★★ The figure carries its interval and says how it was drawn, so anyone can recompute it.</summary>
    [Fact]
    public async Task STAR_the_interval_names_its_method_seed_and_replicates()
    {
        var (_, body) = await PublishAsync(Run());

        var interval = body.GetProperty("falseAlarmsPer1000LinesInterval");
        var figure = body.GetProperty("falseAlarmsPer1000Lines").GetDouble();
        Assert.Equal("repository-bootstrap-95", interval.GetProperty("method").GetString());
        Assert.Equal(2000, interval.GetProperty("replicates").GetInt32());
        Assert.True(interval.GetProperty("seed").GetInt32() > 0);
        Assert.InRange(figure, interval.GetProperty("low").GetDouble(), interval.GetProperty("high").GetDouble());
    }

    /// <summary>★ Every repository's lines and counts publish, so the arithmetic can be replayed.</summary>
    [Fact]
    public async Task Every_repository_publishes_with_its_lines_and_counts()
    {
        var (_, body) = await PublishAsync(Run());

        var repos = body.GetProperty("repositories").EnumerateArray().ToList();
        Assert.Equal(2, repos.Count);
        Assert.All(repos, r => Assert.Equal(PublicationFixture.LinesEach, r.GetProperty("linesScanned").GetInt64()));
        Assert.Equal(100, repos.Sum(r => r.GetProperty("reported").GetInt32()));
        Assert.Equal(30, repos.Sum(r => r.GetProperty("noise").GetInt32()));
        Assert.Contains("comment", body.GetProperty("lineCounting").GetString()!, StringComparison.Ordinal);
    }

    /// <summary>
    /// ★★ There is no combined "unhelpful findings" figure anywhere in the response. Valid-but-not-
    /// actionable is a real cost and a different one from noise; adding them hides which problem the tool
    /// has, and a merged number is the one that would get quoted.
    /// </summary>
    [Fact]
    public async Task STAR_the_response_publishes_no_merged_noise_plus_unactionable_figure()
    {
        var (_, body) = await PublishAsync(Run());

        var raw = body.GetRawText();
        foreach (var forbidden in new[] { "combined", "unhelpful", "totalNoise" })
        {
            Assert.DoesNotContain(forbidden, raw, StringComparison.OrdinalIgnoreCase);
        }
    }
}
