namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Stamp
{
    private void Rose(Pen p)
    {
        p.Dot(Ground, 0, 0, 4.87);
        Weave(p, Main,
            "...#####...", ".##+++++##.", ".#......++.", "#+.####..+#", "#+.#++##.+#", "#+.#..+#.+#",
            "#+..++##.+#", "##......++#", ".##++++++#.", "..#######..", "....###....");
    }

    private void Foliage(Pen p)
    {
        p.Petal(Trim, 40, 0, 6.45, 2.32, true);
        if (_busy) p.Line(Ground, 0.32, (0, 0), (2.93, -3.3));
    }

    internal void Gagauz(int motif)
    {
        var p = _p;
        if (motif == 1)
        {
            Deer(p);
            return;
        }
        if (motif == 2)
        {
            p.Ring(Trim, 8.1, 0.95);
            for (var i = 0; i < 6; i++)
            {
                var q = p.At(0, 0, 1, i * 60);
                Foliage(q.At(2, -7, 0.86, 37));
                Rose(q.At(0, -8, 0.53));
            }
            return;
        }
        if (motif is 3 or 5)
        {
            for (var i = 0; i < 4; i++)
            {
                var q = p.At(0, 0, 1, i * 90);
                Foliage(q.At(4.5, -4.5, 1.22));
                if (motif == 3) q.Rhombus(Second, 1.87, 0, -9.7);
                else q.Line(Trim, 0.77, (-6, -9.4), (6, -9.4));
            }
            Rose(p.At(0, 0, 1.21));
            return;
        }
        p.Line(Trim, 0.91, (0, -4), (0, 10));
        for (var i = -1; i <= 1; i += 2)
        {
            var q = p.At(0, 0, 1, 0, i);
            q.Line(Trim, 0.87, (0, 8.5), (6, 2.4));
            Foliage(q.At(4.7, -2.7, motif == 4 ? 1.53 : 1.15));
            Foliage(q.At(2.4, 8.6, motif == 4 ? 1.46 : 1.07, 30));
            Rose(q.At(6.6, 1.7, motif == 4 ? 0.6 : 0.8));
            if (_busy) q.Rhombus(Light, 0.93, 8.3, 9);
        }
        Rose(p.At(0, -5.35, motif == 0 ? 0.96 : 0.77));
    }

    private void Deer(Pen p)
    {
        p.Polygon(Main, (-10.7, -2.36), (-8, -0.5), (-3, 0.4), (1, 0), (4, -4.8), (6, -4.4), (4.5, 2.8), (2.7, 4.3), (-4.3, 4), (-7, 5), (-8, 2), (-10, 1));
        p.Polygon(Main, (3.4, -3.25), (4.2, -6.8), (7.2, -6.5), (8.1, -5.2), (11, -4.5), (10.6, -3.1), (6.1, -3.3));
        p.Polygon(Main, (4, -4.7), (1, -7), (4.8, -6.2));
        p.Dot(Ground, 6.7, -5.1, 0.49);
        p.Dot(Ground, 10.5, -4, 0.43);
        p.Line(Main, 1.04, (-6, 3), (-7, 6), (-9, 9.7), (-8, 9.7));
        p.Line(Main, 1.12, (-4.55, 3), (-4.7, 6), (-3.3, 9.7), (-2.2, 9.7));
        p.Line(Main, 1.1, (1.6, 3), (2, 9.7), (3.1, 9.7));
        p.Line(Main, 1, (3, 3), (6.6, 4.8), (5.5, 7.3), (6.4, 7.8));
        p.Line(Trim, 0.83, (5, -6), (3, -8.5), (-0.2, -9), (-2.7, -11));
        p.Line(Trim, 0.78, (0, -9), (0, -11));
        p.Line(Trim, 0.86, (5.6, -6.3), (6, -9), (8, -10.9));
        p.Line(Trim, 0.78, (6, -9), (4.8, -11.1));
        if (_busy)
            for (var i = -2; i <= 1; i++) p.Rhombus(Ground, 0.56, i * 1.95 - 1, 2.08);
        if (_natural)
        {
            Foliage(p.At(7, 10, 0.67));
            p.Line(Second, 0.61, (-6, 0.38), (-1, 1), (2, 0.07));
            p.Line(Second, 0.61, (3, -2), (5.5, -1));
        }
    }
}
