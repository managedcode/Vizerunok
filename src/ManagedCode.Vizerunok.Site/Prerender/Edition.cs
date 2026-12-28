using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed record Motif(string Name, string Description, string Symbol, int[] References);
internal sealed record Tradition(School Data, string Label, Motif[] Motifs, string[] Palette,
    string Region, string Oblast, string Craft, string? Usage, Uri[] Sources, Dictionary<string, int[]> References)
{
    internal string Key => Data.Key;
    internal bool Located => Oblast.Length > 0;
}

internal sealed partial class Edition(string root, string url, PatternLanguage language)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly List<Tradition> schools = [];
    private readonly Dictionary<string, string[]> palettes = new(StringComparer.Ordinal);
    private string[] names = [];
    private string Prefix => T("", "uk/");
    internal string Lang => T("en", "uk");
    internal string BaseUrl => url + Prefix;
    internal IEnumerable<string> Paths => ["", "schools/", .. schools.Select(s => $"schools/{s.Key}/")];

    private string T(string en, string uk) => language == PatternLanguage.English ? en : uk;
    private static string H(string text) => WebUtility.HtmlEncode(text);

    // The ornament for a name whose own one is not in the atlas. The same sum is in editor.js.
    private string Shown(string name) =>
        schools[(int)(name.EnumerateRunes().Aggregate(7u, (sum, letter) => unchecked(sum * 31 + (uint)letter.Value)) % (uint)schools.Count)].Key;
    private static string Json<TValue>(TValue value) =>
        JsonSerializer.Serialize(value, JsonOptions).Replace("<", "\\u003c", StringComparison.Ordinal);

    private void Write(string path, string content)
    {
        var file = Path.Combine(root, Prefix, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, content);
    }

    private Artwork Picture(string path, string name, PatternShape shape, string? school = null, bool badge = false,
        PatternTheme theme = PatternTheme.Traditional)
    {
        var art = Artwork.Draw(name, new() { School = school, Shape = shape, Theme = theme }, language, badge);
        if (school is null && schools.All(s => s.Key != art.Pattern.School.Key))
            art = Artwork.Draw(name, new() { School = Shown(name), Shape = shape, Theme = theme }, language, badge);
        Write(path + ".svg", art.Svg);
        Write(path + ".txt", art.Text);
        return art;
    }

    internal void Publish()
    {
        using var samples = JsonDocument.Parse(File.ReadAllText("Prerender/names.json"));
        names = samples.RootElement.GetProperty(Lang).EnumerateArray().Select(n => n.GetString()!).ToArray();
        ReadSchools();
        for (var i = 0; i < names.Length; i++)
            Picture(i == 0 ? "cover" : $"names/{i}", names[i], PatternShape.Cover);

        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            var sample = PatternGenerator.Generate("Stryi", new PatternOptions { School = "volyn", Shape = PatternShape.Cover, Theme = theme });
            palettes.Add(theme.ToString().ToLowerInvariant(), Inks(sample));
        }
        Write("catalog.json", Json(schools.ToDictionary(s => s.Key, s => new
        {
            s.Label,
            title = s.Data.Title.In(language),
            s.Palette,
            schemes = s.Data.Schemes.Select(v => v.ToString().ToLowerInvariant()),
            sources = s.Sources.Select(uri => new { name = SourceName(uri), url = uri.AbsoluteUri }),
        })));

        Page("", HomeTitle, Description, Keywords, Home());
        Page("schools/", $"{HubTitle} | {Brand}", HubLead, Keywords, Hub());
        foreach (var school in schools)
        {
            var title = school.Data.Title.In(language);
            var heading = T($"{title}: motifs, colors, history", $"{title}: мотиви, кольори, історія");
            Page($"schools/{school.Key}/", $"{heading} | {Brand}", Summary(school, two: true),
                $"{title}, {school.Data.Place.In(language)}, {Motifs(school)}", Article(school), school);
        }
        WriteGuides();
    }

    private void ReadSchools()
    {
        using var labels = JsonDocument.Parse(File.ReadAllText("Prerender/schools.json"));
        using var stream = typeof(Schools).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.Data.Facts.json")!;
        using var facts = JsonDocument.Parse(stream);
        using var regions = JsonDocument.Parse(File.ReadAllText("Prerender/regions.json"));
        var index = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var entry in regions.RootElement.EnumerateObject()) index.Add(entry.Name, index.Count);
        // The atlas shows only ornaments whose age and origin are documented.
        foreach (var data in Schools.All.Where(s => s.Evidence.Status == "documented").OrderBy(s => index[s.Key]))
        {
            var key = data.Key;
            var region = regions.RootElement.GetProperty(key);
            string Local(string part) => region.GetProperty(part)[language == PatternLanguage.English ? 0 : 1].GetString()!;
            var label = labels.RootElement.GetProperty(key).GetProperty(Lang).GetString()!;
            var fact = facts.RootElement.GetProperty("traditions").GetProperty(key);
            var sources = data.Sources.ToList();
            if (fact.TryGetProperty("wikipedia", out var wiki))
            {
                var value = wiki.ValueKind == JsonValueKind.String ? wiki.GetString() :
                    wiki.TryGetProperty(Lang, out var link) ? link.GetString() : null;
                if (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == "https" && !sources.Contains(uri))
                    sources.Add(uri);
            }
            int[] Numbers(JsonElement list) => list.EnumerateArray().Select(n => n.GetInt32())
                .Where(n => n >= 1 && n <= sources.Count).Distinct().ToArray();
            var references = new Dictionary<string, int[]>(StringComparer.Ordinal);
            if (fact.TryGetProperty("references", out var claims))
                foreach (var claim in claims.EnumerateObject()) references.Add(claim.Name, Numbers(claim.Value));
            var usage = fact.TryGetProperty("usage", out var uses) && uses.TryGetProperty(Lang, out var details)
                ? details.GetString() : null;
            var motifs = fact.GetProperty("motifs").EnumerateArray().Select((m, i) =>
                new Motif(data.MotifNames[i].In(language), m.GetProperty("description").GetProperty(Lang).GetString()!,
                    m.GetProperty("en").GetString()!, m.TryGetProperty("references", out var refs) ? Numbers(refs) : [])).ToArray();

            // The approved border uses the same seed in both languages.
            Picture($"schools/{key}", "Леся", PatternShape.Tile, key);
            var path = $"pictures/{key}/";
            var cover = Picture(path + "cover", label, PatternShape.Cover, key);
            Picture(path + "tile", label, PatternShape.Tile, key);
            Picture(path + "strip", label, PatternShape.Strip, key);
            var repeat = Artwork.Draw(label, new() { School = key, Shape = PatternShape.Cover, Scheme = PatternScheme.Repeat }, language);
            Write(path + "repeat.svg", repeat.Svg);
            Write(path + "repeat.txt", repeat.Text);
            schools.Add(new(data, label, motifs, Inks(cover.Pattern), Local("region"), Local("oblast"), Local("craft"),
                usage, [.. sources], references));
        }
    }

    // The engine reports the full five ink roles, including inks absent from a particular drawing.
    private static string[] Inks(Pattern pattern) => Regex.Matches(pattern.Explain(PatternLanguage.English), "#[a-fA-F0-9]{6}")
        .Select(match => match.Value).Take(5).ToArray();

    private string Summary(Tradition school, bool two = false)
    {
        var story = school.Data.Story.In(language);
        var sentences = Regex.Split(story, @"(?<=[.!?]) (?=\p{Lu}|\d)");
        var pair = string.Join(' ', sentences.Take(2));
        return two && pair.Length <= 160 ? pair : sentences[0];
    }

    private static string Motifs(Tradition school) => string.Join(", ", school.Motifs.Select(m => m.Name));
}
