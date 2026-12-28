namespace ManagedCode.Vizerunok;

/// <summary>A generated pattern with its story.</summary>
public sealed class Pattern
{
    internal Pattern(string name, School school, PatternOptions options, string svg, Drawing.DrawingResult drawing)
    {
        Name = name;
        School = school;
        Options = options;
        Svg = svg;
        Drawing = drawing;
        Accessibility = drawing.Report;
    }

    internal Drawing.DrawingResult Drawing { get; }

    /// <summary>The name that the pattern belongs to.</summary>
    public string Name { get; }

    /// <summary>The school that drew it.</summary>
    public School School { get; }

    /// <summary>The settings that were used.</summary>
    public PatternOptions Options { get; }

    /// <summary>The picture, a complete SVG document.</summary>
    public string Svg { get; }

    /// <summary>The result of the color check.</summary>
    public AccessibilityReport Accessibility { get; }

    /// <summary>Tells why this name got this pattern: the school, the motifs, the colors, the story, and the sources.</summary>
    public string Explain(PatternLanguage language = PatternLanguage.Both) => Story.Write(this, language);
}
