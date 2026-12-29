using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using ManagedCode.Vizerunok;

namespace Atlas;

/// <summary>An ornament of the atlas with what the pages need besides its data folder.</summary>
internal sealed record Tradition(School Data, string Label, string[] Palette, string Land)
{
    internal string Thing => Data.Evidence.ObjectType;
    internal string Key => Data.Key;
    internal bool Modern => Data.Group == PatternGroup.Modern;
}

internal sealed partial class Edition(string root, string data, string url, PatternLanguage language)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly List<Tradition> schools = [];
    private readonly Dictionary<string, string[]> palettes = new(StringComparer.Ordinal);
    private string[] names = [];
    private readonly List<object> wearers = [];
    private string Prefix => T("", "uk/");
    internal string Lang => T("en", "uk");
    internal string BaseUrl => url + Prefix;
    internal IEnumerable<string> Paths => ["", "schools/", "kinds/", "patterns/", "create/", "about/", "faq/", "sources/", "terms/", .. schools.Select(s => $"schools/{s.Key}/")];

    /// <summary>The drawings that an image search should find with a page.</summary>
    internal IEnumerable<string> Pictures(string path) => path == "patterns/" ? schools.Select(s => $"patterns/{s.Key}.svg")
        : schools.Where(s => path == $"schools/{s.Key}/").SelectMany(s => new[] { $"patterns/{s.Key}.svg", $"pictures/{s.Key}/cover.svg" });

    private string T(string en, string uk) => language == PatternLanguage.English ? en : uk;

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
        using var samples = JsonDocument.Parse(File.ReadAllText("Atlas/names.json"));
        names = samples.RootElement.GetProperty(Lang).EnumerateArray().Select(n => n.GetString()!).ToArray();
        ReadSchools();
        for (var i = 0; i < names.Length; i++)
        {
            var pattern = Picture(i == 0 ? "cover" : $"names/{i}", names[i], PatternShape.Cover).Pattern;
            wearers.Add(new { keys = pattern.Schools.Select(school => school.Key), summary = pattern.Summary(language) });
        }

        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            var sample = PatternGenerator.Generate("Stryi", new PatternOptions { School = "volyn", Shape = PatternShape.Cover, Theme = theme });
            palettes.Add(theme.ToString().ToLowerInvariant(), Inks(sample));
        }
        Write("catalog.json", Json(schools.ToDictionary(s => s.Key, s => new
        {
            s.Label,
            title = s.Data.Title.In(language),
            modern = s.Modern,
            s.Land,
            s.Palette,
            schemes = s.Data.Schemes.Select(v => v.ToString().ToLowerInvariant()),
            sources = s.Data.Bibliography.Select(b => new { name = b.TitleIn(language), url = b.Url.AbsoluteUri }),
        })));
        WriteData();
        WriteGuides();
    }

    private void ReadSchools()
    {
        foreach (var entry in Schools.All.OrderBy(s => s.Group).ThenBy(s => s.Longitude))
        {
            var key = entry.Key;
            var label = entry.Label.In(language);
            using var folder = JsonDocument.Parse(File.ReadAllText($"../ManagedCode.Vizerunok/patterns/{key}/pattern.json"));
            var palette = folder.RootElement.GetProperty("palettes")[0];
            string[] inks = [.. new[] { "ground", "main", "second", "accent", "line" }.Select(role => palette.GetProperty(role).GetString()!.ToLowerInvariant())];

            var motifs = Motifs(entry, label, inks);
            Write($"schools/{key}.svg", motifs[0].Svg);
            Write($"schools/{key}.txt", motifs[0].Text);
            File.WriteAllBytes(Path.Combine(root, Prefix, $"schools/{key}.png"), ShareCard.Thumbnail(motifs[0].Svg, 200));
            var path = $"pictures/{key}/";
            for (var i = 0; i < motifs.Length; i++)
            {
                Write($"{path}{i + 1}.svg", motifs[i].Svg);
                Write($"{path}{i + 1}.txt", motifs[i].Text);
            }

            var name = Names(label).Take(200).FirstOrDefault(n =>
                First(PatternGenerator.Generate(n, new PatternOptions { School = key, Shape = PatternShape.Cover }), inks)) ?? label;
            Picture(path + "cover", name, PatternShape.Cover, key);
            // Both languages offer the same seamless tile, so its name is the key of the ornament.
            var repeated = Enumerable.Range(1, 200).Select(n => n == 1 ? key : $"{key} {n}").FirstOrDefault(n =>
                First(PatternGenerator.Generate(n, new PatternOptions { School = key, Shape = PatternShape.Tile }), inks)) ?? key;
            Picture($"patterns/{key}", repeated, PatternShape.Tile, key);
            Picture(path + "strip", name, PatternShape.Strip, key);
            var repeat = Artwork.Draw(name, new() { School = key, Shape = PatternShape.Cover, Scheme = PatternScheme.Repeat }, language);
            Write(path + "repeat.svg", repeat.Svg);
            Write(path + "repeat.txt", repeat.Text);
            var sewn = Artwork.Draw(name, new() { School = key, Shape = PatternShape.Strip, Scheme = PatternScheme.Repeat, Grid = 1, Variety = 3 }, language);
            Write(path + "shirt.svg", sewn.Svg);
            Write(path + "shirt.txt", sewn.Text);
            schools.Add(new(entry, label, [.. inks.Distinct()], Land(entry)));
        }
    }

    /// <summary>The name of the ornament first, then people, then pairs of people.</summary>
    private IEnumerable<string> Names(string label) => names.Prepend(label).Concat(
        from step in Enumerable.Range(1, names.Length - 1)
        from i in Enumerable.Range(0, names.Length)
        select $"{names[i]} {T("and", "та")} {names[(i + step) % names.Length]}");

    /// <summary>The first palette of a data folder holds the colours that the sources describe.</summary>
    private static bool First(Pattern pattern, string[] palette)
    {
        var inks = Inks(pattern);
        return inks[0].Equals(palette[0], StringComparison.OrdinalIgnoreCase) && inks.Contains(palette[1], StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// One tile for every motif, in the order of the data folder. The name decides which motif a tile gets,
    /// so the names are tried in turn until each motif has appeared, in the first palette if possible.
    /// </summary>
    private Artwork[] Motifs(School school, string label, string[] palette)
    {
        var (best, any) = (new string?[school.Motifs.Count], new string?[school.Motifs.Count]);
        // Variants of one motif share a description, and their outlines tell them apart.
        var outlines = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var name in Names(label).Take(600))
        {
            if (!best.Contains(null)) break;
            var tile = PatternGenerator.Generate(name, new PatternOptions { School = school.Key });
            var outline = Regex.Replace(tile.Svg, "#[a-fA-F0-9]{6}", "");
            if (!outlines.TryGetValue(outline, out var motif))
            {
                var text = tile.Explain(PatternLanguage.English);
                motif = Enumerable.Range(0, any.Length).FirstOrDefault(m => any[m] is null && text.Contains(school.Motifs[m].Description.English, StringComparison.Ordinal), -1);
                if (motif < 0) continue;
                outlines.Add(outline, motif);
            }

            any[motif] ??= name;
            if (best[motif] is null && First(tile, palette)) best[motif] = name;
        }

        return [.. best.Select((name, i) => Artwork.Draw(name ?? any[i] ?? throw new InvalidDataException($"{school.Key}: motif {i + 1} is never drawn"),
            new() { School = school.Key }, language))];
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

    private string Motifs(Tradition school) => string.Join(", ", school.Data.Motifs.Select(m => (m.Name ?? m.Description).In(language).TrimEnd('.')));
}
