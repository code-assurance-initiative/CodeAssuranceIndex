namespace Cai.Tests;

/// <summary>The rule versions this repository publishes, as the registry reads them.</summary>
internal static class TestRubrics
{
    public static string Root { get; } = Find();

    private static string Find()
    {
        for (var at = new DirectoryInfo(AppContext.BaseDirectory); at is not null; at = at.Parent)
        {
            if (Directory.Exists(Path.Combine(at.FullName, "rubrics")) && File.Exists(Path.Combine(at.FullName, "Cai.slnx")))
            {
                return Path.Combine(at.FullName, "rubrics");
            }
        }

        throw new InvalidOperationException("The repository's rubrics folder was not found above the tests.");
    }
}
