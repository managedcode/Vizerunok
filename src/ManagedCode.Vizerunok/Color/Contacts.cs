using System.Globalization;
using System.Runtime.InteropServices;
using Point = (double X, double Y);

namespace ManagedCode.Vizerunok.Color;

// Paint an indexed mask from the final, rounded path data in painter's order.
// No blended edge pixels: only visible horizontal/vertical neighbours count.
// Masks are local to motifs, independent of their palette and display size.
internal sealed record Contacts(int Pairs, int[] Area, bool Overflow, int EdgePairs)
{
    internal bool Horizontal { get; private init; }
    internal bool Vertical { get; private init; }
    internal bool Seamless { get; private init; }

    // The same, but a slanted line may meet its other half a little further on.
    internal bool Closes { get; private init; }

    // Opposite sides coincide on a closed stamp. Store each axis in both
    // directions so rotations and reflections never need a second raster.
    private byte[][] Edges { get; init; } = [];

    // The same edges without the places where a slanted or thin line crosses.
    private byte[][] Straight { get; init; } = [];
    internal const byte Slanted = 255;

    internal bool HasSlantedEdge => Straight.Any(e => e.Contains(Slanted));

    internal ReadOnlySpan<byte> StraightEdge(bool vertical) => Straight[vertical ? 1 : 0];

    internal ReadOnlySpan<byte> Edge(bool vertical, bool flip, int turn)
    {
        var reverse = turn is 180 or 270;
        if (turn is 90 or 270)
        {
            reverse ^= !vertical;
            vertical = !vertical;
        }
        if (flip && !vertical) reverse = !reverse;
        return Edges[(vertical ? 2 : 0) + (reverse ? 1 : 0)];
    }

    internal static int Bit(int i, int j) => i == j ? 0 : 1 << (5 * Math.Min(i, j) + Math.Max(i, j));

    internal static Contacts Measure(string paths) => Rasterize(paths).Read();

    internal static Mask Rasterize(string paths)
    {
        var mask = new Mask();
        var remaining = paths.AsSpan();
        while (!remaining.IsEmpty)
        {
            var start = remaining.IndexOf(" d=\"".AsSpan(), StringComparison.Ordinal);
            var style = remaining[..start];
            remaining = remaining[(start + 4)..];
            var end = remaining.IndexOf('"');
            var parser = new PathReader(remaining[..end]);
            parser.Draw(mask, style);
            remaining = remaining[(end + 3)..];
        }

        return mask;
    }

    internal sealed class Mask
    {
        private const int Size = 24;
        internal const int N = 192;
        internal byte this[int x, int y] => _image[y * N + x];
        internal ReadOnlySpan<byte> Pixels => _image;

        // A line across the joint goes on a sample or two further along the other
        // side, and a steep one a sample or two deeper.
        internal bool Meets(int i, bool vertical)
        {
            byte At(int edge, int at) => vertical ? this[edge, (at + N) % N] : this[(at + N) % N, edge];
            var a = At(0, i);
            var b = At(N - 1, i);
            if (a == b) return true;
            var (first, last) = (false, false);
            for (var j = i - 3; j <= i + 3; j++)
            {
                for (var depth = 0; depth < 3; depth++)
                {
                    first |= At(N - 1 - depth, j) == a;
                    last |= At(depth, j) == b;
                }
            }
            return first && last;
        }

        internal Mask Reflect(int dx, int dy)
        {
            var result = new Mask();
            for (var y = 0; y < N; y++)
            {
                var row = (Math.Min(y, N - 1 - y) + dy * N / Size) % N;
                for (var x = 0; x < N; x++)
                    result._image[y * N + x] = this[(Math.Min(x, N - 1 - x) + dx * N / Size) % N, row];
            }
            return result;
        }

        private readonly byte[] _image = new byte[N * N];
        private readonly List<(double X, int Sign)>?[] _rows = new List<(double, int)>[N];
        private bool _overflow;
        private int _top = N, _bottom;

        internal Point Map(Point p, double radius = 0)
        {
            _overflow |= Math.Max(Math.Abs(p.X), Math.Abs(p.Y)) + radius > Size * 0.5;
            return (N / 2 + p.X * N / Size, N / 2 + p.Y * N / Size);
        }

        private static int Pixel(double value) => Math.Clamp((int)Math.Ceiling(value - 0.5), 0, N);

        internal void Edge(Point a, Point b)
        {
            var sign = a.Y < b.Y ? 1 : -1;
            if (sign < 0) (a, b) = (b, a);
            var from = Pixel(a.Y);
            var to = Pixel(b.Y);
            _top = Math.Min(_top, from);
            _bottom = Math.Max(_bottom, to);
            for (var y = from; y < to; y++)
            {
                var x = a.X + (b.X - a.X) * (y + 0.5 - a.Y) / (b.Y - a.Y);
                (_rows[y] ??= []).Add((x, sign));
            }
        }

        internal void Fill(byte role, bool evenOdd)
        {
            for (var y = _top; y < _bottom; y++)
            {
                if (_rows[y] is not { Count: > 0 } row) continue;
                var hits = CollectionsMarshal.AsSpan(row);
                hits.Sort();
                var winding = 0;
                var start = 0;
                foreach (var hit in hits)
                {
                    if (winding == 0) start = Pixel(hit.X);
                    winding = evenOdd ? winding ^ 1 : winding + hit.Sign;
                    if (winding == 0) _image.AsSpan(y * N + start, Pixel(hit.X) - start).Fill(role);
                }
                row.Clear();
            }
            (_top, _bottom) = (N, 0);
        }

        // A round stroke is the union of the capsules along its centreline.
        internal void Stroke(Point a, Point b, byte role, double width)
        {
            var r = width * N / (2 * Size);
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            var len = dx * dx + dy * dy;
            var left = Pixel(Math.Min(a.X, b.X) - r);
            var right = Pixel(Math.Max(a.X, b.X) + r);
            var bottom = Pixel(Math.Max(a.Y, b.Y) + r);
            for (var y = Pixel(Math.Min(a.Y, b.Y) - r); y < bottom; y++)
            {
                var py = y + 0.5 - a.Y;
                for (var x = left; x < right; x++)
                {
                    var px = x + 0.5 - a.X;
                    var t = len == 0 ? 0 : Math.Clamp((px * dx + py * dy) / len, 0, 1);
                    var u = px - t * dx;
                    var v = py - t * dy;
                    if (u * u + v * v <= r * r) _image[y * N + x] = role;
                }
            }
        }

        internal Contacts Read()
        {
            var pairs = 0;
            var area = new int[5];
            for (var y = 0; y < N; y++)
            {
                for (var x = 0; x < N; x++)
                {
                    var index = y * N + x;
                    var role = _image[index];
                    area[role]++;
                    if (x != 0) pairs |= Bit(role, _image[index - 1]);
                    if (y != 0) pairs |= Bit(role, _image[index - N]);
                }
            }

            var edgePairs = 0;
            var left = false;
            var right = false;
            var top = false;
            var bottom = false;
            var seamless = true;
            var closes = true;
            byte[][] edges = [new byte[N], new byte[N], new byte[N], new byte[N]];
            byte[][] straight = [new byte[N], new byte[N]];
            for (var i = 0; i < N; i++)
            {
                var a = this[0, i];
                var b = this[N - 1, i];
                var c = this[i, 0];
                var d = this[i, N - 1];
                edges[0][i] = edges[1][N - 1 - i] = c;
                edges[2][i] = edges[3][N - 1 - i] = a;
                edgePairs |= Bit(0, a) | Bit(0, b) | Bit(0, c) | Bit(0, d);
                left |= a != 0;
                right |= b != 0;
                top |= c != 0;
                bottom |= d != 0;
                seamless &= a == b && c == d;
                closes &= Meets(i, vertical: true) && Meets(i, vertical: false);
                for (var depth = 1; depth < 4; depth++)
                {
                    if (this[depth, i] != a || this[N - 1 - depth, i] != a) a = Slanted;
                    if (this[i, depth] != c || this[i, N - 1 - depth] != c) c = Slanted;
                }
                straight[0][i] = c;
                straight[1][i] = a;
            }
            return new(pairs, area, _overflow, edgePairs)
            {
                Horizontal = left && right,
                Vertical = top && bottom,
                Seamless = seamless,
                Closes = closes,
                Edges = edges,
                Straight = straight,
            };
        }
    }

    // Only the SVG path commands emitted by the two pens are needed here.
    private ref struct PathReader(ReadOnlySpan<char> source)
    {
        private ReadOnlySpan<char> _data = source;
        private readonly List<(Point A, Point B)> _edges = [];

        private double Number()
        {
            _data = _data.TrimStart();
            var n = _data[0] == '-' ? 1 : 0;
            while (n < _data.Length && (char.IsAsciiDigit(_data[n]) || _data[n] == '.')) n++;
            var result = double.Parse(_data[..n], CultureInfo.InvariantCulture);
            _data = _data[n..];
            return result;
        }

        private Point Pair() => (Number(), Number());

        private readonly void Line(Point from, Point to) => _edges.Add((from, to));

        private readonly void Curve(Point a, Point b, Point c, Point d)
        {
            var last = a;
            for (var i = 1; i <= 16; i++)
            {
                var t = i / 16d;
                var u = 1 - t;
                double At(double w, double x, double y, double z) => u * u * u * w + 3 * t * u * u * x + 3 * t * t * u * y + t * t * t * z;
                Point p = (At(a.X, b.X, c.X, d.X), At(a.Y, b.Y, c.Y, d.Y));
                Line(last, p);
                last = p;
            }
        }

        private Point Arc(Point from, bool relative)
        {
            var radius = Number();
            Number();
            Number();
            var large = Number() != 0;
            var sweep = Number() != 0;
            var to = Pair();
            if (relative) to = (from.X + to.X, from.Y + to.Y);
            var dx = (to.X - from.X) / 2;
            var dy = (to.Y - from.Y) / 2;
            var dist = dx * dx + dy * dy;
            if (dist == 0) return to;
            var factor = (large == sweep ? -1 : 1) * Math.Sqrt(Math.Max(0, radius * radius / dist - 1));
            var cx = from.X + dx - dy * factor;
            var cy = from.Y + dy + dx * factor;
            var a = Math.Atan2(from.Y - cy, from.X - cx);
            var delta = Math.Atan2(to.Y - cy, to.X - cx) - a;
            if (sweep && delta < 0) delta += Math.Tau;
            if (!sweep && delta > 0) delta -= Math.Tau;
            var last = from;
            radius = Math.Max(radius, Math.Sqrt(dist));
            for (var i = 1; i < 32; i++)
            {
                var (sin, cos) = Math.SinCos(a + i * delta / 32);
                Point point = (cx + radius * cos, cy + radius * sin);
                Line(last, point);
                last = point;
            }
            Line(last, to);
            return to;
        }

        internal void Draw(Mask mask, ReadOnlySpan<char> style)
        {
            Point current = default, first = default;
            var cmd = 'M';
            while (!_data.IsEmpty)
            {
                _data = _data.TrimStart();
                if (char.IsAsciiLetter(_data[0]))
                {
                    cmd = _data[0];
                    _data = _data[1..];
                }
                var prev = current;
                switch (cmd)
                {
                    case 'M': first = current = Pair(); cmd = 'L'; continue;
                    case 'L': current = Pair(); break;
                    case 'z': current = first; break;
                    case 'h': current.X += Number(); break;
                    case 'v': current.Y += Number(); break;
                    case 'H': current.X = Number(); break;
                    case 'V': current.Y = Number(); break;
                    case 'a':
                    case 'A': current = Arc(prev, cmd == 'a'); continue;
                    case 'C':
                        var b = Pair();
                        var c = Pair();
                        current = Pair();
                        Curve(prev, b, c, current);
                        continue;
                    case 'Q':
                        var q = Pair();
                        current = Pair();
                        Point Control(Point p) => ((p.X + 2 * q.X) / 3, (p.Y + 2 * q.Y) / 3);
                        Curve(prev, Control(prev), Control(current), current);
                        continue;
                    default: throw new InvalidOperationException($"Unexpected command {cmd}");
                }
                Line(prev, current);
            }

            var fill = style.IndexOf("fill=\"@", StringComparison.Ordinal);
            var stroke = style.IndexOf("stroke=\"@", StringComparison.Ordinal);
            if (fill >= 0)
            {
                foreach (var (a, b) in _edges) mask.Edge(mask.Map(a), mask.Map(b));
                mask.Fill((byte)(style[fill + 7] - '0'), style.Contains("evenodd", StringComparison.Ordinal));
            }
            if (stroke >= 0)
            {
                var value = style[(style.IndexOf("stroke-width=\"", StringComparison.Ordinal) + 14)..];
                var width = double.Parse(value[..value.IndexOf('"')], CultureInfo.InvariantCulture);
                foreach (var (a, b) in _edges) mask.Stroke(mask.Map(a, width / 2), mask.Map(b, width / 2), (byte)(style[stroke + 9] - '0'), width);
            }
        }
    }
}
