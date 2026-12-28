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
    internal static Paint[] For(string school, PatternOptions options) =>
        options.Harmony is not null ? PaletteGenerator.Select(options).Paints :
        options.Color is { } brand ? Color.Palette.Brand(brand) : options.Theme switch
        {
            PatternTheme.Traditional when options.Style == PatternStyle.Natural && Natural.TryGetValue(school, out var paints) => paints,
            PatternTheme.Traditional => Traditional[school],
            PatternTheme.ManagedCode when options.Style == PatternStyle.Natural && Natural.TryGetValue("mc:" + school, out var paints) => paints,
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

    private static readonly Dictionary<string, Paint[]> Traditional = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = [
            new("#fff4d6", "#d9102b", "#ffb600", "#ffd84d", "#0a7a43"),
            new("#ffc72e", "#d9102b", "#fff4d6", "#fff4d6", "#0a5c38"),
            new("#d9102b", "#ffc72e", "#fff4d6", "#d9102b", "#0a4f30"),
            new("#0f4bd6", "#fff4d6", "#8ec5ff", "#ffc72e", "#0fae5e"),
        ],
        ["krolevets"] = [
            new("#ffffff", "#e0102a", "#e0102a", "#e0102a", "#e0102a"),
            new("#e0102a", "#ffffff", "#ffffff", "#ffffff", "#ffffff"),
        ],
        ["kosiv"] = [
            new("#fff3d1", "#0b7d3c", "#ffc02e", "#ffffff", "#3b1a0c"),
            new("#ffc02e", "#0b7d3c", "#fff3d1", "#ffffff", "#3b1a0c"),
            new("#0b7d3c", "#ffc02e", "#fff3d1", "#ffffff", "#2b1207"),
        ],
        ["hutsul"] = [
            new("#ffb01f", "#c40d24", "#0b8a4b", "#ffe9c2", "#15100f"),
            new("#c40d24", "#ffb01f", "#0b8a4b", "#ffe9c2", "#15100f"),
            new("#15100f", "#ffb01f", "#c40d24", "#ffe9c2", "#0b8a4b"),
        ],
        ["samchykivka"] = [
            new("#ffcf24", "#d9102b", "#1a56db", "#fff6df", "#0c3b24"),
            new("#fff6df", "#1a56db", "#d9102b", "#ffcf24", "#0c3b24"),
            new("#d9102b", "#fff6df", "#1a56db", "#ffcf24", "#0c2f1e"),
        ],
        ["trypillia"] = [
            new("#f58a4b", "#2a0f0a", "#a3230f", "#ffe6c7", "#2a0f0a"),
            new("#ffe6c7", "#a3230f", "#2a0f0a", "#f58a4b", "#2a0f0a"),
            new("#a3230f", "#ffe6c7", "#f58a4b", "#ffe6c7", "#2a0f0a"),
        ],
        ["podillia"] = [
            new("#fff8ea", "#15100f", "#d8102a", "#ffb81c", "#15100f"),
            new("#d8102a", "#fff8ea", "#15100f", "#ffb81c", "#15100f"),
            new("#15100f", "#fff8ea", "#d8102a", "#ffb81c", "#fff8ea"),
        ],
        ["ornek"] = [
            new("#ffffff", "#0a6fd0", "#d9102b", "#ffb81c", "#0b7d57"),
            new("#0a4fb0", "#ffffff", "#5cc8f2", "#ffb81c", "#37c99a"),
            new("#ffd9a8", "#d8102a", "#0a4fb0", "#ffffff", "#0b6b4b"),
        ],
        ["boiko"] = [
            new("#fff8ea", "#d8102a", "#1546b8", "#ffb81c", "#15100f"),
            new("#fff8ea", "#1546b8", "#d8102a", "#ffb81c", "#15100f"),
        ],
        ["yavoriv"] = [
            new("#fff6df", "#d9102b", "#0b8a4b", "#ffc72e", "#0c3b24"),
            new("#ffc72e", "#d9102b", "#fff6df", "#fff6df", "#0c4a2b"),
            new("#d9102b", "#ffc72e", "#fff6df", "#fff6df", "#2b0710"),
        ],
        ["volyn"] = [
            new("#ffffff", "#d8102a", "#15100f", "#ffb81c", "#15100f"),
            new("#d8102a", "#ffffff", "#15100f", "#ffffff", "#15100f"),
            new("#15100f", "#ffffff", "#d8102a", "#ffb81c", "#ffffff"),
        ],
        ["sorokoklyn"] = [
            new("#fff3da", "#15100f", "#ff9d00", "#d9102b", "#fff3da"),
            new("#15100f", "#ff9d00", "#d9102b", "#fff3da", "#0b8a4b"),
        ],
        ["borshchiv"] = [
            new("#15100f", "#d9102b", "#fff0d9", "#ffb000", "#fff0d9"),
            new("#15100f", "#ffb000", "#d9102b", "#fff0d9", "#fff0d9"),
            new("#d9102b", "#15100f", "#15100f", "#ffb000", "#fff0d9"),
        ],
        ["opishnia"] = [
            new("#fff0d2", "#d9601a", "#0f7a3c", "#ffbf24", "#4a1f0d"),
            new("#ffbf24", "#fff0d2", "#d9481c", "#0f7a3c", "#4a1f0d"),
            new("#0f7a3c", "#ffbf24", "#fff0d2", "#d9601a", "#3a1608"),
        ],
        ["polissia"] = [
            new("#ffffff", "#d8102a", "#ff8fa3", "#d8102a", "#d8102a"),
            new("#d8102a", "#ffffff", "#ffb3c0", "#ffffff", "#ffffff"),
            new("#fff3da", "#a80f22", "#15100f", "#a80f22", "#15100f"),
        ],
        ["vytynanka"] = [
            new("#ffffff", "#15100f", "#15100f", "#d9102b", "#15100f"),
            new("#d9102b", "#ffffff", "#ffffff", "#ffc72e", "#ffffff"),
            new("#1546d8", "#ffffff", "#ffffff", "#ffc72e", "#ffffff"),
            new("#ffc72e", "#15100f", "#15100f", "#d9102b", "#15100f"),
        ],
        ["chernihiv"] = [
            new("#2f66bd", "#ffffff", "#a9c7f2", "#ffffff", "#ffffff"),
            new("#eef4fd", "#2f66bd", "#a9c7f2", "#2f66bd", "#2f66bd"),
            new("#c43a52", "#ffffff", "#ffc7cf", "#ffffff", "#ffffff"),
        ],
        ["ruzha"] = [
            new("#d9102b", "#fff3da", "#ffb81c", "#15100f", "#15100f"),
            new("#15100f", "#ffb81c", "#fff3da", "#d9102b", "#d9102b"),
            new("#ffb81c", "#15100f", "#d9102b", "#fff3da", "#fff3da"),
        ],
        ["poltava"] = [
            new("#c3dccf", "#2a665c", "#ffffff", "#f0b95a", "#2a665c"),
            new("#3a776c", "#ffffff", "#c3dccf", "#f0b95a", "#ffffff"),
            new("#fff7e6", "#3a776c", "#eab54f", "#c3dccf", "#3a776c"),
        ],
        ["bubnivka"] = [
            new("#fff0d2", "#d9481c", "#7fb24a", "#ffc02e", "#4a160a"),
            new("#ffb13b", "#8a2312", "#fff0d2", "#fff0d2", "#3a0f06"),
            new("#d9481c", "#fff0d2", "#ffc02e", "#7fb24a", "#3a0f06"),
        ],
        ["kylym"] = [
            new("#1b1f52", "#ff5a7a", "#ffc02e", "#fff0d2", "#3fae6b"),
            new("#ff8fa0", "#b30d2c", "#fff0d2", "#ffc02e", "#1b1f52"),
            new("#136b45", "#ffc02e", "#ff8fa0", "#fff0d2", "#1b1f52"),
        ],
        ["lemko"] = [
            new("#1a2a8a", "#ffffff", "#ffc72e", "#ff5a6e", "#ffffff"),
            new("#d8102a", "#ffffff", "#ffc72e", "#ffffff", "#ffffff"),
            new("#ffc72e", "#15100f", "#d8102a", "#d8102a", "#15100f"),
        ],
        ["horodok"] = [
            new("#ffffff", "#d9102b", "#15100f", "#ffb81c", "#15100f"),
            new("#d9102b", "#ffffff", "#15100f", "#ffb81c", "#15100f"),
            new("#ffc6d0", "#d8102a", "#ffffff", "#15100f", "#15100f"),
        ],
        ["lizhnyk"] = [
            new("#f6eedf", "#1c1614", "#d9102b", "#ff9d00", "#1c1614"),
            new("#1c1614", "#f6eedf", "#9b8f82", "#d9102b", "#f6eedf"),
        ],
        ["tavriia"] = [
            new("#9dd2e9", "#134887", "#499ad3", "#ffffff", "#f35b25"),
            new("#a8d1e4", "#174685", "#368dc2", "#ffffff", "#ef6324"),
        ],
        ["ikanycha"] = [
            new("#100e19", "#f23936", "#ffc427", "#fffced", "#fffced"),
            new("#100e19", "#d7222c", "#ffce33", "#fffced", "#fffced"),
        ],
        ["kryvulka"] = [
            new("#17132b", "#ff4350", "#2cbacf", "#fff5dd", "#ffc12c"),
            new("#181126", "#f83b46", "#40c7cc", "#fff4d7", "#ffa624"),
        ],
        ["rizba"] = [
            new("#e5a060", "#4b2111", "#99471f", "#ffe3a1", "#4b2111"),
            new("#cd814a", "#411807", "#793614", "#ffda91", "#411807"),
        ],
        ["mosiazh"] = [
            new("#17131b", "#ffca43", "#b1742d", "#fff1a6", "#ffd66b"),
            new("#221513", "#f6ac2a", "#ba6922", "#fff2ae", "#ffcc46"),
        ],
        ["plakhta"] = [
            new("#241449", "#d71c57", "#e99221", "#ffe7a4", "#291854"),
            new("#231747", "#d61c58", "#ffa62b", "#ffeed0", "#231747"),
        ],
        ["kots"] = [
            new("#15387b", "#f23a41", "#39a774", "#fff0cd", "#15387b"),
            new("#fff1cd", "#174490", "#cb1436", "#18775e", "#fff1cd"),
        ],
        ["panianky"] = [
            new("#672044", "#ff6290", "#2661bd", "#fff5e3", "#ffcc14"),
            new("#552044", "#f34a86", "#175eb8", "#ffffff", "#ffc628"),
        ],
        ["bereg"] = [
            new("#fff8ed", "#d41432", "#1148a2", "#fff8ed", "#d41432"),
            new("#ffffff", "#104aa2", "#d41432", "#ffffff", "#104aa2"),
        ],
        ["gagauz"] = [
            new("#110f20", "#ff6997", "#de1038", "#ffc8ae", "#57c587"),
            new("#110f20", "#ff8ea6", "#e0144d", "#ffd2aa", "#27a882"),
        ],
        ["vybiika"] = [
            new("#f6e8cd", "#143676", "#143676", "#f6e8cd", "#143676"),
            new("#f2e3c9", "#201e2e", "#201e2e", "#f2e3c9", "#201e2e"),
        ],
        ["kobolchyn"] = [
            new("#15141c", "#e8e7ed", "#9393b0", "#ffffff", "#e8e7ed"),
            new("#17161b", "#d8d6e0", "#9996ab", "#ffffff", "#d8d6e0"),
        ],
    };

    private static readonly Dictionary<string, Paint[]> Natural = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = [
            new("#fffdf7", "#d3202f", "#ffb81c", "#ffe27a", "#1d6b3c"),
            new("#14110f", "#e63946", "#ffb81c", "#fff1c2", "#3fa35b"),
            new("#fffdf7", "#2456c7", "#8fbcff", "#ffb81c", "#1d6b3c"),
        ],
        ["kosiv"] = [
            new("#fbf1d9", "#2e8b4a", "#f0b323", "#fffaf0", "#4a2412"),
            new("#fbf1d9", "#f0b323", "#2e8b4a", "#fffaf0", "#4a2412"),
            new("#f3c64f", "#2e8b4a", "#fffaf0", "#fbf1d9", "#4a2412"),
        ],
        ["samchykivka"] = [
            new("#fff8e6", "#d3202f", "#2456c7", "#ffc72c", "#14422a"),
            new("#fff8e6", "#2456c7", "#d3202f", "#ffc72c", "#14422a"),
            new("#ffc72c", "#d3202f", "#2e8b4a", "#fff8e6", "#14321f"),
        ],
        ["trypillia"] = [
            new("#e49a5f", "#2b1712", "#8a2c1a", "#fff1dc", "#2b1712"),
            new("#f3dcbc", "#8a2c1a", "#2b1712", "#e49a5f", "#2b1712"),
            new("#8a2c1a", "#fbe6c8", "#e49a5f", "#e49a5f", "#2b1712"),
        ],
        ["ornek"] = [
            new("#ffffff", "#1f6fb5", "#d3202f", "#f2b01e", "#17633c"),
            new("#0f4c81", "#ffffff", "#5fc3e4", "#f2b01e", "#a9dcc0"),
            new("#f7ead0", "#c8102e", "#1f6fb5", "#f2b01e", "#17633c"),
        ],
        ["yavoriv"] = [
            new("#ffd23f", "#d3202f", "#fffaf0", "#fffaf0", "#14422a"),
            new("#fffaf0", "#d3202f", "#2e8b4a", "#ffd23f", "#14422a"),
            new("#d3202f", "#ffd23f", "#fffaf0", "#fffaf0", "#2b0d10"),
        ],
        ["sorokoklyn"] = [
            new("#17120f", "#f2b01e", "#d62828", "#fff6e0", "#e8742c"),
            new("#17120f", "#fff6e0", "#d62828", "#f2b01e", "#2f8f4e"),
            new("#d62828", "#fff6e0", "#17120f", "#f2b01e", "#17120f"),
        ],
        ["opishnia"] = [
            new("#fbeed5", "#2e8b4a", "#d97b29", "#f2b01e", "#5a2d14"),
            new("#fbeed5", "#d97b29", "#2e8b4a", "#f2b01e", "#5a2d14"),
            new("#f0c88a", "#fff8ea", "#2e8b4a", "#b8442a", "#4a2412"),
        ],
        ["vytynanka"] = [
            new("#ffffff", "#c8102e", "#c8102e", "#c8102e", "#c8102e"),
            new("#ffffff", "#17151a", "#17151a", "#c8102e", "#17151a"),
            new("#1c4fa0", "#ffffff", "#ffffff", "#ffd23f", "#ffffff"),
            new("#c8102e", "#ffffff", "#ffffff", "#ffd23f", "#ffffff"),
        ],
        ["ruzha"] = [
            new("#c8102e", "#fff6e0", "#f2b01e", "#17120f", "#17120f"),
            new("#17120f", "#f2b01e", "#fff6e0", "#d62828", "#d62828"),
            new("#fff6e0", "#c8102e", "#17120f", "#f2b01e", "#c8102e"),
        ],
        ["bubnivka"] = [
            new("#fff3dc", "#b8442a", "#f2b01e", "#8fb573", "#4a1d10"),
            new("#fff3dc", "#4f8a4c", "#f2b01e", "#e07a4a", "#4a1d10"),
            new("#e8a24e", "#7d2a17", "#fff3dc", "#fff3dc", "#33120a"),
        ],
        ["lemko"] = [
            new("#7d1128", "#ffffff", "#f2b01e", "#ffffff", "#f2b01e"),
            new("#17264d", "#ffffff", "#f2b01e", "#ff7a7a", "#8fd0ff"),
            new("#17120f", "#f2b01e", "#ffffff", "#d62828", "#ffffff"),
        ],
        ["krolevets"] = [
            new("#ffffff", "#c8102e", "#c8102e", "#c8102e", "#c8102e"),
            new("#c8102e", "#ffffff", "#ffffff", "#ffffff", "#ffffff"),
            new("#ffffff", "#c8102e", "#17151a", "#17151a", "#c8102e"),
        ],
        ["hutsul"] = [
            new("#17120f", "#d62828", "#f2a516", "#f6e7c8", "#2f8f4e"),
            new("#17120f", "#f2a516", "#d62828", "#2f8f4e", "#f6e7c8"),
            new("#fbf3e2", "#b3202a", "#17120f", "#f2a516", "#2f8f4e"),
        ],
        ["podillia"] = [
            new("#fffaf0", "#17151a", "#c8102e", "#f2b01e", "#17151a"),
            new("#fffaf0", "#c8102e", "#17151a", "#f2b01e", "#c8102e"),
            new("#c8102e", "#fffaf0", "#17151a", "#f2b01e", "#fffaf0"),
        ],
        ["boiko"] = [
            new("#fffaf0", "#c8102e", "#1c4fa0", "#17151a", "#17151a"),
            new("#fffaf0", "#1c4fa0", "#c8102e", "#f2b01e", "#17151a"),
            new("#fffaf0", "#c8102e", "#17151a", "#f2b01e", "#17151a"),
        ],
        ["volyn"] = [
            new("#ffffff", "#c8102e", "#17151a", "#c8102e", "#17151a"),
            new("#ffffff", "#c8102e", "#1c4fa0", "#f2b01e", "#17151a"),
            new("#c8102e", "#ffffff", "#17151a", "#ffffff", "#ffffff"),
        ],
        ["borshchiv"] = [
            new("#17151a", "#f3ead7", "#c8102e", "#f2b01e", "#f3ead7"),
            new("#17151a", "#d62828", "#f2a516", "#f3ead7", "#f3ead7"),
            new("#fbf3e2", "#17151a", "#8f1d2c", "#e7a72b", "#17151a"),
        ],
        ["polissia"] = [
            new("#ffffff", "#c8102e", "#e8788a", "#c8102e", "#c8102e"),
            new("#fbf3e2", "#b3202a", "#17151a", "#b3202a", "#b3202a"),
            new("#c8102e", "#ffffff", "#ffc2ca", "#ffffff", "#ffffff"),
        ],
        ["chernihiv"] = [
            new("#5b7696", "#ffffff", "#c3d3e6", "#ffffff", "#ffffff"),
            new("#a33a46", "#ffffff", "#f0c3c8", "#ffffff", "#ffffff"),
            new("#37506e", "#ffffff", "#9fb7d1", "#ffffff", "#ffffff"),
        ],
        ["poltava"] = [
            new("#8d7a5c", "#ffffff", "#dccfb6", "#ffffff", "#ffffff"),
            new("#667f86", "#ffffff", "#c4d6d8", "#ffffff", "#ffffff"),
            new("#fbf6ec", "#8d7a5c", "#cdbb98", "#8d7a5c", "#8d7a5c"),
        ],
        ["kylym"] = [
            new("#1c2340", "#d9485f", "#f6c1ab", "#f2b01e", "#7fb069"),
            new("#17151a", "#d9485f", "#7fb069", "#f6e7c8", "#f2b01e"),
            new("#5a1220", "#f2b01e", "#f6c1ab", "#7fb069", "#fff3dc"),
        ],
        ["horodok"] = [
            new("#ffffff", "#c8102e", "#8f1d2c", "#1c4fa0", "#c8102e"),
            new("#ffffff", "#c8102e", "#17151a", "#f2b01e", "#c8102e"),
            new("#c8102e", "#ffffff", "#ffc2ca", "#17151a", "#ffffff"),
        ],
        ["lizhnyk"] = [
            new("#f3ede2", "#2a2624", "#a39a90", "#c8102e", "#2a2624"),
            new("#f3ede2", "#7a4a2b", "#2a2624", "#d9b98c", "#2a2624"),
            new("#f3ede2", "#2a2624", "#d62828", "#2f8f4e", "#2a2624"),
        ],
        ["mc:petrykivka"] = [
            new("#ece5ff", "#512bd4", "#b9a2ff", "#ffd93b", "#1d0a5c"),
            new("#ece5ff", "#512bd4", "#ffa8e2", "#ffd93b", "#1a6dff"),
            new("#1d0a5c", "#b9a2ff", "#ffffff", "#ffd93b", "#1a6dff"),
        ],
        ["mc:krolevets"] = [
            new("#ffffff", "#d90f6b", "#d90f6b", "#1d0a5c", "#d90f6b"),
            new("#d90f6b", "#ffffff", "#ffffff", "#ffffff", "#ffffff"),
            new("#ffe3f5", "#d90f6b", "#512bd4", "#1d0a5c", "#d90f6b"),
        ],
        ["mc:kosiv"] = [
            new("#fff3b8", "#ffd93b", "#1a6dff", "#ffffff", "#1d0a5c"),
            new("#fff3b8", "#d90f6b", "#ffd93b", "#ffffff", "#1d0a5c"),
            new("#ffd93b", "#1a6dff", "#ffffff", "#fff3b8", "#1d0a5c"),
        ],
        ["mc:hutsul"] = [
            new("#1d0a5c", "#1a6dff", "#93d5ff", "#ffd93b", "#d90f6b"),
            new("#1d0a5c", "#d90f6b", "#ffa8e2", "#ffd93b", "#1a6dff"),
            new("#dcf1ff", "#1d0a5c", "#1a6dff", "#d90f6b", "#ffd93b"),
        ],
        ["mc:samchykivka"] = [
            new("#ffe3f5", "#d90f6b", "#512bd4", "#ffd93b", "#1d0a5c"),
            new("#ffa8e2", "#512bd4", "#d90f6b", "#ffd93b", "#1d0a5c"),
            new("#ffe3f5", "#1a6dff", "#d90f6b", "#ffd93b", "#1d0a5c"),
        ],
        ["mc:trypillia"] = [
            new("#b9a2ff", "#1d0a5c", "#512bd4", "#ffffff", "#1d0a5c"),
            new("#512bd4", "#ffffff", "#b9a2ff", "#ffd93b", "#1d0a5c"),
            new("#ece5ff", "#512bd4", "#b9a2ff", "#d90f6b", "#1d0a5c"),
        ],
        ["mc:podillia"] = [
            new("#ffffff", "#d90f6b", "#1d0a5c", "#ffd93b", "#1d0a5c"),
            new("#ffe3f5", "#1d0a5c", "#d90f6b", "#512bd4", "#d90f6b"),
        ],
        ["mc:ornek"] = [
            new("#dcf1ff", "#1a6dff", "#93d5ff", "#d90f6b", "#1d0a5c"),
            new("#1a6dff", "#ffffff", "#93d5ff", "#ffd93b", "#1d0a5c"),
            new("#93d5ff", "#d90f6b", "#ffa8e2", "#ffd93b", "#1d0a5c"),
        ],
        ["mc:boiko"] = [
            new("#dcf1ff", "#1a6dff", "#1d0a5c", "#ffffff", "#1d0a5c"),
            new("#ffffff", "#1a6dff", "#1d0a5c", "#ffd93b", "#1d0a5c"),
            new("#dcf1ff", "#512bd4", "#1a6dff", "#d90f6b", "#1d0a5c"),
        ],
        ["mc:yavoriv"] = [
            new("#ffd93b", "#d90f6b", "#ffffff", "#ffffff", "#1d0a5c"),
            new("#ffd93b", "#512bd4", "#d90f6b", "#ffffff", "#1d0a5c"),
            new("#ffd93b", "#1a6dff", "#d90f6b", "#ffffff", "#1d0a5c"),
        ],
        ["mc:volyn"] = [
            new("#ffffff", "#1d0a5c", "#d90f6b", "#d90f6b", "#1d0a5c"),
            new("#ffe3f5", "#d90f6b", "#1d0a5c", "#ffd93b", "#1d0a5c"),
        ],
        ["mc:sorokoklyn"] = [
            new("#1d0a5c", "#ffd93b", "#d90f6b", "#ffffff", "#512bd4"),
            new("#1d0a5c", "#ffd93b", "#93d5ff", "#ffffff", "#1a6dff"),
            new("#ffd93b", "#1d0a5c", "#ffffff", "#d90f6b", "#512bd4"),
        ],
        ["mc:borshchiv"] = [
            new("#1d0a5c", "#b9a2ff", "#512bd4", "#d90f6b", "#ffffff"),
            new("#1d0a5c", "#512bd4", "#d90f6b", "#ffd93b", "#ffffff"),
        ],
        ["mc:opishnia"] = [
            new("#dcf1ff", "#512bd4", "#93d5ff", "#ffd93b", "#1d0a5c"),
            new("#93d5ff", "#ffffff", "#1a6dff", "#ffd93b", "#1d0a5c"),
            new("#1a6dff", "#93d5ff", "#ffffff", "#ffd93b", "#1d0a5c"),
        ],
        ["mc:polissia"] = [
            new("#ffffff", "#d90f6b", "#d90f6b", "#ffa8e2", "#d90f6b"),
            new("#ffe3f5", "#d90f6b", "#ffa8e2", "#d90f6b", "#d90f6b"),
        ],
        ["mc:vytynanka"] = [
            new("#ece5ff", "#512bd4", "#512bd4", "#d90f6b", "#512bd4"),
            new("#512bd4", "#ffffff", "#ffffff", "#ffd93b", "#ffffff"),
            new("#b9a2ff", "#1d0a5c", "#1d0a5c", "#ffffff", "#1d0a5c"),
        ],
        ["mc:chernihiv"] = [
            new("#1a6dff", "#ffffff", "#93d5ff", "#ffffff", "#ffffff"),
            new("#1d0a5c", "#ffffff", "#93d5ff", "#ffffff", "#ffffff"),
        ],
        ["mc:ruzha"] = [
            new("#d90f6b", "#ffffff", "#ffd93b", "#1d0a5c", "#1d0a5c"),
            new("#1d0a5c", "#ffd93b", "#ffffff", "#d90f6b", "#ffa8e2"),
            new("#ffa8e2", "#d90f6b", "#ffffff", "#1d0a5c", "#512bd4"),
        ],
        ["mc:poltava"] = [
            new("#512bd4", "#ffffff", "#b9a2ff", "#ffffff", "#ffffff"),
            new("#ece5ff", "#512bd4", "#b9a2ff", "#512bd4", "#512bd4"),
        ],
        ["mc:bubnivka"] = [
            new("#fff3b8", "#d90f6b", "#ffa8e2", "#ffd93b", "#1d0a5c"),
            new("#ffd93b", "#512bd4", "#b9a2ff", "#ffffff", "#1d0a5c"),
            new("#fff3b8", "#1a6dff", "#93d5ff", "#ffd93b", "#1d0a5c"),
        ],
        ["mc:kylym"] = [
            new("#1d0a5c", "#512bd4", "#b9a2ff", "#d90f6b", "#ffa8e2"),
            new("#512bd4", "#1d0a5c", "#ffa8e2", "#ffd93b", "#b9a2ff"),
            new("#b9a2ff", "#512bd4", "#ffffff", "#1d0a5c", "#d90f6b"),
        ],
        ["mc:lemko"] = [
            new("#1d0a5c", "#93d5ff", "#ffffff", "#ffd93b", "#ffa8e2"),
            new("#1a6dff", "#ffffff", "#ffd93b", "#ffffff", "#93d5ff"),
            new("#512bd4", "#ffd93b", "#ffffff", "#ffa8e2", "#93d5ff"),
        ],
        ["mc:horodok"] = [
            new("#ffffff", "#d90f6b", "#ffa8e2", "#1d0a5c", "#d90f6b"),
            new("#d90f6b", "#ffffff", "#ffa8e2", "#ffd93b", "#ffffff"),
        ],
        ["mc:lizhnyk"] = [
            new("#dcf1ff", "#1d0a5c", "#1a6dff", "#d90f6b", "#1d0a5c"),
            new("#1a6dff", "#1d0a5c", "#ffffff", "#ffd93b", "#ffffff"),
            new("#93d5ff", "#1d0a5c", "#ffffff", "#1a6dff", "#1d0a5c"),
        ],
    };
}
