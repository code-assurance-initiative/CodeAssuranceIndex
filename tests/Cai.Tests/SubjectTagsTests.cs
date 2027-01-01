using System.Text.Json;
using System.Text.RegularExpressions;
using Cai.Delivery;
using Cai.Pages;
using Cai.Scoring;
using Cai.Web.Registry;
using Xunit;

namespace Cai.Tests;

/// <summary>A delivery may say what kind of software it measured, in the standard's words (decision 0027, docs/spec/subject-tags.md).</summary>
public sealed class SubjectTagsTests
{
    private static readonly SubjectTags Tags = new()
    {
        Architecture = [new SubjectTag { Value = "vertical-slices", Precision = 0.8, Judged = 45 }],
        Frameworks = [new SubjectTag { Value = "aspnetcore", Precision = 0.95, Judged = 34 }],
        Industry = new SubjectTag { Value = "healthcare-life-sciences", Precision = 0.93, Judged = 15 },
    };

    [Fact]
    public void The_registry_admits_a_package_with_tags() => Assert.Empty(DeliveryPackageSchema.Validate(Document(With(Tags))));

    /// <summary>★★ An absent field never enters the signed form, so every signature already issued keeps verifying.</summary>
    [Fact]
    public void A_package_without_tags_signs_as_it_did_before() =>
        Assert.DoesNotContain("tags", System.Text.Encoding.UTF8.GetString(CanonicalJson.Canonicalize(With(null))), StringComparison.Ordinal);

    [Fact]
    public void The_registry_refuses_a_word_the_standard_does_not_define()
    {
        AssertRefused(Tags with { Architecture = [new SubjectTag { Value = "spaghetti", Precision = 0.9, Judged = 40 }] });
        AssertRefused(Tags with { Industry = new SubjectTag { Value = "vertical-slices", Precision = 0.9, Judged = 40 } });
    }

    /// <summary>Decision 0028: <c>flutter</c> is a framework value, from MINOR 1.5, and the survey page names it.</summary>
    [Fact]
    public void The_registry_admits_flutter_and_the_page_names_it()
    {
        var flutter = Tags with { Frameworks = [new SubjectTag { Value = "flutter", Precision = 0.9, Judged = 10 }] };

        Assert.Empty(DeliveryPackageSchema.Validate(Document(With(flutter))));
        Assert.Contains("Built on: Flutter (90% of 10).", JsonSerializer.Serialize(SurveyPageBuilder.Build(SurveyRecord.From([With(flutter)]))),
            StringComparison.Ordinal);
    }

    /// <summary>Decision 0040: every value a facet of the corpus sheet names is one the schema admits, and the survey page has a name for it.</summary>
    [Fact]
    public void Every_value_the_sheet_names_is_admitted_and_has_its_words()
    {
        foreach (var facet in SubjectTagWords.Facets.Where(f => f.Key != "industry"))
        {
            List<SubjectTag> values = [.. facet.Values.Select(v => new SubjectTag { Value = v, Precision = 0.9, Judged = 12 })];
            var tags = facet.Key switch
            {
                "frameworks" => new SubjectTags { Frameworks = values },
                "platforms" => new SubjectTags { Platforms = values },
                _ => new SubjectTags { Architecture = values },
            };
            Assert.Empty(DeliveryPackageSchema.Validate(Document(With(tags))));
            Assert.All(facet.Values, v => Assert.True(SubjectTagWords.Names.ContainsKey(v) && SubjectTagWords.Labels.ContainsKey(v), v));
        }

        Assert.Equal("1.6", DeliverySchema.Current);
    }

    /// <summary>Flutter is what the code is built on, not where it runs: the platforms do not admit it.</summary>
    [Fact]
    public void Flutter_is_not_a_platform() =>
        AssertRefused(Tags with { Platforms = [new SubjectTag { Value = "flutter", Precision = 0.9, Judged = 10 }] });

    [Fact]
    public void The_registry_refuses_a_value_the_producer_is_wrong_about_too_often_or_has_hardly_checked()
    {
        AssertRefused(Tags with { Industry = new SubjectTag { Value = "education", Precision = 0.74, Judged = 40 } });
        AssertRefused(Tags with { Industry = new SubjectTag { Value = "education", Precision = 1, Judged = 9 } });
    }

    [Fact]
    public void The_registry_refuses_an_empty_list_and_an_empty_block()
    {
        AssertRefused(Tags with { Frameworks = [] });
        AssertRefused(new SubjectTags());
    }

    /// <summary>★ One list of words: the page that defines them, the schema that gates them and the survey page that says them.</summary>
    [Fact]
    public void The_specification_the_schema_and_the_page_hold_the_same_values()
    {
        using var schema = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "schemas", "cai-delivery-1.0.schema.json")));
        var facets = schema.RootElement.GetProperty("$defs").GetProperty("payload").GetProperty("properties").GetProperty("subject")
            .GetProperty("properties").GetProperty("tags").GetProperty("properties");
        var gated = facets.EnumerateObject()
            .Select(f => f.Value.TryGetProperty("items", out var items) ? items : f.Value)
            .SelectMany(t => t.GetProperty("properties").GetProperty("value").GetProperty("enum").EnumerateArray().Select(v => v.GetString()!))
            .Order(StringComparer.Ordinal).ToList();

        var page = File.ReadAllText(Path.Combine(Root(), "docs", "spec", "subject-tags.md")).Split("## 3. Values")[1];
        var defined = Regex.Matches(page, "`([a-z-]+)`").Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal).ToList();

        Assert.Equal(gated, defined);
        Assert.Equal(gated, SubjectTagWords.Names.Keys.Order(StringComparer.Ordinal));
    }

    /// <summary>★ The corpus sheet's facets hold the schema's values facet by facet, and every value has a label.</summary>
    [Fact]
    public void The_corpus_facets_hold_the_schemas_values_facet_by_facet()
    {
        using var schema = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "schemas", "cai-delivery-1.0.schema.json")));
        var facets = schema.RootElement.GetProperty("$defs").GetProperty("payload").GetProperty("properties").GetProperty("subject")
            .GetProperty("properties").GetProperty("tags").GetProperty("properties");

        Assert.Equal(
            facets.EnumerateObject().Select(f => f.Name).Order(StringComparer.Ordinal),
            SubjectTagWords.Facets.Select(f => f.Key).Order(StringComparer.Ordinal));
        foreach (var facet in SubjectTagWords.Facets)
        {
            var node = facets.GetProperty(facet.Key);
            var item = node.TryGetProperty("items", out var items) ? items : node;
            var gated = item.GetProperty("properties").GetProperty("value").GetProperty("enum").EnumerateArray().Select(v => v.GetString()!);
            Assert.Equal(gated.Order(StringComparer.Ordinal), facet.Values.Order(StringComparer.Ordinal));
        }

        Assert.Equal(SubjectTagWords.Names.Keys.Order(StringComparer.Ordinal), SubjectTagWords.Labels.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void The_survey_page_shows_the_tags_and_who_stated_them()
    {
        var page = JsonSerializer.Serialize(SurveyPageBuilder.Build(SurveyRecord.From([With(Tags)])));

        Assert.Contains("What kind of software this is", page, StringComparison.Ordinal);
        Assert.Contains("Architecture: vertical slices (80% of 45). Built on: ASP.NET Core (95% of 34).", page, StringComparison.Ordinal);
        Assert.Contains("Industry: healthcare and life sciences (93% of 15). Stated by producer.example.org", page, StringComparison.Ordinal);
    }

    [Fact]
    public void The_survey_page_says_nothing_about_missing_tags() =>
        Assert.DoesNotContain("What kind of software", JsonSerializer.Serialize(SurveyPageBuilder.Build(SurveyRecord.From([With(null)]))), StringComparison.Ordinal);

    private static void AssertRefused(SubjectTags tags) => Assert.NotEmpty(DeliveryPackageSchema.Validate(Document(With(tags))));

    /// <summary>Genuinely signed, so the gate can only fail on the shape.</summary>
    private static JsonElement Document(DeliveryPayload payload)
    {
        using var signer = new DeliverySigner(DeliveryKeyPair.Generate("cai-ed25519-test"));
        return JsonSerializer.Deserialize<JsonElement>(signer.SignPackage(payload).ToJson());
    }

    private static DeliveryPayload With(SubjectTags? tags) => new()
    {
        DeliveryId = "cd_kind_001",
        IssuedAt = "2026-12-12T10:00:00Z",
        RubricVersion = "rubric-2026.08.15",
        Subject = new DeliverySubject { Repository = "acme/checkout-api", Host = "github.com", Commit = "3f9a1c2", Tags = tags },
        Producer = new DeliveryProducer { Name = "producer.example.org" },
        Measurement = new DeliveryMeasurement { ProductionLoc = 1500, ScannedAt = "2026-12-12T09:00:00Z" },
        Verdict = new DeliveryVerdict { Cai = 72.4, Band = "Strong" },
        Evidence = new EvidenceBundle
        {
            RubricVersion = "rubric-2026.08.15",
            ProductionLoc = 1500,
            Dimensions = [new DimensionScore("D1", "code-quality", 7.5, 0.95)],
        },
    };

    private static string Root()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Cai.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("no Cai.slnx above the test output");
    }
}
