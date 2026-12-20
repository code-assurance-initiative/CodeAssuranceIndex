using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cai.Web.Noise;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// The recency declaration: which judged findings fell on code the tool was developed against.
/// </summary>
/// <remarks>
/// <para>★★ THE MOST INTERESTING FIGURE THE STANDARD PRODUCES, and one no vendor would publish about itself
/// unprompted. Every other number here can be improved by building a better tool; this one can only be
/// improved by building a tool that generalises. It was in the specification from the first draft and
/// implemented nowhere — so every published rate was silent on whether it described the instrument or the
/// vendor's familiarity with the sample.</para>
///
/// <para>★ "Has this tool seen this code before?" is a property of the TOOL, so it cannot be derived from the
/// draw. It is declared by the vendor and published by CAI, which is what makes it costly to get wrong.</para>
/// </remarks>
public sealed class RecencyStrataApiTests(RegistryUnconfiguredFixture fx)
    : IClassFixture<RegistryUnconfiguredFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<(HttpStatusCode Status, JsonElement Body)> PublishAsync(object payload)
    {
        using var client = fx.Client();
        var response = await client.PostAsJsonAsync("/api/noise/publication", payload, Ct);
        var text = await response.Content.ReadAsStringAsync(Ct);
        return (response.StatusCode, JsonDocument.Parse(text).RootElement.Clone());
    }

    private static Dictionary<string, object?> Complete() => new()
    {
        // ★ The period the number measures — required since #23-2, so the rate can be tied to the
        // method version that governed it.
        ["period"] = "2027-09",
        ["reported"] = 2000,
        ["adjudicated"] = 1900,
        ["excluded"] = 60,
        ["unrated"] = 40,
        ["validAndActionable"] = 900,
        ["validNotActionable"] = 560,
        ["noise"] = 440,
        ["repositories"] = PublicationFixture.Repositories(2000),
        ["clusterTallies"] = PublicationFixture.Tallies(1900, 440),
        ["recallEstimate"] = 0.62,
        ["recallMethod"] = "pooled-union",
        ["claimClasses"] = new object[] { new { claimClass = "pointwise", judged = 1900, noise = 440 } },
        ["toolVersion"] = "watchdog-engine 2026.08.3",
        ["holdoutSeed"] = "cai-2026-08-a1b2c3",
        ["modelSet"] = "judge-a@2026-07",
        ["gitMiningVerified"] = true,
        ["configuration"] = new { rulesetId = "watchdog-default-2026.08", isProductDefault = true },
        ["fixRateUnavailable"] = "fixture",
        ["rejudgeUnavailable"] = "fixture: no second pass in this test — the re-judge has its own tests",
    };

    [Fact]
    public async Task STAR_The_Strata_Publish_As_Counts_And_No_Share()
    {
        // ★★ The declaration publishes per stratum as judged and noise counts. A share per stratum moves with the
        // code in it, as any share of findings does, so none publishes.
        var run = Complete();
        run["recencyStrata"] = new object[]
        {
            new { stratum = "never-trained", judged = 500, noise = 120 },          // 24 %
            new { stratum = "trained-one-cycle-ago", judged = 900, noise = 110 },  // 12.2 %
            new { stratum = "trained-two-plus-cycles-ago", judged = 500, noise = 60 }, // 12 %
        };

        var (status, body) = await PublishAsync(run);

        Assert.Equal(HttpStatusCode.OK, status);
        var recency = body.GetProperty("recency");
        Assert.True(recency.GetProperty("declared").GetBoolean());
        Assert.True(recency.GetProperty("hasPristineSlice").GetBoolean());

        var strata = recency.GetProperty("strata").EnumerateArray().ToList();
        Assert.Equal(120, strata.Single(t => t.GetProperty("stratum").GetString() == "never-trained")
            .GetProperty("noise").GetInt32());
        Assert.All(strata, t => Assert.False(t.TryGetProperty("noiseRate", out _)));
        Assert.False(recency.TryGetProperty("overfittingGapPoints", out _));
    }

    [Fact]
    public async Task STAR_No_Pristine_Slice_Says_So_Rather_Than_Reading_As_No_Overfitting()
    {
        // ★★ A missing gap and a gap of zero are OPPOSITE claims, and they look identical when one of them is
        // a blank. Without a never-trained endpoint the decay curve measures nothing, and "one cycle of
        // cooling off is enough" stays an assertion rather than a result.
        var run = Complete();
        run["recencyStrata"] = new object[]
        {
            new { stratum = "trained-one-cycle-ago", judged = 1400, noise = 300 },
            new { stratum = "trained-two-plus-cycles-ago", judged = 500, noise = 140 },
        };

        var (status, body) = await PublishAsync(run);

        Assert.Equal(HttpStatusCode.OK, status);
        var recency = body.GetProperty("recency");
        Assert.True(recency.GetProperty("declared").GetBoolean());
        Assert.False(recency.GetProperty("hasPristineSlice").GetBoolean());
        Assert.Contains("pristine slice", recency.GetProperty("note").GetString()!, StringComparison.Ordinal);
    }

    [Fact]
    public async Task STAR_Declaring_Nothing_Is_Reported_As_Saying_Nothing()
    {
        // ★ Not a refusal — a first period can legitimately have no strata yet — but the silence is named, so
        // a reader is not left to assume the rate was checked for overfitting when it was not.
        var (status, body) = await PublishAsync(Complete());

        Assert.Equal(HttpStatusCode.OK, status);
        var recency = body.GetProperty("recency");
        Assert.False(recency.GetProperty("declared").GetBoolean());
        Assert.Contains("says nothing", recency.GetProperty("note").GetString()!, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_Unrecognised_Stratum_Is_Refused_Rather_Than_Folded()
    {
        var run = Complete();
        run["recencyStrata"] = new object[] { new { stratum = "sort-of-trained", judged = 10, noise = 1 } };

        var (status, body) = await PublishAsync(run);

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Contains("sort-of-trained", body.GetProperty("error").GetString()!, StringComparison.Ordinal);
    }
}
