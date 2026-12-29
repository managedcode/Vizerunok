namespace ManagedCode.Vizerunok.Drawing;

// A branch consumes exactly one lot, even when it has only one child.
// This preserves the sequence of choices made by the original natural pens.
internal sealed record Choice(int Index, Choice[]? Children)
{
    internal int Select(Seed seed) => Children is null ? Index : Children[seed.Next(Children.Length)].Select(seed);
}

internal sealed record Variant(Picture Picture, LocalizedText[] Notes);

internal sealed record Motif(PatternMotif Info, LocalizedText Label, Dictionary<string, Picture> Pictures,
    Dictionary<string, Choice> Choices, Variant[] Variants, string? Cutout, bool FlatSmall)
{
    internal bool Cut(double calm) => Cutout == "always" || Cutout == "calm" && calm >= 0.5;

    internal void Render(Canvas canvas, double calm, bool natural, string pen, string form = "tile")
    {
        if (form == "small" && FlatSmall) natural = false;
        var suffix = calm >= 0.5 ? "Calm" : calm > 0 ? "Medium" : "";
        Picture? Find(string prefix) => Pictures.GetValueOrDefault(prefix + suffix) ?? Pictures.GetValueOrDefault(prefix);
        Picture? For(string name) => (natural ? Find(name + "Natural") : null) ?? Find(name);
        var picture = For(form) ?? For("tile")!;
        picture.Render(canvas, calm, natural, pen, finish: natural && Pictures.Count == 1 && Choices.Count == 0);
    }
}

internal sealed record Picture(Part[] Parts)
{
    internal void Render(Canvas canvas, double calm, bool natural, string pen, bool finish = false)
    {
        var tile = new T(canvas, canvas.Roundness, calm);
        foreach (var part in Parts)
        {
            part.Draw(canvas, tile, calm, natural, pen);
            if (finish && part.Cells is null && part.Role != "@0") part.Finish(canvas, pen);
        }
    }
}

internal sealed record Part(string Shape, string Role, double[] Args, double[]? Rounded, double[] At,
    string? Stroke, double Width, string? Path, string[]? Cells)
{
    internal static readonly string[] Inks = ["@0", "@1", "@2", "@3", "@4"];

    internal void Draw(Canvas canvas, T tile, double calm, bool natural, string pen)
    {
        var p = new Pen(canvas, At[0], At[1], At[2], At[3], (int)At[4]);
        var a = Args;
        if (Rounded is not null && canvas.Roundness != 0)
        {
            a = new double[Args.Length];
            for (var i = 0; i < a.Length; i++)
                a[i] = Args[i] + (Rounded[i] - Args[i]) * canvas.Roundness;
        }
        tile.X = At[0];
        tile.Y = At[1];
        tile.Outline(Stroke ?? Role, Width);
        tile.Ink = Shape == "star" ? null : Stroke;
        switch (Shape)
        {
            case "grid":
                if (natural && pen is "stitch" or "bead" or "weave") Counted(p, pen, Cells!, canvas);
                else tile.Cells(Cells!);
                break;
            case "weave": new T(canvas, canvas.Roundness * 0.36, 0).Cells(Cells!); break;
            case "blocks": tile.Cells(Cells!); break;
            case "polygon": p.Polygon(Role, Points(a)); break;
            case "line": p.Line(Role, a[0], Points(a, 1)); break;
            case "curve": p.Curve(Role, a[0], Points(a, 1)); break;
            case "dot": p.Dot(Role, a[0], a[1], a[2]); break;
            case "ring": p.Ring(Role, a[0], a[1]); break;
            case "petal": p.Petal(Role, a[0], a[1], a[2], a[3], a[4] != 0, a[5], a[6]); break;
            case "spiral": p.Spiral(Role, a[0], a[1], a[2], a[3], a[4], a[5], (int)a[6]); break;
            case "crescent": p.Crescent(Role, a[0], a[1], a[2], a[3]); break;
            case "flat": tile.Poly(Role, Points(a)); break;
            case "eye": tile.Raw(Role, T.SoftPath(Points(a), canvas.Roundness)); break;
            case "path": tile.Raw(Role, Path!); break;
            case "star": tile.Star(Role, Stroke!, a[0], a[1]); break;
            case "bar": tile.Bar(Role, a[0], a[1], a[2], a[3]); break;
            case "disc": tile.Dot(Role, a[0], a[1], a[2]); break;
            case "lens": tile.Lens(Role, a[0], a[1], a[2], a[3]); break;
            case "drop": tile.Drop(Role, a[0], a[1], a[2], a[3]); break;
            case "half": tile.Half(Role, a[0], a[1], a[2], a[3], a[4]); break;
            case "beads": new Procedural(p, natural, calm, canvas.Roundness).Beads((int)a[0]); break;
            case "wedges": Procedural.Wedges(tile); break;
            default: throw new InvalidDataException(Shape);
        }
    }

    // A plain transcription can share its silhouette between styles. Exported
    // versions already contain their own brush tips, cuts and glaze outlines.
    internal void Finish(Canvas canvas, string pen)
    {
        var p = new Pen(canvas, At[0], At[1], At[2], At[3], (int)At[4]);
        var a = Args;
        switch (pen, Shape)
        {
            case ("glaze", "polygon"):
                p.Line("@4", 0.48, [.. Points(a), (a[0], a[1])]);
                break;
            case ("glaze", "dot"):
                p.At(a[0], a[1]).Ring("@4", a[2], 0.46);
                break;
            case ("carve", "polygon"):
                p.At(0, 0, 0.8).Polygon("@0", Points(a));
                break;
            case ("carve", "dot"):
                p.Dot("@0", a[0], a[1], a[2] * 0.55);
                break;
            case ("brush" or "glaze", "petal"):
                p.Petal(pen == "brush" ? "@3" : "@0", a[0], a[1], a[1] + (a[2] - a[1]) * 0.74, a[3] * 0.28, true, a[5], a[6]);
                break;
            case ("wax" or "cut", "polygon"):
                p.Line("@0", 0.32, [.. Points(a), (a[0], a[1])]);
                break;
        }
    }

    private static (double, double)[] Points(double[] a, int start = 0)
    {
        var points = new (double, double)[(a.Length - start) / 2];
        for (var i = 0; i < points.Length; i++) points[i] = (a[start + 2 * i], a[start + 2 * i + 1]);
        return points;
    }

    private static void Counted(Pen p, string pen, string[] cells, Canvas canvas)
    {
        var n = (int)Math.Sqrt(cells.Length);
        var step = 24d / n;
        // A square-ended diagonal reaches r + thickness / sqrt(2). Keep
        // each cross inside its own stitch, even with the heavier thread.
        var r = step * (canvas.HeavyThread ? 0.2 : 0.34);
        var thickness = canvas.HeavyThread ? step * 0.42 : r * 0.64;
        var width = canvas.SplitStitches ? n + 1 : n;
        var offset = canvas.SplitStitches ? 0 : 0.5;
        for (var i = 0; i < width * width; i++)
        {
            var col = i % width;
            var row = i / width;
            var color = cells[row % n * n + col % n];
            if (color == "@0") continue;
            var x = (col + offset) * step - 12;
            var y = (row + offset) * step - 12;
            if (pen == "bead") p.Dot(color, x, y, step * 0.46);
            else if (pen == "weave") p.Line(color, step * 0.8, (x - step * 0.1, y), (x + step * 0.1, y));
            else
            {
                p.Line(color, thickness, (x - r, y - r), (x + r, y + r));
                p.Line(color, thickness, (x - r, y + r), (x + r, y - r));
            }
        }
    }
}
