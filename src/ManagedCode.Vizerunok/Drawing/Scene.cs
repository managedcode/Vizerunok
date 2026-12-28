using System.Globalization;
using System.Text;
using ManagedCode.Vizerunok.Color;
using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed record DrawingResult(Design Design, string Body, LocalizedText Layout, List<LocalizedText> Notes, Palette[] Palettes, AccessibilityReport Report);

internal sealed class Scene(School key, string normalized, PatternOptions options)
{
    internal Scene(string key, string normalized, PatternOptions options) : this(Schools.Get(key), normalized, options) { }

    internal Design Design { get; } = Design.Choose(key, normalized, options.Calm >= 0.5, options.Figure);
    internal int Width { get; } = options.Shape switch { PatternShape.Tile => 24, PatternShape.Strip => 432, _ => 72 };
    internal int Height { get; } = options.Shape == PatternShape.Cover ? 72 : 24;
    internal Paint[] Paints { get; } = SelectPaints(key, options);

    private static Paint[] SelectPaints(School key, PatternOptions options)
    {
        var paints = Palettes.For(key, options);
        if (options.Grid is not (6 or 8)) return paints;
        return paints.Select(p =>
        {
            var ink = Outlined(key) ? p.Line : p.Main;
            var accent = p.Second == ink ? p.Accent : p.Second;
            return new Paint(p.Ground, ink, accent, p.Ground, ink);
        }).ToArray();
    }

    internal List<LocalizedText> Notes { get; } = [];
    private bool Mixed => options.Schools is { Count: > 1 };
    internal static bool Outlined(School school) => school.Art.Outlined;
    private readonly List<Placement> _placements = [];
    private static readonly Cache<string, Contacts> Masks = new(2048);
    private sealed record Placement(string Body, string Transform, bool Clip, bool Trim);

    internal static Contacts Mask(string body) => Masks.Get(body, static b => Contacts.Measure(b));

    private int _paint;
    private Contacts? _contacts;

    internal void Add(string body, int paint, double x, double y, double scale = 1, bool flip = false, int turn = 0,
        bool clip = false, bool trim = false)
    {
        if (_contacts is not null && _paint != paint) throw new InvalidOperationException("Keep one palette across the piece.");
        _paint = paint;
        var contacts = Mask(body);
        // Every exposed stamp edge meets the same ground, including the
        // two translated copies that meet across a brick repeat.
        if (Mixed || options.Scheme.HasValue) contacts = contacts with { Pairs = contacts.Pairs | contacts.EdgePairs };
        _contacts = _contacts?.Union(contacts) ?? contacts;
        string Scale(double n) => options.Scheme is null ? Number(n) : n.ToString("0.#####", CultureInfo.InvariantCulture);
        var transform = $"translate({Number(x)} {Number(y)})";
        if (turn != 0) transform += FormattableString.Invariant($" rotate({turn})");
        if (flip) transform += $" scale({Scale(-scale)} {Scale(scale)})";
        else if (scale != 1) transform += $" scale({Scale(scale)})";
        _placements.Add(new(body, transform, clip && contacts.Overflow, trim));
    }

    internal DrawingResult Finish(LocalizedText layout)
    {
        var palette = Palette.Resolve(Paints[_paint], _contacts!, Outlined(key));

        // All internal references are scoped by the normalized request. Single-school
        // tiles contain no IDs. The ground is uninterrupted under all cut edges.
        var identity = Mixed ? string.Join('+', options.Schools!) : key.Key;
        var guided = key.Art.Count(options.Figure) > 0 ||
            (Mixed && options.Schools!.Skip(1).Any(k => Schools.Get(k).Art.Count(options.Figure) > 0));
        var figure = guided ? "/" + options.Figure : "";
        if (options.Scheme.HasValue)
            identity += FormattableString.Invariant($"/{options.Scheme}/{options.Grid}/{options.Variety}/{options.Arrangement}");
        var prefix = "v" + Seed.Score(string.Create(CultureInfo.InvariantCulture,
            $"{identity}/{normalized}/{options.Shape}/{options.Style}/{options.Theme}/{options.ColorKey}/{options.Calm:R}/{options.EffectiveRoundness:R}/{options.CssClass}{figure}")).ToString("x16", CultureInfo.InvariantCulture);
        var svg = new StringBuilder();
        var defs = new StringBuilder();
        var drawn = new Dictionary<string, string>(StringComparer.Ordinal);
        string? clip = null;
        var colors = palette.Colors;
        svg.Append(FormattableString.Invariant($"<path fill=\"{colors[0]}\" d=\"M0 0h{Width}v{Height}h{-Width}z\"/>"));
        var repeated = options.Scheme.HasValue || _placements.Count > 1;
        foreach (var item in _placements)
        {
            var stamp = item.Body;
            if (!drawn.TryGetValue(stamp, out var id))
            {
                var painted = new StringBuilder(item.Body);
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
                var kind = item.Trim ? " data-trim=\"true\"" : "";
                defs.Append($"<g{kind} id=\"{id}\">{painted}</g>");
            }

            svg.Append($"<use href=\"#{id}\" transform=\"{item.Transform}\"");
            if (item.Clip)
            {
                if (clip is null)
                {
                    clip = prefix + "c0";
                    defs.Append($"<clipPath id=\"{clip}\"><path d=\"M-12 -12h24v24h-24z\"/></clipPath>");
                }
                svg.Append($" clip-path=\"url(#{clip})\"");
            }
            svg.Append("/>");
        }

        var content = defs.Length == 0 ? svg.ToString() : $"<defs>{defs}</defs>{svg}";
        return new(Design, content, layout, Notes, [palette], new(Array.AsReadOnly(palette.Results)));
    }
}
