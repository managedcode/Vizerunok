using static ManagedCode.Vizerunok.Drawing.Canvas;

namespace ManagedCode.Vizerunok.Drawing;

internal static partial class Motifs
{
    // Match the five letters used in the design drawings.
    private const string g = "@0", a = "@1", b = "@2", c = "@3", k = "@4";

    private static (double, double) Rotate(double x, double y, double angle) => T.Rotate(x, y, angle);

    private static string Role(char letter) => letter switch { 'a' => a, 'b' => b, 'c' => c, 'k' => k, _ => g };

    private static void Boiko(T t, int peaks, string bands)
    {
        var h = 24d / bands.Length;
        var amplitude = 12d / peaks;
        for (var i = 0; i < bands.Length + (int)Math.Ceiling(amplitude / h); i++)
        {
            var points = new (double, double)[4 * peaks + 2];
            for (var j = 0; j <= 2 * peaks; j++)
            {
                var x = -12 + j * amplitude;
                var y = -12 + i * h - j % 2 * amplitude;
                points[j] = (x, y);
                points[points.Length - 1 - j] = (x, y + h + 0.05);
            }
            t.Poly(Role(bands[i % bands.Length]), points);
        }
    }

    private static void Liz(T t, string bands)
    {
        if (bands[0] == bands[1])
        {
            // A solid five-block centre reads as an emblem in red and white.
            t.Cells(8, (x, y) => Role(bands[Math.Max(2, x + y)]));
            t.Rh(Role(bands[0]), 6);
        }
        else if (t.Calm >= 0.5)
        {
            t.Cells(8, (x, y) => Role(bands[Math.Max(1, x + y)]));
            t.Rh(Role(bands[0]), 5.2);
        }
        else
        {
            t.Cells(8, (x, y) => Role(bands[x + y]));
        }
    }

    private static void KylFlower(T t) => t.Cells(12, (x, y) =>
    {
        var (m, n) = (Math.Max(x, y), Math.Min(x, y));
        return m switch
        {
            0 => c,
            1 => k,
            <= 3 => m - n >= 2 ? a : b,
            4 => n <= 2 ? k : n == 3 ? c : g,
            _ => n < 4 ? g : c,
        };
    });

    private static void HorScale(T t)
    {
        for (var j = 0; j < 3; j++)
        {
            for (var x = j == 1 ? -12 : -8; x <= 12; x += 8)
            {
                t.Half(j == 1 ? b : a, 4, 0, x, j * 8 - 4);
                t.Half(c, 1.8, 0, x, j * 8 - 4);
            }
        }
    }

    private static void TrySpiral(T t)
    {
        var points = new (double, double)[242];
        for (var i = 0; i <= 120; i++)
        {
            var angle = i / 120d * Math.PI * 5.5;
            var (sin, cos) = Math.SinCos(angle);
            var radius = 1 + angle * 0.59;
            (double, double) At(double r) => (r * cos, r * sin);
            points[i] = At(radius + 1.05);
            points[241 - i] = At(Math.Max(0, radius - 1.05));
        }
        t.Poly(a, points);
        t.Arcs(b, 3.4);
    }

    private static void TryEye(T t)
    {
        foreach (var sign in new[] { -1, 1 })
        {
            t.Half(sign > 0 ? a : b, 12, 90 * sign, 0, 0);
            t.Half(g, 9, 90 * sign, 0, 0);
            t.Half(sign > 0 ? b : a, 6, 90 * sign, 0, 0);
            t.Half(c, 3, 90 * sign, 0, 0);
        }
    }

    private static void OrnBadam(T t)
    {
        foreach (var sign in new[] { -1, 1 })
        {
            string P(double x, double y) => $"{Number(x * sign)} {Number(y)}";
            t.Raw(sign > 0 ? a : b, $"M{P(0.5, 12)}C{P(-0.5, 3)} {P(1, -12)} {P(7.4, -11.6)}C{P(12.6, -11.2)} {P(12.6, -4)} {P(9, -3.4)}C{P(12.8, 2)} {P(10, 10)} {P(0.5, 12)}z");
            t.Raw(c, $"M{P(2.8, 8.6)}C{P(2.2, 2)} {P(3, -6)} {P(6.6, -7.4)}C{P(6.4, -2)} {P(9.4, 4)} {P(2.8, 8.6)}z");
        }
        t.Lens(k, 0, -11.6, -1, 0.01);
        t.Rh(k, 2.4, 0, -8.4);
    }

    private static void SorA(T t)
    {
        // Join the two halves of each wedge before rounding. Let the backing
        // triangles recede continuously until the open ground takes their place.
        var q = Math.Min(1, t.Roundness * 4);
        var d = 4 + 0.2 * q;
        t.Fold(b, (12, -12), (d, -12), (d, -d), (12, -d));
        if (q < 1)
        {
            t.Fold8(c, (4 * q, -12), (4, -12), (4, -4 - 8 * q));
            t.Sq(c, 4 * (1 - q));
        }
        for (var angle = 0; angle < 360; angle += 90)
        {
            t.Poly(a, Rotate(-4, -4 + 0.6 * q, angle), Rotate(0, -12 - 0.4 * q, angle), Rotate(4, -4 + 0.6 * q, angle));
        }
        if (q > 0) t.Rh(c, 5.4 * q);
        t.Rh(k, 4 - 1.4 * q);
    }

    private static void Ruz(T t, int rays, double waist, bool ring = false)
    {
        if (ring)
        {
            t.Dot(c, 12);
            t.Dot(k, 10.2);
        }
        else if (t.Calm >= 0.5)
        {
            waist *= 1 + 0.3 * t.Roundness;
        }
        for (var i = 0; i < rays; i++)
        {
            var angle = i * 360d / rays;
            var r = ring ? 10 : angle % 90 == 0 || rays != 8 ? 12 : 13.6;
            var tip = Rotate(0, -r, angle);
            t.Poly(a, (0, 0), Rotate(0, -waist, angle - 180d / rays), tip);
            t.Poly(b, (0, 0), Rotate(0, -waist, angle + 180d / rays), tip);
        }

        if (ring) t.Arcs(b, 3);
        else if (rays == 8) t.Dot(c, 2.6);
        else t.Dot(k, 2.2);
    }

    private static void Lem(T t, int rays)
    {
        for (var i = 0; i < rays; i++) t.Drop(a, i * 360d / rays, 4, 12, rays <= 8 ? 2.1 : 1.6);
        for (var i = 0; i < rays; i++) t.Drop(b, (i + 0.5) * 360 / rays, 3, rays > 8 ? 9 : 12.4, rays > 8 ? 1.4 : 1.7);
        t.Dot(c, 2.6);
        t.Arcs(c, 2.6);
    }

    private static void VytTree(T t)
    {
        t.Bar(a, -1.4, -4, 2.8, 16);
        t.Poly(a, (-7, 12), (-4, 8), (4, 8), (7, 12));
        t.Lens(a, 0, 2, 12, 3.4);
        t.Lens(g, 0, 5, 10, 1.1);
        foreach (var u in new[] { -1, 1 })
        {
            string N(double n) => Number(n * u);
            t.Raw(a, $"M0 9C{N(9)} 9 {N(9.4)} 3 {N(9.4)} -1h{N(-2.4)}C{N(7)} 2 {N(6)} 6 0 6z");
            (t.X, t.Y) = (u * 8.2, 0);
            t.Lens(a, u * 6, 0, 11.6, 3.3);
            t.Lens(g, u * 6, 3, 9.6, 1.1);
            (t.X, t.Y) = (u, 4);
            t.Lens(a, u * 42, 0, 8.6, 2);
            t.X = t.Y = 0;
        }
    }

    private static void VytBird(T t)
    {
        t.Raw(a, "M-12 -9C-8 -9 -5 -6 -3 -1C0 -2 2 -4 3 -7A4.4 4.4 0 0 1 9 -9.4L12 -7.4L9.6 -6C10 2 6 8 -1 8C-6 8 -9 5 -12 1L-7 1.4C-9 -1 -11 -3 -12 -3.4L-7.6 -3.4C-9 -6 -11 -7 -12 -7z");
        t.Dot(g, 1, 7, -6.6);
        t.Raw(g, "M-4 2.6C-1 5.4 4 4 6 -1C3 1 -1 2.6 -4 2.6z");
        t.Bar(a, -1.6, 7.4, 1.4, 4.6);
        t.Bar(a, 1.8, 7, 1.4, 5);
    }
}
