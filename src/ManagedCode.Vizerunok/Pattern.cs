using System.Text;

namespace ManagedCode.Vizerunok;

/// <summary>A motif drawn from a school's numbered catalogue.</summary>
/// <param name="School">The school that owns the drawing.</param>
/// <param name="Number">The one-based file number in its motifs folder.</param>
public sealed record DrawnMotif(School School, int Number)
{
    /// <summary>The window origin in tile units, or null for a whole motif.</summary>
    public (int X, int Y)? Offset { get; internal init; }

    /// <summary>True for a new design made from a mirrored fragment.</summary>
    public bool Invented => Offset.HasValue;

    internal bool Diagonal { get; init; }

    /// <summary>The catalogue entry, including its provenance and sources.</summary>
    public PatternMotif Motif => School.Motifs[Number - 1];
}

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

    internal Lettering? Lettering { get; init; }

    /// <summary>Stitched signs in name order, first name followed by second. Empty for other layouts.</summary>
    public IReadOnlyList<PatternLetter> Letters => Lettering?.Signs ?? [];

    /// <summary>How the name chose each historical ornament, indexed by school key.
    /// Empty for assigned schools and other layouts.</summary>
    public IReadOnlyDictionary<string, PatternHomeland> Homelands { get; internal init; } =
        System.Collections.ObjectModel.ReadOnlyDictionary<string, PatternHomeland>.Empty;

    /// <summary>The lead ornament’s selection, or null when the name did not select it.</summary>
    public PatternHomeland? Homeland => Homelands.GetValueOrDefault(School.Key);

    internal bool Grouped { get; }

    internal Drawing.DrawingResult Drawing { get; }

    /// <summary>The name that the pattern belongs to.</summary>
    public string Name { get; }

    /// <summary>The school that leads the composition.</summary>
    public School School => Schools[0];

    /// <summary>The lead followed by partners in band order for Letters, or ordinal key order for other layouts.</summary>
    public IReadOnlyList<School> Schools { get; }

    /// <summary>The motifs actually drawn, main motif first, followed by its companions in role order.</summary>
    public IReadOnlyList<DrawnMotif> Motifs => Drawing.Motifs;

    /// <summary>The settings used to draw the picture, including the resolved structure, roundness and any school assigned by a group.</summary>
    public PatternOptions Options { get; }

    /// <summary>The picture, a complete SVG document.</summary>
    public string Svg { get; }

    /// <summary>Whether the edges of the drawing meet when repeated in both directions.</summary>
    public bool IsSeamless => Drawing.IsSeamless;

    /// <summary>The result of the color check.</summary>
    public AccessibilityReport Accessibility { get; }

    /// <summary>Ukrainian if the name contains a Cyrillic letter, English otherwise.</summary>
    public PatternLanguage DefaultLanguage => Name.EnumerateRunes().Any(IsCyrillicLetter)
        ? PatternLanguage.Ukrainian : PatternLanguage.English;

    /// <summary>A personal caption in the requested language, at most 220 characters long.</summary>
    public string Summary(PatternLanguage language) => Story.Summary(this, language);

    /// <summary>Tells the story of this pattern in the language selected by its name.</summary>
    public string Explain() => Explain(DefaultLanguage);

    /// <summary>Explains the school, motifs, colors and sources in the requested language.</summary>
    public string Explain(PatternLanguage language) => Story.Write(this, language);

    internal static bool IsCyrillicLetter(Rune rune) => Rune.IsLetter(rune) && rune.Value is
        >= 0x0400 and <= 0x052F or >= 0x1C80 and <= 0x1C8F or 0x1D2B or 0x1D78 or
        >= 0xA640 and <= 0xA69F or >= 0x1E030 and <= 0x1E08F;
}
