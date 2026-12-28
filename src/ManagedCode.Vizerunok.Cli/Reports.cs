using System.Globalization;
using System.Text.Json;

namespace ManagedCode.Vizerunok.Cli;

internal static class Reports
{
    internal static void ListSchools(TextWriter output, PatternLanguage language, bool json)
    {
        var rows = Schools.All.Select(s => new SchoolRow(s.Key, s.Title.In(language), s.Place.In(language))).ToArray();
        if (json)
        {
            output.WriteLine(JsonSerializer.Serialize(rows, CliJson.Context.SchoolRowArray));
            return;
        }

        foreach (var row in rows)
        {
            output.WriteLine($"{row.Key}\t{row.Title}\t{row.Place}");
        }
    }

    internal static void ListPalettes(TextWriter output, string color, PatternLanguage language, bool json)
    {
        var rows = PaletteGenerator.Generate(color).Select(p => new PaletteRow(p.Primary, Program.Key(p.Harmony),
            Program.Key(p.Ground), p.Background, p.Main, p.Second, p.Accent, p.Outline, p.Adjusted, p.Describe(language))).ToArray();
        if (json)
        {
            output.WriteLine(JsonSerializer.Serialize(rows, CliJson.Context.PaletteRowArray));
            return;
        }

        foreach (var row in rows)
            output.WriteLine($"{row.Harmony}\t{row.Ground}\t{row.Background} {row.Main} {row.Second} {row.Accent} {row.Outline}\t{row.Description}");
    }

    internal static int Check(TextWriter output, string? key, bool json)
    {
        var schools = key is null ? Schools.All.Select(s => s.Key) : [string.Join('+', key.Split('+').Select(k => Schools.Get(k).Key))];
        var visions = Enum.GetValues<ColorVision>();
        var rows = (from school in schools
                    from theme in Enum.GetValues<PatternTheme>()
                    select Measure(school, theme, visions)).ToArray();
        if (json)
        {
            output.WriteLine(JsonSerializer.Serialize(rows, CliJson.Context.CheckRowArray));
        }
        else
        {
            output.WriteLine($"School\tTheme\tStyle\t{string.Join('\t', visions)}\tResult");
            foreach (var row in rows)
            {
                foreach (var style in row.Styles)
                {
                    var values = style.Contrast.Values.Select(ratio => ratio?.ToString("F2", CultureInfo.InvariantCulture) ?? "n/a");
                    output.WriteLine($"{row.School}\t{row.Theme}\t{style.Style}\t{string.Join('\t', values)}\t{(style.Passes ? "pass" : "fail")}");
                }
            }
        }

        return rows.All(row => row.Passes) ? 0 : 1;
    }

    private static CheckRow Measure(string school, PatternTheme theme, ColorVision[] visions)
    {
        var options = new PatternOptions { Schools = school.Split('+'), Theme = theme };
        var styles = Enum.GetValues<PatternStyle>().Select(style => MeasureStyle(
            options with { Style = style }, visions)).ToArray();
        // Keep the original abstract summary for existing JSON clients.
        return new CheckRow(school, theme.ToString().ToLowerInvariant(), styles[0].Contrast, styles.All(s => s.Passes), styles);
    }

    private static StyleCheck MeasureStyle(PatternOptions options, ColorVision[] visions)
    {
        string[] names = ["Олена", "Київ", "ManagedCode", "Vizerunok", "dotnet"];
        var calm = options with { Shape = PatternShape.Card, Calm = 0.6, Roundness = 1 };
        var reports = names.SelectMany(name => new[]
        {
            PatternGenerator.Generate(name, options).Accessibility,
            PatternGenerator.Generate(name, calm).Accessibility,
        }).Concat(Enum.GetValues<PatternScheme>().Select((scheme, i) =>
            PatternGenerator.Generate(names[i], options with
            {
                Shape = PatternShape.Cover,
                Scheme = scheme,
                Grid = i == 0 ? 8 : 3,
                Variety = 4,
                Arrangement = scheme == PatternScheme.Repeat ? PatternArrangement.Brick : null,
            }).Accessibility)).ToArray();
        var difference = new Dictionary<string, double>();
        var contrast = new Dictionary<string, double?>();
        foreach (var vision in visions)
        {
            var samples = reports.Select(report => report.Results.SingleOrDefault(r => r.Vision == vision)).ToArray();
            difference[vision.ToString()] = samples.Min(s => s?.ColorDifference ?? 0);
            contrast[vision.ToString()] = samples.Any(sample => sample is null) ? null : samples.Min(sample => sample!.ShapeContrast);
        }

        var passes = reports.All(report => report.Passes) && contrast.Values.All(ratio => ratio.HasValue);
        return new StyleCheck(options.Style.ToString().ToLowerInvariant(), contrast, difference, passes);
    }
}
