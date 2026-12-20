using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cai.Web.Noise;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// The published result: stored by CAI, served by CAI, and never a bare percentage.
/// </summary>
/// <remarks>
/// <para>★★ THERE WAS NOTHING TO TRANSCLUDE. #23-4 decides that CAI owns the published result and
/// <c>watchdog.canine.dev</c> renders it at request time, never storing a copy — because two copies drifting is
/// this codebase's track record, and on this number a caching bug and a suppression are the same event from
/// outside. But <c>/api/noise/publication</c> was POST-only and computed on the fly, storing nothing: there was
/// no published number to render, so a Watchdog surface could only have restated a figure kennel computed
/// itself, which is the option #23-4 explicitly rejects.</para>
///
/// <para>★★ AND THERE WAS NO INTERVAL, anywhere. #23-4's second constraint is that the number never appears
/// without its interval and its period — "if the surface cannot carry the qualifiers, it does not carry the
/// number". That was unsatisfiable: nothing computed one.</para>
///
/// <para>★ Stored APPEND-ONLY per period. A corrected number is a correction, and a store that overwrote would
/// make the second publication indistinguishable from the first — on the one figure where §01 says being seen
/// to suppress ends the standard.</para>
/// </remarks>
public sealed class PublishedResultApiTests(RegistryUnconfiguredFixture fx)
    : IClassFixture<RegistryUnconfiguredFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Dictionary<string, object?> Publication(string period, int noise = 440) => new()
    {
        ["period"] = period,
        ["reported"] = 2000,
        ["adjudicated"] = 1900,
        ["excluded"] = 60,
        ["unrated"] = 40,
        ["validAndActionable"] = 900,
        ["validNotActionable"] = 1900 - 900 - noise,
        ["noise"] = noise,
        ["repositories"] = PublicationFixture.Repositories(2000),
        ["clusterTallies"] = PublicationFixture.Tallies(1900, noise),
        ["recallEstimate"] = 0.62,
        ["recallMethod"] = "pooled-union",
        ["claimClasses"] = new object[] { new { claimClass = "pointwise", judged = 1900, noise } },
        ["toolVersion"] = "watchdog-engine 2026.08.3",
        ["holdoutSeed"] = "cai-2026-09-9f2b41c7e0a85d36",
        ["modelSet"] = "judge-a@2026-07",
        ["gitMiningVerified"] = true,
        ["configuration"] = new { rulesetId = "watchdog-default-2026.08", isProductDefault = true },
        ["fixRateUnavailable"] = "fixture",
        ["rejudgeUnavailable"] = "fixture: no second pass in this test — the re-judge has its own tests",
    };

    private async Task<JsonElement> PublishAsync(object payload)
    {
        using var client = fx.Client();
        var response = await client.PostAsJsonAsync("/api/noise/publication", payload, Ct);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync(Ct)).RootElement.Clone();
    }

    /// <remarks>★ Each test uses its OWN period: this class is one app over one database and xUnit does not
    /// guarantee ordering, so a shared period would make the tests depend on each other.</remarks>
    private async Task<(HttpStatusCode Status, JsonElement Body)> GetPublishedAsync(string period)
    {
        using var client = fx.Client();
        var response = await client.GetAsync($"/api/noise/published/{period}", Ct);
        var text = await response.Content.ReadAsStringAsync(Ct);
        return (response.StatusCode, JsonDocument.Parse(text).RootElement.Clone());
    }

    // ── The interval ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task STAR_The_Published_Figure_Carries_Its_Interval()
    {
        var body = await PublishAsync(Publication("2027-10"));

        var interval = body.GetProperty("falseAlarmsPer1000LinesInterval");
        var low = interval.GetProperty("low").GetDouble();
        var high = interval.GetProperty("high").GetDouble();
        var figure = body.GetProperty("falseAlarmsPer1000Lines").GetDouble();

        Assert.True(low <= figure && figure <= high, $"{low} <= {figure} <= {high}");
        Assert.Equal("repository-bootstrap-95", interval.GetProperty("method").GetString());
    }

    // ── Stored and served ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task STAR_An_Accepted_Publication_Is_Served_Back_For_Its_Period()
    {
        // ★★ The whole reason this endpoint exists: #23-4 has Watchdog render CAI's number at request time.
        // Without a GET there is nothing to render, and the surface could only restate a figure kennel
        // computed itself — the option #23-4 rejects, because that is the artefact that goes stale.
        await PublishAsync(Publication("2027-11", noise: 440));

        var (status, body) = await GetPublishedAsync("2027-11");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("2027-11", body.GetProperty("period").GetString());
        Assert.Equal(440, body.GetProperty("noise").GetInt32());
        Assert.True(body.GetProperty("falseAlarmsPer1000Lines").GetDouble() > 0);
        Assert.True(body.GetProperty("falseAlarmsPer1000LinesInterval").GetProperty("high").GetDouble() > 0);
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("methodVersion").GetString()));
        Assert.True(body.GetProperty("publishedAt").GetDateTimeOffset() > DateTimeOffset.MinValue);
    }

    [Fact]
    public async Task STAR_A_Period_With_No_Published_Result_404s_With_A_REASON()
    {
        // ★★ Never an empty result. A zero-filled body reads as "we measured that period and found nothing",
        // which is a different and false claim from "nothing has been published for it" — the same discipline
        // the holdout endpoint already applies.
        var (status, body) = await GetPublishedAsync("2027-01");

        Assert.Equal(HttpStatusCode.NotFound, status);
        Assert.Contains("no result has been published",
            body.GetProperty("error").GetString()!, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(JsonValueKind.Array, body.GetProperty("published").ValueKind);
    }

    [Fact]
    public async Task STAR_A_Correction_Is_Visible_AS_A_Correction()
    {
        // ★★ Append-only. Publishing a period twice serves the latest AND says how many earlier ones there
        // were — on the one figure where §01 says that being seen to suppress ends the standard, a store that
        // silently overwrote would make the second publication indistinguishable from the first.
        await PublishAsync(Publication("2026-12", noise: 440));
        await PublishAsync(Publication("2026-12", noise: 300));

        var (status, body) = await GetPublishedAsync("2026-12");

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(300, body.GetProperty("noise").GetInt32());
        Assert.Equal(1, body.GetProperty("supersededCount").GetInt32());
        Assert.Equal(2, body.GetProperty("history").GetArrayLength());
    }

    [Fact]
    public async Task A_Refused_Publication_Is_Not_Stored()
    {
        // ★ Only an accepted result publishes. Storing a refused one would make it fetchable as though it had
        // passed the contract.
        var bad = Publication("2027-02");
        bad.Remove("repositories");
        await PublishAsync(bad);

        var (status, _) = await GetPublishedAsync("2027-02");

        Assert.Equal(HttpStatusCode.NotFound, status);
    }
}
