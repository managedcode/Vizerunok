namespace ManagedCode.Vizerunok;

/// <summary>The size and the composition of a pattern.</summary>
public enum PatternShape
{
    /// <summary>One square, for icons and avatars.</summary>
    Tile,

    /// <summary>A composition three times wider than tall, for cards.</summary>
    Card,

    /// <summary>A large square composition, for covers and hero sections.</summary>
    Cover,

    /// <summary>A long band, eighteen times wider than tall, for headers and footers.</summary>
    Strip,
}

/// <summary>The geometry to look for in a school's motifs.</summary>
public enum PatternFigure
{
    /// <summary>Use the full range of motifs, including plants and birds.</summary>
    Any,

    /// <summary>Use circles, petals, arcs and spirals.</summary>
    Round,

    /// <summary>Use squares and diamonds.</summary>
    Square,

    /// <summary>Use triangles, rays and zigzags.</summary>
    Triangular,
}

/// <summary>What the main motif shows.</summary>
public enum PatternSubject
{
    /// <summary>No restriction.</summary>
    Any,
    /// <summary>Geometric ornament.</summary>
    Geometric,
    /// <summary>Flowers, leaves, fruit and trees.</summary>
    Plants,
    /// <summary>Birds and other animals.</summary>
    Animals,
    /// <summary>Objects.</summary>
    Things,
}

/// <summary>How to choose schools and compose their motifs.</summary>
public enum PatternMix
{
    /// <summary>One historical school.</summary>
    One,
    /// <summary>Two to five historical schools, led by the first.</summary>
    Blend,
    /// <summary>Any school, layout and checked palette, with optional invention.</summary>
    Free,
}

/// <summary>How close a pattern stays to the handmade original.</summary>
public enum PatternStyle
{
    /// <summary>The motifs of the school as large flat shapes that fill the whole square.</summary>
    Abstract,

    /// <summary>Close to real embroidery, weaving, or painting: fine lines, small stitches, and borders.</summary>
    Natural,
}

/// <summary>The colors of a pattern.</summary>
public enum PatternTheme
{
    /// <summary>The colors that the school itself uses.</summary>
    Traditional,

    /// <summary>The violet, magenta, blue, and yellow of Managed Code and .NET.</summary>
    ManagedCode,

    /// <summary>.NET violet with lilac, sky blue, and a little yellow, for pages with many patterns.</summary>
    ManagedCodeSoft,

    /// <summary>The fires, flowers, and dark water of the Kupala night.</summary>
    KupalaNight,

    /// <summary>The blue sky above a yellow field.</summary>
    SteppeAndSky,

    /// <summary>Red and pink poppies.</summary>
    Poppies,

    /// <summary>The greens of the Carpathian forest with pink and blue flowers.</summary>
    CarpathianForest,

    /// <summary>Black and white only.</summary>
    Mono,

    /// <summary>Viburnum.</summary>
    Viburnum,

    /// <summary>Sunflower.</summary>
    Sunflower,

    /// <summary>Lavender.</summary>
    Lavender,

    /// <summary>Flax in Bloom.</summary>
    Flax,

    /// <summary>Cherry Orchard.</summary>
    CherryOrchard,

    /// <summary>Black Sea.</summary>
    BlackSea,

    /// <summary>Dnipro Reeds.</summary>
    DniproReeds,

    /// <summary>Snow on Hoverla.</summary>
    Hoverla,

    /// <summary>Linen.</summary>
    Linen,

    /// <summary>Fired Clay.</summary>
    FiredClay,

    /// <summary>Indigo.</summary>
    Indigo,

    /// <summary>Brass.</summary>
    Brass,

    /// <summary>Kyiv Neon.</summary>
    KyivNeon,

    /// <summary>Odesa Dawn.</summary>
    OdesaDawn,

    /// <summary>Autumn Vines.</summary>
    AutumnVines,

    /// <summary>Salt Lakes.</summary>
    SaltLakes,
}

/// <summary>Settings of one pattern. The defaults draw a tile in the traditional colors of the school that the name leads to.</summary>
public sealed record PatternOptions
{
    /// <summary>One key from <see cref="Vizerunok.Schools.All"/>. Omit both school settings to select historical ornaments by name.</summary>
    public string? School { get; init; }

    /// <summary>
    /// One to five distinct school keys. The first leads. Letters places partners in order from the centre out. Other layouts treat them as a set.
    /// Omit <see cref="School"/> unless both settings specify the same single school.
    /// </summary>
    public IReadOnlyList<string>? Schools { get; init; }

    /// <summary>Drawing seed from 0 to 9999. Zero keeps the original drawing.
    /// Changes motifs and layout choices without changing the selected schools.</summary>
    public int Variation { get; init; }

    /// <summary>What to depict. A subject takes priority over a figure.</summary>
    public PatternSubject Subject { get; init; }

    /// <summary>Choose schools automatically. Explicit One retains the single-school tile layouts.
    /// Omit this setting to stitch a name by default.</summary>
    public PatternMix Mix { get => SelectedMix ?? PatternMix.One; init => SelectedMix = value; }
    internal PatternMix? SelectedMix { get; private init; }

    /// <summary>Fix the number of schools in Blend or Free at two to five.</summary>
    public int? Styles { get; init; }

    /// <summary>Try mirrored fragments alongside whole motifs. By default only Free sometimes does this.</summary>
    public bool? Invent { get; init; }

    /// <summary>The layout. A name alone selects Letters. With a chosen school, omit the designer settings
    /// for a single tile, an automatic cover or bands on a card or strip.</summary>
    public PatternScheme? Scheme { get; init; }

    /// <summary>Main tiles across a repeat or centre (1, 2, 3, 4, 6 or 8).
    /// Specifying a grid alone selects a repeat on a square.</summary>
    public int? Grid { get; init; }

    /// <summary>Use up to this many distinct motifs (1–5), at least one per selected school.
    /// A restricted figure or small grid may offer fewer.</summary>
    public int? Variety { get; init; }

    /// <summary>How cells repeat. Setting this selects Repeat. Only straight rows fit an odd grid.</summary>
    public PatternArrangement? Arrangement { get; init; }

    /// <summary>The composition to draw.</summary>
    public PatternShape Shape { get => SelectedShape ?? PatternShape.Tile; init => SelectedShape = value; }

    internal PatternShape? SelectedShape { get; private init; }

    /// <summary>
    /// Selects motifs and, by default, a school with at least two matches.
    /// A named school with no match keeps its own motifs. In natural style this guides the central motif.
    /// </summary>
    public PatternFigure Figure { get; init; } = PatternFigure.Any;

    /// <summary>How close the pattern stays to the handmade original.</summary>
    public PatternStyle Style { get; init; } = PatternStyle.Abstract;

    /// <summary>
    /// From 0, sharp geometry, to 1, round shapes: zigzags become waves, stars become petals, and stepped weaving gets soft edges.
    /// When omitted, this is 1 for <see cref="PatternFigure.Round"/> and 0 for other figures.
    /// In the natural style only brush tips and corners soften.
    /// </summary>
    public double? Roundness { get; init; }

    internal double EffectiveRoundness => Roundness ?? (Figure == PatternFigure.Round ? 1 : 0);

    /// <summary>
    /// From 0, busy, to 1, calm: larger motifs, fewer small details, and fewer changes of color.
    /// In the natural style it simplifies side details and borders, keeping the central motif.
    /// </summary>
    public double Calm { get; init; }

    /// <summary>The colors to use when <see cref="Color"/> is not set.</summary>
    public PatternTheme Theme { get => SelectedTheme ?? PatternTheme.Traditional; init => SelectedTheme = value; }

    internal PatternTheme? SelectedTheme { get; private init; }
    internal School? PaletteSchool { get; init; }

    /// <summary>A brand color such as <c>#512bd4</c>. The generator builds a readable palette from it.</summary>
    public string? Color { get; init; }

    /// <summary>Choose a harmony for <see cref="Color"/>. Omit it to keep the original brand palette.</summary>
    public PaletteHarmony? Harmony { get; init; }

    /// <summary>Ground for a harmony. Defaults to light when a harmony is selected.</summary>
    public PaletteGround? Ground { get; init; }

    // Inline SVGs for different harmonies must not share colored <use> targets.
    internal string? ColorKey => Harmony is null ? Color : $"{Color}/{Harmony}/{Ground ?? PaletteGround.Light}";

    /// <summary>An optional value for the <c>class</c> attribute of the <c>svg</c> element.</summary>
    public string? CssClass { get; init; }
}
