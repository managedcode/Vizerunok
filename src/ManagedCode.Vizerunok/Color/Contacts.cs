using System.Globalization;
using System.Runtime.InteropServices;
using ManagedCode.Vizerunok.Drawing;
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

    // Retain a single scratch raster. Published contacts own only their small edge
    // and area arrays. Concurrent readers and callers of Rasterize own separate masks.
    private static Mask? _spare;

    internal static Contacts Measure(string paths)
    {
        var mask = Interlocked.Exchange(ref _spare, null) ?? new Mask();
        mask.Paint(paths);
        return Finish(mask);
    }

    internal static Contacts MeasureGrid(string[] cells, bool split)
    {
        var mask = Interlocked.Exchange(ref _spare, null) ?? new Mask();
        mask.PaintGrid(cells, split);
        return Finish(mask);
    }

    private static Contacts Finish(Mask mask)
    {
        var contacts = mask.Read();
        mask.Reset();
        Interlocked.Exchange(ref _spare, mask);
        return contacts;
    }

    internal static Mask Rasterize(string paths)
    {
        var mask = new Mask();
        mask.Paint(paths);
        return mask;
    }

    internal sealed class Mask
    {
        internal void Reset()
        {
            // Fill consumes and clears each row of intersections.
            _image.AsSpan().Clear();
            _overflow = false;
        }

        // T.Cells traces the outline of each colour. For an unrounded grid
        // fill the same pixel intervals directly, including split border cells.
        internal void PaintGrid(string[] cells, bool split)
        {
            var period = (int)Math.Sqrt(cells.Length);
            var count = split ? period + 1 : period;
            var size = (double)Size / period;
            var offset = split ? 0.5 : 0;
            Span<int> edges = stackalloc int[count + 1];
            for (var i = 0; i <= count; i++)
            {
                var value = Canvas.RoundCoordinate((i - offset) * size - Size / 2);
                edges[i] = Pixel(N / 2 + value * N / Size);
            }
            _overflow = split;
            for (var y = 0; y < count; y++)
            {
                var row = _image.AsSpan(edges[y] * N, N);
                var start = y % period * period;
                for (var x = 0; x < count; x++)
                    row[edges[x]..edges[x + 1]].Fill((byte)(cells[start + x % period][1] - '0'));
                for (var line = edges[y] + 1; line < edges[y + 1]; line++)
                    row.CopyTo(_image.AsSpan(line * N));
            }
        }

        internal void Paint(ReadOnlySpan<char> remaining)
        {
            while (!remaining.IsEmpty)
            {
                var start = remaining.IndexOf(" d=\"".AsSpan(), StringComparison.Ordinal);
                var style = remaining[..start];
                remaining = remaining[(start + 4)..];
                var end = remaining.IndexOf('"');
                var parser = new PathReader(this, remaining[..end]);
                parser.Draw(style);
                remaining = remaining[(end + 3)..];
            }
        }

        internal bool Closes()
        {
            for (var i = 0; i < N; i++)
                if (!Meets(i, vertical: true) || !Meets(i, vertical: false)) return false;
            return true;
        }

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
            if (from == to) return;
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
                // Count a run of the same colour at once. The span search uses
                // SIMD where available, including for the run on the row above.
                var row = _image.AsSpan(y * N, N);
                for (var x = 0; x < N;)
                {
                    var role = row[x];
                    var length = row[x..].IndexOfAnyExcept(role);
                    if (length < 0) length = N - x;
                    area[role] += length;
                    if (x != 0) pairs |= Bit(role, row[x - 1]);
                    if (y != 0)
                    {
                        var above = _image.AsSpan((y - 1) * N + x, length);
                        while (true)
                        {
                            var other = above[0];
                            pairs |= Bit(role, other);
                            var next = above.IndexOfAnyExcept(other);
                            if (next < 0) break;
                            above = above[next..];
                        }
                    }
                    x += length;
                }
            }

            var edgePairs = 0;
            var left = false;
            var right = false;
            var top = false;
            var bottom = false;
            var seamless = true;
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
                Closes = seamless || Closes(),
                Edges = edges,
                Straight = straight,
            };
        }
    }

    // Only the SVG path commands emitted by the two pens are needed here.
    private ref struct PathReader(Mask mask, ReadOnlySpan<char> source)
    {
        private ReadOnlySpan<char> _data = source;
        private double _width;
        private byte _stroke;
        private bool _outline;

        private double Number()
        {
            _data = _data.TrimStart();
            // The pens emit short decimals. Divide exact integers once to
            // get the same nearest double as the invariant parser.
            var negative = _data[0] == '-';
            var n = negative ? 1 : 0;
            var digits = 0;
            while (n < _data.Length && n < 9 && char.IsAsciiDigit(_data[n]))
                digits = digits * 10 + (_data[n++] - '0');
            var hasDigits = n > (negative ? 1 : 0);
            var scale = 1;
            if (n < _data.Length && _data[n] == '.')
            {
                n++;
                while (n < _data.Length && n < 9 && char.IsAsciiDigit(_data[n]))
                {
                    digits = digits * 10 + (_data[n++] - '0');
                    scale *= 10;
                }
            }
            double result;
            if (n >= 9 || n < _data.Length && _data[n] == '.' || !hasDigits && scale == 1)
            {
                while (n < _data.Length && (char.IsAsciiDigit(_data[n]) || _data[n] == '.')) n++;
                result = double.Parse(_data[..n], CultureInfo.InvariantCulture);
            }
            else result = (negative ? -(double)digits : digits) / scale;
            _data = _data[n..];
            return result;
        }

        private Point Pair() => (Number(), Number());

        private readonly Point Map(Point point) => mask.Map(point, _width / 2);

        private readonly void Line(Point from, Point to)
        {
            if (_outline) mask.Stroke(from, to, _stroke, _width);
            else mask.Edge(from, to);
        }

        private readonly void Curve(Point a, Point b, Point c, Point d)
        {
            var last = Map(a);
            for (var i = 1; i <= 16; i++)
            {
                var t = i / 16d;
                var u = 1 - t;
                var w0 = u * u * u;
                var w1 = 3 * t * u * u;
                var w2 = 3 * t * t * u;
                var w3 = t * t * t;
                var p = Map((w0 * a.X + w1 * b.X + w2 * c.X + w3 * d.X, w0 * a.Y + w1 * b.Y + w2 * c.Y + w3 * d.Y));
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
            var last = Map(from);
            radius = Math.Max(radius, Math.Sqrt(dist));
            for (var i = 1; i < 32; i++)
            {
                var (sin, cos) = Math.SinCos(a + i * delta / 32);
                var point = Map((cx + radius * cos, cy + radius * sin));
                Line(last, point);
                last = point;
            }
            Line(last, Map(to));
            return to;
        }

        private void Trace()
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
                Line(Map(prev), Map(current));
            }
        }

        // Send segments straight to the scan lines. A filled and stroked path
        // needs a second pass so the entire outline stays on top of the fill.
        internal void Draw(ReadOnlySpan<char> style)
        {
            var path = _data;
            var fill = style.IndexOf("fill=\"@", StringComparison.Ordinal);
            var stroke = style.IndexOf("stroke=\"@", StringComparison.Ordinal);
            if (fill >= 0)
            {
                Trace();
                mask.Fill((byte)(style[fill + 7] - '0'), style.Contains("evenodd", StringComparison.Ordinal));
            }
            if (stroke >= 0)
            {
                var value = style[(style.IndexOf("stroke-width=\"", StringComparison.Ordinal) + 14)..];
                _width = double.Parse(value[..value.IndexOf('"')], CultureInfo.InvariantCulture);
                _stroke = (byte)(style[stroke + 9] - '0');
                _outline = true;
                _data = path;
                Trace();
            }
        }
    }
}
