namespace ManagedCode.Vizerunok;

/// <summary>The size and the composition of a pattern.</summary>
public enum PatternShape
{
    /// <summary>One square motif, for icons and avatars.</summary>
    Tile,

    /// <summary>A motif between two side motifs, three times wider than tall, for cards.</summary>
    Card,

    /// <summary>A large square composition, for covers and hero sections.</summary>
    Cover,

    /// <summary>A long band, eighteen times wider than tall, for headers and footers.</summary>
    Strip,
}

/// <summary>The colors of a pattern.</summary>
public enum PatternTheme
{
    /// <summary>The colors that the school itself uses.</summary>
    Traditional,

    /// <summary>The violet, magenta, blue, and yellow of Managed Code and .NET.</summary>
    ManagedCode,

    /// <summary>Black and white only.</summary>
    Mono,
}

/// <summary>Settings of one pattern. The defaults draw a tile in the traditional colors of the school that the name leads to.</summary>
public sealed record PatternOptions
{
    /// <summary>The key of a school from <see cref="Schools.All"/>, or <see langword="null"/> to let the name decide.</summary>
    public string? School { get; init; }

    /// <summary>The composition to draw.</summary>
    public PatternShape Shape { get; init; } = PatternShape.Tile;

    /// <summary>The colors to use when <see cref="Color"/> is not set.</summary>
    public PatternTheme Theme { get; init; } = PatternTheme.Traditional;

    /// <summary>A brand color such as <c>#512bd4</c>. The generator builds a readable palette from it.</summary>
    public string? Color { get; init; }

    /// <summary>An optional value for the <c>class</c> attribute of the <c>svg</c> element.</summary>
    public string? CssClass { get; init; }
}
