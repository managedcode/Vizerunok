using System.Runtime.InteropServices;
using System.Text;
using static ManagedCode.Vizerunok.Drawing.Canvas;
using Point = (double X, double Y);

namespace ManagedCode.Vizerunok.Drawing;

// One full-bleed tile. The local origin is the centre of a 24-unit square.
internal sealed class T(Canvas canvas, double roundness, double calm, bool natural = false)
{
    internal Stamp Stamp => new(new Pen(canvas, 0, 0), natural, calm, roundness);
    internal double X { get; set; }
    internal double Y { get; set; }
    internal string? Ink { get; set; }
    internal double Calm => calm;
    internal double Roundness => roundness;
    private double _width;

    internal void Outline(string color, double width = 1.1) => (Ink, _width) = (color, width);

    internal static Point Rotate(double x, double y, double angle)
    {
        var (sin, cos) = Math.SinCos(angle * Math.PI / 180);
        return (x * cos - y * sin, x * sin + y * cos);
    }

    private static string Pair(Point p) => $"{Number(p.X)} {Number(p.Y)}";

    private string Polar(double x, double radius, double angle)
    {
        var p = Rotate(x, -radius, angle);
        return Pair((p.X + X, p.Y + Y));
    }

    internal void Raw(string color, string d, double tip = 0)
    {
        void Draw(string stroke, double width) =>
            canvas.Add($"fill=\"{color}\" stroke=\"{stroke}\" stroke-width=\"{Number(width)}\" stroke-linejoin=\"round\"", d);
        if (Ink is not null)
        {
            Draw(Ink, _width + 2 * tip);
            if (tip > 0)
            {
                Draw(color, Math.Max(0.1, 2 * tip - _width));
            }
        }
        else
        {
            Draw(color, Math.Max(0.1, 2 * tip));
        }
    }

    internal void Lens(string color, double angle, double start, double end, double width)
    {
        if (width < calm * 1.5)
        {
            return;
        }

        var tip = width > 0.3 ? roundness * Math.Min(Math.Min(width * 0.62, 1.9), (end - start) * 0.2) : 0;
        start += tip * 0.8;
        end -= tip;
        width = (width - tip * 0.75) / 0.75;
        var h = end - start;
        string P(double x, double y) => Polar(x, y, angle);
        Raw(color, $"M{P(0, start)}C{P(width, start + h * 0.3)} {P(width, start + h * 0.7)} {P(0, end)}C{P(-width, start + h * 0.7)} {P(-width, start + h * 0.3)} {P(0, start)}z", tip);
    }

    internal void Drop(string color, double angle, double start, double end, double width)
    {
        var t = end - width;
        var w = Number(width);
        string P(double x, double y) => Polar(x, y, angle);
        Raw(color, $"M{P(0, start)}C{P(width * 0.35, start + (t - start) * 0.3)} {P(width, t - width * 0.9)} {P(width, t)}A{w} {w} 0 0 0 {P(-width, t)}C{P(-width, t - width * 0.9)} {P(-width * 0.35, start + (t - start) * 0.3)} {P(0, start)}z");
    }

    internal void Dot(string color, double radius, double x = 0, double y = 0)
    {
        var r = Number(radius);
        Raw(color, $"M{Pair((x + X - radius, y + Y))}a{r} {r} 0 1 0 {Number(2 * radius)} 0a{r} {r} 0 1 0-{Number(2 * radius)} 0z");
    }

    internal void Half(string color, double radius, double angle, double x, double y, double hole = 0)
    {
        string P(double length)
        {
            var p = Rotate(length, 0, angle);
            return Pair((p.X + x, p.Y + y));
        }

        var r = Number(radius);
        var h = Number(hole);
        var path = $"M{P(-radius)}A{r} {r} 0 0 1 {P(radius)}";
        Raw(color, path + (hole > 0 ? $"L{P(hole)}A{h} {h} 0 0 0 {P(-hole)}z" : "z"));
    }

    internal void Poly(string color, params ReadOnlySpan<Point> vertices)
    {
        Span<Point> points = vertices.Length <= 256 ? stackalloc Point[vertices.Length] : new Point[vertices.Length];
        double area = 0;
        for (var i = 0; i < vertices.Length; i++)
        {
            var p = vertices[i];
            var prev = vertices[(i + vertices.Length - 1) % vertices.Length];
            area += prev.X * p.Y - p.X * prev.Y;
            points[i] = (p.X + X, p.Y + Y);
        }

        if (Math.Abs(area) >= 24 * calm * calm)
        {
            Raw(color, SoftPath(points, roundness));
        }
    }

    // Corners on a cut edge are half of a curve continued in the next tile.
    internal static string SoftPath(ReadOnlySpan<Point> input, double amount)
    {
        Span<Point> points = input.Length <= 256 ? stackalloc Point[input.Length] : new Point[input.Length];
        var count = 0;
        foreach (var p in input)
        {
            if (count == 0 || Distance(p, points[count - 1]) > 0.02)
            {
                points[count++] = p;
            }
        }

        if (count > 1 && Distance(points[0], points[count - 1]) <= 0.02)
        {
            count--;
        }

        var d = new StringBuilder();
        for (var i = 0; i < count; i++)
        {
            var v = points[i];
            var left = points[(i + count - 1) % count];
            var right = points[(i + 1) % count];
            var before = Side(left, v);
            var after = Side(v, right);
            d.Append(i == 0 ? 'M' : 'L');
            if (amount == 0 || count < 3 || (before != 0 && after != 0))
            {
                d.Append(Pair(v));
            }
            else if (before == 0 && after == 0)
            {
                d.Append(Pair(Cut(v, left))).Append('Q').Append(Pair(v)).Append(' ').Append(Pair(Cut(v, right)));
            }
            else
            {
                var w = Cut(v, before == 0 ? left : right);
                Point control = ((w.X + v.X) / 2, (w.Y + v.Y) / 2);
                Point middle = (before | after) == 1 ? (v.X, control.Y) : (control.X, v.Y);
                d.Append(Pair(before == 0 ? w : middle)).Append('Q').Append(Pair(control)).Append(' ').Append(Pair(before == 0 ? middle : w));
            }
        }

        return d.Append('z').ToString();

        static double Distance(Point a, Point b) => double.Hypot(a.X - b.X, a.Y - b.Y);
        static int Side(Point a, Point b) =>
            (a.X >= 11.99 && b.X >= 11.99) || (a.X <= -11.99 && b.X <= -11.99) ? 1 :
            (a.Y >= 11.99 && b.Y >= 11.99) || (a.Y <= -11.99 && b.Y <= -11.99) ? 2 : 0;
        Point Cut(Point v, Point w)
        {
            var t = amount * Math.Min(5.2 / Distance(v, w), 0.5);
            return (v.X + (w.X - v.X) * t, v.Y + (w.Y - v.Y) * t);
        }
    }

    internal void Rh(string color, double r, double x = 0, double y = 0) => Poly(color, (x, y - r), (x + r, y), (x, y + r), (x - r, y));
    internal void Sq(string color, double r) => Poly(color, (-r, -r), (r, -r), (r, r), (-r, r));
    internal void Corners(string color, double n) => Fold(color, (12, 12), (12 - n, 12), (12, 12 - n));
    internal void Bar(string color, double x, double y, double w, double h) =>
        canvas.Add($"fill=\"{color}\"", $"M{Pair((x, y))}h{Number(w)}v{Number(h)}h{Number(-w)}z");

    internal void Arcs(string color, double radius)
    {
        for (var x = -12; x <= 12; x += 24)
        {
            Dot(color, radius, x, -12);
            Dot(color, radius, x, 12);
        }
    }

    internal void Mirror(string color, params Point[] points)
    {
        Poly(color, points);
        Poly(color, points.Select(p => (-p.X, p.Y)).ToArray());
    }

    internal void Fold(string color, params Point[] points)
    {
        Mirror(color, points);
        Mirror(color, points.Select(p => (p.X, -p.Y)).ToArray());
    }

    internal void Fold8(string color, params Point[] points)
    {
        Fold(color, points);
        Fold(color, points.Select(p => (p.Y, p.X)).ToArray());
    }

    internal void Star(string first, string second, double r, double w)
    {
        // A little space keeps the eight pointed rays distinct in two-colour stars.
        var gap = calm >= 0.5 ? 0.055 * r * (1 - roundness) : 0;
        Fold(first, (gap, -2 * gap), (gap, -w), (w, -r), (w - gap, -w));
        Fold(second, (2 * gap, -gap), (w, -w + gap), (r, -w), (w, -gap));
    }

    // Trace each colour as one region. Right turns at diagonal contacts
    // separate the loops. Removing collinear points lets long edges round as one.
    internal void Cells(int n, Func<int, int, string> color) => Cells(n, (x, y, _) => color(x, y));

    internal void Cells(int n, Func<int, int, int, string?> color)
    {
        var grid = new string[n * n];
        var size = 24d / n;
        int Offset(int i) => Math.Abs(2 * i - n + 1) / 2;
        for (var i = 0; i < grid.Length; i++)
        {
            grid[i] = color(Offset(i % n), Offset(i / n), i / n - n / 2) ?? Paint.Roles.Ground;
        }

        foreach (var paint in grid.Distinct(StringComparer.Ordinal))
        {
            var edges = new Dictionary<int, List<int>>();
            var stride = n + 1;
            bool Same(int x, int y) => x >= 0 && x < n && y >= 0 && y < n && grid[y * n + x] == paint;
            void Edge(int from, int to)
            {
                if (!edges.TryGetValue(from, out var next))
                {
                    edges[from] = next = [];
                }

                next.Add(to);
            }

            for (var j = 0; j < n; j++)
            {
                for (var i = 0; i < n; i++)
                {
                    if (!Same(i, j))
                    {
                        continue;
                    }

                    var p = j * stride + i;
                    if (!Same(i, j - 1)) Edge(p, p + 1);
                    if (!Same(i + 1, j)) Edge(p + 1, p + 1 + stride);
                    if (!Same(i, j + 1)) Edge(p + 1 + stride, p + stride);
                    if (!Same(i - 1, j)) Edge(p + stride, p);
                }
            }

            int Cross(int u, int v) => u % stride * (v / stride) - u / stride * (v % stride);
            var path = new StringBuilder();
            while (edges.Count > 0)
            {
                var start = edges.Keys.First();
                var current = start;
                var prev = start;
                var loop = new List<int>();
                do
                {
                    loop.Add(current);
                    var next = edges[current];
                    var end = next.Count == 1 || Cross(current - prev, next[0] - current) >= 0 ? next[0] : next[1];
                    next.Remove(end);
                    if (next.Count == 0) edges.Remove(current);
                    (prev, current) = (current, end);
                } while (current != start);

                var corners = new List<Point>();
                for (var i = 0; i < loop.Count; i++)
                {
                    var p = loop[i];
                    if (loop[(i + loop.Count - 1) % loop.Count] + loop[(i + 1) % loop.Count] != 2 * p)
                    {
                        corners.Add((p % stride * size - 12, p / stride * size - 12));
                    }
                }

                path.Append(SoftPath(CollectionsMarshal.AsSpan(corners), roundness));
            }

            var stroke = roundness == 0 ? "shape-rendering=\"crispEdges\"" : $"stroke=\"{paint}\" stroke-width=\".12\"";
            canvas.Add($"fill=\"{paint}\" fill-rule=\"evenodd\" {stroke}", path.ToString());
        }
    }
}
