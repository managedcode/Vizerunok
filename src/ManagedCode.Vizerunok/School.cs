namespace ManagedCode.Vizerunok;

/// <summary>A historical tradition or modern design, its place, technique and story.</summary>
public sealed record School
{
    /// <summary>A stable key such as <c>petrykivka</c>.</summary>
    public required string Key { get; init; }

    /// <summary>The historical pool is used for automatic selection unless the mix is Free.</summary>
    public PatternGroup Group => Evidence?.Status == "modern" ? PatternGroup.Modern : PatternGroup.Historical;

    /// <summary>The schemes used for automatic covers from this school.</summary>
    public IReadOnlyList<PatternScheme> Schemes { get; init; } = [];

    internal Drawing.Alphabet Art { get; init; } = null!;

    /// <summary>Nominative noun phrase for a personal summary, up to 60 characters without a final full stop.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720", Justification = "Short names the catalogue’s short phrase, not a numeric type.")]
    public required LocalizedText Short { get; init; }

    /// <summary>Short map label.</summary>
    public LocalizedText Label { get; init; } = null!;

    /// <summary>Kind of work, for example embroidery or pottery.</summary>
    public LocalizedText Craft { get; init; } = null!;

    /// <summary>Ethnographic region, which may span several administrative units.</summary>
    public LocalizedText Region { get; init; } = null!;

    /// <summary>Administrative area or areas.</summary>
    public LocalizedText Oblast { get; init; } = null!;

    /// <summary>ISO 3166-2:UA codes in the order of the Ukrainian administrative areas. Empty for places abroad.</summary>
    public IReadOnlyList<string> Oblasts { get; init; } = [];

    /// <summary>Where and how the ornament is applied.</summary>
    public LocalizedText Usage { get; init; } = null!;

    /// <summary>Short description of the tradition.</summary>
    public LocalizedText Description { get; init; } = null!;

    /// <summary>History in display order. Undated accounts have no year.</summary>
    public IReadOnlyList<PatternFact> History { get; init; } = [];

    /// <summary>Source IDs for each descriptive field, including the location.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Citations { get; init; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Historical evidence or the modern design's credit, basis and publication rights.</summary>
    public PatternEvidence Evidence { get; init; } = null!;

    /// <summary>Bibliography with stable IDs for footnotes.</summary>
    public IReadOnlyList<PatternSource> Bibliography { get; init; } = [];

    /// <summary>First Wikipedia entry, when cited.</summary>
    public Uri? Wikipedia => Bibliography.FirstOrDefault(source => source.Kind == SourceKind.Wikipedia)?.Url;

    /// <summary>Drawing provenance, in the same order as the drawing files.</summary>
    public IReadOnlyList<PatternMotif> Motifs { get; init; } = [];

    /// <summary>The name of the tradition.</summary>
    public required LocalizedText Title { get; init; }

    /// <summary>The village, town, or region.</summary>
    public required LocalizedText Place { get; init; }

    /// <summary>How people make it.</summary>
    public required LocalizedText Technique { get; init; }

    /// <summary>The type of mark used to render natural motifs.</summary>
    public string Pen { get; init; } = "";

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
