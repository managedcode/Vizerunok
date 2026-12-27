namespace ManagedCode.Vizerunok;

/// <summary>A way of seeing colors that every pattern must survive.</summary>
public enum ColorVision
{
    /// <summary>Full color vision.</summary>
    Full,

    /// <summary>No red cones.</summary>
    Protanopia,

    /// <summary>No green cones.</summary>
    Deuteranopia,

    /// <summary>No blue cones.</summary>
    Tritanopia,

    /// <summary>Black and white: print, e-ink, or no color vision.</summary>
    Grayscale,
}

/// <summary>How readable a pattern is in one kind of color vision.</summary>
/// <param name="Vision">The kind of vision.</param>
/// <param name="ShapeContrast">The WCAG contrast ratio between the outline of the motif and the ground.</param>
/// <param name="ColorDifference">The smallest difference between two neighbor colors, where 0 means the same color and 1 means black next to white.</param>
/// <param name="Passes">Whether both values reach the required minimum.</param>
public sealed record AccessibilityResult(ColorVision Vision, double ShapeContrast, double ColorDifference, bool Passes);

/// <summary>The result of the color check of one pattern.</summary>
public sealed record AccessibilityReport(IReadOnlyList<AccessibilityResult> Results)
{
    /// <summary>The minimum contrast between a motif and its ground, from WCAG 2.2, success criterion 1.4.11.</summary>
    public const double MinimumShapeContrast = 3;

    /// <summary>The minimum difference between two neighbor colors.</summary>
    public const double MinimumColorDifference = 0.08;

    /// <summary>Whether the pattern is readable in every kind of vision.</summary>
    public bool Passes => Results.All(result => result.Passes);
}
