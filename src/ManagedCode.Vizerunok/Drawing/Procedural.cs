namespace ManagedCode.Vizerunok.Drawing;

// A complete motif in the same 24-unit space for both styles. Keep cuts, thread
// and highlights in the indexed paths so they participate in contact checks.
internal sealed class Procedural(Pen pen, bool natural, double calm, double roundness)
{
    private const string Ground = "@0", Main = "@1", Second = "@2", Light = "@3", Trim = "@4";
    private readonly Pen _p = pen;
    private readonly bool _natural = natural;
    private readonly bool _busy = calm < 0.5;
    private readonly bool _fine = natural && calm < 0.5;
    private readonly double _round = roundness;

    internal void Beads(int motif)
    {
        // Set the strings on circular arcs. Increase the bead count with the
        // radius so the beads stay round and the spacing stays even.
        var p = _p;
        var rows = _natural ? 9 : 7;
        var spacing = 10d / rows;
        var r = spacing * (0.413 + 0.045 * _round);
        var center = p.At(0, -10);
        for (var j = 0; j < rows; j++)
        {
            var radius = 7.6 + j * spacing;
            var half = Math.Asin(Math.Min(1, (12 - r) / radius));
            var n = Math.Max(1, (int)Math.Round(radius * half / spacing));
            for (var i = -n; i <= n; i++)
            {
                var angle = 180 + 180 / Math.PI * half * i / n;
                var (x, y) = Pen.Polar(radius, angle);
                var a = Math.Abs(i + (motif == 4 ? 4 : 0)) % 8;
                var dx = Math.Min(a, 8 - a);
                var dy = j - rows / 2;
                var ink = motif switch
                {
                    1 or 5 => (dx + Math.Abs(dy)) switch { 3 => Light, 1 or 2 => Main, _ => Second },
                    2 or 3 => dy == dx - 2 ? Light : dy < dx - 2 ? Main : Second,
                    _ => (dx + Math.Abs(dy)) switch { 0 => Trim, 1 => Second, 2 => Light, _ => Main },
                };
                if (motif == 5 && Math.Abs(dy) < 2 && dx == 0) ink = Ground;
                if (j == 0 || j == rows - 1) ink = i % 2 == 0 ? Light : Trim;
                if (motif is 3 or 5 && i % 2 == 0 && j % 2 == 1) ink = Trim;
                // Pierced beads keep the diamond and zigzag paths legible in one ink.
                Bead(center, x, y, r, ink, ink == Second ? r * 0.52 : 0);
            }
        }
        var pendants = motif == 0 ? 3 : 2;
        for (var i = -pendants; i <= pendants; i++)
        {
            var angle = 180 + i * 35d / pendants;
            var drop = center.At(0, 0, 1, angle);
            drop.Line(Trim, 0.42, (0, -16), (0, -18.3));
            Bead(drop, 0, -18.5, 1.24, i % 2 == 0 ? Main : Second, _natural ? 0.41 : 0);
            if (_busy) drop.At(0, -18.5).Ring(Trim, 1.46, 0.3);
        }
    }

    private void Bead(Pen p, double x, double y, double r, string ink, double hole)
    {
        p.Dot(ink, x, y, r);
        if (hole > 0) p.Dot(Ground, x, y, hole);
        if (_fine && ink != Light) p.Dot(Light, x - r * 0.28, y - r * 0.36, r * 0.26);
    }

    internal static void Wedges(T t)
    {
        // Join the two halves of each wedge before rounding. Let the backing
        // triangles recede continuously until the open ground takes their place.
        var q = Math.Min(1, t.Roundness * 4);
        var d = 4 + 0.2 * q;
        t.Fold(Second, (12, -12), (d, -12), (d, -d), (12, -d));
        if (q < 1)
        {
            t.Fold8(Light, (4 * q, -12), (4, -12), (4, -4 - 8 * q));
            t.Sq(Light, 4 * (1 - q));
        }
        for (var angle = 0; angle < 360; angle += 90)
        {
            t.Poly(Main, T.Rotate(-4, -4 + 0.6 * q, angle), T.Rotate(0, -12 - 0.4 * q, angle), T.Rotate(4, -4 + 0.6 * q, angle));
        }
        if (q > 0) t.Rh(Light, 5.4 * q);
        t.Rh(Trim, 4 - 1.4 * q);
    }
}
