using System.Text.RegularExpressions;
using Cai.Delivery;
using Cai.Scoring;

namespace Cai.Pages;

/// <summary>One check behind a score, as a survey page names it.</summary>
internal sealed record SurveyCheck(string Id, string Name, string Lens, string Says, double Score);

/// <summary>
/// The checks behind a survey's score that its page may name, worst first.
/// </summary>
/// <remarks>
/// <para>★★ NO SECURITY CHECK IS NAMED WITH ITS SCORE. These pages are about other people's projects, and "secrets in the history: 0 of 10"
/// beside a name tells a stranger where to look before it tells the project. The area's own score is shown; which check pulled it is not.</para>
/// <para>★ A check that only a language model read never counted in the number, so it is not shown as if it had. One that asks about another
/// language's own feature (C# nullable types, for a Python project) scores full marks for being beside the point, and is left out.</para>
/// </remarks>
internal static partial class SurveyChecks
{
    /// <summary>Below this a check is critical: it holds its area's word at Adequate, whatever the number.</summary>
    internal const double Critical = CaiScorer.CriticalGate;

    public static List<SurveyCheck> Of(DeliveryPayload delivery, RubricCatalog? catalog)
    {
        if (catalog is null)
        {
            return [];
        }

        var csharp = string.Equals(delivery.Subject.Languages?.Primary, "csharp", StringComparison.OrdinalIgnoreCase);
        var defined = catalog.Dimensions.GroupBy(d => d.Id, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var measured = delivery.Evidence.Dimensions.Where(d => !d.Advisory).Select(d => (d.Id, Category: (string?)d.Category, Score: (double?)d.ScoreZeroToTen))
            .Concat(delivery.Evidence.MetaDimensions.Where(d => !d.Advisory).Select(d => (d.Id, Category: (string?)null, Score: d.ScoreZeroToTen)));

        return [.. measured
            .Where(m => m.Score is not null && defined.ContainsKey(m.Id))
            .Select(m => (m.Category, Definition: defined[m.Id], Score: m.Score!.Value))
            .Where(m => m.Definition.Advisory != true && !IsSecurity(m.Category ?? m.Definition.Category, m.Definition.Lens)
                && (csharp || !DotnetOnly().IsMatch(m.Definition.WhatItMeasures)))
            .Select(m => new SurveyCheck(m.Definition.Id, m.Definition.Name, m.Definition.Lens, Plain(m.Definition.WhatItMeasures), m.Score))
            .OrderBy(c => c.Score).ThenBy(c => c.Name, StringComparer.Ordinal)];
    }

    internal static bool IsSecurity(string? category, string lens) =>
        lens == "securityCompliance" || category?.Replace("-", "", StringComparison.Ordinal).ToLowerInvariant() is "security" or "securitycompliance";

    /// <summary>The first sentence of what a check measures, without its parentheses: enough to know what was asked.</summary>
    internal static string Plain(string text)
    {
        for (var before = ""; before != text;)
        {
            before = text;
            text = Parenthesis().Replace(text, "");
        }

        var end = new[] { text.IndexOf(". ", StringComparison.Ordinal), text.IndexOf(" — ", StringComparison.Ordinal) }.Where(i => i > 0).DefaultIfEmpty(text.Length).Min();
        return text[..end].TrimEnd('.', ' ') is { Length: > 0 } said ? said + "." : "";
    }

    [GeneratedRegex(@" ?\([^()]*\)")]
    private static partial Regex Parenthesis();

    [GeneratedRegex(@"C#|\.NET\b")]
    private static partial Regex DotnetOnly();
}
