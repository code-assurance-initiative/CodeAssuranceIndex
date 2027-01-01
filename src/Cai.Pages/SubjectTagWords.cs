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
        ["layered"] = "layers by technical role",
        ["event-driven"] = "parts that work together through events",
        ["aspnetcore"] = "ASP.NET Core",
        ["fastapi"] = "FastAPI",
        ["flutter"] = "Flutter",
        ["react"] = "React",
        ["spring-boot"] = "Spring Boot",
        ["android"] = "Android",
        ["ios"] = "iOS",
        ["desktop"] = "the desktop",
        ["server"] = "a server",
        ["web"] = "the web",
        ["angular"] = "Angular",
        ["axum"] = "Axum",
        ["chi"] = "chi",
        ["django"] = "Django",
        ["express"] = "Express",
        ["flask"] = "Flask",
        ["gin"] = "Gin",
        ["gorilla-mux"] = "Gorilla mux",
        ["grpc"] = "gRPC",
        ["hono"] = "Hono",
        ["jetpack-compose"] = "Jetpack Compose",
        ["laravel"] = "Laravel",
        ["nestjs"] = "NestJS",
        ["nextjs"] = "Next.js",
        ["rails"] = "Ruby on Rails",
        ["react-native"] = "React Native",
        ["streamlit"] = "Streamlit",
        ["tauri"] = "Tauri",
        ["vue"] = "Vue",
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

    /// <summary>
    /// The four facets of subject-tags.md §3, in the order the corpus sheet sets them out, each with every value the standard defines
    /// for it. ★ The values are the standard's, so a facet lists a value nobody carries yet: that is how a page can say which ones are
    /// defined and have no carrier, rather than letting an empty row look like a value that does not exist.
    /// </summary>
    public static readonly IReadOnlyList<TagFacet> Facets =
    [
        new("industry", "Industry",
        [
            "agriculture-food", "developer-tools-infrastructure", "education", "energy-utilities", "finance-banking",
            "general-business-software", "healthcare-life-sciences", "insurance", "learning-and-examples", "manufacturing-industrial",
            "media-entertainment-games", "professional-services", "public-sector", "real-estate-construction", "research-science",
            "retail-ecommerce", "security", "telecommunications", "transport-logistics", "travel-hospitality",
        ]),
        new("frameworks", "Framework",
        [
            "angular", "aspnetcore", "axum", "chi", "django", "express", "fastapi", "flask", "flutter", "gin",
            "gorilla-mux", "grpc", "hono", "jetpack-compose", "laravel", "nestjs", "nextjs", "rails", "react",
            "react-native", "spring-boot", "streamlit", "tauri", "vue",
        ]),
        new("platforms", "Platform", ["android", "desktop", "ios", "server", "web"]),
        new("architecture", "Architecture", ["vertical-slices", "clean-hexagonal-onion", "ddd-tactical", "cqrs", "layered", "event-driven"]),
    ];

    /// <summary>Every value, by the short name a row of a chart carries. ★ The sentence form is <see cref="Names"/>; this is its label.</summary>
    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["vertical-slices"] = "Vertical slices",
        ["clean-hexagonal-onion"] = "Clean, hexagonal or onion",
        ["ddd-tactical"] = "Domain model (DDD)",
        ["cqrs"] = "CQRS",
        ["layered"] = "Layered",
        ["event-driven"] = "Event-driven",
        ["aspnetcore"] = "ASP.NET Core",
        ["fastapi"] = "FastAPI",
        ["flutter"] = "Flutter",
        ["react"] = "React",
        ["spring-boot"] = "Spring Boot",
        ["android"] = "Android",
        ["ios"] = "iOS",
        ["desktop"] = "Desktop",
        ["server"] = "Server",
        ["web"] = "Web",
        ["angular"] = "Angular",
        ["axum"] = "Axum",
        ["chi"] = "chi",
        ["django"] = "Django",
        ["express"] = "Express",
        ["flask"] = "Flask",
        ["gin"] = "Gin",
        ["gorilla-mux"] = "Gorilla mux",
        ["grpc"] = "gRPC",
        ["hono"] = "Hono",
        ["jetpack-compose"] = "Jetpack Compose",
        ["laravel"] = "Laravel",
        ["nestjs"] = "NestJS",
        ["nextjs"] = "Next.js",
        ["rails"] = "Ruby on Rails",
        ["react-native"] = "React Native",
        ["streamlit"] = "Streamlit",
        ["tauri"] = "Tauri",
        ["vue"] = "Vue",
        ["agriculture-food"] = "Agriculture and food",
        ["developer-tools-infrastructure"] = "Developer tools and infrastructure",
        ["education"] = "Education",
        ["energy-utilities"] = "Energy and utilities",
        ["finance-banking"] = "Finance and banking",
        ["general-business-software"] = "General business software",
        ["healthcare-life-sciences"] = "Healthcare and life sciences",
        ["insurance"] = "Insurance",
        ["learning-and-examples"] = "Learning and examples",
        ["manufacturing-industrial"] = "Manufacturing",
        ["media-entertainment-games"] = "Media, entertainment and games",
        ["professional-services"] = "Professional services",
        ["public-sector"] = "Public sector",
        ["real-estate-construction"] = "Real estate and construction",
        ["research-science"] = "Research and science",
        ["retail-ecommerce"] = "Retail and e-commerce",
        ["security"] = "Security",
        ["telecommunications"] = "Telecommunications",
        ["transport-logistics"] = "Transport and logistics",
        ["travel-hospitality"] = "Travel and hospitality",
    };

    /// <summary>The values a subject's tags carry under one facet, known to this build, or none.</summary>
    public static IReadOnlyList<string> ValuesOf(SubjectTags? tags, string facet)
    {
        if (tags is null)
        {
            return [];
        }

        IEnumerable<SubjectTag> values = facet switch
        {
            "architecture" => tags.Architecture ?? [],
            "frameworks" => tags.Frameworks ?? [],
            "platforms" => tags.Platforms ?? [],
            "industry" => tags.Industry is { } industry ? [industry] : [],
            _ => [],
        };

        // ★ A value this build does not know is left out, never counted under its raw word (see the type's remarks).
        return [.. values.Select(v => v.Value).Where(Names.ContainsKey).Distinct(StringComparer.Ordinal)];
    }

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

/// <summary>One facet of subject-tags.md §3: its key in the package, its heading on a page, and every value the standard defines for it.</summary>
public sealed record TagFacet(string Key, string Heading, IReadOnlyList<string> Values);
