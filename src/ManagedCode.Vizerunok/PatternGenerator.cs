using System.Globalization;
using System.Text;
using System.Xml;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

/// <summary>Draws Ukrainian folk patterns from names, individually or in groups.</summary>
public static class PatternGenerator
{
    /// <summary>Draws the pattern of a name. The same name and options always give the same picture.</summary>
    /// <param name="name">Any text: a package id, a project, or a person. Case and outer spaces do not matter.</param>
    /// <param name="options">The school, figure, shape, style and colors.</param>
    /// <exception cref="ArgumentException">The name is empty, or a setting is invalid.</exception>
    public static Pattern Generate(string name, PatternOptions? options = null)
    {
        options ??= new();
        Validate(options);
        var normalized = NameKey.Normalize(name);
        var schools = Schools.Requested(options);
        return Draw(name, normalized, schools, options, grouped: false);
    }

    /// <summary>Draws a numbered pattern. Pass its name and settings to Generate to repeat it.
    /// Surprises default to a cover.</summary>
    public static Pattern Surprise(PatternOptions? options = null)
    {
        options ??= new();
        var number = System.Security.Cryptography.RandomNumberGenerator.GetInt32(1, 1_000_000_000);
        return Generate(FormattableString.Invariant($"№ {number}"), options with { Shape = options.SelectedShape ?? PatternShape.Cover });
    }

    /// <summary>
    /// Draws a group in input order. All shapes of the same name share a school or mix.
    /// Groups no larger than the historical catalogue draw distinct schools regardless of order. Longer lists avoid
    /// the schools of the previous 12 different names, counting each name at its first appearance.
    /// Explicit schools and figure restrictions take priority when they leave too few schools.
    /// </summary>
    /// <param name="items">Names and settings for one group. Use <see langword="null"/> for the default settings.</param>
    /// <exception cref="ArgumentException">A setting is invalid or one name has conflicting schools or figures.</exception>
    public static IEnumerable<Pattern> GenerateGroup(IEnumerable<(string Name, PatternOptions? Options)> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var requests = items.Select(item =>
        {
            var options = item.Options ?? new PatternOptions();
            Validate(options);
            return (item.Name, Key: NameKey.Normalize(item.Name), Options: options);
        }).ToArray();
        var schools = Groups.Assign(requests.Select(r => (r.Key, r.Options)));
        return requests.Select(r => Draw(r.Name, r.Key, schools[r.Key], r.Options, grouped: true));
    }

    internal static Pattern Draw(string name, string normalized, IReadOnlyList<School>? schools, PatternOptions options, bool grouped)
    {
        Lettering? lettering = null;
        IReadOnlyDictionary<string, PatternHomeland>? homes = null;
        // A numbered surprise must keep its original layout when replayed by name.
        var numbered = normalized.StartsWith("№ ", StringComparison.Ordinal) && normalized.Length > 2 &&
            normalized.AsSpan(2).IndexOfAnyExceptInRange('0', '9') < 0;
        if (options.Scheme == PatternScheme.Letters || schools is null && !numbered &&
            options is { Scheme: null, SelectedMix: null, Invent: null, Styles: null, Grid: null, Variety: null, Arrangement: null })
        {
            if (options.Arrangement.HasValue) throw new ArgumentException("Arrangement requires a repeat.", nameof(options));
            lettering = Lettering.Read(name);
            normalized = lettering.Key;
            if (schools is null)
            {
                (schools, homes) = NameRegions.Choose(lettering);
            }
            options = options with { Scheme = PatternScheme.Letters, Grid = null, Variety = null };
        }
        schools ??= Schools.Select(normalized, options);
        var school = schools[0];
        if (grouped || options.Roundness is null || options.Schools is not null || schools.Count > 1)
        {
            options = options with
            {
                School = grouped && schools.Count == 1 ? school.Key : options.School,
                Schools = schools.Count > 1 || options.Schools is not null
                    ? Array.AsReadOnly(schools.Select(s => s.Key).ToArray()) : null,
                Roundness = options.EffectiveRoundness,
            };
        }
        if (options.PaletteSchool is not null) options = options with { PaletteSchool = null };
        if (lettering is null && options.Mix == PatternMix.Free)
        {
            var seed = new Seed(school.Key + "/fantasy/" + normalized);
            var invent = seed.Next(2) == 0;
            options = options with { Invent = options.Invent ?? invent };
            if (options.Color is null && !options.SelectedTheme.HasValue)
            {
                var choice = seed.Next(schools.Count > 1 ? 3 : 2);
                if (choice == 1) options = options with { Theme = (PatternTheme)(1 + seed.Next(Enum.GetValues<PatternTheme>().Length - 1)) };
                if (choice == 2) options = options with { PaletteSchool = schools[1 + seed.Next(schools.Count - 1)] };
            }
        }
        if (options.Variation != 0) normalized += FormattableString.Invariant($"/variation/{options.Variation}");
        if (lettering is null) options = Composition.Resolve(schools, normalized, options);
        var drawing = options.Style switch
        {
            _ when options.Scheme.HasValue => Composition.Draw(schools, normalized, options, lettering),
            _ when schools.Count > 1 => Mix.Draw(schools, normalized, options),
            PatternStyle.Abstract => Abstract.Draw(school, normalized, options),
            _ => Painted.Draw(school, normalized, options),
        };
        // Replay automatic names without pinning the keys to preserve their selection reasons.
        if (homes is null) return new(name.Trim(), schools, options, drawing, grouped) { Lettering = lettering };
        return new(name.Trim(), schools, options with { Schools = null }, drawing, grouped)
        {
            Lettering = lettering,
            Homelands = homes,
        };
    }

    private static readonly System.Buffers.SearchValues<char> HexDigits = System.Buffers.SearchValues.Create("0123456789abcdefABCDEF");

    internal static void ValidateColor(string hex)
    {
        ArgumentNullException.ThrowIfNull(hex);
        if (hex.Length != 7 || hex[0] != '#' || hex.AsSpan(1).ContainsAnyExcept(HexDigits))
            throw new ArgumentException("Use a color in #RRGGBB format.", nameof(hex));
    }

    private static void Validate(PatternOptions options)
    {
        if (!Enum.IsDefined(options.Mix) || !Enum.IsDefined(options.Subject))
            throw new ArgumentOutOfRangeException(nameof(options));
        if (options.Variation is < 0 or > 9999)
            throw new ArgumentOutOfRangeException(nameof(options), "Variation must be between 0 and 9999.");
        if (options.Styles is < 2 or > 5)
            throw new ArgumentOutOfRangeException(nameof(options), "Styles must be between 2 and 5.");
        if (options.Grid is not (null or 1 or 2 or 3 or 4 or 6 or 8))
            throw new ArgumentOutOfRangeException(nameof(options), "Grid must be 1, 2, 3, 4, 6 or 8.");
        if (options.Variety is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(options), "Variety must be between 1 and 5.");
        if (options.Scheme is { } scheme && !Enum.IsDefined(scheme) ||
            options.Arrangement is { } arrangement && !Enum.IsDefined(arrangement))
            throw new ArgumentOutOfRangeException(nameof(options));
        if (options.EffectiveRoundness is not (>= 0 and <= 1)) throw new ArgumentOutOfRangeException(nameof(options), "Roundness must be between 0 and 1.");
        if (options.Calm is not (>= 0 and <= 1)) throw new ArgumentOutOfRangeException(nameof(options), "Calm must be between 0 and 1.");
        if (!Enum.IsDefined(options.Figure) || !Enum.IsDefined(options.Style) || !Enum.IsDefined(options.Theme) || !Enum.IsDefined(options.Shape))
            throw new ArgumentOutOfRangeException(nameof(options));
        if (options.Color is { } hex) ValidateColor(hex);
        if (options.Harmony is { } harmony && !Enum.IsDefined(harmony) || options.Ground is { } ground && !Enum.IsDefined(ground))
            throw new ArgumentOutOfRangeException(nameof(options));
        if (options.Harmony is not null && options.Color is null)
            throw new ArgumentException("A harmony requires a color.", nameof(options));
        if (options.Ground is not null && options.Harmony is null)
            throw new ArgumentException("A ground requires a harmony.", nameof(options));
    }

    internal static string OpenSvg(PatternOptions options)
    {
        var box = options.Shape switch
        {
            PatternShape.Card => "72 24",
            PatternShape.Cover => "72 72",
            PatternShape.Strip => "432 24",
            _ => "24 24",
        };
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {box}\"{Class(options)}>";
    }

    private static string Class(PatternOptions options) => options.CssClass is { } css ? $" class=\"{Escape(css)}\"" : "";

    private static string Escape(string value)
    {
        var result = new StringBuilder();
        foreach (var rune in value.EnumerateRunes())
        {
            result.Append(rune.Value switch
            {
                '&' => "&amp;",
                '<' => "&lt;",
                '>' => "&gt;",
                '"' => "&quot;",
                '\'' => "&apos;",
                _ => !rune.IsBmp || XmlConvert.IsXmlChar((char)rune.Value) ? rune.ToString() : "�",
            });
        }
        return result.ToString();
    }

    /// <summary>Draws a badge: the pattern of the label, the label itself, and an optional value.</summary>
    public static string GenerateBadge(string label, string? value = null, PatternOptions? options = null) =>
        GenerateBadge(label, value, options ?? new(), out _);

    internal static string GenerateBadge(string label, string? value, PatternOptions options, out Pattern tile)
    {
        tile = Generate(label, options with { Shape = PatternShape.Tile });
        var colors = tile.Drawing.Palettes[0].Colors;
        var left = colors[0];
        var right = colors[1];
        var split = 48 + TextWidth(label);
        var width = split + (string.IsNullOrEmpty(value) ? 0 : TextWidth(value) + 20);
        var title = Escape(string.IsNullOrEmpty(value) ? label : label + " · " + value);
        var svg = new StringBuilder();
        svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"28\" viewBox=\"0 0 {width} 28\" role=\"img\"{Class(options)}><title>{title}</title>");
        svg.Append(CultureInfo.InvariantCulture, $"<rect width=\"{width}\" height=\"28\" rx=\"6\" fill=\"{left}\"/>");
        var id = "b" + Seed.Score(tile.Svg + title).ToString("x16", CultureInfo.InvariantCulture);
        svg.Append($"<clipPath id=\"{id}\"><rect x=\"4\" y=\"4\" width=\"20\" height=\"20\" rx=\"2\"/></clipPath>");
        svg.Append($"<g clip-path=\"url(#{id})\"><g transform=\"translate(4 4) scale(.83)\">{tile.Drawing.Body}</g></g>");
        if (!string.IsNullOrEmpty(value))
        {
            svg.Append(CultureInfo.InvariantCulture, $"<path fill=\"{right}\" d=\"M{split} 0H{width - 6}q6 0 6 6v16q0 6-6 6H{split}z\"/>");
        }
        svg.Append("<g font-family=\"system-ui,-apple-system,Segoe UI,Arial,sans-serif\" font-size=\"12\" font-weight=\"600\" text-anchor=\"middle\">");
        Text(label, 28, split, left);
        if (!string.IsNullOrEmpty(value)) Text(value, split, width, right);
        return svg.Append("</g></svg>").ToString();

        void Text(string content, int from, int to, string ground)
        {
            var ink = new Swatch(ground).Views[0].Luminance > 0.179 ? "#000000" : "#ffffff";
            svg.Append($"<text x=\"{Canvas.Number((from + to) / 2d)}\" y=\"18.5\" fill=\"{ink}\" textLength=\"{Canvas.Number(to - from - 20)}\" lengthAdjust=\"spacingAndGlyphs\">{Escape(content)}</text>");
        }
    }

    private static int TextWidth(string text)
    {
        // Advances in tenths of a pixel, measured at 12 px in the bold Arial fallback.
        ReadOnlySpan<byte> latin = [33, 40, 57, 67, 67, 107, 87, 29, 40, 40, 47, 70, 33, 40, 33, 33, 67, 67, 67, 67, 67, 67, 67, 67, 67, 67, 40, 40, 70, 70, 70, 73, 117, 87, 87, 87, 87, 80, 73, 93, 87, 33, 67, 87, 73, 100, 87, 93, 80, 93, 87, 80, 73, 87, 80, 113, 80, 80, 73, 40, 33, 40, 70, 67, 40, 67, 73, 67, 73, 67, 40, 73, 73, 33, 33, 67, 33, 107, 73, 73, 73, 73, 47, 67, 40, 73, 67, 93, 67, 67, 60, 47, 34, 47, 70];
        ReadOnlySpan<byte> cyrillic = [80, 80, 106, 72, 85, 80, 33, 33, 67, 131, 128, 105, 73, 86, 75, 86, 87, 86, 87, 68, 85, 80, 108, 75, 86, 86, 73, 84, 100, 87, 93, 86, 80, 87, 73, 75, 102, 80, 88, 84, 121, 122, 104, 117, 86, 85, 124, 86, 67, 74, 74, 50, 76, 67, 85, 60, 74, 74, 60, 76, 89, 72, 73, 72, 73, 67, 59, 67, 105, 67, 74, 70, 100, 101, 87, 102, 74, 66, 102, 70, 67, 67, 73, 50, 66, 67, 33, 33, 33, 116, 109, 73, 60, 74, 67, 72];
        var width = 0;
        foreach (var rune in text.EnumerateRunes())
        {
            width += rune.Value switch
            {
                >= 32 and < 127 => latin[rune.Value - 32],
                >= 0x400 and < 0x460 => cyrillic[rune.Value - 0x400],
                _ when Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark or UnicodeCategory.Format => 0,
                >= 0x2e80 => 120,
                _ => 80,
            };
        }
        return Math.Max(1, (width + 9) / 10);
    }
}
