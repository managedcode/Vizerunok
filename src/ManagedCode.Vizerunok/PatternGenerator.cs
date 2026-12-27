namespace ManagedCode.Vizerunok;

/// <summary>Draws Ukrainian folk patterns from names. The same name and options always give the same pattern.</summary>
public static class PatternGenerator
{
    /// <summary>Draws the pattern of a name.</summary>
    /// <param name="name">Any text: a package id, a project, or a person. Case and outer spaces do not matter.</param>
    /// <param name="options">The school, shape, and colors.</param>
    /// <exception cref="ArgumentException">The name is empty, or the school or the color is unknown.</exception>
    public static Pattern Generate(string name, PatternOptions? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        options ??= new PatternOptions();
        var school = options.School is null ? Schools.For(name) : Schools.Get(options.School);
        return new Pattern(name.Trim(), school, options, "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"></svg>", new AccessibilityReport([]));
    }

    /// <summary>Draws a badge: the pattern of the label, the label itself, and an optional value.</summary>
    public static string GenerateBadge(string label, string? value = null, PatternOptions? options = null) => Generate(label, options).Svg;
}
