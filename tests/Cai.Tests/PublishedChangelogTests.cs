using Cai.Delivery;
using Cai.Pages;
using Xunit;

namespace Cai.Tests;

/// <summary>★★ These are other people's projects: a page never lists what was found in which file.</summary>
public sealed class PublishedChangelogTests
{
    private const string Document = """
        # Changelog

        > **This is the PUBLIC form of this artifact. Findings are listed in full, but the details of SECURITY findings are withheld.**

        ## Score

        - CAI 49.1 → 53.5 (+4.4)

        ## Resolved (3)

        - High secret: WD-SECRET-0005 (azure-pipelines-release.yml)
        - High: security finding (details withheld)

        ### By severity

        - Leaked secret: hardcoded-credential (src/App.config)

        ## New (2)

        - Secret: aws-access-token (deploy/prod.env)
        - Renamed kind of finding (deploy/new.env)

        ## A section nobody has seen before

        - Something (deploy/other.env)

        ## Notable commits

        - fix: Correct the timeout

        ## Removed endpoints (breaking) (1)

        - GET /v1/old
        """;

    [Fact]
    public void The_lists_of_findings_are_left_out_and_the_numbers_stay()
    {
        var published = PublishedChangelog.Of(Document)!;

        foreach (var hidden in new[] { "ecret:", "azure-pipelines", "App.config", ".env", "By severity", "Resolved", "New (", "PUBLIC form", "nobody has seen" })
        {
            Assert.DoesNotContain(hidden, published, StringComparison.Ordinal);
        }

        foreach (var shown in new[] { "CAI 49.1 → 53.5", "fix: Correct the timeout", "GET /v1/old", PublishedChangelog.Withheld })
        {
            Assert.Contains(shown, published, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("# Changelog\r\n\r\n## New (1)\r\n\r\n- Leaked secret: private-key (id_rsa)")]
    [InlineData("- Leaked secret: private-key (id_rsa)")]
    [InlineData("# New (1)\n- Leaked secret: private-key (id_rsa)")]
    [InlineData("## New findings by Score\n- Leaked secret: private-key (id_rsa)")]
    [InlineData("## Scored findings\n- Leaked secret: private-key (id_rsa)")]
    [InlineData(" ")]
    [InlineData(null)]
    public void A_changelog_of_nothing_but_findings_is_no_changelog(string? markdown) => Assert.Null(PublishedChangelog.Of(markdown));

    [Fact]
    public void A_changelog_without_findings_is_published_as_it_was_written()
    {
        const string first = "# Changelog\n\n## Baseline\n\n- First survey — no prior run to compare against. CAI 61.0\n";

        Assert.Equal(first, PublishedChangelog.Of(first));
    }

    [Fact]
    public void The_page_itself_names_none_of_them()
    {
        var json = PageText.Json(SurveyPageBuilder.Build(SurveyRecord.From([new DeliveryPayload
        {
            DeliveryId = "cd_1",
            IssuedAt = "2026-11-26T06:27:21Z",
            RubricVersion = "rubric-2026.11.5",
            Subject = new DeliverySubject { Repository = "acme/api", Host = "github.com", Commit = "3f9a1c2" },
            Producer = new DeliveryProducer { Name = "cca.canine.dev" },
            Verdict = new DeliveryVerdict { Cai = 53.5, Band = "Adequate" },
            Narration = new DeliveryNarration { SystemOverview = "A payments API.", Changelog = Document },
        }]))!);

        Assert.Contains("How this codebase got here", json, StringComparison.Ordinal);
        Assert.Contains("\"text\":\"Score\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("azure-pipelines", json, StringComparison.Ordinal);
        Assert.DoesNotContain(".env", json, StringComparison.Ordinal);
    }
}
