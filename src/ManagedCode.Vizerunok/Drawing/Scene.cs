using System.Globalization;
using System.Text;
using ManagedCode.Vizerunok.Color;
using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed record DrawingResult(Design Design, string Body, LocalizedText Layout, List<LocalizedText> Notes, Palette[] Palettes, AccessibilityReport Report);

internal sealed class Scene(string key, string normalized, PatternOptions options)
{
    internal Design Design { get; } = Design.Choose(key, normalized, options.Calm >= 0.5);
    internal int Width { get; } = options.Shape switch { PatternShape.Tile => 24, PatternShape.Strip => 432, _ => 72 };
    internal int Height { get; } = options.Shape == PatternShape.Cover ? 72 : 24;
    internal Paint[] Paints { get; } = Palettes.For(key, options);
    internal List<LocalizedText> Notes { get; } = [];
    internal bool Outlined { get; } = key is "kosiv" or "opishnia" or "bubnivka";
    private readonly List<Placement> _placements = [];
    private readonly Dictionary<int, Contacts> _contacts = [];
    private static readonly Cache<(string Body, int H, int V, int Size), Contacts> Masks = new(2048);

    private sealed record Placement(string Body, int Paint, string Transform, int H, int V, bool Clip, string? Ground);

    internal void Add(string body, int paint, double x, double y, double scale = 1, bool flip = false, int turn = 0,
        int h = 0, int v = 0, int size = 24, bool clip = false, double groundSize = 0)
    {
        var cropX = h != 0 ? h : x <= 0 ? 1 : x >= Width ? -1 : 0;
        var cropY = v != 0 ? v : y <= 0 ? 1 : y >= Height ? -1 : 0;
        var contacts = Masks.Get((body, flip ? -cropX : cropX, cropY, size),
            static k => Contacts.Measure(k.Body, k.H, k.V, k.Size));

        _contacts[paint] = _contacts.TryGetValue(paint, out var current) ? current.Union(contacts) : contacts;
        var transform = $"translate({Number(x)} {Number(y)})";
        if (turn != 0) transform += FormattableString.Invariant($" rotate({turn})");
        if (flip) transform += $" scale({Number(-scale)} {Number(scale)})";
        else if (scale != 1) transform += $" scale({Number(scale)})";
        var ground = groundSize == 0 ? null : Rectangle(x - groundSize / 2, y - groundSize / 2, groundSize, groundSize);
        if (h != 0) transform += FormattableString.Invariant($" translate({-6 * h} {-6 * v})");
        _placements.Add(new(body, paint, transform, h, v, clip && (h != 0 || contacts.Overflow), ground));
    }

    private static string Rectangle(double x, double y, double w, double h) =>
        $"M{Number(x)} {Number(y)}h{Number(w)}v{Number(h)}h{Number(-w)}z";

    internal DrawingResult Finish(LocalizedText layout)
    {
        var palettes = _contacts.ToDictionary(t => t.Key, t => Palette.Resolve(Paints[t.Key], t.Value, Outlined));
        var results = new AccessibilityResult[5];
        for (var v = 0; v < results.Length; v++)
        {
            var samples = palettes.Values.Select(p => p.Results[v]);
            results[v] = new((ColorVision)v, samples.Min(s => s.ShapeContrast), samples.Min(s => s.ColorDifference), samples.All(s => s.Passes));
        }

        // All internal references are scoped by the normalized request. Single
        // tiles contain no IDs. The ground is uninterrupted under all cut edges.
        var prefix = "v" + Seed.Score(string.Create(CultureInfo.InvariantCulture,
            $"{key}/{normalized}/{options.Shape}/{options.Style}/{options.Theme}/{options.Color}/{options.Calm:R}/{options.Roundness:R}/{options.CssClass}")).ToString("x16", CultureInfo.InvariantCulture);
        var svg = new StringBuilder();
        var defs = new StringBuilder();
        var drawn = new Dictionary<(string Body, int Paint), string>();
        var clips = new Dictionary<(int H, int V), string>();
        var background = palettes.Values.First().Colors[0];
        svg.Append($"<path fill=\"{background}\" d=\"{Rectangle(0, 0, Width, Height)}\"/>");
        foreach (var item in _placements)
        {
            var ground = palettes[item.Paint].Colors[0];
            if (item.Ground is not null && ground != background)
            {
                svg.Append($"<path fill=\"{ground}\" shape-rendering=\"crispEdges\" d=\"{item.Ground}\"/>");
            }
        }

        var repeated = _placements.Count > 1;
        foreach (var item in _placements)
        {
            var stamp = (item.Body, item.Paint);
            if (!drawn.TryGetValue(stamp, out var id))
            {
                var painted = new StringBuilder(item.Body);
                var colors = palettes[item.Paint].Colors;
                for (var i = 0; i < 5; i++)
                {
                    painted.Replace("@" + (char)('0' + i), colors[i]);
                }

                if (!repeated)
                {
                    svg.Append($"<g transform=\"{item.Transform}\">{painted}</g>");
                    continue;
                }

                id = prefix + "m" + drawn.Count.ToString(CultureInfo.InvariantCulture);
                drawn[stamp] = id;
                defs.Append($"<g id=\"{id}\">{painted}</g>");
            }

            svg.Append($"<use href=\"#{id}\" transform=\"{item.Transform}\"");
            if (item.Clip)
            {
                var cut = (item.H, item.V);
                if (!clips.TryGetValue(cut, out var clip))
                {
                    clip = prefix + "c" + clips.Count.ToString(CultureInfo.InvariantCulture);
                    clips[cut] = clip;
                    var rect = item.H == 0 ? "M-12 -12h24v24h-24z" : Rectangle(item.H < 0 ? -12 : 0, item.V < 0 ? -12 : 0, 12, 12);
                    defs.Append($"<clipPath id=\"{clip}\"><path d=\"{rect}\"/></clipPath>");
                }
                svg.Append($" clip-path=\"url(#{clip})\"");
            }
            svg.Append("/>");
        }

        var content = defs.Length == 0 ? svg.ToString() : $"<defs>{defs}</defs>{svg}";
        return new(Design, content, layout, Notes, [.. palettes.Values], new(Array.AsReadOnly(results)));
    }
}
