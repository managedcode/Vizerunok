using System.Globalization;
using System.Text;
using ManagedCode.Vizerunok.Color;
using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed record DrawingResult(Design Design, string Body, LocalizedText Layout, List<LocalizedText> Notes, Palette[] Palettes, AccessibilityReport Report);

// Local coordinates are shared by the SVG clip and the visible colour mask.
internal readonly record struct Window(int X, int Y, int Width, int Height)
{
    internal static Window Full => new(-12, -12, 24, 24);
    internal static Window Middle => new(-12, -6, 24, 12);
    internal static Window Edge(int h, int v) =>
        new(h > 0 ? 0 : -12, v > 0 ? 0 : -12, h == 0 ? 24 : 12, v == 0 ? 24 : 12);
}

internal sealed class Scene(string key, string normalized, PatternOptions options)
{
    internal Design Design { get; } = Design.Choose(key, normalized, options.Calm >= 0.5, options.Figure);
    internal int Width { get; } = options.Shape switch { PatternShape.Tile => 24, PatternShape.Strip => 432, _ => 72 };
    internal int Height { get; } = options.Shape == PatternShape.Cover ? 72 : 24;
    internal Paint[] Paints { get; } = Palettes.For(key, options);
    internal List<LocalizedText> Notes { get; } = [];
    private bool Mixed => options.Schools is { Count: > 1 };
    internal static bool Outlined(string school) => school is "kosiv" or "opishnia" or "bubnivka";
    private readonly List<Placement> _placements = [];
    private readonly Dictionary<int, Contacts> _contacts = [];
    private static readonly Cache<(string Body, Window View, int Size), Contacts> Masks = new(2048);

    private sealed record Placement(string Body, int Paint, string Transform, Window? Clip, string? Ground);

    internal static Contacts Mask(string body, Window view, int size = 24) =>
        Masks.Get((body, view, size), static k => Contacts.Measure(k.Body, k.View, k.Size));

    internal void Add(string body, int paint, double x, double y, double scale = 1, bool flip = false, int turn = 0,
        int size = 24, bool clip = false, bool fill = false, Window? window = null)
    {
        var cropX = x <= 0 ? 1 : x >= Width ? -1 : 0;
        var cropY = y <= 0 ? 1 : y >= Height ? -1 : 0;
        var view = window ?? Window.Edge(flip ? -cropX : cropX, cropY);
        var contacts = Mask(body, view, size);

        // Mixed cells have a narrow channel of bare ground around them, even
        // where a full-bleed stitch or stroke ends exactly at the clip.
        if (Mixed) contacts = contacts with { Pairs = contacts.Pairs | contacts.EdgePairs };
        _contacts[paint] = _contacts.TryGetValue(paint, out var current) ? current.Union(contacts) : contacts;
        var transform = $"translate({Number(x)} {Number(y)})";
        if (turn != 0) transform += FormattableString.Invariant($" rotate({turn})");
        if (flip) transform += $" scale({Number(-scale)} {Number(scale)})";
        else if (scale != 1) transform += $" scale({Number(scale)})";
        var box = window ?? Window.Full;
        var w = box.Width * scale;
        var h = box.Height * scale;
        var ground = fill ? Rectangle(x - w / 2, y - h / 2, w, h) : null;
        if (window is not null)
        {
            transform += FormattableString.Invariant($" translate({-box.X - box.Width / 2} {-box.Y - box.Height / 2})");
        }
        _placements.Add(new(body, paint, transform, clip && (window.HasValue || contacts.Overflow) ? box : null, ground));
    }

    private static string Rectangle(double x, double y, double w, double h) =>
        $"M{Number(x)} {Number(y)}h{Number(w)}v{Number(h)}h{Number(-w)}z";

    internal DrawingResult Finish(LocalizedText layout)
    {
        var palettes = _contacts.ToDictionary(t => t.Key, t => Palette.Resolve(Paints[t.Key], t.Value, Outlined(key)));
        var results = new AccessibilityResult[5];
        for (var v = 0; v < results.Length; v++)
        {
            var samples = palettes.Values.Select(p => p.Results[v]);
            results[v] = new((ColorVision)v, samples.Min(s => s.ShapeContrast), samples.Min(s => s.ColorDifference), samples.All(s => s.Passes));
        }

        // All internal references are scoped by the normalized request. Single-school
        // tiles contain no IDs. The ground is uninterrupted under all cut edges.
        var identity = Mixed ? string.Join('+', options.Schools!) : key;
        var guided = Motifs.Schools[key].Count(options.Figure) > 0 ||
            (Mixed && options.Schools!.Skip(1).Any(k => Motifs.Schools[k].Count(options.Figure) > 0));
        var figure = guided ? "/" + options.Figure : "";
        var prefix = "v" + Seed.Score(string.Create(CultureInfo.InvariantCulture,
            $"{identity}/{normalized}/{options.Shape}/{options.Style}/{options.Theme}/{options.ColorKey}/{options.Calm:R}/{options.EffectiveRoundness:R}/{options.CssClass}{figure}")).ToString("x16", CultureInfo.InvariantCulture);
        var svg = new StringBuilder();
        var defs = new StringBuilder();
        var drawn = new Dictionary<(string Body, int Paint), string>();
        var clips = new Dictionary<Window, string>();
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
            if (item.Clip is { } cut)
            {
                if (!clips.TryGetValue(cut, out var clip))
                {
                    clip = prefix + "c" + clips.Count.ToString(CultureInfo.InvariantCulture);
                    clips[cut] = clip;
                    var rect = Rectangle(cut.X, cut.Y, cut.Width, cut.Height);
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
