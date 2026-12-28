using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ManagedCode.Vizerunok;
using Prerender;

const string name = "Леся";
var output = args[0];
var url = new Uri(args[1]).AbsoluteUri.TrimEnd('/') + "/";
var cover = PatternGenerator.Generate(name, new PatternOptions { Shape = PatternShape.Cover });
var tiles = Directory.CreateDirectory(Path.Combine(output, "schools"));
using var labels = JsonDocument.Parse(File.ReadAllText("Prerender/schools.json"));
var schools = Schools.All.Select(school =>
{
    var tile = PatternGenerator.Generate(name, new PatternOptions { School = school.Key });
    var file = Path.Combine(tiles.FullName, school.Key);
    File.WriteAllText(file + ".svg", tile.Svg);
    WriteStories(file, tile);
    return new
    {
        key = school.Key,
        title = new { uk = school.Title.Ukrainian, en = school.Title.English },
        label = labels.RootElement.GetProperty(school.Key).GetProperty("label"),
        motifs = labels.RootElement.GetProperty(school.Key).GetProperty("motifs"),
        layout = Layout.For(school.Key),
    };
}).ToArray();

// Use real paint from a sample in each theme.
var palettes = Enum.GetValues<PatternTheme>().ToDictionary(
    theme => theme.ToString().ToLowerInvariant(),
    theme => Colors(new PatternOptions { Theme = theme, Shape = PatternShape.Cover }));
var catalog = JsonSerializer.Serialize(new { schools, palettes }, new JsonSerializerOptions
{
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
}).Replace("<", "\\u003c", StringComparison.Ordinal);

var html = File.ReadAllText("index.html")
    .Replace("{{shirt}}", File.ReadAllText("shirt.svg"), StringComparison.Ordinal)
    .Replace("{{url}}", url, StringComparison.Ordinal)
    .Replace("{{host}}", new Uri(url).Host, StringComparison.Ordinal)
    .Replace("{{name}}", name, StringComparison.Ordinal)
    .Replace("{{key}}", cover.School.Key, StringComparison.Ordinal)
    .Replace("{{inks}}", string.Concat(palettes["traditional"].Select(hex => $"<i style=\"--color:{hex}\"></i>")), StringComparison.Ordinal)
    .Replace("{{catalog}}", catalog, StringComparison.Ordinal)
    .Replace("{{stitches}}", Ukraine.Stitches(), StringComparison.Ordinal)
    .Replace("{{places}}", Layout.Places(), StringComparison.Ordinal)
    .Replace("{{school}}", cover.School.Title.Ukrainian, StringComparison.Ordinal)
    .Replace("{{cover}}", cover.Svg, StringComparison.Ordinal);
File.WriteAllText(Path.Combine(output, "index.html"), html);
WriteStories(Path.Combine(output, "cover"), cover);
WriteTexts(Path.Combine(output, "favicon"), "Знак сайту «Візерунок».", "The Vizerunok site icon.");
WriteTexts(Path.Combine(output, "apple-touch-icon"), "Знак сайту «Візерунок» розміром 180 × 180 пікселів.",
    "The Vizerunok site icon at 180 × 180 pixels.");
WriteTexts(Path.Combine(output, "social"),
    "Твоє ім’я. Твій візерунок.\n\n" + string.Join("\n", new[] { "Леся", "Олена", "Київ", "Роман" }
        .Select(person => PatternGenerator.Generate(person, cover.Options).Explain(PatternLanguage.Ukrainian))),
    "Your name. Your pattern.\n\nThe four panels show modern interpretations of Volyn embroidery, Samchykivka painting, Hutsul embroidery and Petrykivka painting.\nhttps://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md");
File.WriteAllText(Path.Combine(output, "robots.txt"), $"User-agent: *\nAllow: /\nSitemap: {url}sitemap.xml\n");
File.WriteAllText(Path.Combine(output, "sitemap.xml"), $"""
    <?xml version="1.0" encoding="UTF-8"?>
    <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><url><loc>{url}</loc></url></urlset>
    """);
File.WriteAllText(Path.Combine(output, "llms.txt"), $"""
    # Vizerunok

    > Give a name a Ukrainian folk pattern and a story in English or Ukrainian. The drawings are modern interpretations.

    - [Make a pattern]({url}) runs locally. Try {url}#name=Olena&shape=cover
    - [Library](https://www.nuget.org/packages/ManagedCode.Vizerunok) provides the engine. PatternGenerator.Generate(name) returns a Pattern with Svg, School, Accessibility and Explain().
    - [CLI](https://www.nuget.org/packages/Vizerunok) installs with `dotnet tool install --global Vizerunok`.
    - [24 schools and sources](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md)
    - [Ukrainian guide](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.uk.md)

    Where WebMCP is available, use list_schools, generate_pattern and explain_pattern. Set language to english or ukrainian to override the page language. Keep SVG and TXT together.
    """);

static void WriteStories(string file, Pattern ukrainian)
{
    var english = PatternGenerator.Generate("Lesia", ukrainian.Options);
    WriteTexts(file, ukrainian.Explain(PatternLanguage.Ukrainian), english.Explain(PatternLanguage.English));
    // The English map needs the tile for the name in its story. Covers are drawn in the editor.
    if (english.Options.Shape == PatternShape.Tile) File.WriteAllText(file + ".en.svg", english.Svg);
}

static void WriteTexts(string file, string ukrainian, string english)
{
    File.WriteAllText(file + ".uk.txt", ukrainian);
    File.WriteAllText(file + ".en.txt", english);
    // A repeat publish may still contain the old bilingual files and their precompressed copies.
    foreach (var suffix in new[] { ".txt", ".txt.br", ".txt.gz" }) File.Delete(file + suffix);
}

static string[] Colors(PatternOptions options) =>
    Regex.Matches(PatternGenerator.Generate(name, options).Svg, "#[a-fA-F0-9]{6}")
        .Select(match => match.Value).Distinct().Take(5).ToArray();
