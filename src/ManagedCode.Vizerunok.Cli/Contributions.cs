using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Cli;

internal static partial class Contributions
{
    internal static int Run(string action, string? folder, TextWriter output, TextWriter errors)
    {
        const string catalogue = "src/ManagedCode.Vizerunok/patterns";
        var root = Directory.Exists(catalogue) ? catalogue : "patterns";
        var folders = folder is null
            ? Directory.GetDirectories(root).Where(p => Path.GetFileName(p) != "_template").Order(StringComparer.Ordinal).ToArray()
            : [folder];
        if (folders.Length == 0) throw new InvalidDataException($"{root}: no pattern folders");
        var schools = new List<School>();
        foreach (var path in folders)
        {
            try
            {
                // Rendering is also used to review drawings that still need simplifying.
                var school = PatternReader.Folder(path, validateConstruction: action == "validate");
                CheckColors(school);
                if (action == "preview") Preview(school, path);
                schools.Add(school);
                output.WriteLine($"{school.Key}: {school.Motifs.Count} motifs, {school.Evidence.Status}");
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                errors.WriteLine(ex.Message);
            }
        }
        if (schools.Count != folders.Length) return 1;
        if (action == "tables")
        {
            var sorted = schools.OrderBy(s => s.Art.Order).ThenBy(s => s.Key, StringComparer.Ordinal).ToArray();
            Table("README.md", sorted, PatternLanguage.English);
            Table("README.uk.md", sorted, PatternLanguage.Ukrainian);
            SourceTitles(sorted);
        }
        output.WriteLine($"{schools.Count(s => s.Group == PatternGroup.Historical)} historical, {schools.Count(s => s.Group == PatternGroup.Modern)} modern.");
        return 0;
    }

    private static void CheckColors(School school)
    {
        var art = school.Art;
        foreach (var motif in art.Draw)
        {
            var path = $"{school.Key}/motifs/{motif.Info.Id}.json";
            try
            {
                foreach (var natural in new[] { false, true })
                {
                    var canvas = new Canvas();
                    motif.Render(canvas, 0, natural, art.Pen);
                    Check(canvas.Body(), natural);
                }
                foreach (var variant in motif.Variants)
                {
                    var canvas = new Canvas();
                    variant.Picture.Render(canvas, 0, true, art.Pen);
                    Check(canvas.Body(), true);
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or FormatException or IndexOutOfRangeException or ArgumentException)
            {
                throw new InvalidDataException($"{path}: drawing or palette failed: {ex.Message}", ex);
            }

            void Check(string body, bool natural)
            {
                var contacts = Scene.Mask(body);
                if (contacts.Area[0] == contacts.Area.Sum()) throw new InvalidDataException($"{path}: no visible ink");
                var palettes = natural ? art.Natural ?? art.Palettes : art.Palettes;
                foreach (var paint in natural && art.Managed is not null ? palettes.Concat(art.Managed) : palettes)
                {
                    var palette = Palette.Resolve(paint, contacts, art.Outlined);
                    foreach (var result in palette.Results)
                        if (!result.Passes)
                            throw new InvalidDataException($"{path}: {result.Vision} colour check failed for {string.Join(' ', paint.Colors)}");
                }
            }
        }
    }

    private static void Preview(School school, string path)
    {
        var dir = Directory.CreateDirectory(Path.Combine(path, "preview")).FullName;
        Draw("tile", PatternShape.Tile, null);
        Draw("band", PatternShape.Card, PatternScheme.Bands);
        Draw("repeat", PatternShape.Cover, PatternScheme.Repeat);

        void Draw(string file, PatternShape shape, PatternScheme? scheme)
        {
            const string name = "Lviv";
            var options = new PatternOptions
            {
                School = school.Key,
                Shape = shape,
                Scheme = scheme,
                Style = PatternStyle.Natural,
                Roundness = 0,
            };
            var pattern = PatternGenerator.Draw(name, NameKey.Normalize(name), [school], options, false);
            var basename = Path.Combine(dir, file);
            File.WriteAllText(basename + ".svg", pattern.Svg);
            File.WriteAllText(basename + ".txt", pattern.Explain(PatternLanguage.Ukrainian));
            File.WriteAllText(basename + ".en.txt", pattern.Explain(PatternLanguage.English));
        }
    }

    private static void SourceTitles(School[] schools)
    {
        const string file = "docs/Schools.md";
        var titles = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var source in schools.SelectMany(s => s.Bibliography))
            titles[source.Url.OriginalString] = source.TitleIn(PatternLanguage.English);

        // The guide has its own numbering and still cites some older editions.
        var guide = SourceLink().Replace(File.ReadAllText(file), match =>
        {
            var url = match.Groups[2].Value;
            return titles.TryGetValue(url, out var title) ? $"{match.Groups[1].Value}[{title}](<{url}>)" : match.Value;
        });
        File.WriteAllText(file, guide);
    }

    [GeneratedRegex(@"^(\d+\. )\[.*?\]\(<([^>]+)>\)", RegexOptions.Multiline)]
    private static partial Regex SourceLink();

    private static void Table(string file, School[] schools, PatternLanguage language)
    {
        const string start = "<!-- patterns:start -->", end = "<!-- patterns:end -->";
        var original = File.ReadAllText(file);
        var first = original.IndexOf(start, StringComparison.Ordinal);
        var last = original.IndexOf(end, StringComparison.Ordinal);
        if (first < 0 || last <= first) throw new InvalidDataException($"{file}: missing pattern table markers");
        var uk = language == PatternLanguage.Ukrainian;
        var table = new StringBuilder(original[..first]).Append(start).Append("\n\n");
        string Cell(LocalizedText value) => WebUtility.HtmlEncode(value.In(language)).Replace("|", "&#124;", StringComparison.Ordinal)
            .ReplaceLineEndings(" ");
        foreach (var group in Enum.GetValues<PatternGroup>())
        {
            table.Append("### ").Append(Reports.Heading(group, language)).Append("\n\n");
            var entries = schools.Where(s => s.Group == group).ToArray();
            if (entries.Length == 0)
            {
                table.Append(uk ? "Поки що немає записів.\n\n" : "No entries yet.\n\n");
                continue;
            }
            table.Append(uk ? "| Візерунок | Школа | Регіон | Свідчення | Застосування |" : "| Pattern | School | Region | Evidence | Use |")
                .Append("\n| --- | --- | --- | --- | --- |\n");
            foreach (var school in entries)
            {
                var path = $"src/ManagedCode.Vizerunok/patterns/{school.Key}";
                var tile = $"https://raw.githubusercontent.com/managedcode/Vizerunok/main/{path}/preview/tile";
                var link = $"https://github.com/managedcode/Vizerunok/blob/main/{path}/pattern.json";
                var title = Cell(school.Title);
                var evidence = school.Evidence.Author is { } author ? $"{Cell(author)}, {school.Evidence.Created}"
                    : school.Evidence.RecordedLater ? (uk ? "Записано пізніше" : "Recorded later")
                    : (uk ? "До 1950 року" : "Before 1950");
                table.Append($"| [<img width=\"80\" alt=\"{title}\" src=\"{tile}.svg\">]({tile}{(uk ? "" : ".en")}.txt) | ")
                    .Append($"[{title}]({link}) | {Cell(school.Region)} | {evidence} | {Cell(school.Usage)} |\n");
            }
            table.Append('\n');
        }
        File.WriteAllText(file, table.Append(original.AsSpan(last)).ToString());
    }
}
