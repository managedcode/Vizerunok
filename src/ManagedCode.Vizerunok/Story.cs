using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok;

internal static class Story
{
    internal static string Write(Pattern pattern, PatternLanguage language)
    {
        if (language == PatternLanguage.Both)
        {
            return Write(pattern, PatternLanguage.English) + "\n" + Write(pattern, PatternLanguage.Ukrainian);
        }

        var uk = language == PatternLanguage.Ukrainian;
        var school = pattern.School;
        var options = pattern.Options;
        var drawing = pattern.Drawing;
        var story = new StringBuilder();
        void Line(string text = "") => story.Append(text).Append('\n');
        Line(uk ? $"«{pattern.Name}» · {school.Title.Ukrainian}" : $"“{pattern.Name}” · {school.Title.English}");
        Line(school.Place.In(language));
        Line();
        Line(school.Story.In(language));
        Line(school.Technique.In(language));
        Line();
        var lot = uk
            ? "Кожна школа тягне для імені свій жереб. Виграє найбільше число. Для того самого імені числа завжди однакові, тож і школа та сама."
            : "Each school draws a numbered lot for the name. The highest number wins. The same name always gives each school the same number, so it always leads to the same school.";
        if (pattern.Grouped)
        {
            lot = uk ? "Цю школу вибрано для цієї групи." : "This school was chosen for this group.";
        }
        else if (options.School is not null)
        {
            lot = uk ? "Для цього візерунка школу вибрано вручну. За автоматичного вибору кожна школа тягне для імені жереб. Виграє найбільше число, а для того самого імені воно щоразу те саме."
                     : "This school was chosen by hand. In automatic selection each school draws a numbered lot for the name. The highest number wins, and the same name always draws the same lots.";
        }
        else if (options.Figure != PatternFigure.Any)
        {
            lot = uk ? "Серед шкіл, які мають щонайменше два мотиви потрібної форми, виграє школа з найбільшим жеребом для цього імені."
                     : "Among schools with at least two motifs of the requested figure, the highest lot for this name wins.";
        }
        Line(lot);
        if (options.Figure != PatternFigure.Any)
        {
            var figure = options.Figure switch
            {
                PatternFigure.Round => uk ? "круглі" : "round",
                PatternFigure.Square => uk ? "квадратні й ромбічні" : "square and diamond",
                _ => uk ? "трикутні" : "triangular",
            };
            var matches = Drawing.Motifs.Schools[school.Key].Count(options.Figure) > 0;
            Line(uk
                ? $"Запитано {figure} мотиви. " + (matches ? "Їхня форма визначає вибір основного мотиву." : "У цієї школи таких немає, тож використано її власні мотиви.")
                : $"You asked for {figure} motifs. " + (matches ? "This guides the choice of the main motif." : "This school has none, so the pattern keeps the school's own motifs."));
        }
        Line(uk ? $"Композиція — {drawing.Layout.Ukrainian}. Це вільна сучасна інтерпретація традиції."
                : $"The design takes the form of {drawing.Layout.English}. The drawing is a free modern interpretation of the tradition.");

        var details = new List<string>();
        foreach (var note in drawing.Notes)
        {
            var text = note.In(language);
            if (text.EndsWith('.')) Line(text);
            else details.Add(text);
        }
        if (details.Count > 0) Line((uk ? "У візерунку є " : "Look for ") + Join(details, uk) + ".");

        Line();
        var (theme, english, ukrainian) = Theme(options.Theme);
        var palette = options.Color is null ? (uk ? ukrainian : english) : (uk ? $"за кольором {options.Color}" : $"based on {options.Color}");
        var round = options.EffectiveRoundness.ToString("R", CultureInfo.InvariantCulture);
        var calm = options.Calm.ToString("R", CultureInfo.InvariantCulture);
        var natural = options.Style == PatternStyle.Natural;
        Line(uk ? $"Стиль {(natural ? "натуральний" : "абстрактний")}. Заокруглення — {round}, спокій — {calm}. Палітра {palette}."
                : $"The style is {(natural ? "natural" : "abstract")}, with roundness {round} and calm {calm}. The palette is {palette}.");
        if (natural)
        {
            Line(uk ? "Заокруглення пом’якшує кути й кінчики мазків. Спокій спрощує бічні мотиви та облямівку."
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
        Line((uk ? "Традиційні барви · " : "Traditional palette · ") + school.Colors.In(language));
        var report = pattern.Accessibility;
        var contrast = report.Results.Min(r => r.ShapeContrast).ToString("F2", CultureInfo.InvariantCulture);
        var difference = report.Results.Min(r => r.ColorDifference).ToString("F3", CultureInfo.InvariantCulture);
        Line(uk ? $"Перевірка кольорів для п’яти типів зору {(report.Passes ? "успішна" : "не пройдена")}. Найменший контраст {contrast}∶1, відстань в OKLab {difference}."
                : $"Colour check in five views {(report.Passes ? "passed" : "failed")}. Minimum contrast {contrast}∶1, minimum OKLab distance {difference}.");
        Line();
        Line(uk ? $"Щоб відтворити малюнок, скористайтеся Vizerunok {LibraryVersion.Value}." : $"To draw this again, use Vizerunok {LibraryVersion.Value}.");
        var color = options.Color is null ? "" : " --color " + Quote(options.Color);
        var css = options.CssClass is null ? "" : " --css-class " + Quote(options.CssClass);
        var selected = options.School is null ? "" : " --school " + school.Key;
        if (options.Figure != PatternFigure.Any) selected += " --figure " + options.Figure.ToString().ToLowerInvariant();
        Line($"vizerunok generate{selected} --shape {options.Shape.ToString().ToLowerInvariant()} --style {(natural ? "natural" : "abstract")} --roundness {round} --calm {calm} --theme {theme}{color}{css} --language both -- {Quote(pattern.Name)}");
        Line();
        Line(uk ? "Джерела" : "Sources");
        foreach (var source in school.Sources) Line(source.OriginalString);
        return story.ToString();
    }

    private static string Quote(string text) => "'" + text.Replace("'", "'\\''", StringComparison.Ordinal) + "'";

    private static string Join(List<string> details, bool uk) => details.Count == 1
        ? details[0]
        : string.Join(", ", details.Take(details.Count - 1)) + (uk ? " і " : " and ") + details[^1];

    private static (string Command, string English, string Ukrainian) Theme(PatternTheme theme) => theme switch
    {
        PatternTheme.ManagedCode => ("managed-code", "Managed Code", "Managed Code"),
        PatternTheme.ManagedCodeSoft => ("managed-code-soft", "Managed Code Soft", "Managed Code Soft"),
        PatternTheme.KupalaNight => ("kupala-night", "Kupala Night", "«Купальська ніч»"),
        PatternTheme.SteppeAndSky => ("steppe-and-sky", "Steppe and Sky", "«Степ і небо»"),
        PatternTheme.Poppies => ("poppies", "Poppies", "«Маки»"),
        PatternTheme.CarpathianForest => ("carpathian-forest", "Carpathian Forest", "«Карпатський ліс»"),
        PatternTheme.Mono => ("mono", "black and white", "чорно-біла"),
        _ => ("traditional", "traditional", "традиційна"),
    };
}
