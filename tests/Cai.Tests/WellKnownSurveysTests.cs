using Cai.Delivery;
using Cai.Pages;
using Xunit;

namespace Cai.Tests;

/// <summary>
/// Which surveys search engines are pointed to. The choice is a list in the repository, so what is tested is that the
/// list is read whole, that it lands on the addresses the pages really have, and that no score can move it.
/// </summary>
public sealed class WellKnownSurveysTests
{
    [Fact]
    public void The_published_list_names_about_a_thousand_projects_and_every_line_has_an_address()
    {
        Assert.InRange(WellKnownSurveys.Published.Count, 500, 1500);
        Assert.Contains("surveys/github/psf/requests", WellKnownSurveys.Published);
    }

    [Fact]
    public void A_line_is_read_as_the_address_the_page_has()
    {
        var addresses = WellKnownSurveys.Addresses("# a note\nViewComponent/view_component\r\n\nJasperFx/marten\n");

        Assert.Equal(
            [SurveyAddress.For("github.com", "JasperFx/marten")!, SurveyAddress.For("github.com", "ViewComponent/view_component")!],
            addresses.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void A_line_that_is_no_project_is_refused()
    {
        Assert.Throws<InvalidOperationException>(() => WellKnownSurveys.Addresses("psf/requests\nrequests\n"));
    }

    [Theory]
    [InlineData("psf/requests", 12.0, true)]
    [InlineData("psf/requests", 97.0, true)]
    [InlineData("nobody-has-heard-of/this-one", 12.0, false)]
    [InlineData("nobody-has-heard-of/this-one", 97.0, false)]
    public void A_survey_is_listed_for_how_known_its_project_is_and_never_for_its_score(string repository, double cai, bool listed)
    {
        Assert.Equal(listed, SurveyPageBuilder.Build(SurveyRecord.From([Delivery("github.com", repository, cai)]))!.Listed);
    }

    /// <summary>The list is of GitHub projects: a namesake on another forge is another project.</summary>
    [Fact]
    public void A_namesake_on_another_forge_is_not_listed()
    {
        Assert.False(SurveyPageBuilder.Build(SurveyRecord.From([Delivery("gitlab.com", "psf/requests", 73.1)]))!.Listed);
    }

    private static DeliveryPayload Delivery(string host, string repository, double cai) => new()
    {
        DeliveryId = "cd_1",
        IssuedAt = "2026-11-26T00:55:52Z",
        RubricVersion = "rubric-2026.11.5",
        Subject = new DeliverySubject
        {
            Repository = repository, Host = host, Commit = "3f9a1c2", Languages = new SubjectLanguages { Primary = "python" },
        },
        Producer = new DeliveryProducer { Name = "cca.canine.dev", Scanner = "cca" },
        Measurement = new DeliveryMeasurement { ScannedAt = "2026-11-26T00:55:52Z", ProductionLoc = 5266 },
        Verdict = new DeliveryVerdict { Cai = cai, Band = "Strong" },
    };
}
