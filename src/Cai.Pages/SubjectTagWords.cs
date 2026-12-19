using Cai.Delivery;

namespace Cai.Pages;

/// <summary>The standard's words for a subject's tags (docs/spec/subject-tags.md §3) and the paragraph a survey page shows them in.</summary>
/// <remarks>★ THE WORDS ARE THE STANDARD'S. A producer supplies a value the schema admits and how often it was right about it; it
/// writes no part of the sentence. A value this build does not know (a newer MINOR's) is left out, never printed raw.</remarks>
public static class SubjectTagWords
{
    /// <summary>Every value, with its name on a page.</summary>
    public static readonly IReadOnlyDictionary<string, string> Names = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["vertical-slices"] = "vertical slices",
        ["clean-hexagonal-onion"] = "a core that depends on no infrastructure (clean, hexagonal or onion)",
        ["ddd-tactical"] = "a domain model of aggregates and value objects (DDD)",
        ["cqrs"] = "separate models for reading and changing state (CQRS)",
        ["aspnetcore"] = "ASP.NET Core",
        ["fastapi"] = "FastAPI",
        ["flutter"] = "Flutter",
        ["react"] = "React",
        ["spring-boot"] = "Spring Boot",
        ["android"] = "Android",
        ["ios"] = "iOS",
        ["agriculture-food"] = "agriculture and food",
        ["developer-tools-infrastructure"] = "developer tools and infrastructure",
        ["education"] = "education",
        ["energy-utilities"] = "energy and utilities",
        ["finance-banking"] = "finance and banking",
        ["general-business-software"] = "general business software",
        ["healthcare-life-sciences"] = "healthcare and life sciences",
        ["insurance"] = "insurance",
        ["learning-and-examples"] = "learning and examples, not meant for real use",
        ["manufacturing-industrial"] = "manufacturing",
        ["media-entertainment-games"] = "media, entertainment and games",
        ["professional-services"] = "professional services",
        ["public-sector"] = "the public sector",
        ["real-estate-construction"] = "real estate and construction",
        ["research-science"] = "research and science",
        ["retail-ecommerce"] = "retail and e-commerce",
        ["security"] = "security",
        ["telecommunications"] = "telecommunications",
        ["transport-logistics"] = "transport and logistics",
        ["travel-hospitality"] = "travel and hospitality",
    };

    /// <summary>The tags as plain sentences, with who stated them, or null when there is nothing to say.</summary>
    public static string? Sentences(SubjectTags? tags, string producer)
    {
        if (tags is null)
        {
            return null;
        }

        var said = new List<string>();
        Add("Architecture", tags.Architecture);
        Add("Built on", tags.Frameworks);
        Add("Runs on", tags.Platforms);
        Add("Industry", tags.Industry is { } industry ? [industry] : null);
        return said.Count == 0
            ? null
            : $"{string.Join(" ", said)} Stated by {producer}; in brackets, how often it was right about that value when it was checked. "
              + "A tag describes the code and has no part in the score, and a value that is not listed says nothing.";

        void Add(string label, IReadOnlyList<SubjectTag>? values)
        {
            var known = (values ?? []).Where(v => Names.ContainsKey(v.Value))
                .Select(v => string.Create(System.Globalization.CultureInfo.InvariantCulture,
                    $"{Names[v.Value]} ({Math.Round(v.Precision * 100):0}% of {v.Judged})"))
                .ToList();
            if (known.Count > 0)
            {
                said.Add($"{label}: {string.Join("; ", known)}.");
            }
        }
    }
}
