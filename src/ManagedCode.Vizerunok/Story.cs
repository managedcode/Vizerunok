using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok;

internal static partial class Story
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
        Line(uk ? $"«{OneLine(pattern.Name)}» · {school.Title.Ukrainian}" : $"“{OneLine(pattern.Name)}” · {school.Title.English}");
        foreach (var entry in pattern.Schools)
        {
            if (pattern.Lettering is not null && entry.Group == PatternGroup.Historical) continue;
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
        if (pattern.Lettering is not null) Letters(pattern, language, Line);
        else
        {
            Line(school.Story.In(language));
            Line(school.Technique.In(language));
            Line();
            Describe(pattern, language, Line);

            var details = new List<string>();
            foreach (var note in drawing.Notes)
            {
                var text = note.In(language);
                if (text.EndsWith('.')) Line(text);
                else details.Add(text);
            }
            if (details.Count > 0) Line((uk ? "У візерунку є " : "Look for ") + Join(details, uk) + ".");
        }

        Line();
        var theme = options.Mix == PatternMix.Free && options.SelectedTheme is null ? "" : " --theme " + Key(options.Theme);
        var modern = school.Group == PatternGroup.Modern;
        var palette = options.Color is null ? ThemeName(options.Theme, uk) : (uk ? $"за кольором {options.Color}" : $"based on {options.Color}");
        if (modern && options.Color is null && options.Theme == PatternTheme.Traditional)
            palette = uk ? "авторська" : "the designer’s own";
        if (options.PaletteSchool is { } partner)
            palette = uk ? $"зі школи «{partner.Title.Ukrainian}»" : $"from {partner.Title.English}";
        var round = options.EffectiveRoundness.ToString("R", CultureInfo.InvariantCulture);
        var calm = options.Calm.ToString("R", CultureInfo.InvariantCulture);
        var natural = options.Style == PatternStyle.Natural;
        Line(uk ? $"Стиль {(natural ? "природний" : "абстрактний")}. Округлість — {Number(round)}, спокій — {Number(calm)}. Палітра {palette}."
                : $"The style is {(natural ? "natural" : "abstract")}, with roundness {round} and calm {calm}. The palette is {palette}.");
        if (options.Variation != 0)
            Line(uk ? $"Варіант малюнка — {options.Variation}." : $"Drawing variation {options.Variation}.");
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
        var colorSchool = options.PaletteSchool ?? school;
        var colorsLabel = colorSchool.Group == PatternGroup.Modern ? (uk ? "Авторські барви" : "Designer’s palette") : (uk ? "Традиційні барви" : "Traditional palette");
        Line(colorsLabel + " · " + colorSchool.Colors.In(language));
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
        if (options.SelectedMix is { } mix) selected += " --mix " + Key(mix);
        if (options.Variation != 0) selected += FormattableString.Invariant($" --variation {options.Variation}");
        if (options.Styles is { } styles) selected += FormattableString.Invariant($" --styles {styles}");
        if (options.Subject != PatternSubject.Any) selected += " --subject " + Key(options.Subject);
        if (options.Invent is { } invent) selected += invent ? " --invent true" : " --invent false";
        if (options.Figure != PatternFigure.Any) selected += " --figure " + options.Figure.ToString().ToLowerInvariant();
        if (options.Scheme is { } scheme)
        {
            selected += " --scheme " + scheme.ToString().ToLowerInvariant();
            if (options.Grid is { } grid) selected += FormattableString.Invariant($" --grid {grid} --variety {options.Variety}");
            if (options.Arrangement is { } arrangement) selected += " --arrangement " + arrangement.ToString().ToLowerInvariant();
        }
        var command = badge is null ? "generate" : "badge";
        var shape = badge?.Shape ?? options.Shape;
        var value = badge?.Value is { } badgeValue ? " " + Quote(badgeValue) : "";
        Line($"vizerunok {command}{selected} --shape {shape.ToString().ToLowerInvariant()} --style {(natural ? "natural" : "abstract")} --roundness {round} --calm {calm}{theme}{color}{css} --language {language.ToString().ToLowerInvariant()} -- {Quote(pattern.Name)}{value}");
        Line();
        Line(uk ? "Джерела" : "Sources");
        if (pattern.Homeland is { Source: { } reference, Title: { } titleText })
        {
            Line("* " + titleText.In(language));
            Line(reference.OriginalString);
        }
        foreach (var source in pattern.Schools.SelectMany(s => s.Sources).Select(s => s.OriginalString).Distinct(StringComparer.Ordinal))
            Line(source);
        return story.ToString();
    }

    private static void Describe(Pattern pattern, PatternLanguage language, Action<string> line)
    {
        var uk = language == PatternLanguage.Ukrainian;
        var school = pattern.School;
        var options = pattern.Options;
        var drawing = pattern.Drawing;
        var selection = uk
            ? "За іменем і ключем кожної історичної школи програма обчислює число. Виграє школа з найбільшим числом."
            : "Each historical school gets a score based on its key and the name. The highest score wins.";
        if (options.Mix == PatternMix.Free)
        {
            selection = uk
                ? "Це вільна фантазія, а не традиційний візерунок. Програма може поєднувати історичні й сучасні орнаменти та вільно обирати композицію."
                : "This is a free fantasy, not a traditional pattern. The program can combine historical and modern ornaments in any layout.";
        }
        else if (pattern.Schools.Count > 1)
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
        else if (options.Subject != PatternSubject.Any)
        {
            selection = uk ? "Програма обрала за іменем історичну школу з потрібним мотивом."
                           : "The name selected a historical school with the requested subject.";
        }
        else if (options.Figure != PatternFigure.Any)
        {
            selection = uk ? "Спершу програма добирає історичні школи, які мають хоча б два мотиви потрібної форми. З них обирає ту, що отримала за іменем найбільше число."
                           : "Only historical schools with at least two motifs of the requested shape take part. The school with the highest score for this name wins.";
        }
        line(selection);
        if (options.Subject != PatternSubject.Any)
        {
            var subject = options.Subject switch
            {
                PatternSubject.Plants => uk ? "рослини" : "plants",
                PatternSubject.Animals => uk ? "тварини" : "animals",
                PatternSubject.Things => uk ? "предмети" : "objects",
                _ => uk ? "геометричні фігури" : "geometric shapes",
            };
            line(uk ? $"Тема головного мотиву за запитом — {subject}." : $"You asked for a main motif showing {subject}.");
            foreach (var entry in pattern.Schools.Where(s => s.Motifs.All(m => m.Subject != options.Subject)))
                line(uk ? $"«{entry.Title.Ukrainian}». У цієї школи таких немає, тож використано її власні мотиви."
                        : $"{entry.Title.English}. This school has none, so the pattern keeps the school's own motifs.");
        }
        if (options.Figure != PatternFigure.Any && options.Subject != PatternSubject.Any)
            line(uk ? "Якщо форма й тема не збігаються, перевагу має тема."
                    : "When no motif matches both the shape and the subject, the subject comes first.");
        else if (options.Figure != PatternFigure.Any)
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
                line(uk
                    ? $"За твоїм вибором кожна школа, яка має {figure} мотиви, додає такий мотив до візерунка."
                    : $"You asked for {figure} motifs. Each school contributes one where it can.");
            }
            else
            {
                line(uk
                    ? $"Запитано {figure} мотиви. " + (matches ? "Їхня форма визначає вибір основного мотиву." : "У цієї школи таких немає, тож використано її власні мотиви.")
                    : $"You asked for {figure} motifs. " + (matches ? "This guides the choice of the main motif." : "This school has none, so the pattern keeps the school's own motifs."));
            }
        }
        var composition = options.Scheme.HasValue ? drawing.Layout.In(language)
            : uk ? $"Композиція — {drawing.Layout.Ukrainian}." : $"The design takes the form of {drawing.Layout.English}.";
        if (options.Mix != PatternMix.Free && pattern.Schools.All(s => s.Group == PatternGroup.Historical))
            composition += uk ? " Це вільна сучасна інтерпретація традиції." : " The drawing is a free modern interpretation of the tradition.";
        line(composition);

        if (options.Invent == true || options.Mix != PatternMix.One)
        {
            foreach (var motif in pattern.Motifs)
            {
                var title = motif.School.Title.In(language);
                var number = motif.Number.ToString(CultureInfo.InvariantCulture);
                var label = motif.Motif.Name?.In(language);
                var source = label is null ? $"{title} № {number}" : $"{title} № {number} ({label})";
                if (motif.Invented)
                    line(uk ? $"Цей мотив вигаданий: програма взяла шматок мотиву «{source}» і віддзеркалила його. У джерелах такого немає."
                            : $"This motif is invented: the program took a piece of {source} and mirrored it. You will not find it in the sources.");
                else
                    line(uk ? $"Мотив «{source}» використано цілком." : $"The pattern uses the whole motif from {source}.");
            }
        }
    }

    internal static LocalizedText Layout(PatternOptions options, int count) => options.Scheme switch
    {
        PatternScheme.Letters when count == 1 => new(
            "The signs of the name fill the space between the borders. The alphabet is modern.",
            "Усередині — поле зі знаків імені. Ця абетка сучасна."),
        PatternScheme.Letters => new(
            "This is a modern mix. The signs of the name run above and below the central band.",
            "Це сучасне поєднання. Знаки імені обрамляють центральну смугу згори й знизу."),
        PatternScheme.Bands when count == 1 => new(
            "The same motif repeats in bands across the cloth.",
            "Той самий мотив повторюється смугами впоперек полотна."),
        PatternScheme.Bands when options.Grid is 1 or 2 or 3 => new(
            "A broad band runs across the middle of the cloth. Smaller motifs line the top and bottom edges.",
            "Посередині полотна пролягає широка смуга. Уздовж верхнього й нижнього країв повторюються дрібніші мотиви."),
        PatternScheme.Bands => new(
            "Horizontal bands run across the cloth. The bands above and below the middle mirror each other.",
            "Смуги простягаються впоперек полотна. Від середини до обох країв мотиви йдуть в однаковому порядку."),
        PatternScheme.Medallion => new(
            "A narrow border of square tiles frames the central medallion.",
            "Вузька облямівка з квадратних плиток обрамляє центральний медальйон."),
        PatternScheme.Radial => new(
            "Twelve square tiles form a ring around the centre.",
            "Дванадцять квадратних плиток утворюють облямівку навколо середини."),
        PatternScheme.Axis => new(
            "The two halves of the runner mirror each other between narrow side borders.",
            "Між двома вузькими бічними смугами одна половина доріжки дзеркально відтворює другу."),
        _ => options.Arrangement switch
        {
            PatternArrangement.Brick => new(
                "Every other row shifts sideways by half a tile.",
                "Кожен другий ряд зсунуто вбік на пів плитки."),
            PatternArrangement.Mirror => new(
                "Each pair of columns shows a motif and its mirror image.",
                "У кожній парі стовпчиків другий дзеркально відтворює перший."),
            PatternArrangement.Checkerboard when count == 1 => new(
                "The motif alternates with its reflection like the light and dark squares of a chessboard.",
                "Мотив і його дзеркальне відображення чергуються в шаховому порядку."),
            PatternArrangement.Checkerboard => new(
                "The motifs alternate across each row and down each column, like squares on a chessboard.",
                "Мотиви чергуються в шаховому порядку і в рядах, і в стовпчиках."),
            _ when count == 1 => new(
                "One square motif fills the pattern from edge to edge.",
                "Один квадратний мотив заповнює візерунок від краю до краю."),
            _ when options.Grid == 1 => new(
                "The motifs follow one another in a single row.",
                "Мотиви змінюють один одного в одному ряду."),
            _ => new(
                "Each row repeats one motif. A fine line separates rows with different motifs.",
                "У кожному ряду повторюється один мотив. Тонка лінія розділяє ряди з різними мотивами."),
        },
    };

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
