using Cai.Delivery;
using Cai.Pages;
using Xunit;

namespace Cai.Tests;

/// <summary>What a survey is compared with, and that the comparison stands still for a week.</summary>
public sealed class SurveyPeersTests
{
    private static readonly DateTimeOffset Wednesday = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);

    private static DeliveryPayload Delivery(string repository, double cai, string issuedAt = "2026-12-01T10:00:00Z", string language = "python") => new()
    {
        DeliveryId = $"cd_{repository}_{issuedAt}",
        IssuedAt = issuedAt,
        RubricVersion = "rubric-2026.12.1",
        Subject = new DeliverySubject { Repository = repository, Host = "github.com", Commit = issuedAt, Languages = new SubjectLanguages { Primary = language } },
        Producer = new DeliveryProducer { Name = "cca.canine.dev" },
        Measurement = new DeliveryMeasurement { ScannedAt = issuedAt },
        Verdict = new DeliveryVerdict
        {
            Cai = cai, Band = "Adequate",
            Lenses = [new DeliveryLens { Lens = "maturity", Score = cai, Band = "Adequate", Weight = 1, Contribution = cai }],
        },
    };

    private static string Path(string repository) => SurveyAddress.For("github.com", repository)!;

    /// <summary>Thirty projects scoring 10, 12, … 68.</summary>
    private static List<SurveyRecord> Corpus() => [.. Enumerable.Range(0, 30).Select(i => SurveyRecord.From([Delivery($"acme/p{i}", 10 + 2 * i)]))];

    [Theory]
    [InlineData("2026-12-21T00:00:00Z", "2026-12-21")]      // a Monday
    [InlineData("2026-12-23T10:00:00Z", "2026-12-21")]
    [InlineData("2026-12-27T23:59:59Z", "2026-12-21")]      // a Sunday
    [InlineData("2026-12-28T00:00:00Z", "2026-12-28")]
    [InlineData("2027-01-01T00:30:00+01:00", "2026-12-28")]
    public void The_comparison_is_taken_when_the_week_begins(string now, string asOf)
    {
        var peers = SurveyPeers.Of(Corpus(), DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(asOf, peers.AsOf.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void A_project_measured_during_the_week_changes_no_other_page_until_the_next()
    {
        var before = Corpus();
        var after = Corpus();
        after[3] = SurveyRecord.From([.. after[3].Deliveries, Delivery("acme/p3", 95, "2026-12-22T10:00:00Z")]);
        after.Add(SurveyRecord.From([Delivery("acme/new", 50, "2026-12-22T11:00:00Z")]));

        string PageOf(List<SurveyRecord> corpus, DateTimeOffset now) => PageText.Json(
            SurveyPageBuilder.Build(corpus[7], ProducerListing.Published, SurveyPeers.Of(corpus, now), null)!);

        Assert.Equal(PageOf(before, Wednesday), PageOf(after, Wednesday));
        Assert.NotEqual(PageOf(before, Wednesday.AddDays(7)), PageOf(after, Wednesday.AddDays(7)));
    }

    [Fact]
    public void A_place_counts_the_others_and_the_surveys_own_newest_score()
    {
        var corpus = Corpus();
        var field = SurveyPeers.Of(corpus, Wednesday).For(corpus[0].Latest)!;
        var scores = corpus.ToDictionary(r => r.Latest.Subject.Repository, r => r.Latest.Verdict.Cai);

        foreach (var (repository, score) in new[] { ("acme/p0", 10.0), ("acme/p29", 68.0), ("acme/p10", 30.0), ("acme/p10", 41.0), ("acme/p10", 11.0), ("acme/new", 50.0), ("acme/new", 99.9) })
        {
            var others = scores.Where(s => s.Key != repository).Select(s => s.Value).ToList();
            var place = field.PlaceOf(Path(repository), score);

            Assert.Equal((others.Count(s => s < score), others.Count(s => s > score), others.Count), (place.Lower, place.Higher, place.Others));
            Assert.Equal(others.Count + 1, place.Counts.Sum());
            Assert.Equal(others.Count(s => s >= 50 && s < 55) + (score is >= 50 and < 55 ? 1 : 0), place.Counts[10]);
        }
    }

    [Fact]
    public void A_language_with_few_projects_is_compared_with_nothing()
    {
        var corpus = Corpus().Take(SurveyPeers.Fewest - 1).ToList();

        Assert.Null(SurveyPeers.Of(corpus, Wednesday).For(corpus[0].Latest));
        Assert.Null(SurveyPeers.Of(Corpus(), Wednesday).For(Delivery("acme/other", 50, language: "cobol")));
    }

    [Fact]
    public void The_well_known_ones_are_named_best_known_first_and_the_survey_itself_is_not()
    {
        var corpus = Corpus();
        corpus.AddRange(new[] { "psf/requests", "pallets/flask", "django/django" }.Select(r => SurveyRecord.From([Delivery(r, 50)])));
        var order = WellKnownSurveys.InOrder.Where(p => p is "surveys/github/psf/requests" or "surveys/github/pallets/flask" or "surveys/github/django/django").ToList();
        var peers = SurveyPeers.Of(corpus, Wednesday);

        Assert.Equal(order, peers.For(corpus[0].Latest)!.Known.Select(k => k.Path));
        var page = PageText.Json(SurveyPageBuilder.Build(corpus[^1], ProducerListing.Published, peers, null)!);
        Assert.Contains("/surveys/github/pallets/flask/", page, StringComparison.Ordinal);
        Assert.DoesNotContain("/surveys/github/django/django/", page, StringComparison.Ordinal);
    }
}
