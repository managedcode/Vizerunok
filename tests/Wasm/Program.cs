using System.Text.Json;
using ManagedCode.Vizerunok;

string[] names = ["Соломія Крушельницька", "І\u0308вга", "O'Neil & <Петро>", " 👩🏽‍💻 ", "é", "e\u0301", "한글", "張偉", "مريم", "İıΣς", "А\0Б", "A\nB", new('ї', 513)];
var keys = Schools.All.Select(s => s.Key).ToArray();
var selections = keys.Append("").Concat([string.Join('+', keys[..2]), string.Join('+', keys[^3..]), string.Join('+', keys[..4]), string.Join('+', keys[^5..])]);
var themes = Enum.GetValues<PatternTheme>();
var figures = Enum.GetValues<PatternFigure>();
var cases = from style in Enum.GetValues<PatternStyle>()
            from selection in selections
            from shape in Enum.GetNames<PatternShape>().Append("badge")
            select (style, selection, shape);

Console.WriteLine(JsonSerializer.Serialize(Schools.All.Select(s => new
{
    key = s.Key,
    en = s.Title.English,
    uk = s.Title.Ukrainian,
    group = s.Group.ToString().ToLowerInvariant(),
})));
var count = 0;
foreach (var (style, selection, shape) in cases)
{
    var i = count++;
    var name = names[i % names.Length];
    var badge = shape == "badge";
    var options = new PatternOptions
    {
        School = keys.Contains(selection) ? selection : null,
        Schools = selection.Contains('+') ? selection.Split('+') : null,
        Shape = badge ? PatternShape.Tile : Enum.Parse<PatternShape>(shape),
        Style = style,
        Figure = figures[i % figures.Length],
        Roundness = i % 11 / 10.0,
        Calm = i % 7 / 6.0,
        Theme = themes[i % themes.Length],
        Color = i % 17 == 0 ? "#0ba3DF" : null,
    };
    foreach (var language in Enum.GetValues<PatternLanguage>())
    {
        var art = Artwork.Draw(name, options, language, badge);
        object[] request = [name, selection, shape.ToLowerInvariant(), style.ToString().ToLowerInvariant(),
            options.Figure.ToString().ToLowerInvariant(), options.Roundness.Value, options.Calm,
            options.Theme.ToString().ToLowerInvariant(), options.Color ?? "", language == PatternLanguage.Ukrainian];
        string[] expected = [art.Svg, art.Pattern.School.Key, art.Text, .. art.Pattern.Accessibility.Results.Select(result =>
            FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
        Console.WriteLine(JsonSerializer.Serialize(new { request, expected }));

        var pattern = art.Pattern;
        var resolved = pattern.Options;
        var settings = new
        {
            scheme = resolved.Scheme?.ToString(),
            grid = resolved.Grid,
            variety = resolved.Variety,
            arrangement = resolved.Arrangement?.ToString(),
        };
        request = [.. request, settings];
        Extended(request, expected, pattern, language);
    }
}

foreach (var mix in Enum.GetValues<PatternMix>())
{
    foreach (var subject in Enum.GetValues<PatternSubject>())
    {
        foreach (var language in Enum.GetValues<PatternLanguage>())
        {
            var uk = language == PatternLanguage.Ukrainian;
            var options = new PatternOptions
            {
                Shape = PatternShape.Cover,
                Mix = mix,
                Styles = mix == PatternMix.One ? null : 5,
                Variation = 97,
                Subject = subject,
                Invent = !uk,
                Roundness = 0,
            };
            const string Name = "№ 18";
            var art = Artwork.Draw(Name, options, language);
            var settings = new
            {
                mix = mix.ToString().ToLowerInvariant(),
                styles = options.Styles,
                variation = options.Variation,
                subject = subject.ToString().ToLowerInvariant(),
                invent = options.Invent,
            };
            object[] request = [Name, "", "cover", "abstract", "any", 0, 0, "", "", uk, settings];
            string[] fields = [art.Svg, art.Pattern.School.Key, art.Text, .. art.Pattern.Accessibility.Results.Select(result =>
                FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
            Extended(request, fields, art.Pattern, language);
        }
    }
}

foreach (var name in new[] { "Ілля Коваленко", "Данило", "123", "КС", "ks", "Bóhdan", "Оксана + Тарас", "Анастасія + Ія", "Соломія Крушельницька", "Ю & Ж", "Shch zgh-7", "👩🏽‍💻", "東京", "مريم" })
{
    foreach (var language in Enum.GetValues<PatternLanguage>())
    {
        var uk = language == PatternLanguage.Ukrainian;
        var schools = name == "Ю & Ж" ? keys[..2] : Array.Empty<string>();
        var options = new PatternOptions
        {
            Schools = schools.Length == 0 ? null : schools,
            Shape = PatternShape.Cover,
            Scheme = PatternScheme.Letters,
            Variation = uk ? 9999 : 0,
        };
        var art = Artwork.Draw(name, options, language);
        object[] request = [name, schools, "cover", "abstract", "any", 0, 0, "", "", uk, new { scheme = "letters", variation = options.Variation, summary = true }];
        string[] fields = [art.Svg, art.Pattern.School.Key, art.Text, .. art.Pattern.Accessibility.Results.Select(result =>
            FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
        Extended(request, fields, art.Pattern, language, summary: true);
    }
}

static void Extended(object[] request, string[] fields, Pattern pattern, PatternLanguage language, bool summary = false)
{
    var resolved = pattern.Options;
    var letters = string.Join(' ', pattern.Letters.Select(sign =>
    {
        // Three ternary cells per base-27 digit, 27 digits per 9 by 9 sign.
        var code = string.Concat(sign.Sign.Chunk(3).Select(cells =>
            "0123456789abcdefghijklmnopq"[cells.Aggregate(0, (n, cell) => n * 3 + cell - '0')]));
        var kind = sign.Number == 0 ? 's' : sign.IsDigit ? 'd' : sign.IsVowel ? 'v' : 'c';
        var typed = sign.Typed.Replace(" ", "%20", StringComparison.Ordinal).Replace("\n", "%0A", StringComparison.Ordinal);
        return FormattableString.Invariant($"{typed}:{sign.Letter}:{sign.Number}:{kind}:{code}");
    }));
    var homeland = JsonSerializer.Serialize(pattern.Homelands.ToDictionary(pair => pair.Key, pair => pair.Value switch
    {
        { Source: { } url } h => (object)new { region = h.Oblast, url = url.OriginalString, why = h.Why!.In(language) },
        { Letter: char letter } => new { letter },
        _ => new { catalogue = true },
    }, StringComparer.Ordinal));
    string[] caption = summary ? [pattern.Summary(language)] : [];
    string[] expected = [.. fields, resolved.Scheme?.ToString().ToLowerInvariant() ?? "", FormattableString.Invariant($"{resolved.Grid}"),
        FormattableString.Invariant($"{resolved.Variety}"), resolved.Arrangement?.ToString().ToLowerInvariant() ?? "",
        string.Join(' ', pattern.Motifs.Select(m => FormattableString.Invariant($"{m.School.Key}/{m.Number}") +
            (m.Offset is { } offset ? FormattableString.Invariant($"~{offset.X},{offset.Y}") : ""))),
        pattern.IsSeamless ? "true" : "false", letters, homeland, .. caption, .. pattern.Schools.Select(s => s.Key)];
    Console.WriteLine(JsonSerializer.Serialize(new { request, expected }));
}
