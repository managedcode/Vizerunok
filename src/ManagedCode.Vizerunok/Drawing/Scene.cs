using System.Globalization;
using System.Text;
using ManagedCode.Vizerunok.Color;
using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed record DrawingResult(IReadOnlyList<DrawnMotif> Motifs, string Body, LocalizedText Layout, List<LocalizedText> Notes, Palette[] Palettes, AccessibilityReport Report, bool IsSeamless, int LetterColumns);

internal sealed class Scene(School key, string normalized, PatternOptions options)
{
    internal Scene(string key, string normalized, PatternOptions options) : this(Schools.Get(key), normalized, options) { }

    internal Design Design { get; } = options.Scheme.HasValue ? default : Design.Choose(key, normalized, options);
    internal int Width { get; } = options.Shape switch { PatternShape.Tile => 24, PatternShape.Strip => 432, _ => 72 };
    internal int Height { get; } = options.Shape == PatternShape.Cover ? 72 : 24;
    internal Paint[] Paints { get; } = SelectPaints(key, options);

    private static Paint[] SelectPaints(School key, PatternOptions options)
    {
        var paints = Palettes.For(options.PaletteSchool ?? key, options);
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
    private readonly List<Stamp> _stamps = [];
    private sealed record Stamp(string Body, Contacts Contacts, bool Trim, (int X, int Y)? Window);
    private static readonly Cache<(string Body, int X, int Y), Contacts> Windows = new(256);
    private readonly record struct Placement(int Stamp, string Transform, bool Clip, double Scale);

    internal static Contacts Mask(string body) => Masks.Get(body, static b => Contacts.Measure(b));

    private bool _singleOrInset = true;
    private int _paint;
    private readonly int[] _area = new int[5];
    private int _pairs;

    internal Contacts Add(string body, int paint, double x, double y, double scale = 1, bool flip = false, int turn = 0,
        bool clip = false, bool trim = false, (int X, int Y)? window = null)
    {
        if (_placements.Count > 0 && _paint != paint) throw new InvalidOperationException("Keep one palette across the piece.");
        _paint = paint;

        // A strip can reuse a large stitch drawing more than a thousand times.
        // Look up its few distinct stamps without hashing every path on every use.
        var index = 0;
        while (index < _stamps.Count && (_stamps[index].Body != body || _stamps[index].Window != window)) index++;
        if (index == _stamps.Count)
        {
            var mask = window is { } offset ? Windows.Get((body, offset.X, offset.Y),
                static k => Contacts.Rasterize(k.Body).Reflect(k.X, k.Y).Read()) : Mask(body);
            _stamps.Add(new(body, mask, trim, window));
            _pairs |= mask.Pairs;
            if (Mixed || options.Scheme.HasValue) _pairs |= mask.EdgePairs;
        }
        var contacts = _stamps[index].Contacts;
        if (!options.Scheme.HasValue)
        {
            // The original mixed frame has a ground margin around every
            // stamp. A full-size standalone tile has to close on its own.
            var inset = scale < 1 && (clip || !contacts.Overflow);
            _singleOrInset &= Mixed ? inset : inset || contacts.Closes;
        }
        for (var i = 0; i < contacts.Area.Length; i++) _area[i] += contacts.Area[i];
        string Coordinate(double n) => options.Scheme is null ? Number(n) : n.ToString("0.###############", CultureInfo.InvariantCulture);
        var transform = $"translate({Coordinate(x)} {Coordinate(y)})";
        if (turn != 0) transform += FormattableString.Invariant($" rotate({turn})");
        if (flip) transform += $" scale({Coordinate(-scale)} {Coordinate(scale)})";
        else if (scale != 1) transform += $" scale({Coordinate(scale)})";
        _placements.Add(new(index, transform, clip && contacts.Overflow, scale));
        return contacts;
    }

    internal DrawingResult Finish(LocalizedText layout, IReadOnlyList<School>? schools = null, DrawnMotif[]? motifs = null, bool? seamless = null, LetterField? field = null)
    {
        if (field is not null)
        {
            // Reserve every distinct thread against the ground and every
            // other thread, including pairs absent from the border stamp.
            for (var i = 1; i < 5; i++)
                for (var j = 0; j < i; j++) _pairs |= Contacts.Bit(i, j);
        }
        var palette = Palette.Resolve(Paints[_paint], new Contacts(_pairs, _area, false, 0), Outlined(key),
            threads: field is not null, fixedGround: field is not null && options.Color is not null);

        // All internal references are scoped by the normalized request. Single-school
        // tiles contain no IDs. The ground is uninterrupted under all cut edges.
        var identity = Mixed ? string.Join('+', options.Schools!) : key.Key;
        var guided = schools?.Any(s => s.Art.Count(options.Figure) > 0) ?? key.Art.Count(options.Figure) > 0;
        var figure = guided ? "/" + options.Figure : "";
        if (options.Scheme.HasValue)
            identity += FormattableString.Invariant($"/{options.Scheme}/{options.Grid}/{options.Variety}/{options.Arrangement}");
        if (options.Subject != PatternSubject.Any || options.Invent == true || options.PaletteSchool is not null)
            identity += $"/{options.Subject}/{options.Invent}/{options.PaletteSchool?.Key}";
        var prefix = "v" + Seed.Score(string.Create(CultureInfo.InvariantCulture,
            $"{identity}/{normalized}/{options.Shape}/{options.Style}/{options.Theme}/{options.ColorKey}/{options.Calm:R}/{options.EffectiveRoundness:R}/{options.CssClass}{figure}")).ToString("x16", CultureInfo.InvariantCulture);
        var svg = new StringBuilder();
        var defs = new StringBuilder();
        var joins = new StringBuilder();
        var strokes = new Dictionary<(int Stamp, double Scale), string>();
        var drawn = new string?[_stamps.Count];
        string? clip = null;
        var colors = palette.Colors;
        svg.Append(FormattableString.Invariant($"<path fill=\"{colors[0]}\" d=\"M0 0h{Width}v{Height}h{-Width}z\"/>"));
        var repeated = options.Scheme.HasValue || _placements.Count > 1;
        foreach (var item in _placements)
        {
            var id = drawn[item.Stamp];
            if (id is null)
            {
                var stamp = _stamps[item.Stamp];
                if (!repeated)
                {
                    svg.Append($"<g transform=\"{item.Transform}\">");
                    PaintBody(svg, stamp.Body, colors);
                    svg.Append("</g>");
                    continue;
                }

                id = prefix + "m" + item.Stamp.ToString(CultureInfo.InvariantCulture);
                drawn[item.Stamp] = id;
                var kind = stamp.Trim ? " data-trim=\"true\" shape-rendering=\"crispEdges\"" : "";
                if (stamp.Window is { } window)
                {
                    defs.Append($"<svg id=\"{id}s\" width=\"24.12\" height=\"24.12\" viewBox=\"-12.06 -12.06 24.12 24.12\" overflow=\"hidden\">");
                    PaintBody(defs, stamp.Body, colors);
                    defs.Append("</svg>");
                    Kaleidoscope.Write(defs, id, window);
                }
                else
                {
                    // Without its own layer every path fades at the clip by itself, and the
                    // colours that lie below shine through the joint as a thin thread.
                    if (item.Clip && stamp.Contacts.HasSlantedEdge) kind = " opacity=\".999\"";
                    defs.Append($"<g{kind} id=\"{id}\">");
                    PaintBody(defs, stamp.Body, colors);
                    defs.Append("</g>");
                }
            }

            if (options.Scheme.HasValue && !_stamps[item.Stamp].Trim)
            {
                if (!strokes.TryGetValue((item.Stamp, item.Scale), out var edge))
                {
                    edge = prefix + "e" + strokes.Count.ToString(CultureInfo.InvariantCulture);
                    strokes.Add((item.Stamp, item.Scale), edge);
                    var width = Height / (800 * item.Scale);
                    defs.Append($"<g id=\"{edge}\">");
                    PaintBody(defs, TileJoints.Overlap(_stamps[item.Stamp].Contacts, width), colors);
                    defs.Append("</g>");
                }
                joins.Append($"<use href=\"#{edge}\" transform=\"{item.Transform}\"/>");
            }
            else FlushJoins();
            svg.Append($"<use href=\"#{id}\" transform=\"{item.Transform}\"");
            if (item.Clip)
            {
                if (clip is null)
                {
                    clip = prefix + "c0";
                    defs.Append($"<clipPath id=\"{clip}\"><path d=\"M-12.06 -12.06h24.12v24.12h-24.12z\"/></clipPath>");
                }
                svg.Append($" clip-path=\"url(#{clip})\"");
            }
            svg.Append("/>");
        }

        void FlushJoins()
        {
            if (joins.Length == 0) return;
            svg.Append($"<g id=\"{prefix}j\">").Append(joins).Append("</g>");
            joins.Clear();
        }
        FlushJoins();
        field?.Write(defs, svg, prefix, colors, Width, Height);
        var content = defs.Length == 0 ? svg.ToString() : $"<defs>{defs}</defs>{svg}";
        return new(Array.AsReadOnly(motifs ?? [new(key, Design.Main + 1)]), content, layout, Notes, [palette], new(Array.AsReadOnly(palette.Results)),
            seamless ?? _singleOrInset, field?.Columns ?? 0);
    }

    private static void PaintBody(StringBuilder output, ReadOnlySpan<char> body, string[] colors)
    {
        while (body.IndexOf('@') is >= 0 and var at)
        {
            output.Append(body[..at]).Append(colors[body[at + 1] - '0']);
            body = body[(at + 2)..];
        }
        output.Append(body);
    }
}
