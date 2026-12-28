namespace ManagedCode.Vizerunok.Drawing;

internal sealed record Paint(string Ground, string Main, string Second, string Accent, string Line)
{
    internal static readonly Paint Roles = new("@0", "@1", "@2", "@3", "@4");
    internal string[] Colors => [Ground, Main, Second, Accent, Line];

    // Alternate the details on adjacent tiles without changing the ground or silhouette.
    internal Paint[] Variations() => [this, this with { Second = Accent, Accent = Second }];
}

internal static class Palettes
{
    internal static Paint[] For(string school, PatternOptions options) => For(Schools.Get(school), options);

    internal static Paint[] For(School school, PatternOptions options) =>
        options.Harmony is not null ? PaletteGenerator.Select(options).Paints :
        options.Color is { } brand ? Color.Palette.Brand(brand) : options.Theme switch
        {
            PatternTheme.Traditional when options.Style == PatternStyle.Natural && school.Art.Natural is { } paints => paints,
            PatternTheme.Traditional => school.Art.Palettes,
            PatternTheme.ManagedCode when options.Style == PatternStyle.Natural && school.Art.Managed is { } paints => paints,
            PatternTheme.ManagedCode => ManagedCode,
            PatternTheme.ManagedCodeSoft => ManagedCodeSoft,
            PatternTheme.KupalaNight => KupalaNight,
            PatternTheme.SteppeAndSky => SteppeAndSky,
            PatternTheme.Poppies => Poppies,
            PatternTheme.CarpathianForest => CarpathianForest,
            PatternTheme.Mono => Mono,
            _ => Color.NamedPalette.All[options.Theme].Paints,
        };

    private static readonly Paint[] Mono =
    [
        new("#ffffff", "#000000", "#000000", "#ffffff", "#000000"),
        new("#000000", "#ffffff", "#ffffff", "#000000", "#ffffff"),
    ];

    private static readonly Paint[] ManagedCode = [
            new("#512bd4", "#ffd93b", "#ff9ede", "#ffffff", "#1d0a5c"),
            new("#ffb3e6", "#512bd4", "#c4127f", "#ffffff", "#1d0a5c"),
            new("#ffe04a", "#512bd4", "#d1118a", "#ffffff", "#1d0a5c"),
            new("#93d5ff", "#1d0a5c", "#512bd4", "#ffe04a", "#1d0a5c"),
            new("#d1118a", "#ffffff", "#ffd93b", "#ffb3e6", "#3a0a4c"),
        ];

    private static readonly Paint[] KupalaNight = [
            new("#0d1147", "#ff3d8b", "#ffd52e", "#2de0c8", "#ffd52e"),
            new("#ffd52e", "#0d1147", "#e0126b", "#ffffff", "#0d1147"),
            new("#e0126b", "#ffe9f2", "#ffd52e", "#2de0c8", "#0d1147"),
            new("#2de0c8", "#0d1147", "#c20f5c", "#ffffff", "#0d1147"),
        ];

    private static readonly Paint[] SteppeAndSky = [
            new("#ffd000", "#0057b7", "#ffffff", "#d9102b", "#00286b"),
            new("#0057b7", "#ffd000", "#ffffff", "#7cc7ff", "#ffffff"),
            new("#bfe4ff", "#0057b7", "#d8102a", "#ffd000", "#00286b"),
            new("#ffffff", "#0057b7", "#ffd000", "#d9102b", "#00286b"),
        ];

    private static readonly Paint[] Poppies = [
            new("#ff5a36", "#4a0420", "#ffe9d6", "#ffc2d6", "#4a0420"),
            new("#ffc2d6", "#d00f3a", "#8a0f3f", "#ffffff", "#4a0420"),
            new("#8a0f3f", "#ffc2d6", "#ff7a4d", "#ffe9d6", "#ffe9d6"),
            new("#ffe9d6", "#d00f3a", "#ff8a3d", "#8a0f3f", "#4a0420"),
        ];

    private static readonly Paint[] CarpathianForest = [
            new("#0a5c46", "#c9f26b", "#ffffff", "#ff8fb8", "#c9f26b"),
            new("#c9f26b", "#0a5c46", "#1f3fd6", "#ffffff", "#06382b"),
            new("#ffb0cb", "#0a5c46", "#1f3fd6", "#ffffff", "#06382b"),
            new("#1f3fd6", "#c9f26b", "#ffb0cb", "#ffffff", "#ffffff"),
        ];

    private static readonly Paint[] ManagedCodeSoft = [
            new("#e6deff", "#512bd4", "#a48bfb", "#c5a5ff", "#512bd4"),
            new("#ffd0eb", "#c8107f", "#ff8acf", "#c5a5ff", "#c8107f"),
            new("#ffe583", "#512bd4", "#ff97d6", "#c5a5ff", "#512bd4"),
            new("#c2e5ff", "#512bd4", "#56b1f2", "#c5a5ff", "#512bd4"),
            new("#512bd4", "#ffffff", "#a48bfb", "#ffd93b", "#ffffff"),
        ];
}
