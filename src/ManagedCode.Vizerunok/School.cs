namespace ManagedCode.Vizerunok;

/// <summary>One regional tradition: where it comes from, how it is made, and its story.</summary>
public sealed record School
{
    /// <summary>A stable key such as <c>petrykivka</c>.</summary>
    public required string Key { get; init; }

    /// <summary>The schemes used for automatic covers from this school.</summary>
    public IReadOnlyList<PatternScheme> Schemes => Drawing.Composition.Schemes(Key);

    /// <summary>The name of the tradition.</summary>
    public required LocalizedText Title { get; init; }

    /// <summary>The village, town, or region.</summary>
    public required LocalizedText Place { get; init; }

    /// <summary>How people make it.</summary>
    public required LocalizedText Technique { get; init; }

    /// <summary>The traditional colors.</summary>
    public required LocalizedText Colors { get; init; }

    /// <summary>A short documented story.</summary>
    public required LocalizedText Story { get; init; }

    /// <summary>Documented motifs, with transliteration and meaning in English.</summary>
    public IReadOnlyList<LocalizedText> MotifNames { get; init; } = [];

    /// <summary>Latitude of the center of the tradition.</summary>
    public required double Latitude { get; init; }

    /// <summary>Longitude of the center of the tradition.</summary>
    public required double Longitude { get; init; }

    /// <summary>Pages that support the facts above.</summary>
    public required IReadOnlyList<Uri> Sources { get; init; }
}
