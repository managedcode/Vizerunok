using System.CommandLine;
using System.CommandLine.Help;
using System.CommandLine.Parsing;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace ManagedCode.Vizerunok.Cli;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        using var input = Console.OpenStandardInput();
        if (!Console.IsOutputRedirected) return await RunAsync(args, input, Console.Out, Console.Error);

        // A single batch item can contain hundreds of kilobytes of SVG.
        // Keep each item visible to the reader without hundreds of tiny writes.
        await using var output = new StreamWriter(Console.OpenStandardOutput(), Console.OutputEncoding, 16 * 1024) { AutoFlush = true };
        return await RunAsync(args, input, output, Console.Error);
    }

    internal static async Task<int> RunAsync(string[] args, Stream stdin, TextWriter stdout, TextWriter stderr)
    {
        var names = new Argument<string[]>("name") { Arity = ArgumentArity.OneOrMore };
        var label = new Argument<string>("label");
        var value = new Argument<string?>("value") { Arity = ArgumentArity.ZeroOrOne };
        var input = new Argument<string>("input.json|-");
        var school = new Option<string[]>("--school")
        {
            Arity = ArgumentArity.OneOrMore,
            Description = "Mix 1–5 keys (a+b or repeat --school). First leads.",
        };
        var shape = new Option<string>("--shape").AcceptOnlyFromAmong("tile", "card", "cover", "strip");
        var scheme = new Option<string>("--scheme") { Description = "Layout. Letters stitches a name on any shape and is the default for a name alone." }
            .AcceptOnlyFromAmong("repeat", "bands", "medallion", "radial", "axis", "letters");
        var variation = new Option<int>("--variation") { HelpName = "0..9999", Description = "Vary the drawing within the same schools. Default 0." };
        var grid = new Option<int?>("--grid") { HelpName = "1|2|3|4|6|8", Description = "Main tiles across. A grid alone repeats a square." };
        var variety = new Option<int?>("--variety") { HelpName = "1..5", Description = "Maximum motifs, at least one per school." };
        var arrangement = new Option<string>("--arrangement") { Description = "Repeat only. Use straight on odd grids." }
            .AcceptOnlyFromAmong("straight", "checkerboard", "brick", "mirror");
        var figure = new Option<string>("--figure")
        {
            Description = "Match the motifs to a figure (default any). A named school with no match keeps its own motifs.",
        }.AcceptOnlyFromAmong("any", "round", "square", "triangular");
        var subject = new Option<string>("--subject") { Description = "What the main motif shows." }
            .AcceptOnlyFromAmong("any", "geometric", "plants", "animals", "things");
        var mix = new Option<string>("--mix") { Description = "One school, a historical blend or a free fantasy." }
            .AcceptOnlyFromAmong("one", "blend", "free");
        var styles = new Option<int?>("--styles") { HelpName = "2|3|4|5", Description = "Schools in a blend or free mix." };
        var invent = new Option<bool?>("--invent") { Description = "Try mirrored pieces of motifs. Use false to keep every motif whole." };
        var theme = new Option<string>("--theme")
        {
            Description = string.Join(", ", Enum.GetValues<PatternTheme>().Select(Key)),
        };
        var style = new Option<string>("--style").AcceptOnlyFromAmong("abstract", "natural");
        var roundness = new Option<string>("--roundness") { HelpName = "0..1", Description = "Defaults to 1 for round and 0 otherwise" };
        var calm = new Option<string>("--calm") { HelpName = "0..1" };
        var css = new Option<string>("--css-class");
        var color = new Option<string>("--color") { HelpName = "#RRGGBB" };
        var harmony = new Option<string>("--harmony")
        {
            Description = "With --color. " + string.Join(", ", Enum.GetValues<PaletteHarmony>().Select(Key)),
        };
        var ground = new Option<string>("--ground") { Description = "With --harmony. Light (default), dark or primary." };
        var language = new Option<PatternLanguage?>("--language")
        {
            Description = "Story language. Defaults to Ukrainian for names with a Cyrillic letter and English otherwise. Schools default to English.",
        }.AcceptOnlyFromAmong("english", "ukrainian");
        var output = new Option<string>("--output") { HelpName = "dir" };
        var json = new Option<bool>("--json") { Description = "Write JSON to standard output" };

        const string Example = "vizerunok generate Lviv --shape cover --scheme repeat --grid 4 --variety 2 --arrangement brick";
        var generate = new Command("generate", "Draw a pattern for each name. Example: " + Example)
            { names, school, shape, scheme, variation, grid, variety, arrangement, figure, subject, mix, styles, invent, style, roundness, calm, theme, color, harmony, ground, css, language, output };
        var surprise = new Command("surprise", "Draw a random numbered pattern. Defaults to a cover.")
            { school, shape, scheme, variation, grid, variety, arrangement, figure, subject, mix, styles, invent, style, roundness, calm, theme, color, harmony, ground, css, language, output };
        var badge = new Command("badge", "Draw a badge with an optional value")
            { label, value, school, shape, scheme, variation, grid, variety, arrangement, figure, subject, mix, styles, invent, style, roundness, calm, theme, color, harmony, ground, css, language, output };
        var batch = new Command("batch", "Read a JSON array from a file or stdin (-). Each item needs a name and accepts subject, mix, styles, invent, scheme, variation, grid, variety and arrangement. Optional figure selects any, round, square or triangular motifs. Give neighbours the same group string to spread schools across names.")
            { input, output, json, language };
        var group = new Option<PatternGroup?>("--group") { Description = "List just one pattern group." }
            .AcceptOnlyFromAmong("historical", "modern");
        var schools = new Command("schools", "List historical and modern schools with their keys and places") { json, language, group };
        var palettes = new Command("palettes", "List checked palettes for one primary color")
            { color, json, language };
        var check = new Command("check", "Check palette contrast for every theme") { school, json };
        var folder = new Argument<string?>("folder") { Arity = ArgumentArity.ZeroOrOne };
        var target = new Argument<string>("folder");
        var validate = new Command("validate", "Check one pattern folder or the entire catalogue") { folder };
        var preview = new Command("preview", "Write a tile, band and repeat with stories in both languages") { target };
        var tables = new Command("tables", "Refresh both README tables and the English guide's source titles");
        validate.SetAction(result => Contributions.Run(validate.Name, result.GetValue(folder), stdout, stderr));
        preview.SetAction(result => Contributions.Run(preview.Name, result.GetRequiredValue(target), stdout, stderr));
        tables.SetAction(_ => Contributions.Run(tables.Name, null, stdout, stderr));
        var root = new Command("vizerunok", "Give a name its own Ukrainian folk pattern. Example: " + Example)
            { new HelpOption { Recursive = true }, new VersionOption(), generate, surprise, badge, batch, PictureConverter.Command(), schools, palettes, check, validate, preview, tables };

        string? SchoolKeys(ParseResult result) =>
            result.GetValue(school) is { Length: > 0 } keys ? string.Join('+', keys) : null;

        PatternOptions Style(ParseResult result) => Options(SchoolKeys(result), result.GetValue(shape),
            result.GetValue(theme), result.GetValue(color), result.GetValue(css), result.GetValue(style),
            Number(result.GetValue(roundness), "roundness"), Number(result.GetValue(calm), "calm") ?? 0, result.GetValue(figure),
            harmony: result.GetValue(harmony), ground: result.GetValue(ground),
            scheme: result.GetValue(scheme), grid: result.GetValue(grid), variety: result.GetValue(variety), arrangement: result.GetValue(arrangement),
            subject: result.GetValue(subject), mix: result.GetValue(mix), styles: result.GetValue(styles), invent: result.GetValue(invent), variation: result.GetValue(variation));

        generate.SetAction(result =>
        {
            var files = new PictureFiles(result.GetValue(output) ?? ".");
            var options = Style(result);
            foreach (var name in result.GetRequiredValue(names))
            {
                files.Write(PatternGenerator.Generate(name, options), result.GetValue(language));
            }
        });
        surprise.SetAction(result =>
        {
            var pattern = PatternGenerator.Surprise(Style(result));
            new PictureFiles(result.GetValue(output) ?? ".").Write(pattern, result.GetValue(language));
            stdout.WriteLine(pattern.Name);
        });
        badge.SetAction(result =>
        {
            var name = result.GetRequiredValue(label);
            var options = Style(result);
            var badgeValue = result.GetValue(value);
            var svg = PatternGenerator.GenerateBadge(name, badgeValue, options, out var tile);
            var story = Story.Write(tile, result.GetValue(language) ?? tile.DefaultLanguage, (options.Shape, badgeValue));
            new PictureFiles(result.GetValue(output) ?? ".").Write(name, options.Shape, svg, story);
        });
        batch.SetAction((result, token) =>
        {
            var directory = result.GetValue(output);
            if (result.GetValue(json) == (directory is not null))
            {
                throw new ArgumentException("Choose exactly one of --output or --json");
            }

            return Batch.RunAsync(result.GetRequiredValue(input), directory, result.GetValue(language), stdin, stdout, token);
        });
        schools.SetAction(result => Reports.ListSchools(stdout, Schools.All, result.GetValue(language) ?? PatternLanguage.English,
            result.GetValue(json), result.GetValue(group)));
        palettes.SetAction(result => Reports.ListPalettes(stdout,
            result.GetValue(color) ?? throw new ArgumentException("Specify --color '#RRGGBB'"),
            result.GetValue(language) ?? PatternLanguage.English, result.GetValue(json)));
        check.SetAction(result => Reports.Check(stdout, SchoolKeys(result), result.GetValue(json)));

        try
        {
            var parsed = root.Parse(args, new ParserConfiguration { ResponseFileTokenReplacer = null });
            if (parsed.Errors.Count > 0)
            {
                return Error(stderr, parsed.Errors[0].Message, 2);
            }

            // Variadic arguments can otherwise consume misspelled options as names.
            foreach (var token in parsed.Tokens.TakeWhile(t => t.Type != TokenType.DoubleDash))
            {
                if (token.Type == TokenType.Argument && token.Value.StartsWith("--", StringComparison.Ordinal))
                {
                    return Error(stderr, $"Unknown option '{token.Value}'", 2);
                }
            }

            return await parsed.InvokeAsync(new InvocationConfiguration
            {
                Output = stdout,
                Error = stderr,
                EnableDefaultExceptionHandler = false,
            });
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            return Error(stderr, ex.Message, ex is ArgumentException ? 2 : 1);
        }
    }

    private static double? Number(string? text, string field) =>
        text is null ? null : double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new ArgumentException($"Use a number from 0 to 1 for {field}");

    internal static PatternOptions Options(string? school, string? shape, string? theme, string? color, string? cssClass = null,
        string? style = null, double? roundness = null, double calm = 0, string? figure = null, string[]? schools = null,
        string? harmony = null, string? ground = null,
        string? scheme = null, int? grid = null, int? variety = null, string? arrangement = null,
        string? subject = null, string? mix = null, int? styles = null, bool? invent = null, int variation = 0)
    {
        if (color is not null && (color.Length != 7 || color[0] != '#' || !color.Skip(1).All(char.IsAsciiHexDigit)))
        {
            throw new ArgumentException("Use a color in #RRGGBB format");
        }

        if (school?.Contains('+') == true)
        {
            if (schools is not null) throw new ArgumentException("Specify a mix in either school or schools.");
            schools = school.Split('+');
            school = null;
        }
        var options = new PatternOptions
        {
            School = school,
            Schools = schools,
            Scheme = scheme is null ? null : Choice<PatternScheme>(scheme, "scheme"),
            Grid = grid,
            Variety = variety,
            Arrangement = arrangement is null ? null : Choice<PatternArrangement>(arrangement, "arrangement"),
            Figure = Choice<PatternFigure>(figure, "figure"),
            Subject = Choice<PatternSubject>(subject, "subject"),
            Styles = styles,
            Variation = variation,
            Invent = invent,
            Harmony = harmony is null ? null : PaletteChoice<PaletteHarmony>(harmony, "harmony"),
            Ground = ground is null ? null : Choice<PaletteGround>(ground, "ground"),
            Style = Choice<PatternStyle>(style, "style"),
            Roundness = roundness,
            Calm = calm,
            Color = color,
            CssClass = cssClass,
        };
        if (mix is not null) options = options with { Mix = Choice<PatternMix>(mix, "mix") };
        if (shape is not null) options = options with { Shape = Choice<PatternShape>(shape, "shape") };
        return theme is null ? options : options with { Theme = PaletteChoice<PatternTheme>(theme, "theme") };
    }

    internal static string Key<T>(T value) where T : struct, Enum =>
        JsonNamingPolicy.KebabCaseLower.ConvertName(value.ToString());

    private static T PaletteChoice<T>(string? text, string field) where T : struct, Enum
    {
        if (text?.Contains('-') == true)
        {
            foreach (var value in Enum.GetValues<T>())
                if (Key(value).Equals(text, StringComparison.OrdinalIgnoreCase)) return value;
        }
        return Choice<T>(text, field);
    }

    internal static T Choice<T>(string? text, string field) where T : struct, Enum =>
        text is null ? default :
        Enum.TryParse<T>(text, true, out var choice) && text.Equals(Enum.GetName(choice), StringComparison.OrdinalIgnoreCase)
            ? choice
            : throw new ArgumentException($"Unknown {field} '{text}'");

    private static int Error(TextWriter writer, string message, int code)
    {
        // Keep punctuation inside quoted values, but omit extra advice and parameter names.
        var sentence = message.ReplaceLineEndings(" ").Replace('\t', ' ');
        var quoted = false;
        for (var i = 0; i + 1 < sentence.Length; i++)
        {
            if (sentence[i] == '\'')
            {
                quoted = !quoted;
            }
            else if (!quoted && sentence[i] == '.' && sentence[i + 1] == ' ')
            {
                sentence = sentence[..i];
                break;
            }
        }

        writer.WriteLine(sentence.TrimEnd('.', ' ') + ".");
        return code;
    }
}
