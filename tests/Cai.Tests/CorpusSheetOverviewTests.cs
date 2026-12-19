using System.Text.Json;
using System.Text.RegularExpressions;
using Cai.Delivery;
using Cai.Pages;
using Cai.Scoring;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// The corpus sheet as decision 0029 sets it out: an overview first, §3 and §4 as compact boards, §5 by kind of software, and a
/// precision light on every row in place of its count.
/// </summary>
public sealed partial class CorpusSheetOverviewTests
{
    private static readonly DateTimeOffset TakenAt = new(2026, 12, 19, 2, 0, 0, TimeSpan.Zero);

    [Fact]
    public void The_reading_is_dated_above_the_title_and_nothing_else_is_said_there()
    {
        var json = PageText.Json(Sheet(Corpus(industries: 2)));

        var updated = json.IndexOf("Updated 19 December 2026", StringComparison.Ordinal);
        Assert.True(updated >= 0 && updated < json.IndexOf("The state of the corpus", StringComparison.Ordinal));
        Assert.DoesNotContain("Read for security", json, StringComparison.Ordinal);
    }

    /// <summary>★★ The cards carry the headline and nothing else (owner, 19 December 2026); §2's card carries two figures.</summary>
    [Fact]
    public void The_overview_comes_first_with_one_card_per_section_and_only_its_headline()
    {
        var page = Sheet(Corpus(industries: 2), History());

        var cards = Array(Island(page, "cai-overview", null), "cards");
        Assert.Equal(
            ["§1 Population", "§2 Findings", "§3 By language", "§4 By country", "§5 By kind of software", "§6 Series"],
            cards.Select(c => c.GetProperty("label").GetString()));
        Assert.All(cards, c => Assert.StartsWith("#", c.GetProperty("href").GetString(), StringComparison.Ordinal));
        Assert.Equal(
            ["had no readable dependency graph", "have known-vulnerable dependencies", "have no disclosure policy", "median CAI",
                "countries", "classified", "median CAI"],
            cards.SelectMany(c => c.GetProperty("figures").EnumerateArray()).Select(f => f.GetProperty("text").GetString()));
        Assert.Equal(2, cards[1].GetProperty("figures").GetArrayLength());
        Assert.EndsWith("%", cards[4].GetProperty("figures")[0].GetProperty("value").GetString(), StringComparison.Ordinal);

        var widgets = PageShape.Widgets(Parse(page));
        Assert.Equal(0, widgets.IndexOf("cai-overview"));
    }

    /// <summary>★ Classified is taken over the codebases that could have been: whose newest package is MINOR 1.4 or later.</summary>
    [Theory]
    [InlineData("1.3", false)]
    [InlineData("1.4", true)]
    [InlineData("1.5", true)]
    [InlineData("2.0", true)]
    [InlineData("", false)]
    public void Only_a_package_of_1_4_or_later_can_carry_tags(string version, bool can) =>
        Assert.Equal(can, CorpusSheetBuilder.CanCarryTags(version));

    [Fact]
    public void The_overview_carries_the_key_to_the_lights_and_only_there_are_their_words()
    {
        var page = Sheet(Corpus(industries: 2));

        var overview = Island(page, "cai-overview", null);
        Assert.Equal("How sure each figure is:", overview.GetProperty("legend-heading").GetString());
        Assert.Equal(
            ["green", "yellow", "red"],
            Array(overview, "legend").Select(l => l.GetProperty("key").GetString()));
        Assert.StartsWith("Sure:", Array(overview, "legend")[0].GetProperty("text").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public void The_sections_are_numbered_one_to_seven()
    {
        // ★ An island's own JSON escapes "§" once more than the page does.
        var json = PageText.Json(Sheet(Corpus(industries: 2), History())).Replace("\\u00A7", "§", StringComparison.Ordinal);

        var order = new[] { "\"§1 Population", "\"§2 Findings", "\"§3 By language", "\"§4 By country", "\"§5 By kind of software", "\"§6 Series", "\"§7 Elsewhere" }
            .Select(s => json.LastIndexOf(s, StringComparison.Ordinal))
            .ToList();
        Assert.True(order.All(i => i >= 0), string.Join(",", order));
        Assert.Equal(order.Order().ToList(), order);
    }

    /// <summary>★★ The owner removed every "Read it as a table", both full-table folds, and the word "new" from the sheet.</summary>
    [Fact]
    public void The_sheet_says_neither_read_it_as_a_table_nor_new_and_folds_no_table()
    {
        var json = PageText.Json(Sheet(Corpus(industries: 3), History()));

        Assert.DoesNotContain("Read it as a table", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("The full table", json, StringComparison.Ordinal);
        Assert.DoesNotContain("All countries, and", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Too few to read as a group", json, StringComparison.Ordinal);
        Assert.False(NewWord().IsMatch(json), "the sheet says: " + (NewWord().Match(json) is { Success: true } m
            ? json.Substring(Math.Max(0, m.Index - 60), 120)
            : string.Empty));
    }

    [Fact]
    public void Every_row_of_the_language_and_country_boards_carries_a_light_with_its_counts()
    {
        var page = Sheet(Corpus(industries: 2));

        foreach (var kicker in new[] { "§3 By language", "§4 By country" })
        {
            foreach (var row in Board(page, kicker).GetProperty("rows").EnumerateArray())
            {
                var light = row.GetProperty("light");
                Assert.Contains(light.GetProperty("key").GetString(), new[] { "green", "yellow", "red" });
                Assert.Matches("[0-9] codebases", light.GetProperty("tip").GetString()!);
            }
        }
    }

    /// <summary>★ Every language with a page is a row, light and all, in two columns; one under the page gate is no row.</summary>
    [Fact]
    public void Every_language_with_a_page_is_a_row_in_two_columns()
    {
        var page = Sheet(Corpus(industries: 2, rust: 6));

        Assert.Equal("2", Island(page, "cai-cut-board", "§3 By language").GetProperty("columns").GetString());
        var rows = Board(page, "§3 By language").GetProperty("rows").EnumerateArray().ToList();
        // ★ Light first, then median: Rust's median is higher, and it is too few to read, so it comes after C#.
        Assert.Equal(["C#", "Rust"], rows.Select(r => r.GetProperty("label").GetString()));
        Assert.Equal("yellow", rows[0].GetProperty("light").GetProperty("key").GetString());
        Assert.Equal("red", rows[1].GetProperty("light").GetProperty("key").GetString());
        Assert.True(rows[1].GetProperty("median").GetDouble() > rows[0].GetProperty("median").GetDouble());

        Assert.DoesNotContain(
            Board(Sheet(Corpus(industries: 2, rust: 3)), "§3 By language").GetProperty("rows").EnumerateArray(),
            r => r.GetProperty("label").GetString() == "Rust");
    }

    /// <summary>
    /// ★★ Every country with a page, ranked by light and then by median, in two columns as §3; then one row for the codebases whose owner could not be
    /// placed, folded like any row from the same records.
    /// </summary>
    [Fact]
    public void Every_country_is_a_row_ranked_by_light_then_median_and_the_unplaced_close_the_board()
    {
        var page = Sheet(Corpus(industries: 2, countries: 20, unplaced: 7));

        Assert.Equal("2", Island(page, "cai-cut-board", "§4 By country").GetProperty("columns").GetString());
        var rows = Board(page, "§4 By country").GetProperty("rows").EnumerateArray().ToList();
        Assert.Equal(21, rows.Count);
        // ★ Ranked by light first (green, yellow, red), then by median, highest first.
        var order = rows.Take(20)
            .Select(r => (Level: System.Array.IndexOf(["green", "yellow", "red"], r.GetProperty("light").GetProperty("key").GetString()),
                Median: r.GetProperty("median").GetDouble()))
            .ToList();
        Assert.Equal(order.OrderBy(o => o.Level).ThenByDescending(o => o.Median).ToList(), order);

        var unknown = rows[^1];
        Assert.Equal("Unknown", unknown.GetProperty("label").GetString());
        Assert.True(unknown.GetProperty("unplaced").GetBoolean());
        // ★ Its real median and share, from the codebases whose owner could not be placed, like any row.
        Assert.Equal(30.0, unknown.GetProperty("median").GetDouble());
        Assert.True(unknown.TryGetProperty("share", out var share) && share.ValueKind == JsonValueKind.Number);
        Assert.Matches("of [0-9]+\\)", unknown.GetProperty("shareTip").GetString()!);
        Assert.Contains("7 codebases", unknown.GetProperty("light").GetProperty("tip").GetString(), StringComparison.Ordinal);
        Assert.False(unknown.TryGetProperty("href", out _));
    }

    /// <summary>★★ The rows come straight from the data, so a panel grows by itself as more codebases carry tags.</summary>
    [Fact]
    public void A_kind_panel_grows_as_more_codebases_carry_tags()
    {
        var two = Rows(Panel(Sheet(Corpus(industries: 2)), "Industry"));
        var three = Rows(Panel(Sheet(Corpus(industries: 3)), "Industry"));

        Assert.Equal(2, two.Count);
        Assert.Equal(3, three.Count);
    }

    [Fact]
    public void A_kind_row_too_few_to_read_is_faded_and_one_that_can_be_read_is_not()
    {
        var rows = Rows(Panel(Sheet(Corpus(industries: 2, fewIndustry: true)), "Industry"));

        var few = Assert.Single(rows, r => r.GetProperty("label").GetString() == "Insurance");
        Assert.True(few.GetProperty("faded").GetBoolean());
        Assert.Equal("red", few.GetProperty("light").GetProperty("key").GetString());
        Assert.All(rows.Where(r => r.GetProperty("label").GetString() != "Insurance"), r => Assert.False(r.GetProperty("faded").GetBoolean()));
    }

    /// <summary>★ The rows are the data's (decision 0030): a panel names no value nobody carries, and a facet nobody carries is no panel.</summary>
    [Fact]
    public void A_panel_lists_only_the_values_somebody_carries_and_a_facet_nobody_carries_is_no_panel()
    {
        var page = Sheet(Corpus(industries: 2));
        var panels = Array(Island(page, "cai-kind-panels", "§5 By kind of software"), "panels");

        Assert.All(panels, p => Assert.False(p.TryGetProperty("none", out _)));
        Assert.All(panels, p => Assert.NotEmpty(Rows(p)));
        Assert.DoesNotContain(panels, p => p.GetProperty("heading").GetString() == "Architecture");
    }

    [Fact]
    public void The_band_card_has_a_reference_row_and_lists_the_industries_too_few_to_read()
    {
        var island = Island(Sheet(Corpus(industries: 2, fewIndustry: true)), "cai-kind-panels", "§5 By kind of software");
        var bands = JsonDocument.Parse(island.GetProperty("bands").GetString()!).RootElement;

        var rows = bands.GetProperty("rows").EnumerateArray().ToList();
        Assert.Equal("All in this reading", rows[0].GetProperty("label").GetString());
        Assert.True(rows[0].GetProperty("reference").GetBoolean());
        Assert.Equal(3, rows.Count);
        Assert.Equal("Too few to read yet: Insurance.", bands.GetProperty("after").GetString());
    }

    [Fact]
    public void Section_five_says_whose_newest_delivery_its_population_is()
    {
        var island = Island(Sheet(Corpus(industries: 2)), "cai-kind-panels", "§5 By kind of software");

        Assert.Contains("whose newest delivery says what kind of software it is", island.GetProperty("footnote").GetString(), StringComparison.Ordinal);
    }

    /// <summary>★ No tags in the corpus is no §5 — and §6 keeps its number, as a missing §5 Series always did.</summary>
    [Fact]
    public void A_corpus_without_tags_has_no_section_five_and_keeps_the_numbers()
    {
        var json = PageText.Json(Sheet(Corpus(industries: 0), History()));

        Assert.DoesNotContain("cai-kind-panels", json, StringComparison.Ordinal);
        Assert.DoesNotContain("§5 By kind of software", json, StringComparison.Ordinal);
        Assert.Contains("§6 Series", json, StringComparison.Ordinal);
    }

    // ---------------------------------------------------------------- reading the page

    [GeneratedRegex(@"\b[Nn]ew\b")]
    private static partial Regex NewWord();

    private static SurveyPage Sheet(IReadOnlyList<SurveyRecord> records, IReadOnlyList<DatedReading>? history = null) =>
        CorpusSheetBuilder.Build(records, TakenAt, history);

    private static JsonElement Parse(SurveyPage page) =>
        JsonDocument.Parse(JsonSerializer.Serialize(page)).RootElement;

    /// <summary>The props of the one island with this tag and kicker.</summary>
    private static JsonElement Island(SurveyPage page, string tag, string? kicker)
    {
        var found = new List<JsonElement>();
        PageShape.Walk(Parse(page).GetProperty("Node"), n =>
        {
            if (n.TryGetProperty("type", out var t) && t.GetString() == "widget" && n.GetProperty("tag").GetString() == tag
                && (kicker is null
                    ? !n.GetProperty("props").TryGetProperty("kicker", out _)
                    : n.GetProperty("props").TryGetProperty("kicker", out var k) && k.GetString() == kicker))
            {
                found.Add(n.GetProperty("props").Clone());
            }
        });
        return Assert.Single(found);
    }

    private static List<JsonElement> Array(JsonElement props, string name) =>
        [.. JsonDocument.Parse(props.GetProperty(name).GetString()!).RootElement.EnumerateArray()];

    private static JsonElement Board(SurveyPage page, string kicker) =>
        JsonDocument.Parse(Island(page, "cai-cut-board", kicker).GetProperty("board").GetString()!).RootElement;

    private static JsonElement Panel(SurveyPage page, string heading) =>
        Assert.Single(
            Array(Island(page, "cai-kind-panels", "§5 By kind of software"), "panels"),
            p => p.GetProperty("heading").GetString() == heading);

    private static List<JsonElement> Rows(JsonElement panel) => [.. panel.GetProperty("rows").EnumerateArray()];

    // ---------------------------------------------------------------- the corpus

    private static int _ordinal;

    private static readonly string[] Industries = ["education", "finance-banking", "public-sector"];

    /// <summary>
    /// 120 C# codebases (read), 3 Rust (too few), spread over <paramref name="countries"/> countries; every C# codebase carries an
    /// industry, spread over <paramref name="industries"/> values (40 or more each), and with <paramref name="fewIndustry"/> five more
    /// carry insurance, too few to read.
    /// </summary>
    private static List<SurveyRecord> Corpus(int industries, int countries = 3, bool fewIndustry = false, int rust = 3, int unplaced = 0)
    {
        var records = new List<SurveyRecord>();
        for (var i = 0; i < 120; i++)
        {
            var industry = industries > 0 ? Industries[i % industries] : null;
            records.Add(Codebase("csharp", 40 + (i % 30), $"Country {1 + (i % countries)}", industry));
        }

        for (var i = 0; i < rust; i++)
        {
            records.Add(Codebase("rust", 75, "Country 1", null));
        }

        for (var i = 0; i < unplaced; i++)
        {
            records.Add(Codebase("csharp", 30, null, null));
        }

        if (fewIndustry)
        {
            for (var i = 0; i < 5; i++)
            {
                records.Add(Codebase("csharp", 50, "Country 1", "insurance"));
            }
        }

        // ★ Every country needs ten codebases for a page of its own; the extra ones land in the smallest.
        for (var c = 1; c <= countries; c++)
        {
            var have = records.Count(r => r.Latest.Subject.Origin?.Country == $"Country {c}");
            for (var i = have; i < CorpusCuts.MinimumCountryCodebases + c; i++)
            {
                records.Add(Codebase("csharp", 50, $"Country {c}", null));
            }
        }

        return records;
    }

    private static SurveyRecord Codebase(string language, double cai, string? country, string? industry)
    {
        var ordinal = Interlocked.Increment(ref _ordinal);
        return SurveyRecord.From([new DeliveryPayload
        {
            DeliveryId = $"cd_overview_{ordinal}",
            IssuedAt = "2026-12-18T10:00:00Z",
            RubricVersion = "rubric-2026.08.15",
            Subject = new DeliverySubject
            {
                Repository = $"acme/overview-{ordinal}",
                Host = "github.com",
                Languages = new SubjectLanguages { Primary = language },
                Origin = country is null
                    ? new SubjectOrigin { Declared = false, UnresolvedReason = "blank" }
                    : new SubjectOrigin { Country = country, Declared = true, ResolvedBy = "countryName" },
                Tags = industry is null ? null : CorpusKindsTests.Industry(industry),
            },
            Producer = new DeliveryProducer { Name = "producer.example.org" },
            Verdict = new DeliveryVerdict { Cai = cai, Band = cai >= 60 ? "Strong" : "Adequate" },
            Evidence = new EvidenceBundle
            {
                RubricVersion = "rubric-2026.08.15",
                ProductionLoc = 1000,
                SecurityReading = new SecurityReading
                {
                    VulnMeasurable = true,
                    VulnAffected = ordinal % 3 == 0,
                    DisclosureMeasured = true,
                },
            },
        }]);
    }

    private static List<DatedReading> History() =>
    [
        new(new DateTimeOffset(2026, 11, 1, 2, 0, 0, TimeSpan.Zero), 50, 52.0),
        new(new DateTimeOffset(2026, 12, 1, 2, 0, 0, TimeSpan.Zero), 60, 53.0),
    ];
}
