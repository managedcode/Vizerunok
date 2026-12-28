using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

/// <summary>How the two detail colors relate to a primary hue in OKLCH.</summary>
public enum PaletteHarmony
{
    /// <summary>Shades of the primary.</summary>
    Monochrome,
    /// <summary>Neighboring hues, 30 degrees on either side.</summary>
    Analogous,
    /// <summary>The opposite hue and a tint of the primary.</summary>
    Complementary,
    /// <summary>The hues 30 degrees either side of the opposite.</summary>
    SplitComplementary,
    /// <summary>Three hues spaced 120 degrees apart.</summary>
    Triadic,
    /// <summary>The primary with warm and cool grays.</summary>
    WithNeutrals,
}

/// <summary>Where to place the primary color.</summary>
public enum PaletteGround
{
    /// <summary>Use the primary as ink on a light ground.</summary>
    Light,
    /// <summary>Use the primary as ink on a dark ground.</summary>
    Dark,
    /// <summary>Use the exact primary as the ground.</summary>
    Primary,
}

/// <summary>A checked set of colors. Pass Primary, Harmony and Ground as Color, Harmony and Ground in <see cref="PatternOptions"/>.</summary>
/// <param name="Primary">The requested color in lower case.</param>
/// <param name="Harmony">The color relationship.</param>
/// <param name="Ground">The selected ground.</param>
/// <param name="Background">The ground color.</param>
/// <param name="Main">The main ink.</param>
/// <param name="Second">One detail color. Details can trade places across tiles.</param>
/// <param name="Accent">The other detail color.</param>
/// <param name="Outline">The ink used for ceramic outlines.</param>
public sealed record GeneratedPalette(string Primary, PaletteHarmony Harmony, PaletteGround Ground,
    string Background, string Main, string Second, string Accent, string Outline)
{
    internal Paint[] Paints => new Paint(Background, Main, Second, Accent, Outline).Variations();
    internal bool ReducedChroma { get; init; }

    /// <summary>Whether the primary ink needed a change for contrast.</summary>
    public bool Adjusted => Ground != PaletteGround.Primary && Main != Primary;

    /// <summary>One story line describing the harmony, ground and any adjustment to the primary.</summary>
    public string Describe(PatternLanguage language)
    {
        var (en, uk) = Harmony switch
        {
            PaletteHarmony.Monochrome => ("Monochrome", "Монохромна палітра"),
            PaletteHarmony.Analogous => ("Analogous hues", "Сусідні кольори"),
            PaletteHarmony.Complementary => ("Complementary hues", "Доповняльні кольори"),
            PaletteHarmony.SplitComplementary => ("Split-complementary hues", "Розділено-доповняльна палітра"),
            PaletteHarmony.Triadic => ("Triadic hues", "Тріада кольорів"),
            _ => ("Primary with neutrals", "Основний колір із нейтральними відтінками"),
        };
        var (surface, tlo) = Ground switch
        {
            PaletteGround.Light => ("a light ground", "світлому тлі"),
            PaletteGround.Dark => ("a dark ground", "темному тлі"),
            _ => ($"the primary color {Primary}", $"тлі основного кольору {Primary}"),
        };
        var ukrainian = language == PatternLanguage.Ukrainian;
        var description = ukrainian ? $"{uk} на {tlo}." : $"{en} on {surface}.";
        if (!Adjusted) return description;
        var (change, adjustment) = ReducedChroma ? ("Lightness and chroma", "світлоту й насиченість") : ("Lightness", "світлоту");
        return description + (ukrainian
            ? $" Для контрасту змінено {adjustment} основної барви з {Primary} на {Main}."
            : $" {change} adjusted for contrast from {Primary} to {Main}.");
    }
}
