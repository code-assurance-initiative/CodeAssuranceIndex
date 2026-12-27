#:property PublishAot=false
// Writes src/Cai.Pages/Publishing/well-known-surveys.txt: the surveyed projects search engines are pointed to.
//
//   GH_TOKEN=$(gh auth token) dotnet run tools/well-known-surveys.cs <surveyed.txt> [count]
//
// The rule is one line: the published surveys whose project has the most stars on GitHub, most first. ★ How well known a project is, and
// NEVER how it scored: an index that sent searchers to the good results only would be advertising, not a measurement. Every other survey
// stays public at its address and is reached from the site itself; it only asks search engines not to list it.
//
// surveyed.txt holds one GitHub "owner/name" a line, as the deliveries spell it (a page's address does not: it writes view_component as
// view-component). On the registry's host: sqlite3 -readonly registry.db "select distinct d.repository from deliveries d join publications p
// using (owner_org_id, repository) where p.withdrawn_at is null and d.host = 'github.com'". A project GitHub does not answer for (deleted,
// closed) is left out. Run it again when the corpus has grown; the file says the day it was read.
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

var most = args is [_, var n, ..] ? int.Parse(n) : 1000;
var token = Environment.GetEnvironmentVariable("GH_TOKEN") ?? throw new InvalidOperationException("GH_TOKEN is not set.");
using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("cai-tools", "1"));

var projects = (await File.ReadAllLinesAsync(args[0])).Select(l => l.Trim()).Where(l => l.Count(c => c == '/') == 1)
    .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.Ordinal).ToList();
Console.WriteLine($"{projects.Count} surveyed projects on GitHub");

var stars = new List<(string Project, int Stars)>();
using var gate = new SemaphoreSlim(3);
await Task.WhenAll(projects.Chunk(100).Select(async chunk =>
{
    await gate.WaitAsync();
    try
    {
        var fields = chunk.Select((p, i) => $"r{i}: repository(owner: \"{p.Split('/')[0]}\", name: \"{p.Split('/')[1]}\") {{ stargazerCount isPrivate }}");
        var answer = await AskAsync("{" + string.Join(' ', fields) + "}");
        lock (stars)
        {
            for (var i = 0; i < chunk.Length; i++)
            {
                if (answer.TryGetProperty($"r{i}", out var r) && r.ValueKind == JsonValueKind.Object && !r.GetProperty("isPrivate").GetBoolean())
                {
                    stars.Add((chunk[i], r.GetProperty("stargazerCount").GetInt32()));
                }
            }
        }
    }
    finally { gate.Release(); }
}));

var chosen = stars.OrderByDescending(s => s.Stars).ThenBy(s => s.Project, StringComparer.Ordinal).Take(most).ToList();
Console.WriteLine($"{stars.Count} answered for; the {chosen.Count} best known have {chosen[^1].Stars} stars or more");
await File.WriteAllLinesAsync("src/Cai.Pages/Publishing/well-known-surveys.txt",
[
    $"# The {chosen.Count} surveyed projects with the most stars on GitHub, most first, read {DateTime.UtcNow:yyyy-MM-dd} by tools/well-known-surveys.cs.",
    "# Search engines are pointed to these surveys and asked not to list the others. Never chosen by score.",
    .. chosen.Select(s => s.Project),
]);
return 0;

async Task<JsonElement> AskAsync(string query)
{
    for (var attempt = 1; ; attempt++)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.github.com/graphql") { Content = JsonContent.Create(new { query }) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await http.SendAsync(request);
        var status = (int)response.StatusCode;
        // A project that is gone comes back as null beside the others, with an error that says so: still an answer.
        if (status == 200 && (await response.Content.ReadFromJsonAsync<JsonElement>()) is var body
            && body.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object)
        {
            return data;
        }

        if (attempt == 6)
        {
            throw new HttpRequestException($"GitHub answered {status} six times.");
        }

        // GitHub asks a caller that is too fast to wait, and says how long.
        await Task.Delay(response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(8 * attempt));
    }
}
