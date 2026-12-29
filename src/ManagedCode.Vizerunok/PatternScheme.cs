namespace ManagedCode.Vizerunok;

/// <summary>The structure of a complete ornament.</summary>
public enum PatternScheme
{
    /// <summary>A periodic field of equally spaced cells.</summary>
    Repeat,
    /// <summary>Horizontal bands of square tiles.</summary>
    Bands,
    /// <summary>A square centre with a narrow frame of tiles.</summary>
    Medallion,
    /// <summary>A square centre surrounded by twelve tiles.</summary>
    Radial,
    /// <summary>Mirrored columns between two side borders.</summary>
    Axis,
    /// <summary>Stitched signs in a bordered field for one school or in two rows flanking the centre of a mix.</summary>
    Letters,
}

/// <summary>How neighbouring cells form a repeat.</summary>
public enum PatternArrangement
{
    /// <summary>Aligned rows.</summary>
    Straight,
    /// <summary>Alternate motifs or reflections on both axes. Requires an even grid.</summary>
    Checkerboard,
    /// <summary>Shift alternate rows by half a cell. Requires an even grid.</summary>
    Brick,
    /// <summary>Reflect adjacent columns. Requires an even grid.</summary>
    Mirror,
}
