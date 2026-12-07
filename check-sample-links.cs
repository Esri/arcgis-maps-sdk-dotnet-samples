// Checks unique Relevant API URLs in sample READMEs without modifying files.
// Reports HTTP errors, redirects, invalid URLs, and request failures with README locations.
// Run: dotnet run --file check-sample-links.cs -- [directory-to-check]
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

if (args.Length > 1 || args.FirstOrDefault() is "-h" or "--help")
{
    Console.WriteLine("Usage: dotnet run --file check-sample-links.cs -- [directory-to-check]");
    return args.Length > 1 ? 2 : 0;
}

var scriptDirectory = AppContext.GetData("EntryPointFileDirectoryPath") as string
    ?? throw new Exception("Couldn't get file entry point");
var root = Path.GetFullPath(args.FirstOrDefault() ?? Path.Combine(scriptDirectory, "src"));
if (!Directory.Exists(root))
{
    Console.Error.WriteLine($"Directory does not exist: {root}");
    return 2;
}

var sections = new Regex(@"(?ms)^## Relevant API[ \t]*\r?\n.*?(?=^##[ \t]|\z)");
var apiLinks = new Regex(@"(?m)^[ \t]*[*-][ \t]+\[(?<symbol>[^\]\r\n]+)\]\((?<link>[^\r\n]+)\)[ \t]*\r?$");
var links = new Dictionary<string, List<string>>(StringComparer.Ordinal);
var readmeCount = 0;
var options = new EnumerationOptions
{
    MatchCasing = MatchCasing.CaseInsensitive,
    RecurseSubdirectories = true
};

foreach (var path in Directory.EnumerateFiles(root, "readme.md", options))
{
    var text = File.ReadAllText(path);
    var section = sections.Match(text);
    if (!section.Success)
        continue;

    readmeCount++;
    foreach (Match match in apiLinks.Matches(section.Value))
    {
        var url = match.Groups["link"].Value;
        var line = text[..(section.Index + match.Index)].Count(character => character == '\n') + 1;
        if (!links.TryGetValue(url, out var references))
        {
            references = new List<string>();
            links[url] = references;
        }
        references.Add($"{Path.GetRelativePath(root, path)}:{line} [{match.Groups["symbol"].Value}]");
    }
}

if (links.Count == 0)
{
    Console.Error.WriteLine($"No Relevant API links found under {root}");
    return 2;
}

using var handler = new HttpClientHandler { AllowAutoRedirect = false };
using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
client.DefaultRequestHeaders.UserAgent.ParseAdd("ArcGIS-Sample-Api-Link-Checker/1.0");
var failures = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
var completed = 0;
Console.WriteLine($"Checking {links.Count} unique Relevant API URLs from {readmeCount} READMEs under {root}");

await Parallel.ForEachAsync(links.Keys, new ParallelOptions { MaxDegreeOfParallelism = 4 }, async (url, token) =>
{
    if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
    {
        failures[url] = "Invalid HTTP(S) URL";
    }
    else
    {
        try
        {
            using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, token);
            if (!response.IsSuccessStatusCode)
            {
                var status = $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}";
                failures[url] = response.Headers.Location is { } location &&
                    (int)response.StatusCode is >= 300 and < 400
                    ? $"{status} -> {new Uri(uri, location)}"
                    : status;
            }
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException)
        {
            failures[url] = error is OperationCanceledException ? "Timed out after 30 seconds" : error.Message;
        }
    }

    var count = Interlocked.Increment(ref completed);
    if (count % 50 == 0)
        Console.WriteLine($"Checked {count}/{links.Count} URLs");
});

foreach (var failure in failures.OrderBy(pair => pair.Key, StringComparer.Ordinal))
{
    Console.WriteLine($"\nFAIL: {failure.Key}\n  {failure.Value}");
    foreach (var reference in links[failure.Key])
        Console.WriteLine($"  {reference}");
}

Console.WriteLine($"\nChecked {links.Count} unique URLs: {links.Count - failures.Count} passed, {failures.Count} failed.");
return failures.IsEmpty ? 0 : 1;
