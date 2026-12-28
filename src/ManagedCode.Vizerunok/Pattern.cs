using System.Text;

namespace ManagedCode.Vizerunok;

/// <summary>A generated pattern with its story.</summary>
public sealed class Pattern
{
    internal Pattern(string name, IReadOnlyList<School> schools, PatternOptions options, string svg, Drawing.DrawingResult drawing, bool grouped)
    {
        Grouped = grouped;
        Name = name;
        Schools = schools;
        Options = options;
        Svg = svg;
        Drawing = drawing;
        Accessibility = drawing.Report;
    }

    internal bool Grouped { get; }

    internal Drawing.DrawingResult Drawing { get; }

    /// <summary>The name that the pattern belongs to.</summary>
    public string Name { get; }

    /// <summary>The school that leads the composition.</summary>
    public School School => Schools[0];

    /// <summary>The lead followed by any partners in stable key order.</summary>
    public IReadOnlyList<School> Schools { get; }

    /// <summary>The settings used to draw the picture, including the resolved structure, roundness and any school assigned by a group.</summary>
    public PatternOptions Options { get; }

    /// <summary>The picture, a complete SVG document.</summary>
    public string Svg { get; }

    /// <summary>The result of the color check.</summary>
    public AccessibilityReport Accessibility { get; }

    /// <summary>Ukrainian if the name contains a Cyrillic letter, English otherwise.</summary>
    public PatternLanguage DefaultLanguage => Name.EnumerateRunes().Any(IsCyrillicLetter)
        ? PatternLanguage.Ukrainian : PatternLanguage.English;

    /// <summary>Tells the story of this pattern in the language selected by its name.</summary>
    public string Explain() => Explain(DefaultLanguage);

    /// <summary>Explains the school, motifs, colors and sources in the requested language.</summary>
    public string Explain(PatternLanguage language) => Story.Write(this, language);

    internal static bool IsCyrillicLetter(Rune rune) => Rune.IsLetter(rune) && rune.Value is
        >= 0x0400 and <= 0x052F or >= 0x1C80 and <= 0x1C8F or 0x1D2B or 0x1D78 or
        >= 0xA640 and <= 0xA69F or >= 0x1E030 and <= 0x1E08F;
}
