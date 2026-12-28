using System.Text;
using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>Draws in a local space where one motif fills the square from -12 to 12.</summary>
internal sealed class Pen(Canvas canvas, double x, double y, double scale = 1, double turn = 0, int flip = 1)
{
    private readonly double _cos = Math.Cos(turn * Math.PI / 180);
    private readonly double _sin = Math.Sin(turn * Math.PI / 180);

    /// <summary>The point at a distance from the center, where the angle 0 is up.</summary>
    public static (double X, double Y) Polar(double radius, double angle) =>
        (radius * Math.Sin(angle * Math.PI / 180), -radius * Math.Cos(angle * Math.PI / 180));

    public Pen At(double dx, double dy, double size = 1, double angle = 0, int mirror = 1)
    {
        var (px, py) = Map((dx, dy));
        return new Pen(canvas, px, py, scale * size, turn + (angle * flip), flip * mirror);
    }

    /// <summary>One brush stroke. It leaves a point along an angle, where 0 is up.</summary>
    public void Petal(string color, double angle, double start, double end, double width, bool pointed = false, double cx = 0, double cy = 0)
    {
        if (width < canvas.Calm * 1.05) return;
        var (dx, dy) = Polar(1, angle);
        var length = end - start;
        (double X, double Y) Local(double t, double side) =>
            (cx + ((start + (t * length)) * dx) - (side * width * dy), cy + ((start + (t * length)) * dy) + (side * width * dx));
        var (t1, s1, t2, s2) = pointed ? (0.3, 0.75, 0.75, 0.6) : (0.45, 0.8, 1.06, 0.95);
        t2 += (1.12 - t2) * canvas.Roundness;
        s2 += (1 - s2) * canvas.Roundness;
        canvas.Add(Fill(color), $"M{Points(Local(0, 0))}C{Points(Local(t1, s1), Local(t2, s2), Local(1, 0))}C{Points(Local(t2, -s2), Local(t1, -s1), Local(0, 0))}z");
    }

    /// <summary>A petal with an outline, the way potters draw it.</summary>
    public void Leaf(string line, string color, double angle, double start, double end, double width, double cx = 0, double cy = 0, bool pointed = true)
    {
        Petal(line, angle, start, end, width, pointed, cx, cy);
        Petal(color, angle, start + (0.12 * (end - start)), end - (0.09 * (end - start)), width * 0.6, pointed, cx, cy);
    }

    public void Dot(string color, double cx, double cy, double radius)
    {
        if (radius >= canvas.Calm * 1.15) canvas.Add(Fill(color), Circle(cx, cy, radius));
    }

    public void Dot(string color, (double X, double Y) center, double radius) => Dot(color, center.X, center.Y, radius);

    public void Ring(string color, double radius, double width) => canvas.Add(Stroke(color, width, "round"), Circle(0, 0, radius));

    /// <summary>A half-moon: a disc with a bite on one side.</summary>
    public void Crescent(string color, double angle, double distance, double radius, double bite = 0.62)
    {
        var (dx, dy) = Polar(1, angle);
        var (cx, cy) = (distance * dx, distance * dy);
        var (ax, ay) = (cx - (radius * dy), cy + (radius * dx));
        var (bx, by) = (cx + (radius * dy), cy - (radius * dx));
        var outer = Number(radius * scale);
        var inner = Number(radius * scale * (1 + (bite * bite)) / (2 * bite));
        var sweep = flip > 0 ? 1 : 0;
        canvas.Add(Fill(color), $"M{Points((ax, ay))}A{outer} {outer} 0 0 {1 - sweep} {Points((bx, by))}A{inner} {inner} 0 0 {sweep} {Points((ax, ay))}z");
    }

    public void Polygon(string color, params ReadOnlySpan<(double X, double Y)> points)
    {
        var path = canvas.Roundness == 0 ? $"M{Points(points)}z" : T.SoftPath(points.ToArray().Select(Map).ToArray(), canvas.Roundness * 0.36);
        canvas.Add($"fill=\"{color}\" stroke=\"{color}\" stroke-width=\".15\" stroke-linejoin=\"round\"", path);
    }

    /// <summary>A polygon and its reflections in the four quarters of the square.</summary>
    public void Fold(string color, params ReadOnlySpan<(double X, double Y)> points)
    {
        var copy = new (double X, double Y)[points.Length];
        foreach (var (sx, sy) in new[] { (1, 1), (-1, 1), (-1, -1), (1, -1) })
        {
            for (var index = 0; index < points.Length; index++)
            {
                copy[index] = (points[index].X * sx, points[index].Y * sy);
            }

            Polygon(color, copy);
        }
    }

    public void Rhombus(string color, double radius, double cx = 0, double cy = 0) =>
        Polygon(color, (cx, cy - radius), (cx + radius, cy), (cx, cy + radius), (cx - radius, cy));

    /// <summary>Triangles in the four corners. Neighbor tiles join them into rhombuses.</summary>
    public void Corners(string color, double size) => Fold(color, (12, 12), (12 - size, 12), (12, 12 - size));

    /// <summary>A line with sharp corners.</summary>
    public void Line(string color, double width, params ReadOnlySpan<(double X, double Y)> points) =>
        canvas.Add(Stroke(color, width, canvas.Roundness > 0 ? "round" : "square"), $"M{Points(points)}");

    // Let the two edges of the ribbon meet the next unit exactly. Rounding
    // affects the peaks, never the seam. A stroked line would add end caps.
    public void Ribbon(string color, double y, double thickness, int peaks = 0, double rise = 0)
    {
        var path = new StringBuilder("M").Append(Points((0, y)));
        if (peaks == 0)
        {
            path.Append('L').Append(Points((24, y), (24, y + thickness), (0, y + thickness)));
        }
        else
        {
            var step = 12d / peaks;
            var handle = step * canvas.Roundness * 0.53;
            Edge(0, y, 1);
            path.Append('L').Append(Points((24, y + thickness)));
            Edge(24, y + thickness, -1);

            void Edge(double x, double start, int direction)
            {
                for (var i = 0; i < peaks * 2; i++)
                {
                    var end = x + step * direction;
                    var from = start + (i % 2 == 0 ? 0 : rise);
                    var to = start + (i % 2 == 0 ? rise : 0);
                    if (handle == 0) path.Append('L').Append(Points((end, to)));
                    else path.Append('C').Append(Points((x + direction * handle, from), (end - direction * handle, to), (end, to)));
                    x = end;
                }
            }
        }
        canvas.Add(Fill(color), path.Append('z').ToString());
    }

    /// <summary>A smooth line: a start point and any number of cubic segments.</summary>
    public void Curve(string color, double width, params ReadOnlySpan<(double X, double Y)> points) =>
        canvas.Add(Stroke(color, width, "round"), $"M{Points(points[..1])}C{Points(points[1..])}");

    public void Spiral(string color, double width, double cx, double cy, double radius, double turns, double start = 0, int direction = 1)
    {
        var steps = Math.Max(1, (int)Math.Round(turns * 4));
        var path = new StringBuilder();
        (double X, double Y) point = default, tangent = default;
        double previousRadius = 0;
        for (var step = 0; step <= steps; step++)
        {
            var angle = (start + (direction * 90 * step)) * Math.PI / 180;
            var r = radius * (1 - (0.86 * step / steps));
            (double X, double Y) next = (cx + (r * Math.Cos(angle)), cy + (r * Math.Sin(angle)));
            (double X, double Y) heading = (-Math.Sin(angle) * direction, Math.Cos(angle) * direction);
            path.Append(step == 0
                ? $"M{Points(next)}"
                : $"C{Points((point.X + (0.55 * previousRadius * tangent.X), point.Y + (0.55 * previousRadius * tangent.Y)), (next.X - (0.55 * r * heading.X), next.Y - (0.55 * r * heading.Y)), next)}");
            (point, tangent, previousRadius) = (next, heading, r);
        }

        canvas.Add(Stroke(color, width, "round"), path.ToString());
    }

    /// <summary>Woven cells, mirrored from the center. The function gets the distance from both axes and the signed row.</summary>
    public void Cells(int half, Func<int, int, int, string?> color) =>
        new T(canvas, canvas.Roundness * 0.36, 0).Cells(half * 2, color);

    private static string Fill(string color) => $"fill=\"{color}\"";

    private string Stroke(string color, double width, string cap) =>
        $"fill=\"none\" stroke=\"{color}\" stroke-linecap=\"{cap}\" stroke-width=\"{Number(width * scale)}\"";

    private string Circle(double cx, double cy, double radius)
    {
        var (px, py) = Map((cx, cy));
        var r = Math.Max(0.1, Math.Round(Math.Round(radius * scale, 6), 2, MidpointRounding.AwayFromZero));
        return $"M{Number(px - r)} {Number(py)}a{Number(r)} {Number(r)} 0 1 0 {Number(2 * r)} 0a{Number(r)} {Number(r)} 0 1 0-{Number(2 * r)} 0z";
    }

    private string Points(params ReadOnlySpan<(double X, double Y)> points)
    {
        var text = new StringBuilder();
        foreach (var point in points)
        {
            var (px, py) = Map(point);
            text.Append(text.Length == 0 ? "" : " ").Append(Number(px)).Append(' ').Append(Number(py));
        }

        return text.ToString();
    }

    private (double X, double Y) Map((double X, double Y) point)
    {
        var (px, py) = (point.X * flip * scale, point.Y * scale);
        return (x + (px * _cos) - (py * _sin), y + (px * _sin) + (py * _cos));
    }
}
