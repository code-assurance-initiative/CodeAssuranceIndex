using Cai.Delivery;
using Cai.Pages;
using Cai.Scoring;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// The corpus read by kind of software (decision 0029): for each value of subject-tags.md §3, the codebases whose newest delivery
/// carries it, their median, middle half and bands.
/// </summary>
public sealed class CorpusKindsTests
{
    [Fact]
    public void The_population_is_the_codebases_whose_newest_delivery_carries_a_tag()
    {
        var kinds = CorpusKinds.From(
        [
            Codebase(50, "Adequate", Industry("education")),
            Codebase(60, "Adequate", Industry("education")),
            Codebase(70, "Strong", null),
            // ★ Tagged once, untagged since: the newest delivery is the reading, so this codebase is not in the population.
            Record("acme/older", (40, "Weak", Industry("education")), (45, "Weak", null)),
        ]);

        Assert.NotNull(kinds.All);
        Assert.Equal(2, kinds.All.Codebases);
        Assert.Equal(55, kinds.All.Median, 3);
        Assert.Equal(2, Stat(kinds, "industry", "education").Codebases);
    }

    [Fact]
    public void A_value_states_its_median_its_middle_half_and_its_bands()
    {
        var kinds = CorpusKinds.From(
        [
            Codebase(40, "Weak", Frameworks("react")),
            Codebase(50, "Adequate", Frameworks("react")),
            Codebase(60, "Adequate", Frameworks("react")),
            Codebase(70, "Strong", Frameworks("react")),
            Codebase(80, "Strong", Frameworks("react")),
        ]);

        var react = Stat(kinds, "frameworks", "react");
        Assert.Equal(5, react.Codebases);
        Assert.Equal(60, react.Median, 3);
        Assert.Equal(50, react.LowerQuartile, 3);
        Assert.Equal(70, react.UpperQuartile, 3);
        Assert.Equal(1, react.Bands["Weak"]);
        Assert.Equal(2, react.Bands["Adequate"]);
        Assert.Equal(2, react.Bands["Strong"]);
        Assert.Equal(0, react.Bands["Critical"]);
    }

    /// <summary>★ A codebase with two frameworks is a carrier of each; the population counts it once.</summary>
    [Fact]
    public void A_codebase_counts_under_every_value_it_carries_and_once_in_the_population()
    {
        var kinds = CorpusKinds.From([Codebase(50, "Adequate", Frameworks("react", "aspnetcore"))]);

        Assert.Equal(1, kinds.All!.Codebases);
        Assert.Equal(1, Stat(kinds, "frameworks", "react").Codebases);
        Assert.Equal(1, Stat(kinds, "frameworks", "aspnetcore").Codebases);
    }

    /// <summary>★ The rows come from the data: a value nobody carries is no row.</summary>
    [Fact]
    public void A_value_nobody_carries_is_no_row()
    {
        var kinds = CorpusKinds.From([Codebase(50, "Adequate", Frameworks("react"))]);

        Assert.DoesNotContain(kinds.Values, v => v.Value == "flutter");
        Assert.Contains(kinds.Values, v => v.Value == "react");
    }

    [Fact]
    public void A_corpus_with_no_tags_has_no_population()
    {
        var kinds = CorpusKinds.From([Codebase(50, "Adequate", null)]);

        Assert.Null(kinds.All);
        Assert.Empty(kinds.Values);
    }

    /// <summary>Decision 0040: the codebases a facet says nothing about are a row of their own, and no row where nobody carries the facet.</summary>
    [Fact]
    public void The_codebases_no_value_is_stated_for_are_counted_per_facet()
    {
        var kinds = CorpusKinds.From(
        [
            Codebase(40, "Weak", Frameworks("react")),
            Codebase(60, "Adequate", Industry("education")),
            Codebase(70, "Strong", Industry("education")),
        ]);

        var frameworks = Assert.Single(kinds.Unstated, v => v.Facet == "frameworks");
        Assert.Equal(2, frameworks.Codebases);
        Assert.Equal(65, frameworks.Median, 3);
        Assert.Equal(1, Assert.Single(kinds.Unstated, v => v.Facet == "industry").Codebases);
        Assert.DoesNotContain(kinds.Unstated, v => v.Facet is "platforms" or "architecture");
    }

    /// <summary>★ A value this build does not know (a newer MINOR's) is left out, never counted under its raw word.</summary>
    [Fact]
    public void An_unknown_value_is_left_out()
    {
        var kinds = CorpusKinds.From([Codebase(50, "Adequate", Frameworks("not-a-value"))]);

        Assert.Null(kinds.All);
        Assert.Empty(kinds.Values);
    }

    // ---------------------------------------------------------------- fixtures

    private static int _ordinal;

    private static KindStat Stat(CorpusKinds kinds, string facet, string value) =>
        Assert.Single(kinds.Values, v => v.Facet == facet && v.Value == value);

    internal static SubjectTags Industry(string value) =>
        new() { Industry = new SubjectTag { Value = value, Precision = 0.9, Judged = 12 } };

    internal static SubjectTags Frameworks(params string[] values) =>
        new() { Frameworks = [.. values.Select(v => new SubjectTag { Value = v, Precision = 0.9, Judged = 12 })] };

    internal static SurveyRecord Codebase(double cai, string band, SubjectTags? tags) =>
        Record($"acme/kind-{Interlocked.Increment(ref _ordinal)}", (cai, band, tags));

    private static SurveyRecord Record(string repository, params (double Cai, string Band, SubjectTags? Tags)[] deliveries) =>
        SurveyRecord.From(deliveries.Select((d, i) => new DeliveryPayload
        {
            DeliveryId = $"cd_kind_{Interlocked.Increment(ref _ordinal)}",
            IssuedAt = $"2026-12-{10 + i:00}T10:00:00Z",
            RubricVersion = "rubric-2026.08.15",
            Subject = new DeliverySubject
            {
                Repository = repository,
                Host = "github.com",
                Commit = $"c{i}",
                Tags = d.Tags,
            },
            Producer = new DeliveryProducer { Name = "producer.example.org" },
            Verdict = new DeliveryVerdict { Cai = d.Cai, Band = d.Band },
            Evidence = new EvidenceBundle { RubricVersion = "rubric-2026.08.15", ProductionLoc = 1000 },
        }));
}
