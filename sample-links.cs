// Normalizes Relevant API URLs in sample READMEs to preferred /api/netwin/ links.
// Also converts identical shared API links used on WPF, WinUI, and MAUI, preserving platform-specific UI links.
// Rewrites README links in place. Run: dotnet run --file sample-links.cs
using System.IO;
using System.Text.RegularExpressions;

var cwd = AppContext.GetData("EntryPointFileDirectoryPath") as string ?? throw new Exception("Couldn't get file entry point");
var opts = new EnumerationOptions()
{
    MatchCasing = MatchCasing.CaseInsensitive,
    RecurseSubdirectories = true
};

var links = new Dictionary<string, HashSet<string>>();
var platforms = new Dictionary<string, HashSet<string>>();
var readmes = new Dictionary<string, string>();
var sections = new Regex(@"(?ms)^## Relevant API[ \t]*\r?\n.*?(?=^##[ \t]|\z)");
var apiLinks = new Regex(@"(?m)^[ \t]*[*-][ \t]+\[(?<symbol>[^\]\r\n]+)\]\((?<link>[^\r\n]+)\)[ \t]*\r?$");

foreach (var fpath in Directory.EnumerateFiles(Path.Combine(cwd, "src"), "readme.md", opts))
{
    if (!fpath.Split(Path.DirectorySeparatorChar).Contains("Samples"))
        continue;

    var platform = Path.GetRelativePath(Path.Combine(cwd, "src"), fpath)
        .Split(Path.DirectorySeparatorChar)[0];
    var text = File.ReadAllText(fpath);
    var relevant = sections.Match(text);
    if (!relevant.Success)
        continue;

    readmes[fpath] = text;
    foreach (Match match in apiLinks.Matches(relevant.Value))
    {
        var symbol = match.Groups["symbol"].Value;
        var link = match.Groups["link"].Value;

        if (!links.ContainsKey(symbol)) {
            links[symbol] = new HashSet<string>();
            platforms[symbol] = new HashSet<string>();
        }
        links[symbol].Add(link);
        platforms[symbol].Add(platform);
    }
}

var preferredLinks = new Dictionary<string, string>();
foreach (var pair in links)
{
    // Keep platform-specific WPF, WinUI, and MAUI UI links separate.
    var netwinLinks = pair.Value.Where(link => link.StartsWith(
        "https://developers.arcgis.com/net/api-reference/api/netwin/Esri.ArcGISRuntime/",
        StringComparison.Ordinal)).ToArray();
    if (pair.Value.Count > 1 && netwinLinks.Length == 1)
        preferredLinks[pair.Key] = netwinLinks[0];
    else if (pair.Value.Count == 1 &&
        platforms[pair.Key].IsSupersetOf(new[] { "WPF", "WinUI", "MAUI" }))
    {
        var link = pair.Value.Single();
        const string sharedPrefix = "https://developers.arcgis.com/net/api-reference/api/net/Esri.ArcGISRuntime/";
        if (link.StartsWith(sharedPrefix, StringComparison.Ordinal))
            preferredLinks[pair.Key] = link.Replace("/api/net/", "/api/netwin/", StringComparison.Ordinal);
    }
}

var updatedFiles = 0;
var updatedLinks = 0;
foreach (var pair in readmes)
{
    var updated = sections.Replace(pair.Value, section => apiLinks.Replace(section.Value, match =>
    {
        var symbol = match.Groups["symbol"].Value;
        var link = match.Groups["link"];
        if (!preferredLinks.TryGetValue(symbol, out var preferred) || link.Value == preferred)
            return match.Value;

        updatedLinks++;
        var offset = link.Index - match.Index;
        return match.Value[..offset] + preferred + match.Value[(offset + link.Length)..];
    }));
    if (updated != pair.Value)
    {
        File.WriteAllText(pair.Key, updated);
        updatedFiles++;
    }
}

Console.WriteLine($"Updated {updatedLinks} links in {updatedFiles} READMEs using {preferredLinks.Count} shared API links.");
foreach (var pair in links.Where(pair => pair.Value.Count > 1 && !preferredLinks.ContainsKey(pair.Key)))
{
    Console.WriteLine($"Kept distinct links for {pair.Key}:");
    foreach (var link in pair.Value.Order())
        Console.WriteLine("\t" + link);
}
