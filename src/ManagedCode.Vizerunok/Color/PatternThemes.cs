using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok;

/// <summary>Display names for the built-in palettes.</summary>
public static class PatternThemes
{
    /// <summary>Returns the name to show beside a palette swatch.</summary>
    public static LocalizedText Name(PatternTheme theme) => theme switch
    {
        PatternTheme.Traditional => new("Traditional", "Традиційна"),
        PatternTheme.ManagedCode => new("Managed Code", "Фірмова"),
        PatternTheme.ManagedCodeSoft => new("Soft tones", "Пастельна"),
        PatternTheme.KupalaNight => new("Kupala Night", "Купальська ніч"),
        PatternTheme.SteppeAndSky => new("Steppe and Sky", "Степ і небо"),
        PatternTheme.Poppies => new("Poppies", "Маки"),
        PatternTheme.CarpathianForest => new("Carpathian Forest", "Карпатський ліс"),
        PatternTheme.Mono => new("Black and White", "Чорно-біла"),
        _ when NamedPalette.All.TryGetValue(theme, out var palette) => palette.Name,
        _ => throw new ArgumentOutOfRangeException(nameof(theme)),
    };
}
