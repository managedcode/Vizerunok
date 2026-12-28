using ManagedCode.Vizerunok;

namespace Prerender;

internal readonly record struct Point(double X, double Y)
{
    internal double Distance(Point other) => double.Hypot(X - other.X, Y - other.Y);
    internal double Angle(Point other) => Math.Atan2(other.Y - Y, other.X - X);
    internal Point Along(Point end, double t) => new(X + (end.X - X) * t, Y + (end.Y - Y) * t);
    public override string ToString() => $"{X:0.##},{Y:0.##}";
}

// Measurements are in CSS pixels at the smallest width of each layout.
internal sealed class Layout
{
    internal const int Width = 990;
    private const int Pitch = 46;
    private const int BottomRow = 92;
    private readonly double rowWidth;
    private readonly record struct Slot(Point Tile, Point Port, Point Edge);
    internal sealed record Placement(Point Tile, Point Pin, string Line);
    internal int Height { get; }
    internal double TileWidth(Point tile) => tile.Y == 0 || tile.Y == Height - BottomRow ? rowWidth : 84;
    internal Dictionary<string, Placement> Atlas { get; } = new(StringComparer.Ordinal);

    internal static Point Project(School school, int width, int height, int landWidth)
    {
        var (x, y) = Ukraine.Project(school.Longitude, school.Latitude);
        return new(width / 2d + (x - 680) * landWidth / 1000, height / 2d + (y - 438) * landWidth / 1000);
    }

    // Shared coordinates and clusters need distinct, keyboard- and touch-accessible pins.
    // Start on a lattice, then slide each target back toward its geographic anchor.
    internal static Point[] Spread(Point[] anchors, int width, int height, int inset = 0)
    {
        var columns = (width - 2 * inset) / Pitch;
        var rows = height / Pitch;
        var free = (from x in Enumerable.Range(0, columns)
                    from y in Enumerable.Range(0, rows)
                    select new Point((width + (2 * x + 1 - columns) * Pitch) / 2d,
                        (height + (2 * y + 1 - rows) * Pitch) / 2d)).ToList();
        var pins = new Point[anchors.Length];
        foreach (var i in Enumerable.Range(0, pins.Length).OrderBy(i => anchors[i].X))
        {
            pins[i] = free.MinBy(anchors[i].Distance);
            free.Remove(pins[i]);
        }

        for (var pass = 0; pass < 12; pass++)
        {
            for (var i = 0; i < pins.Length; i++)
            {
                var a = anchors[i];
                for (var j = 0; j < i; j++)
                {
                    var b = anchors[j];
                    if (a.Distance(pins[j]) + b.Distance(pins[i]) < a.Distance(pins[i]) + b.Distance(pins[j]))
                        (pins[i], pins[j]) = (pins[j], pins[i]);
                }

                var (x, y) = pins[i];
                var left = inset + 22d;
                var right = width - left;
                foreach (var q in pins)
                {
                    if (Math.Abs(q.Y - y) >= Pitch) continue;
                    if (q.X < x) left = Math.Max(left, q.X + Pitch);
                    if (q.X > x) right = Math.Min(right, q.X - Pitch);
                }
                x = Math.Clamp(a.X, left, Math.Max(left, right));
                var top = 22d;
                var bottom = height - top;
                foreach (var q in pins)
                {
                    if (Math.Abs(q.X - x) >= Pitch) continue;
                    if (q.Y < y) top = Math.Max(top, q.Y + Pitch);
                    if (q.Y > y) bottom = Math.Min(bottom, q.Y - Pitch);
                }
                pins[i] = new(x, Math.Clamp(a.Y, top, Math.Max(top, bottom)));
            }
        }
        return pins;
    }

    internal Layout(School[] schools)
    {
        var sides = Math.Max(1, (schools.Length - 10) / 4);
        Height = 220 + sides * 96;
        var top = (schools.Length - 2 * sides) / 2;
        var bottom = schools.Length - 2 * sides - top;
        rowWidth = Math.Min(80, (double)Width / bottom - 2);
        var slots = Ring(top, sides, bottom).ToArray();
        var anchors = schools.Select(s => Project(s, Width, Height, 770)).ToArray();
        var pins = Spread(anchors, Width, Height, 120);

        // Choose the least stretched cyclic assignment. Trying a few nearby
        // origins keeps dense clusters from all pulling toward a single corner.
        foreach (var (center, order) in Candidates(pins, slots))
        {
            var routes = order.Select((i, j) => new Route(pins[i], slots[j], center, Height)).ToArray();
            Route.Connect(routes, center, Height);
            if (!Route.Clear(routes)) continue;
            for (var j = 0; j < routes.Length; j++)
            {
                var route = routes[j];
                Atlas.Add(schools[order[j]].Key, new(route.Slot.Tile, route.Pin, string.Join(' ', route.Path)));
            }
            return;
        }
        throw new InvalidOperationException("No clear routes for the school atlas.");
    }

    private static IEnumerable<(Point Center, int[] Order)> Candidates(Point[] pins, Slot[] slots)
    {
        var middle = new Point(pins.Average(p => p.X), pins.Average(p => p.Y));
        var candidates = new List<(double Cost, Point Center, int[] Sorted, int Shift)>();
        for (var x = -8; x <= 8; x++)
        {
            for (var y = -6; y <= 6; y++)
            {
                var origin = new Point(middle.X + x * 12, middle.Y + y * 12);
                var sorted = Enumerable.Range(0, pins.Length).OrderBy(i => origin.Angle(pins[i])).ToArray();
                for (var shift = 0; shift < slots.Length; shift++)
                {
                    var score = 0d;
                    for (var j = 0; j < pins.Length; j++)
                    {
                        var pin = pins[sorted[(j + shift) % pins.Length]];
                        var edge = slots[j].Edge;
                        var turn = Math.IEEERemainder(origin.Angle(edge) - origin.Angle(pin), Math.Tau);
                        score += Math.Pow(pin.Distance(edge), 2) + 60000 * turn * turn;
                    }
                    candidates.Add((score, origin, sorted, shift));
                }
            }
        }
        foreach (var (_, center, sorted, shift) in candidates.OrderBy(c => c.Cost))
            yield return (center, [.. sorted[shift..], .. sorted[..shift]]);
    }

    // Lines enter the frame perpendicular to their own tile. The four corners
    // use short insets so even a steep diagonal misses the adjacent column.
    private IEnumerable<Slot> Ring(int top, int sides, int bottom)
    {
        for (var i = 0; i < top; i++)
        {
            var x = (i + .5) * Width / top;
            yield return new(new(x, 0), new(x, 98), new(Math.Clamp(x, 94, Width - 94), 112));
        }
        for (var i = 0; i < sides; i++)
        {
            var y = 116 + i * 96;
            yield return new(new(Width - 44, y), new(Width - 88, y + 29), new(Width - 94, y + 29));
        }
        for (var i = bottom - 1; i >= 0; i--)
        {
            var x = (i + .5) * Width / bottom;
            yield return new(new(x, Height - BottomRow), new(x, Height - 99), new(Math.Clamp(x, 94, Width - 94), Height - 112));
        }
        for (var i = sides - 1; i >= 0; i--)
        {
            var y = 116 + i * 96;
            yield return new(new(44, y), new(88, y + 29), new(94, y + 29));
        }
    }

    // Follow concentric rectangles from the pins to the inside of the frame.
    // At each slice a leader may turn toward its slot only as far as the next
    // ray allows. Sorting just the endpoints doesn't protect interior pins.
    private sealed class Route(Point pin, Slot slot, Point center, int height)
    {
        internal readonly Point Pin = pin;
        internal readonly Slot Slot = slot;
        internal readonly List<Point> Path = [pin];
        private readonly double start = center.Angle(pin);
        private readonly double radius = pin.Distance(center) / Border(center, center.Angle(pin), height).Distance(center);
        private double angle;

        private static Point Border(Point origin, double direction, int height)
        {
            var (dy, dx) = Math.SinCos(direction);
            var tx = ((dx > 0 ? Width - 94 : 94) - origin.X) / dx;
            var ty = ((dy > 0 ? height - 112 : 112) - origin.Y) / dy;
            return new(origin.X + dx * Math.Min(Math.Abs(tx), Math.Abs(ty)), origin.Y + dy * Math.Min(Math.Abs(tx), Math.Abs(ty)));
        }

        internal static bool Clear(Route[] routes)
        {
            static double Side(Point a, Point b, Point p) =>
                (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X);

            foreach (var line in routes)
            {
                for (var i = 1; i < line.Path.Count; i++)
                {
                    var a = line.Path[i - 1];
                    var b = line.Path[i];
                    foreach (var other in routes)
                    {
                        if (other == line) continue;
                        var p = other.Pin;
                        if (Math.Abs(Side(a, b, p)) < 12 * a.Distance(b) &&
                            (p.X - a.X) * (p.X - b.X) + (p.Y - a.Y) * (p.Y - b.Y) < 144) return false;
                        for (var j = 1; j < other.Path.Count; j++)
                        {
                            var c = other.Path[j - 1];
                            var d = other.Path[j];
                            if (Side(a, b, c) * Side(a, b, d) < 0 && Side(c, d, a) * Side(c, d, b) < 0)
                                return false;
                        }
                    }
                }
            }
            return true;
        }

        internal static void Connect(Route[] routes, Point origin, int height)
        {
            const int steps = 70;
            for (var step = 1; step < steps; step++)
            {
                var r = (double)step / steps;
                foreach (var line in routes)
                {
                    var t = Math.Clamp((r - line.radius) / (1 - line.radius), 0, 1);
                    line.angle = line.start + Math.IEEERemainder(origin.Angle(line.Slot.Edge) - line.start, Math.Tau) * t;
                }

                // Preserve angular order across the seam at -π too. A line
                // already in flight yields to a pin it is passing.
                for (var pass = 0; pass < 16; pass++)
                {
                    for (var i = 0; i < routes.Length; i++)
                    {
                        var a = routes[i];
                        var b = routes[(i + 1) % routes.Length];
                        var wa = Math.Clamp((r - a.radius) * 5, 0, 1);
                        var wb = Math.Clamp((r - b.radius) * 5, 0, 1);
                        if (wa + wb == 0) continue;
                        var spacing = Math.Min(.085, (1 - r) * .8) * Math.Max(wa, wb);
                        var overlap = a.angle + spacing - b.angle - (a.start > b.start ? Math.Tau : 0);
                        if (overlap <= 0) continue;
                        a.angle -= overlap * wa / (wa + wb);
                        b.angle += overlap * wb / (wa + wb);
                    }
                }
                foreach (var line in routes)
                {
                    if (r > line.radius) line.Path.Add(origin.Along(Border(origin, line.angle, height), r));
                }
            }
            foreach (var line in routes)
            {
                line.Path.Add(line.Slot.Edge);
            }
            // Tension the polylines, leaving clearance at neighboring pins.
            for (var pass = 0; pass < 45; pass++)
            {
                foreach (var route in routes)
                {
                    var path = route.Path;
                    for (var j = 1; j < path.Count - 1; j++)
                    {
                        var p = path[j - 1].Along(path[j + 1], .5);
                        foreach (var other in routes)
                        {
                            if (other == route) continue;
                            var d = p.Distance(other.Pin);
                            if (d is > 0 and < 15)
                                p = other.Pin.Along(p, 15 / d);
                        }
                        path[j] = path[j].Along(p, .65);
                    }
                }
            }
            foreach (var line in routes) line.Path.Add(line.Slot.Port);
        }
    }
}
