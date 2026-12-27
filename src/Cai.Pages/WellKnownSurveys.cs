namespace Cai.Pages;

/// <summary>
/// The surveys search engines are pointed to: the projects with the most stars on GitHub, as
/// <c>tools/well-known-surveys.cs</c> read them.
/// </summary>
/// <remarks>
/// <para>★★ HOW WELL KNOWN THE PROJECT IS, NEVER HOW IT SCORED. An index that sent searchers to the good results only
/// would be advertising, not a measurement.</para>
/// <para>★ A corpus of twenty-five thousand surveys is far more than a search engine will list for one site, and offering
/// them all got none of them listed. The others stay public and linked; they only ask not to be listed.</para>
/// </remarks>
internal static class WellKnownSurveys
{
    private const string ResourceName = "Cai.Pages.well-known-surveys.txt";

    /// <summary>The addresses of the surveys this repository names, as <see cref="SurveyAddress"/> writes them, best known first.</summary>
    public static IReadOnlyList<string> InOrder { get; } = Read();

    /// <summary>The same addresses, to ask whether a survey is one of them.</summary>
    public static IReadOnlySet<string> Published { get; } = InOrder.ToHashSet(StringComparer.Ordinal);

    private static List<string> Read()
    {
        using var stream = typeof(WellKnownSurveys).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"{ResourceName} is not embedded.");
        using var reader = new StreamReader(stream);
        return Addresses(reader.ReadToEnd());
    }

    /// <summary>One GitHub <c>owner/name</c> a line; a line that opens with # is a note.</summary>
    /// <exception cref="InvalidOperationException">A line that is no project: one lost line is one survey nobody finds.</exception>
    internal static List<string> Addresses(string text) =>
        [.. text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !line.StartsWith('#'))
            .Select(line => SurveyAddress.For("github.com", line)
                ?? throw new InvalidOperationException($"'{line}' in {ResourceName} is not an owner/name."))
            .Distinct(StringComparer.Ordinal)];
}
