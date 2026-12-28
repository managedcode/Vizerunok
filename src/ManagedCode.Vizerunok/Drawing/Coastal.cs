namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Stamp
{
    internal void Tavriia(int motif, bool waves = true)
    {
        var p = _p;
        if (motif is 0 or 5)
        {
            // Each pair of lines shares its end points with the next mesh.
            var rows = _busy ? 5 : 3;
            var cols = motif == 0 ? 6 : 4;
            (double, double) Knot(int i, int j)
            {
                var x = (2d * i + j % 2) / cols - 1;
                return (11 * x, -10 + 5.2 * (1 - x * x) + 10d * j / rows);
            }
            for (var j = 0; j < rows; j++)
            {
                for (var i = 0; i < cols; i++)
                {
                    var even = j + j % 2;
                    var odd = j + 1 - j % 2;
                    p.Line(Main, _natural ? 0.38 : 0.68, Knot(i, even), Knot(i, odd), Knot(i + 1, even));
                }
            }
            p.Curve(Main, 1, (-11, -10), (-5, -3), (5, -3), (11, -10));
            for (var i = 0; i <= cols; i++) p.Dot(i % 2 == 0 ? Trim : Light, Knot(i, 0), 0.92);
        }
        else if (motif is 1 or 3)
        {
            if (waves) p.Dot(Trim, -7, -7.7, 2.85);
            p.Line(Main, 0.65, (0.6, -10.6), (0.6, 4));
            p.Polygon(Trim, (1, -10.6), (5.3, -9.6), (1, -8.4));
            p.Polygon(Main, (0, -10), (-8.7, 2.1), (0, 2.1));
            p.Polygon(Light, (1.3, -7.8), (9.5, 1.9), (1.3, 1.9));
            p.Line(Second, 0.36, (1.3, -7.8), (9.5, 1.9), (1.3, 1.9));
            if (motif == 3) p.Line(Second, 0.68, (2.3, -4.7), (6.9, 0.88), (2.3, 0.88));
            if (_fine) p.Line(Light, 0.26, (-1, -7), (-6.6, 1), (-1, 1));
            p.Polygon(Main, (-10.9, 3), (10.9, 3), (7, 6.6), (-6.7, 6.6));
            if (_busy) p.Line(Light, 0.52, (-6.7, 4.5), (6.7, 4.5));
        }
        else if (motif == 2)
        {
            if (waves) p.Dot(Trim, 6.6, -7.3, 3.8);
            for (var j = 0; j < 3; j++)
            {
                var crest = p.At(-7 + j * 6, -1.5 + j * 2.7, 0.74);
                crest.Spiral(Main, 2.9, 0, 0, 5, 1.16, 68);
                crest.Spiral(Light, 0.7, 0, 0, 5, 1.16, 68);
            }
        }
        else
        {
            // Neck and legs reach in opposite directions in flight.
            if (waves) p.Dot(Trim, -8.7, -6.9, 2.31);
            p.Line(Main, 0.64, (-4, 1), (-11, 3.6));
            p.Line(Main, 0.56, (-4, 1), (-10, 5.6));
            p.Curve(Main, 1.4, (0, 1), (4, 1), (4, -4.8), (7.7, -4.8));
            p.Polygon(Trim, (8, -5.5), (11.9, -4.2), (8, -4.2));
            p.Dot(Main, 7.6, -4.8, 1.18);
            p.Dot(Light, 7.9, -5, 0.26);
            p.Polygon(Main, (-6.9, 0.2), (-2, -0.6), (-6, -9), (-0.2, -6.7), (2.6, -2), (2.8, 1), (-1, 2.6));
            p.Polygon(Second, (-3, 0), (-4, -6), (-1, -10.8), (0, -6.6), (1, -10), (2, -5), (3, -7.4), (3, -3), (1, 0));
            p.Curve(Main, 0.51, (-3.3, -0.5), (-2, -3), (-1, -5), (-1, -8.8));
            p.Petal(Light, 245, 0, 8, 1.25, true, 2, 0);
            if (_fine) p.Curve(Light, 0.32, (-2, 0), (-3, -2), (-3, -5), (-1, -7));
        }

        if (!waves) return;
        for (var row = 0; row < (_busy ? 2 : 1); row++)
        {
            var y = 8.3 + row * 2.55;
            for (var i = -12; i < 12; i += 8)
            {
                p.Curve(row == 0 ? Second : Main, 1.65 + _round * 0.35, (i, y + 0.7), (i + 1, y + 0.7), (i + 3, y), (i + 4, y - 1.1), (i + 5, y), (i + 7, y + 0.7), (i + 8, y + 0.7));
                if (_natural) p.Dot(Light, i + 4, y - 1, 0.44);
            }
        }
    }

    private void Link(Pen p, string ink)
    {
        p.Curve(Trim, (_natural ? 0.54 : 0.7) + _round * 0.08, (0, -2.5), (2.4, -2.5), (2.4, 2.5), (0, 2.5), (-2.4, 2.5), (-2.4, -2.5), (0, -2.5));
        p.Curve(ink, _natural ? 1.02 : 1.23, (0, -0.6), (0, 0), (0, 0), (0, 0.6));
    }

    private void EggFlower(Pen p, int count)
    {
        for (var i = 0; i < count; i++)
        {
            var petal = p.At(0, 0, i % 2 == 0 ? 1 : 0.76, 360d * i / count);
            var width = 32d / count;
            petal.Petal(Trim, 0, 0, 10.6, width);
            petal.Petal(i % 2 == 0 ? Main : Second, 0, 1, 9.7, width * 0.76);
            if (_fine) petal.Petal(Ground, 0, 2, 8, 0.43, true);
        }
        p.Dot(Ground, 0, 0, 3.25);
        p.Ring(Trim, 2.98, 0.53);
        p.Dot(Second, 0, 0, 1.97);
        if (_busy) p.Dot(Ground, 0, 0, 0.77);
    }

    internal void Ikanycha(int motif)
    {
        var p = _p;
        if (motif <= 1)
        {
            EggFlower(p.At(0, -2.4, 0.83), motif == 0 ? 7 : 9);
            for (var i = -2; i <= 2; i++) Link(p.At(i * 4.6, 8.5, 0.9, 90), i % 2 == 0 ? Main : Second);
        }
        else if (motif is 2 or 5)
        {
            for (var row = -1; row <= 1; row++)
            {
                var band = p.At(0, 0, 1, motif == 2 ? 0 : 90);
                for (var i = -2; i <= 2; i++)
                    Link(band.At(row * 7, i * 4.6, 0.92), (i + row) % 2 == 0 ? Main : Second);
                if (row != 0 && _busy)
                    for (var i = -1; i <= 1; i++) band.Rhombus(Second, 1.1, row * 3.5, i * 6);
            }
        }
        else
        {
            for (var j = 0; j < 3; j++) Link(p.At(0, 8.5 - 4.9 * j), Second);
            foreach (var sign in new[] { -1, 1 })
            {
                var branch = p.At(0, 0, 1, 0, sign);
                branch.Curve(Trim, 0.73, (0, 6), (5, 5), (7, 1), (8, -4));
                if (_natural) branch.Petal(Trim, 24, 0, 3.8, 1.36, true, 4.23, 3.4);
                branch.Petal(Main, 46, 0, 4.5, 1.95, false, 7.6, -3.3);
                branch.Petal(Second, -25, 0, 4.3, 1.5, false, 6, 1.3);
                if (_busy) branch.Petal(Main, 70, 0, 6, 2.1, true, 2, 7);
            }
            EggFlower(p.At(0, -6.6, 0.47), motif == 3 ? 5 : 8);
        }
    }
}
