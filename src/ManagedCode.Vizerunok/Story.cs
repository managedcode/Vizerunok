using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok;

internal static class Story
{
    internal static string Write(Pattern pattern, PatternLanguage language, (PatternShape Shape, string? Value)? badge = null)
    {
        var uk = language == PatternLanguage.Ukrainian;
        string Number(string value) => uk ? value.Replace('.', ',') : value;
        var school = pattern.School;
        var options = pattern.Options;
        var drawing = pattern.Drawing;
        var story = new StringBuilder();
        void Line(string text = "") => story.Append(text).Append('\n');
        Line(uk ? $"«{pattern.Name}» · {school.Title.Ukrainian}" : $"“{pattern.Name}” · {school.Title.English}");
        foreach (var entry in pattern.Schools)
        {
            var title = pattern.Schools.Count > 1 ? entry.Title.In(language) + " · " : "";
            var place = entry.Place.In(language);
            var evidence = entry.Evidence;
            if (entry.Group == PatternGroup.Historical)
            {
                Line(title + (uk ? $"Історичний візерунок · {place}" : $"Historical pattern · {place}"));
                if (evidence.RecordedLater && evidence.Earliest?.Year is int year)
                {
                    var era = year < 0 ? (uk ? " до н. е" : " BCE") : "";
                    Line(uk ? $"Традицію записано {Math.Abs(year)} року{era}."
                            : $"The tradition was written down in {Math.Abs(year)}{era}.");
                }
                continue;
            }
            Line(title + (uk ? $"Сучасний візерунок · {place}" : $"Modern pattern · {place}"));
            Line(uk ? $"Авторство — {evidence.Author!.Ukrainian}, {evidence.Created} р."
                    : $"Designed by {evidence.Author!.English} in {evidence.Created}.");
            Line((uk ? "Основа — " : "Inspiration — ") + evidence.Basis!.In(language));
        }
        Line();
        Line(school.Story.In(language));
        Line(school.Technique.In(language));
        Line();
        var selection = uk
            ? "За іменем і ключем кожної історичної школи програма обчислює число. Виграє школа з найбільшим числом."
            : "Each historical school gets a score based on its key and the name. The highest score wins.";
        if (pattern.Schools.Count > 1)
        {
            var partners = Join(pattern.Schools.Skip(1).Select(s => s.Title.In(language)).ToList(), uk);
            var traditional = options.Color is null && options.Theme == PatternTheme.Traditional;
            var pair = pattern.Schools.Count == 2;
            selection = uk
                ? $"На твоє прохання тут поєднано кілька шкіл. Провідна школа — {school.Title.Ukrainian}. "
                    + (traditional ? "Вона визначає композицію, ритм і палітру. " : "Вона визначає композицію й ритм. ")
                    + (pair ? "Школа-партнерка" : "Школи-партнерки") + $" — {partners}."
                : $"You asked for a mix of schools. The lead school is {school.Title.English}. "
                    + (traditional ? "It sets the composition, rhythm and colours. " : "It sets the composition and rhythm. ")
                    + (pair ? "Partner" : "Partners") + $" — {partners}.";
        }
        else if (pattern.Grouped)
        {
            selection = uk ? "Школу обрано для цієї групи." : "This school was chosen for this group.";
        }
        else if (options.School is not null || options.Schools is not null)
        {
            selection = uk ? "Школу обрано вручну. Від імені залежать деталі композиції."
                           : "You chose the school. The name determines the details of the design.";
        }
        else if (options.Figure != PatternFigure.Any)
        {
            selection = uk ? "Спершу програма добирає історичні школи, які мають хоча б два мотиви потрібної форми. З них обирає ту, що отримала за іменем найбільше число."
                           : "Only historical schools with at least two motifs of the requested shape take part. The school with the highest score for this name wins.";
        }
        Line(selection);
        if (options.Figure != PatternFigure.Any)
        {
            var figure = options.Figure switch
            {
                PatternFigure.Round => uk ? "круглі" : "round",
                PatternFigure.Square => uk ? "квадратні й ромбічні" : "square and diamond",
                _ => uk ? "трикутні" : "triangular",
            };
            var matches = school.Art.Count(options.Figure) > 0;
            if (pattern.Schools.Count > 1)
            {
                Line(uk
                    ? $"За твоїм вибором кожна школа, яка має {figure} мотиви, додає такий мотив до візерунка."
                    : $"You asked for {figure} motifs. Each school contributes one where it can.");
            }
            else
            {
                Line(uk
                    ? $"Запитано {figure} мотиви. " + (matches ? "Їхня форма визначає вибір основного мотиву." : "У цієї школи таких немає, тож використано її власні мотиви.")
                    : $"You asked for {figure} motifs. " + (matches ? "This guides the choice of the main motif." : "This school has none, so the pattern keeps the school's own motifs."));
            }
        }
        var composition = uk ? $"Композиція — {drawing.Layout.Ukrainian}." : $"The design takes the form of {drawing.Layout.English}.";
        if (pattern.Schools.All(s => s.Group == PatternGroup.Historical))
            composition += uk ? " Це вільна сучасна інтерпретація традиції." : " The drawing is a free modern interpretation of the tradition.";
        Line(composition);

        var details = new List<string>();
        foreach (var note in drawing.Notes)
        {
            var text = note.In(language);
            if (text.EndsWith('.')) Line(text);
            else details.Add(text);
        }
        if (details.Count > 0) Line((uk ? "У візерунку є " : "Look for ") + Join(details, uk) + ".");

        Line();
        var theme = Key(options.Theme);
        var modern = school.Group == PatternGroup.Modern;
        var palette = options.Color is null ? ThemeName(options.Theme, uk) : (uk ? $"за кольором {options.Color}" : $"based on {options.Color}");
        if (modern && options.Color is null && options.Theme == PatternTheme.Traditional)
            palette = uk ? "авторська" : "the designer’s own";
        var round = options.EffectiveRoundness.ToString("R", CultureInfo.InvariantCulture);
        var calm = options.Calm.ToString("R", CultureInfo.InvariantCulture);
        var natural = options.Style == PatternStyle.Natural;
        Line(uk ? $"Стиль {(natural ? "природний" : "абстрактний")}. Округлість — {Number(round)}, спокій — {Number(calm)}. Палітра {palette}."
                : $"The style is {(natural ? "natural" : "abstract")}, with roundness {round} and calm {calm}. The palette is {palette}.");
        if (options.Harmony is not null)
            Line(PaletteGenerator.Select(options).Describe(language));
        else if (options.Color is null && Color.NamedPalette.All.TryGetValue(options.Theme, out var named))
            Line(named.Story.In(language));
        if (natural)
        {
            Line(uk ? "Округлість пом’якшує кути й кінчики мазків. Спокій спрощує бічні мотиви та облямівку."
                    : "Roundness softens corners and brush tips. Calm simplifies the side motifs and borders.");
        }
        foreach (var set in drawing.Palettes)
        {
            var colors = set.Colors;
            Line(uk ? $"Тло {colors[0]}, основні барви {colors[1]} і {colors[2]}, акцент {colors[3]}, контур {colors[4]}."
                    : $"On {colors[0]}, the main colours are {colors[1]} and {colors[2]}, with {colors[3]} for accents and {colors[4]} for outlines.");
            var changes = set.Original.Colors.Zip(colors).Where(pair => pair.First != pair.Second)
                .Select(pair => $"{pair.First} → {pair.Second}").Distinct(StringComparer.Ordinal).ToArray();
            if (changes.Length > 0)
            {
                Line((uk ? "Для кращої видимості змінено світлоту " : "Lightness adjusted for visibility ") + string.Join(", ", changes) + ".");
            }
        }
        var colorsLabel = modern ? (uk ? "Авторські барви" : "Designer’s palette") : (uk ? "Традиційні барви" : "Traditional palette");
        Line(colorsLabel + " · " + school.Colors.In(language));
        var report = pattern.Accessibility;
        var contrast = report.Results.Min(r => r.ShapeContrast).ToString("F2", CultureInfo.InvariantCulture);
        var difference = report.Results.Min(r => r.ColorDifference).ToString("F3", CultureInfo.InvariantCulture);
        Line(uk ? $"Перевірка кольорів для п’яти типів зору {(report.Passes ? "успішна" : "не пройдена")}. Найменший контраст {Number(contrast)}∶1, найменша відстань в OKLab — {Number(difference)}."
                : $"Colour check in five views {(report.Passes ? "passed" : "failed")}. Minimum contrast {contrast}∶1, minimum OKLab distance {difference}.");
        Line();
        Line(uk ? $"Щоб відтворити малюнок, виконай цю команду у Vizerunok {LibraryVersion.Value}." : $"To draw this again, use Vizerunok {LibraryVersion.Value}.");
        var color = options.Color is null ? "" : " --color " + Quote(options.Color);
        if (options.Harmony is { } harmony)
            color += $" --harmony {Key(harmony)} --ground {Key(options.Ground ?? PaletteGround.Light)}";
        var css = options.CssClass is null ? "" : " --css-class " + Quote(options.CssClass);
        var selected = options.School is null && options.Schools is null
            ? "" : " --school " + string.Join('+', pattern.Schools.Select(s => s.Key));
        if (options.Figure != PatternFigure.Any) selected += " --figure " + options.Figure.ToString().ToLowerInvariant();
        if (options.Scheme is { } scheme)
        {
            selected += FormattableString.Invariant($" --scheme {scheme.ToString().ToLowerInvariant()} --grid {options.Grid} --variety {options.Variety}");
            if (options.Arrangement is { } arrangement) selected += " --arrangement " + arrangement.ToString().ToLowerInvariant();
        }
        var command = badge is null ? "generate" : "badge";
        var shape = badge?.Shape ?? options.Shape;
        var value = badge?.Value is { } badgeValue ? " " + Quote(badgeValue) : "";
        Line($"vizerunok {command}{selected} --shape {shape.ToString().ToLowerInvariant()} --style {(natural ? "natural" : "abstract")} --roundness {round} --calm {calm} --theme {theme}{color}{css} --language {language.ToString().ToLowerInvariant()} -- {Quote(pattern.Name)}{value}");
        Line();
        Line(uk ? "Джерела" : "Sources");
        foreach (var source in pattern.Schools.SelectMany(s => s.Sources).Select(s => s.OriginalString).Distinct(StringComparer.Ordinal))
            Line(source);
        return story.ToString();
    }

    private static string Quote(string text) => "'" + text.Replace("'", "'\\''", StringComparison.Ordinal) + "'";

    private static string Join(List<string> details, bool uk) => details.Count == 1
        ? details[0]
        : string.Join(", ", details.Take(details.Count - 1)) + (uk ? " і " : " and ") + details[^1];

    private static string Key<T>(T value) where T : struct, Enum =>
        System.Text.Json.JsonNamingPolicy.KebabCaseLower.ConvertName(value.ToString());

    private static string ThemeName(PatternTheme theme, bool uk)
    {
        var name = PatternThemes.Name(theme);
        if (!uk) return theme is PatternTheme.Traditional or PatternTheme.Mono ? name.English.ToLowerInvariant() : name.English;
        return theme is PatternTheme.Traditional or PatternTheme.ManagedCode or PatternTheme.ManagedCodeSoft or PatternTheme.Mono
            ? name.Ukrainian.ToLowerInvariant() : $"«{name.Ukrainian}»";
    }
}
