namespace ManagedCode.Vizerunok;

/// <summary>The structure of a complete ornament.</summary>
public enum PatternScheme
{
    /// <summary>A periodic field of equally spaced cells.</summary>
    Repeat,
    /// <summary>Horizontal rows between narrow borders.</summary>
    Bands,
    /// <summary>A large centre, four corners and a frame.</summary>
    Medallion,
    /// <summary>A centre with concentric rings of rays.</summary>
    Radial,
    /// <summary>Pairs reflected across a vertical axis.</summary>
    Axis,
}

/// <summary>How neighbouring cells form a repeat.</summary>
public enum PatternArrangement
{
    /// <summary>Aligned rows.</summary>
    Straight,
    /// <summary>Alternate large and small cells on both axes. Requires an even grid.</summary>
    Checkerboard,
    /// <summary>Shift alternate rows by half a cell. Requires an even grid.</summary>
    Brick,
    /// <summary>Reflect adjacent columns. Requires an even grid.</summary>
    Mirror,
}
