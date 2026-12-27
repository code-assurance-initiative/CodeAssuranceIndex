using System.Text.Json;
using System.Text.RegularExpressions;
using Cai.Delivery;
using Cai.Pages;
using Cai.Scoring;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// What a survey page says about one project, in the order the evidence earns it: the number and where it stands, what it is made of, each
/// area, how it moved, the others, and last who measured it.
/// </summary>
/// <remarks>
/// ★ The owner approved this page on 27 December 2026, in place of the one ported from the first producer. That one drew its figures with
/// scripts and said two hundred words of its own, the same on every page; search engines listed almost none of them.
/// </remarks>
public sealed class SurveyPageShapeTests
{
    private static readonly RubricCatalog Rules = new()
    {
        RubricVersion = "rubric-2026.12.1",
        Dimensions =
        [
            new() { Id = "D1", Name = "Complexity", Lens = "codeHealth", Category = "code-quality", WhatItMeasures = "How tangled the control flow is (by branches (nested ones count more)). Lower is better." },
            new() { Id = "D4", Name = "Nullable types", Lens = "codeHealth", Category = "code-quality", WhatItMeasures = "Whether C# nullable reference types are on." },
            new() { Id = "D5", Name = "Project cohesion", Lens = "architecture", Category = "architecture", WhatItMeasures = "Whether each project is one thing — not a grab-bag." },
            new() { Id = "D7", Name = "Read by a model", Lens = "maturity", WhatItMeasures = "An opinion.", Advisory = true },
            new() { Id = "M2", Name = "Architecture documentation", Lens = "maturity", WhatItMeasures = "Whether key decisions are written down." },
            new() { Id = "D13", Name = "Secure coding", Lens = "productionReadiness", Category = "security", WhatItMeasures = "Injection and the like." },
            new() { Id = "D28", Name = "Secrets (history)", Lens = "securityCompliance", Category = "security-compliance", WhatItMeasures = "Whether any secrets were committed." },
        ],
    };

    private static readonly DateTimeOffset Now = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);

    private static DeliveryPayload Delivery(
        string repository = "acme/checkout-api", double cai = 60, string at = "2026-12-01T10:00:00Z", string language = "python", string band = "Adequate",
        string note = "", IReadOnlyList<DeliveryCategory>? parts = null, DeliveryLens? architecture = null, string rules = "rubric-2026.12.1") => new()
        {
            DeliveryId = $"cd_{repository}_{at}",
            IssuedAt = at,
            RubricVersion = rules,
            Subject = new DeliverySubject { Repository = repository, Host = "github.com", Commit = "3f9a1c2", Languages = new SubjectLanguages { Primary = language } },
            Producer = new DeliveryProducer { Name = "cca.canine.dev", Scanner = "cca" },
            Measurement = new DeliveryMeasurement { ScannedAt = at, ProductionLoc = 5266 },
            Verdict = new DeliveryVerdict
            {
                Cai = cai, Band = band, CoherenceNote = note, Categories = parts ?? [],
                Lenses =
                [
                    new DeliveryLens { Lens = "codeHealth", Score = 90, Band = "Exemplary", Weight = 0.1, Contribution = 9 },
                    architecture ?? new DeliveryLens { Lens = "architecture", Score = 80, Band = "Strong", Weight = 0.2, Contribution = 16 },
                    new DeliveryLens { Lens = "maturity", Score = 50, Band = "Adequate", Weight = 0.7, Contribution = cai - 25 },
                ],
            },
            Evidence = new EvidenceBundle
            {
                ProductionLoc = 5266,
                Dimensions =
                [
                    new DimensionScore("D1", "code-quality", 9, 1), new DimensionScore("D4", "code-quality", 10, 1), new DimensionScore("D5", "architecture", 2, 1),
                    new DimensionScore("D13", "security", 0, 1), new DimensionScore("D28", "security-compliance", 0, 1),
                ],
                MetaDimensions = [new MetaDimensionScore("M2", "maturity", 0), new MetaDimensionScore("D7", "maturity", 1), new MetaDimensionScore("M99", "maturity", 1)],
            },
        };

    private static List<SurveyRecord> Crowd() => [.. Enumerable.Range(0, 40).Select(i => SurveyRecord.From([Delivery($"crowd/p{i}", 30 + i)]))];

    private static SurveyPage Page(params DeliveryPayload[] deliveries) =>
        SurveyPageBuilder.Build(SurveyRecord.From(deliveries), ProducerListing.Published, SurveyPeers.Of(Crowd(), Now), Rules)!;

    /// <summary>The words and figures of a page in reading order, a figure as its tag.</summary>
    private static List<string> Reading(SurveyPage page)
    {
        var found = new List<string>();
        PageShape.Walk(JsonSerializer.SerializeToElement(page.Node), node =>
        {
            if (!node.TryGetProperty("type", out var type))
            {
                return;
            }

            switch (type.GetString())
            {
                case "heading": found.Add(node.GetProperty("text").GetString()!); break;
                case "richtext": found.Add(Regex.Replace(node.GetProperty("html").GetString()!, "<[^>]+>", "")); break;
                case "widget": found.Add(node.GetProperty("tag").GetString()!); break;
            }
        });
        return found;
    }

    private static JsonElement Figure(SurveyPage page, string tag)
    {
        JsonElement? found = null;
        PageShape.Walk(JsonSerializer.SerializeToElement(page.Node), node =>
        {
            if (node.TryGetProperty("tag", out var actual) && actual.GetString() == tag)
            {
                found = JsonSerializer.Deserialize<JsonElement>(node.GetProperty("props").GetProperty("data").GetString()!);
            }
        });
        Assert.NotNull(found);
        return found.Value;
    }

    [Fact]
    public void The_page_reads_from_the_number_to_who_took_it()
    {
        var page = Page(Delivery(cai: 50.4, at: "2026-11-01T10:00:00Z"), Delivery(cai: 60));

        Assert.Equal("acme/checkout-api: code quality score 60.0 (Adequate)", page.Title);
        Assert.Equal("surveys/github/acme/checkout-api", page.Path);
        Assert.Equal(
            "acme/checkout-api scores 60.0 of 100 on the Code Assurance Index: Adequate, higher than 75% of 41 Python projects. Maturity costs it the most points. See every area and check.",
            page.MetaDescription);
        Assert.Equal(
            [
                "Surveys / Python", "acme/checkout-api",
                "acme/checkout-api scores 60.0 out of 100 on the Code Assurance Index: Adequate. That is higher than 75% of the 41 Python projects measured here.",
                "cai-figure-scale", "cai-figure-facts",
                "Where the missing 40.0 points went",
                "Maturity costs 35.0 of them. The weakest area counts the most in the score, so one weak area cannot hide behind the strong ones.",
                "cai-figure-bars", "The checks that pulled it down", "cai-figure-checks",
                "Area by area",
                "The bar is acme/checkout-api. The mark is the middle of the Python projects measured here. Open an area to see the checks in it.",
                "cai-figure-areas",
            ],
            Reading(page).Take(13));
        Assert.Equal(
            ["Over time", "Both published measurements.", "cai-figure-history", "Among 41 Python projects",
                "Half of them score between 40 and 59. The middle one scores 50. The others as they stood on 21 December 2026.", "cai-figure-place", "All Python projects", "About this measurement"],
            Reading(page).SkipWhile(r => r != "Over time").Take(8));
        Assert.Equal("cai-link-cards", Reading(page)[^1]);
    }

    /// <summary>★★ RULED BY THE OWNER, 2026-09-22: PUBLISH ALWAYS, SHOW THE LATEST, not the best there has been, and say which it is.</summary>
    [Fact]
    public void The_number_is_the_latest_and_not_the_best()
    {
        var page = Page(Delivery(cai: 72.4, at: "2026-10-01T10:00:00Z"), Delivery(cai: 61));

        Assert.Equal(61, Figure(page, "cai-figure-scale").GetProperty("score").GetDouble());
        Assert.Contains("most recent published measurement, taken on 1 December 2026", string.Join('\n', Reading(page)), StringComparison.Ordinal);
        Assert.Equal(["2026-10-01", "2026-12-01"], Figure(page, "cai-figure-history").EnumerateArray().Select(p => p.GetProperty("date").GetString()));
    }

    /// <summary>★★ NOT ONE FIGURE IS GIVEN SOMEWHERE TO FETCH FROM: a widget that can fetch will, and another project's number came to stand
    /// under a thousand names that way. And none needs a script: each is drawn into the page by the site.</summary>
    [Fact]
    public void Every_figure_is_handed_its_numbers_and_drawn_by_the_site()
    {
        var page = Page(Delivery(cai: 50, at: "2026-11-01T10:00:00Z"), Delivery());

        Assert.DoesNotContain("api-base", JsonSerializer.Serialize(page.Node), StringComparison.OrdinalIgnoreCase);
        Assert.All(Reading(page).Where(r => r.StartsWith("cai-", StringComparison.Ordinal)),
            tag => Assert.True(tag == "cai-link-cards" || tag.StartsWith("cai-figure-", StringComparison.Ordinal), tag));
    }

    /// <summary>★★ These are other people's projects. Which security check is low would tell a stranger where to look before it tells the project.</summary>
    [Fact]
    public void No_security_check_is_named_with_its_score()
    {
        var json = PageText.Json(Page(Delivery(parts:
            [new() { Category = "Security", Lens = "productionReadiness", Score = 0 }, new() { Category = "SecurityCompliance", Lens = "securityCompliance", Score = 0 }],
            note: "Band capped at Weak: the weakest category (0%) reads Critical.", band: "Weak")));

        Assert.DoesNotContain("Secrets", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Secure coding", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Injection", json, StringComparison.Ordinal);
        Assert.Contains("The number alone would read Adequate, but one of its parts is much weaker, and a weak part holds the word down.", json, StringComparison.Ordinal);
    }

    [Fact]
    public void A_check_is_shown_when_it_counted_and_is_about_this_project()
    {
        List<string> Named(string language) => [.. Figure(Page(Delivery(language: language)), "cai-figure-areas").EnumerateArray()
            .SelectMany(a => a.GetProperty("checks").EnumerateArray()).Select(c => c.GetProperty("name").GetString()!)];

        // Not the one only a model read, not the one the rules do not know, and C#'s own only for C#.
        Assert.Equal(["Complexity", "Project cohesion", "Architecture documentation"], Named("python"));
        Assert.Equal(["Complexity", "Nullable types", "Project cohesion", "Architecture documentation"], Named("csharp"));
    }

    [Fact]
    public void The_checks_that_pulled_it_down_start_in_the_area_that_cost_the_most()
    {
        var checks = Figure(Page(Delivery()), "cai-figure-checks").EnumerateArray().ToList();

        Assert.Equal(["Architecture documentation", "Project cohesion"], checks.Select(c => c.GetProperty("name").GetString()));
        Assert.Equal("Whether each project is one thing.", checks[1].GetProperty("note").GetString());
        Assert.Equal("How tangled the control flow is.", SurveyChecks.Plain(Rules.Dimensions[0].WhatItMeasures));
    }

    [Fact]
    public void The_points_the_areas_took_add_up_to_what_is_missing_or_are_not_shown()
    {
        var points = Figure(Page(Delivery(cai: 60)), "cai-figure-bars").EnumerateArray().Select(b => b.GetProperty("value").GetDouble()).ToList();
        Assert.Equal([35, 4, 1], points);
        Assert.Equal(40, points.Sum());

        var broken = Delivery(cai: 60) with { Verdict = Delivery(cai: 60).Verdict with { Cai = 80 } };
        Assert.DoesNotContain(Reading(Page(broken)), r => r.StartsWith("Where the missing", StringComparison.Ordinal));
    }

    [Fact]
    public void A_word_lower_than_its_number_says_why()
    {
        var held = Page(Delivery(
            parts: [new() { Category = "Testing", Lens = "productionReadiness", Score = 0.4 }, new() { Category = "CodeQuality", Lens = "codeHealth", Score = 88 }],
            note: "Band capped at Weak: the weakest category (0%) reads Critical.", band: "Weak",
            architecture: new DeliveryLens { Lens = "architecture", Score = 80, Band = "Adequate", Weight = 0.2, Contribution = 16, CriticalGated = true, CriticalContributors = ["D5"] }));

        Assert.Contains("The number alone would read Adequate, but Tests scored 0 of 100, and a weak part holds the word down.", PageText.Json(held), StringComparison.Ordinal);
        var notes = Figure(held, "cai-figure-areas").EnumerateArray().Select(a => a.GetProperty("note").GetString()!).ToList();
        Assert.Equal("Level with the middle (90). Code quality 88.", notes[0]);
        Assert.Equal("Level with the middle (80). Held at Adequate by Project cohesion, which scored under 4 of 10.", notes[1]);
        Assert.DoesNotContain("The number alone", PageText.Json(Page(Delivery())), StringComparison.Ordinal);
    }

    /// <summary>★ A LENS THE SURVEY DID NOT REACH IS NOT A ZERO: a reader who sees three areas here and five elsewhere is owed the difference.</summary>
    [Fact]
    public void A_lens_the_survey_did_not_reach_is_named_rather_than_scored_zero()
    {
        Assert.Contains(Reading(Page(Delivery())), r => r.Contains("stayed dark", StringComparison.Ordinal));
        Assert.Equal(3, Figure(Page(Delivery()), "cai-figure-areas").GetArrayLength());
    }

    /// <summary>★ A link or a word in bold is markup once and not text, and a name from a repository is text and never markup.</summary>
    [Fact]
    public void Links_are_links_and_names_are_text()
    {
        var html = new List<string>();
        PageShape.Walk(JsonSerializer.SerializeToElement(Page(Delivery(parts: [new() { Category = "<b>x</b>", Lens = "maturity", Score = 0 }], note: "held", band: "Weak")).Node), node =>
        {
            if (node.TryGetProperty("html", out var value))
            {
                html.Add(value.GetString()!);
            }
        });

        Assert.Equal("<p><a href=\"/surveys/\">Surveys</a> / <a href=\"/surveys/lang/python/\">Python</a></p>", html[0]);
        Assert.StartsWith("<p>acme/checkout-api scores <strong>60.0 out of 100</strong>", html[1], StringComparison.Ordinal);
        Assert.Contains("but &lt;b&gt;x&lt;/b&gt; scored 0 of 100", html[1], StringComparison.Ordinal);
        Assert.All(html, h => Assert.DoesNotContain("&amp;lt;", h, StringComparison.Ordinal));
        Assert.All(html, h => Assert.DoesNotContain("&lt;a ", h, StringComparison.Ordinal));
    }

    /// <summary>★ A signed delivery from before December 2026 may carry the producer's own description and changelog. The owner took both out of
    /// the product on 29 November 2026, and the page says what was measured in the standard's own words.</summary>
    [Fact]
    public void The_producers_own_prose_is_not_on_the_page()
    {
        var narrated = Delivery() with { Narration = new DeliveryNarration { SystemOverview = "A payments API.", Changelog = "## New (1)\n\n- Leaked secret: private-key (id_rsa)" } };

        Assert.Equal(PageText.Json(Page(Delivery())), PageText.Json(Page(narrated)));
    }

    [Fact]
    public void One_lens_that_stayed_dark_is_one()
    {
        var all = LensCatalog.All.Where(l => !l.Core).Select(l => new DeliveryLens { Lens = l.Key, Score = 50, Band = "Adequate" }).ToList();
        string Said(int dark) => Reading(Page(Delivery() with { Verdict = Delivery().Verdict with { Lenses = [.. all.Skip(dark)] } })).Single(r => r.Contains("stayed dark", StringComparison.Ordinal));

        Assert.Contains(" lens stayed dark: this codebase's architecture does not call for it.", Said(1), StringComparison.Ordinal);
        Assert.Contains(" lenses stayed dark: this codebase's architecture does not call for them.", Said(2), StringComparison.Ordinal);
    }

    [Fact]
    public void What_cannot_be_said_is_left_out()
    {
        // One measurement, a language too few projects are written in, and rules the registry does not hold.
        var page = SurveyPageBuilder.Build(SurveyRecord.From([Delivery(language: "cobol")]), ProducerListing.Published, SurveyPeers.Of(Crowd(), Now), null)!;

        var reading = Reading(page);
        Assert.DoesNotContain("Over time", reading);
        Assert.DoesNotContain(reading, r => r.StartsWith("Among", StringComparison.Ordinal) || r.Contains("The mark is", StringComparison.Ordinal) || r.Contains("Open an area", StringComparison.Ordinal));
        Assert.DoesNotContain("cai-figure-checks", reading);
        Assert.Contains("cai-figure-scale", reading);
        Assert.Equal("Surveys", reading[0]);
        Assert.Equal(["Measured", "Production code", "Language", "Published so far"], Figure(page, "cai-figure-facts").EnumerateArray().Select(f => f.GetProperty("label").GetString()));
    }
}
