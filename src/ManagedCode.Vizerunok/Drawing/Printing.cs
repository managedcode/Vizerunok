namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Stamp
{
    internal void Vybiika(int motif)
    {
        var p = _p;
        if (motif is 0 or 5)
        {
            var n = motif == 0 ? 8 : 6;
            for (var i = 0; i < n; i++)
            {
                var petal = p.At(0, 0, 1, 360d * i / n);
                petal.Petal(Main, 0, 1, 9.3, 25d / n);
                petal.Petal(Ground, 0, 1.7, 7.8, 1.26, true);
                petal.Dot(Main, 0, -10.65, 0.82);
            }
            p.Dot(Ground, 0, 0, 3.21);
            p.Dot(Main, 0, 0, 2.52);
            p.Dot(Ground, 0, 0, 1);
        }
        else if (motif == 4)
        {
            p.Curve(Main, 1.23, (-7, 10), (-1, 5), (-1, -5), (6, -9));
            for (var i = -1; i <= 1; i++)
            {
                var q = p.At(2.5 * i - 1, -5.7 * i);
                q.Petal(Main, -42, 0, 7.8, 2.52, true);
                q.Petal(Main, 69, 0, 9.3, 2.99, true);
                q.Petal(Ground, 69, 0, 7, 0.68, true);
            }
            p.Dot(Main, 6, -9, 1.69);
        }
        else
        {
            for (var i = -2; i <= 2; i++)
            {
                var x = i * 4.8;
                if (motif == 2 || motif == 1 && i % 2 == 0 && _busy)
                {
                    p.Line(Main, 1.13, (x - 1.6, -12), (x - 1.6, 12));
                    p.Line(Main, 0.51 + _round * 0.17, (x + 1.6, -12), (x + 1.6, 12));
                }
                for (var j = -2; j <= 2; j++)
                {
                    if (motif == 3)
                    {
                        p.Rhombus(Main, 1.91, x, j * 4.8);
                        if (_busy) p.Dot(Ground, x, j * 4.8, 0.68);
                    }
                    else p.Dot(Main, x, j * 4.8, motif == 1 && i % 2 != 0 ? 1.41 + 0.36 * _round : 0.6);
                }
            }
        }
        if (_busy && motif is 0 or 5)
        {
            for (var i = 0; i < 4; i++)
            {
                var corner = p.At(0, 0, 1, i * 90);
                corner.Rhombus(Main, 1.28, 9.6, 9.6);
            }
        }
        if (!_natural) return;
        // Narrow voids where the block misses a thread.
        for (var j = 0; j < (_busy ? 62 : 19); j++)
        {
            var x = ((j * 37) % 109 - 54) * 0.2;
            var y = ((j * j + 13 * j) % 113 - 56) * 0.2;
            p.Line(Ground, 0.21, (x, y), (x + 0.38 + j % 4 * 0.19, y - 0.09));
        }
    }

    internal void Panianky(int motif)
    {
        var p = _p;
        switch (motif)
        {
            case 2:
                Lady(p);
                break;
            case 3:
                Horse(p);
                break;
            case 5:
                Rooster(p);
                break;
            case 0:
            case 4:
                p.Dot(Main, 0, 0, 10.48);
                p.Ring(Light, 9.45, 0.79);
                for (var i = 0; i < (motif == 0 ? 5 : 6); i++)
                    p.At(0, 0, 1, i * 360d / (motif == 0 ? 5 : 6)).Spiral(Light, 0.89 + 0.28 * _round, 0, -5.72, 2.87, _busy ? 1.24 : 0.86, 90);
                p.Dot(Trim, 0, 0, 2.22);
                break;
            default:
                Star(p, Main, 8, 11.38, 7.29);
                Star(p, Light, 8, 9.83, 6.42);
                Star(p, Main, 8, 7.88, 5.51);
                p.Ring(Light, 3.4, 0.97);
                p.Dot(Trim, 0, 0, 2.12);
                break;
        }
        if (_natural && motif is 0 or 1 or 4)
            for (var i = 0; i < 8; i += _busy ? 1 : 2) p.Dot(Second, Pen.Polar(4.5, 45 * i), 0.38);
    }

    private void Lady(Pen p)
    {
        p.Dot(Main, 0, -7.68, 3.16);
        p.Polygon(Main, (-1.6, -6.2), (1.6, -6.2), (2.2, -4.7), (5.4, -4.3), (8, 0), (6, 2.5),
            (3.3, 0.3), (9.8, 10.6), (-9.8, 10.6), (-3.3, 0.3), (-6, 2.5), (-8, 0), (-5.4, -4.3), (-2.2, -4.7));
        p.At(0, -7.68).Ring(Light, 2.28, 0.79);
        p.Dot(Trim, 0, -10.65, 0.74);
        p.Curve(Light, 0.68, (-2.31, -8.5), (-1.5, -6.6), (0.5, -8.5), (1.55, -9.41));
        if (_natural) p.Curve(Trim, 0.46, (-4, 8.35), (-2, 7.53), (2, 7.53), (4, 8.35));
        p.Line(Light, 0.84, (-2.7, -0.36), (2.7, -0.36));
        p.Line(Light, 0.81, (-7.28, 9.17), (7.28, 9.17));
        foreach (var sign in new[] { -1, 1 })
        {
            var half = p.At(0, 0, 1, 0, sign);
            half.Line(Light, 0.85, (0, -2.14), (3.75, -3.35), (6.13, -0.16));
            half.Line(Light, 0.76, (2.75, 1.03), (6.92, 8.23));
            half.Spiral(Light, 0.86, 2.14, 5.69, 1.86, 1.17, 93);
            if (_busy) half.Dot(Trim, 4.76, 7.77, 0.57);
            if (_fine) half.Dot(Light, 5.46, 0.44, 0.37);
        }
        p.Rhombus(Second, 1.12, 0, 2.34);
        p.Dot(Trim, 0, -2.74, 0.73);
    }

    private void Horse(Pen p)
    {
        p.Curve(Main, 2.68, (-5, 0), (-10, -5), (-8.14, 3.66), (-10.52, 4.79));
        p.Polygon(Main, (-7, -1), (-5, -2.26), (0, -1.69), (2.56, -8), (4.33, -8.6), (5, -11), (6.4, -8.48),
            (10.86, -5.21), (10.02, -2.93), (6.1, -3.52), (5.8, 1.93), (4.19, 3.57), (5.67, 9.59), (2.61, 9.59),
            (1, 4.12), (-2.26, 3.61), (-4.77, 9.59), (-7.76, 9.59), (-5.87, 3.09), (-7.24, 1.33));
        p.Curve(Light, 0.88, (-10.33, 4.51), (-8, 2.66), (-10, -4), (-5, 0));
        p.Line(Light, 0.96, (1.27, -1.37), (3.33, -6.84), (5, -7.45), (9.58, -4.77));
        p.Dot(Light, 6.04, -6, 0.84);
        p.Dot(Second, 6.04, -6, 0.54);
        p.Line(Light, 0.87, (-5.9, 8.38), (-3.7, 2.81));
        p.Line(Light, 0.87, (3.99, 8.38), (2.74, 3.45));
        p.Spiral(Light, 0.92, 2.64, 0.42, 2.46, 1.22, -88);
        p.Curve(Light, 0.95, (-4.82, -1.39), (-5, 2.95), (-1, 3.8), (-0.49, -1.03));
        p.Dot(Trim, -2.76, 0, 0.97);
        if (_natural)
        {
            for (var i = 0; i < 3; i++) p.Dot(Light, 1.25 + i * 0.67, -3.3 - i * 1.52, 0.36);
            p.Line(Second, 0.51, (8.14, -4.29), (9.14, -5.61));
            p.Line(Trim, 0.67, (-5.3, -2), (-0.74, -1.62));
        }
    }

    private void Rooster(Pen p)
    {
        for (var i = 0; i < 3; i++)
        {
            var q = p.At(-2.6, 3, 1, -17 * i);
            q.Curve(Main, 2.6, (0, 0), (-1, -6), (-3.51, -12), (-7, -7.82));
            q.Curve(Light, 0.68, (0, 0), (-1, -6), (-3.51, -12), (-7, -7.82));
        }
        p.Dot(Main, 0.9, 1.33, 5.74);
        p.Polygon(Main, (0, 1.17), (2.92, -6.57), (7, -5.14), (6.5, 2));
        p.Dot(Main, 5.49, -5.59, 2.95);
        for (var i = -1; i <= 1; i++) p.Dot(Main, 4.71 + 1.84 * i, -8.56 + 0.72 * i * i, 1.41);
        p.Polygon(Trim, (7.75, -6.26), (11.3, -4.77), (7.64, -3.91));
        p.Dot(Light, 6.06, -6.04, 1.1);
        p.Dot(Second, 6.06, -6.04, 0.56);
        p.Spiral(Light, 1, 0.71, 1.69, 3.61, 1.38, -142);
        p.Line(Main, 1.14, (-0.2, 6), (-1.5, 9.32), (0.96, 9.32));
        p.Line(Main, 1.14, (2.14, 5.06), (3.14, 9.32), (5.41, 9.32));
        if (_natural) p.Curve(Light, 0.74, (3, -3), (5, -2), (6, -2), (6, 0));
    }
}
