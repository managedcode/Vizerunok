using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed record Motif(string Name, string Description);
internal sealed record Example(string Name, string Theme, string School, string Src);
internal sealed record Tradition(School Data, string Label, Motif[] Motifs, string[] Palette, string PinColor)
{
    public string Key => Data.Key;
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
        Write(path + ".svg", art.Svg);
        Write(path + ".txt", art.Text);
        return art;
    }

    internal void Publish()
    {
        using var samples = JsonDocument.Parse(File.ReadAllText("Prerender/names.json"));
        names = samples.RootElement.GetProperty(Lang).EnumerateArray().Select(n => n.GetString()!).ToArray();
        var themes = Enum.GetValues<PatternTheme>().Where(t => t != PatternTheme.Mono).ToArray();
        var random = new Random(42);
        var examples = new List<Example>(names.Length);
        Artwork DrawExample(int i)
        {
            var theme = themes[i % themes.Length];
            var path = i == 0 ? "cover" : $"names/{i}";
            var art = Picture(path, names[i], PatternShape.Cover, theme: theme);
            examples.Add(new(names[i], theme.ToString().ToLowerInvariant(), art.Pattern.School.Key, path + ".svg"));
            return art;
        }

        var opening = DrawExample(0);
        for (var i = 1; i < names.Length; i++)
        {
            // Keep the static cover traditional. Mix each following set reproducibly.
            if (i % themes.Length == 0)
            {
                var previous = themes[^1];
                do random.Shuffle(themes); while (themes[0] == previous);
            }
            DrawExample(i);
        }

        ReadSchools();
        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            var sample = PatternGenerator.Generate("Леся", new PatternOptions { Shape = PatternShape.Cover, Theme = theme });
            palettes.Add(theme.ToString().ToLowerInvariant(), Colors(sample.Svg));
        }
        palettes["traditional"] = schools.Single(s => s.Key == examples[0].School).Palette;

        Page("", HomeTitle, Description, Keywords, Home(opening, examples), Application());
        Page("schools/", $"{HubTitle} | {Brand}", HubLead, Keywords, Hub());
        foreach (var school in schools)
        {
            var title = school.Data.Title.In(language);
            var heading = T($"{title}: motifs, colors, history", $"{title}: мотиви, кольори, історія");
            Page($"schools/{school.Key}/", $"{heading} | {Brand}", Summary(school, two: true),
                $"{title}, {school.Data.Place.In(language)}, {Motifs(school)}", Article(school), ArticleData(school));
        }
        WriteGuides();
    }

    private void ReadSchools()
    {
        using var labels = JsonDocument.Parse(File.ReadAllText("Prerender/schools.json"));
        using var stream = typeof(Schools).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.Data.Facts.json")!;
        using var facts = JsonDocument.Parse(stream);
        foreach (var data in Schools.All)
        {
            var key = data.Key;
            var label = labels.RootElement.TryGetProperty(key, out var item) ? item.GetProperty(Lang).GetString()! : data.Title.In(language);
            var motifs = facts.RootElement.GetProperty("traditions").GetProperty(key).GetProperty("motifs")
                .EnumerateArray().Select(m => new Motif(m.GetProperty(Lang).GetString()!,
                    m.GetProperty("description").GetProperty(Lang).GetString()!)).ToArray();

            // The approved border uses the same seed in both languages.
            var tile = Picture($"schools/{key}", "Леся", PatternShape.Tile, key);
            var path = $"pictures/{key}/";
            Picture(path + "cover", label, PatternShape.Cover, key);
            Picture(path + "tile", label, PatternShape.Tile, key);
            Picture(path + "card", label, PatternShape.Card, key);
            Picture(path + "strip", label, PatternShape.Strip, key);
            Picture(path + "badge", label, PatternShape.Tile, key, badge: true);
            var sample = PatternGenerator.Generate(key, new PatternOptions { Shape = PatternShape.Cover, School = key });
            // Use the tile's ground color unless it is very light, then use its first contrasting thread.
            var colors = Colors(tile.Svg);
            var pin = colors.FirstOrDefault(c => Convert.FromHexString(c[1..]).Min() < 150) ?? colors[0];
            schools.Add(new(data, label, motifs, Colors(sample.Svg), pin));
        }
    }

    private static string[] Colors(string svg) => Regex.Matches(svg, "(?<=\")#[a-fA-F0-9]{6}(?=\")")
        .Select(match => match.Value).Distinct(StringComparer.Ordinal).Take(5).ToArray();

    private string Summary(Tradition school, bool two = false)
    {
        var story = school.Data.Story.In(language);
        var sentences = Regex.Split(story, @"(?<=[.!?]) (?=\p{Lu}|\d)");
        var pair = string.Join(' ', sentences.Take(2));
        return two && pair.Length <= 160 ? pair : sentences[0];
    }

    private static string Motifs(Tradition school) => string.Join(", ", school.Motifs.Select(m => m.Name));
}
