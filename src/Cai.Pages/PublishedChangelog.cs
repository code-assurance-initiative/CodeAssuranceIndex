namespace Cai.Pages;

/// <summary>
/// A producer's changelog as the standard publishes it: how the numbers moved, and never which findings are behind them.
/// </summary>
/// <remarks>
/// <para>★★ These are other people's projects. A list of what was found, file by file, belongs to the project and not on a public page.</para>
/// <para>★★ SO THE SECTIONS ARE NAMED THAT MAY PASS, NOT THE WORDS THAT MAY NOT. A list of words is behind the day a rule is renamed. A
/// section this standard does not know is left out.</para>
/// </remarks>
internal static class PublishedChangelog
{
    /// <summary>What the page says in place of the lists.</summary>
    internal const string Withheld =
        "The findings behind these numbers are not listed here: some of them would point to an open problem in someone else's project.";

    /// <summary>The sections that hold counts, scores and the project's own commits.</summary>
    private static readonly string[] Passing =
    [
        "Baseline", "Score", "Lenses", "Architecture", "API surface", "Changes since last survey", "By area", "Notable commits",
        "Added bounded contexts", "Removed bounded contexts", "Added containers", "Removed containers",
        "Added dependency edges", "Removed dependency edges", "Added endpoints", "Removed endpoints",
    ];

    /// <summary>The changelog without its findings; null when nothing that may pass is left.</summary>
    public static string? Of(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
        {
            return null;
        }

        var kept = new List<string>();
        var (passes, left) = (false, false);
        foreach (var line in markdown.ReplaceLineEndings("\n").Split('\n'))
        {
            var level = line.TakeWhile(c => c == '#').Count();
            if (level is 1 or 2)
            {
                var name = line[level..].Trim();
                passes = Array.Exists(Passing, p => name == p || name.StartsWith(p + " (", StringComparison.Ordinal));
            }

            if (passes)
            {
                kept.Add(line);
            }
            else if (level != 1 && line.Trim().Length > 0)
            {
                left = true;
            }
        }

        if (kept.Count == 0)
        {
            return null;
        }

        // The page takes a document's first heading for its title and leaves it out, so there is one to leave out.
        return "# Changelog\n\n" + string.Join('\n', kept) + (left ? $"\n\n{Withheld}\n" : "");
    }
}
