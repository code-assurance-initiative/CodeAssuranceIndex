namespace Cai.Tests;

/// <summary>
/// The repositories and per-repository tallies a publication fixture carries, split evenly over two repositories
/// so the census, the repositories and the tallies describe the same findings.
/// </summary>
internal static class PublicationFixture
{
    /// <summary>Production lines per fixture repository.</summary>
    public const long LinesEach = 2_100_000L;

    private static readonly string[] Ids = ["fixture/alpha", "fixture/beta"];

    /// <summary>The run's repositories, with their lines and the reported findings split between them.</summary>
    public static object[] Repositories(int reported) =>
    [
        new { repoId = Ids[0], linesScanned = LinesEach, reported = reported / 2 },
        new { repoId = Ids[1], linesScanned = LinesEach, reported = reported - (reported / 2) },
    ];

    /// <summary>The judged and noise counts per repository, adding up to the census.</summary>
    public static object[] Tallies(int judged, int noise) =>
    [
        new { clusterId = Ids[0], judged = judged / 2, noise = noise / 2 },
        new { clusterId = Ids[1], judged = judged - (judged / 2), noise = noise - (noise / 2) },
    ];
}
