namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Stamp
{
    internal void Kryvulka(int motif)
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

    internal void Plakhta(int motif)
    {
        var count = _busy ? 3 : 2;
        var width = 24d / count;
        for (var j = 0; j < count; j++)
        {
            for (var i = 0; i < count; i++)
            {
                var p = _p.At((i + 0.5) * width - 12, (j + 0.5) * width - 12, width / 24);
                var odd = (i + j) % 2 == 1;
                DrawCheck(p, i == j ? motif : (motif + i + j * 2) % 6, odd);
            }
        }
    }

    internal static string Check(int motif, double roundness, double calm, bool natural, bool odd)
    {
        var canvas = new Canvas(roundness);
        var pen = new Pen(canvas, 0, 0);
        new Stamp(pen, natural, calm, roundness).DrawCheck(pen, motif, odd, single: true);
        return canvas.Body();
    }

    private void DrawCheck(Pen p, int kind, bool odd, bool single = false)
    {
        var ink = odd ? Ground : Main;
        var field = odd ? Main : Ground;
        Box(p, field, 11.86);
        var color = odd ? Light : Second;
        for (var k = 0; k < 4; k++)
        {
            var q = p.At(0, 0, 1, k * 90);
            q.Line(Second, 0.68, (-12, -10.65), (12, -10.65));
            if (_natural) q.Line(Light, 0.3, (-12, -9.6), (12, -9.6));
            if (_fine)
                for (var t = -4; t <= 4; t++) q.Line(ink, 0.47, (2 * t, -9), (2 * t + 0.33, -8.25));
        }
        if (kind is 0 or 5)
        {
            var petals = single && kind == 5 ? 6 : 8;
            for (var k = 0; k < petals; k++) p.Petal(color, k * (360 / petals), 1.2, 8.94, 3.01);
        }
        else if (kind is 1 or 3)
        {
            for (var k = 0; k < 4; k++)
            {
                var q = p.At(0, 0, 1, k * 90);
                q.Rhombus(color, 4.14, 0, -4.65);
                if (kind == 3) q.Rhombus(ink, 1.47, 0, -4.65);
            }
        }
        else Star(p, color, kind == 2 ? 8 : 6, 9, 4.32);
        p.Rhombus(ink, 2.95);
        p.Rhombus(color, 1.45);
    }

    internal void Kots(int motif)
    {
        var p = _p;
        p.Rhombus(Main, 14);
        p.Rhombus(Ground, 10.48);
        p.Rhombus(Second, 9.37);
        p.Rhombus(Ground, 6.45);
        for (var i = 0; i < 4; i++)
        {
            var q = p.At(0, 0, 1, i * 90);
            q.Dot(Light, 11.88, 11.88, 5.25);
            q.Dot(Second, 11.88, 11.88, 3.4);
            if (motif is 0 or 5)
            {
                q.Dot(Light, 0, -11.99, 2.58);
                q.Dot(Second, 0, -11.99, 1.32);
            }
            if (_natural)
            {
                for (var t = 0; t < 19; t++)
                {
                    var x = 1.4 + t * 0.592;
                    var h = (t * 7 % 5) * 0.13;
                    q.Line(Main, 0.39, (x, x - 14.4 - h), (x - 0.64, x - 12.5));
                    q.Line(Main, 0.39, (x, x - 11), (x - 0.6, x - 10.46 + h));
                    if (_busy) q.Line(Second, 0.33, (x - 2, x - 11.73 - h), (x - 2.57, x - 10.5));
                }
            }
        }
        if (motif is 0 or 3)
        {
            p.Dot(Light, 0, 0, 4.42);
            p.Dot(Main, 0, 0, motif == 0 ? 2.64 : 1.64);
        }
        else if (motif is 1 or 5)
        {
            p.Rhombus(Light, 5.67);
            if (motif == 5) p.Dot(Main, 0, 0, 2.75);
            else p.Rhombus(Main, 3.5);
        }
        else
        {
            for (var i = 0; i < 2; i++)
            {
                var q = p.At(0, 0, 1, i * 180 + (motif == 2 ? 0 : 90));
                q.Polygon(Main, (-4, 0), (0, -5), (4, 0));
                q.Line(Light, 0.65, (-1.81, -0.98), (0, -3.15), (1.81, -0.98));
            }
        }
        if (_fine)
            for (var i = 0; i < 4; i++) p.At(0, 0, 1, i * 90).Line(Light, 0.23, (1, -11.2), (9.8, -2.4));
    }

    // One chart unit represents a block of warp threads. Each row
    // combines adjacent threads of one colour into a single step.
    private void Weave(Pen p, string ink, params ReadOnlySpan<string> rows)
    {
        for (var y = 0; y < rows.Length; y++)
        {
            var row = rows[y];
            for (var x = 0; x < row.Length; x++)
            {
                if (row[x] == '.') continue;
                var start = x;
                while (x + 1 < row.Length && row[x + 1] == row[start]) x++;
                var left = start - row.Length / 2d;
                var right = x + 1 - row.Length / 2d;
                var top = y - rows.Length / 2d;
                var color = row[x] == '+' ? Second : ink;
                var gap = _natural ? (_busy ? 0.21 : 0.14) : 0;
                p.Polygon(color, (left, top), (right, top), (right, top + 1 - gap), (left, top + 1 - gap));
            }
        }
    }

    internal void Bereg(int motif)
    {
        var p = _p;
        p.Line(Second, 0.94, (0, 2.4), (0, 9.7));
        foreach (var sign in new[] { -1, 1 })
        {
            var branch = p.At(0, 0, 1, 0, sign);
            branch.Line(Second, 0.87, (0, 9), (3, 6), (6, 6), (9, 3));
            Weave(branch.At(7.7, 3.3, 1.12), Second, "...##", "..###", ".###.", "###..", "##...");
            if (_busy) branch.Rhombus(Main, 1.25, 8.5, 8.6);
            if (_fine) branch.Line(Main, 0.38, (1, 10.1), (10.2, 10.1));
        }
        var bloom = p.At(0, -4, 1.47);
        switch (motif)
        {
            case 0:
            case 4:
                Weave(bloom, Main, "....#....", "#..###..#", "##.###.##", "##.###.##", "#########", ".#######.", "..#####..", "...+++...", "....+....");
                if (motif == 4) p.Rhombus(Ground, 1.48, 0, -2.31);
                break;
            case 1:
                Weave(bloom, Main, "....#....", ".#.###.#.", "#########", ".#######.", "..#####..", "...###...", "..+++++..", "...+++...", "....+....");
                break;
            case 2:
                Weave(bloom, Main, ".....+.", "....+..", ".+++++.", "+++++++", ".#####.", ".#####.", ".#####.", "..###..", "...#...");
                break;
            case 3:
                Weave(bloom, Main, "....#....", "...###...", ".#..#..#.", ".#######.", "....#....", "##.###.##", "#########", "..#####..", "....#....");
                p.Line(Ground, 0.43, (0, 0.83), (0, -7));
                break;
            default:
                Weave(bloom, Main, "..#.#.#..", "...###...", "..#####..", ".#######.", "###...###", "##..+..##", "###...###", ".#######.", "..#####..");
                break;
        }
    }
}
