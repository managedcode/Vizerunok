namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Stamp
{
    internal void Rizba(int motif)
    {
        var p = _p;
        if (_natural)
        {
            for (var y = -10; y <= 10; y += _busy ? 4 : 7)
            {
                p.Curve(Second, 0.12, (-12, y), (-5, y + 0.9), (5, y - 1.6), (12, y));
                p.Curve(Light, 0.11, (-12, y + 0.3), (-5, y + 1.2), (5, y - 1.3), (12, y + 0.3));
            }
        }
        if (motif is 1 or 2)
        {
            p.Ring(Main, 9.3, 1);
            p.Dot(Ground, 0, 0, 8.6);
            var petals = motif == 1 ? 6 : 8;
            for (var i = 0; i < petals; i++)
            {
                var blade = p.At(0, 0, 1, 360d * i / petals);
                var w = 12d / petals;
                blade.Polygon(Main, (0, 0), (-w, -4.2), (0, -8.6), (w, -4.2));
                blade.Polygon(Light, (0, -0.3), (0, -8.2), (w - 0.18, -4.2));
                if (_fine) blade.Line(Second, 0.27, (0, 0), (0, -8.1));
            }
            p.Dot(Main, 0, 0, 1.35);
            p.Dot(Light, 0, 0, 0.68);
            for (var i = 0; i < 4; i++)
            {
                var edge = p.At(0, 0, 1, i * 90);
                for (var j = -1; j <= 1; j++)
                {
                    var x = 3.8 * j;
                    Tooth(edge.At(x, -11.8, 0.61, 180));
                }
                Drill(edge.At(8.7, 8.7), 2.27);
            }
            return;
        }
        for (var i = -1; i <= 1; i++)
        {
            var strip = p.At(0, 0, 1, motif == 3 ? 90 : 0).At(0, i * 7.7);
            strip.Line(Main, 0.58, (-12, -3.56), (12, -3.56));
            strip.Line(Light, 0.36, (-12, -3.08), (12, -3.08));
            for (var j = -1; j <= 1; j++)
            {
                var cell = strip.At(8 * j, 0);
                if (motif == 3 && i != 0 || motif == 4 && i == 0)
                {
                    for (var k = -1; k <= 1; k++)
                        cell.Line(Main, 1.09, (2.65 * k, -2.6), (2.65 * k, 3.3));
                }
                else if (motif is 3 or 4)
                {
                    cell.Rhombus(Main, 3.58);
                    Drill(cell, 2.1);
                }
                else
                {
                    Tooth(cell.At(0, 2.9, 1.12));
                    if (motif == 5) Drill(cell.At(0, 0), 1.1);
                }
            }
        }
    }

    private void Tooth(Pen p)
    {
        p.Polygon(Main, (-3, 0), (0, -5), (3, 0));
        p.Polygon(Second, (0, -5), (3, 0), (0, -0.94));
        p.Polygon(Light, (-3, 0), (0, -1.27), (3, 0));
        var cuts = _fine ? 5 : _busy ? 3 : 2;
        for (var i = 1; i <= cuts; i++)
        {
            var x = 2.15 * i / cuts;
            p.Line(Light, _fine ? 0.18 : 0.24, (-x, -1.45 + x * 0.42), (-0.02, -1.45 - x * 1.24));
        }
    }

    private static void Drill(Pen p, double r)
    {
        p.Dot(Main, 0, 0, r);
        p.Dot(Light, 0, 0, r * 0.74);
        p.Dot(Main, 0, 0, r * 0.46);
    }

    internal void Mosiazh(int motif)
    {
        var p = _p;
        var count = motif is 0 or 5 ? 12 : 8;
        if (motif is 3 or 4)
        {
            Box(p, Main, 11.1);
            Box(p, Ground, 10.4);
            p.Rhombus(Second, 10);
            p.Rhombus(Ground, 8.6);
            for (var j = 0; j < 4; j++)
            {
                var corner = p.At(0, 0, 1, j * 90);
                Rake(corner.At(7.4, -7.4, 0.8, 45));
                Rivet(corner.At(6.7, 0), 1.15);
            }
            if (motif == 3) Rake(p.At(0, 0, 1.55));
            else Rivet(p, 3.9);
            return;
        }

        p.Dot(Main, 0, 0, 11.3);
        p.Dot(Ground, 0, 0, 10.5);
        if (_natural)
        {
            p.Ring(Light, 11.25, 0.26);
            p.Ring(Second, 10.34, 0.35);
        }
        for (var i = 0; i < count * 2; i++)
        {
            var rim = p.At(0, 0, 1, i * 180d / count);
            if (motif is 0 or 5)
            {
                rim.Line(Main, 0.66, Pen.Polar(9.8, -90d / count), (0, -8), Pen.Polar(9.8, 90d / count));
                if (_fine) rim.Dot(Light, 0, -9.6, 0.28);
            }
            else Rivet(rim.At(0, -8.88), 0.97);
        }
        p.Ring(Main, 7.36, 0.54);
        if (_natural) p.Ring(Second, 6.97, 0.28);
        for (var i = 0; i < count; i++)
        {
            var ray = p.At(0, 0, 1, i * 360d / count);
            if (motif == 5) Rake(ray.At(0, -5.24, 0.52, 180));
            else if (motif == 1)
            {
                ray.Polygon(Main, (-1, -2), (0, -7.07), (1, -2));
                ray.At(0, 0, 1, 22.5).Line(Second, 0.59, (0, -3.3), (0, -6.33));
            }
            else ray.Polygon(Main, (-1.13, -2.35), (0, -7.14), (1.13, -2.35));
            if (_fine && motif != 5) ray.Line(Light, 0.28, (0, -2.94), (0, -5.77));
        }
        Rivet(p, 2.72);
    }

    private void Rivet(Pen p, double r)
    {
        p.Dot(Main, 0, 0, r);
        p.Dot(Ground, 0, 0, r * 0.73);
        p.Dot(Trim, 0, 0, r * 0.42);
        if (_natural) p.Dot(Light, -r * 0.16, -r * 0.16, r * 0.17);
    }

    private static void Rake(Pen p)
    {
        p.Line(Main, 0.64, (-2.2, -0.9), (2.2, -0.9));
        p.Line(Main, 0.75, (0, -0.9), (0, 2.7));
        for (var j = -1; j <= 1; j++) p.Line(Trim, 0.64, (2 * j, -2.45), (2 * j, -0.9));
    }

    internal void Kobolchyn(int motif)
    {
        var p = _p;
        if (motif is 1 or 4)
        {
            for (var i = 0; i < 4; i++)
            {
                var axis = p.At(0, 0, 1, 90 * i);
                var gap = axis.At(0, 6.95);
                gap.Ring(Main, 2.02, 0.84 + 0.22 * _round);
                if (_natural) gap.Ring(Second, 1.28, 0.32);
                if (_busy) Zig(axis.At(0, -11));
            }
            foreach (var angle in new[] { 45, -45 })
            {
                var axis = p.At(0, 0, 1, angle);
                for (var row = 0; row < 4; row++)
                {
                    var x = (row - 1.5) * 1.13;
                    for (var j = -9; j <= 9; j++)
                    {
                        if (angle < 0 && Math.Abs(j) < 2) continue;
                        Mark(axis.At(x, j * 1.62), row is 1 or 2 ? Main : Second);
                    }
                }
            }
            if (motif == 1) p.Ring(Main, 3, 0.78);
        }
        else if (motif is 0 or 3)
        {
            var turns = motif == 0 ? 2 : 3;
            // Equal increments of squared radius keep the impressions evenly
            // spaced as the wheel travels farther on each successive turn.
            const double Inner = 1.3, Outer = 9.25;
            var count = (_natural ? 22 : 17) * turns;
            for (var i = 0; i <= count; i++)
            {
                var radius = Math.Sqrt(Inner * Inner + (Outer * Outer - Inner * Inner) * i / count);
                var angle = (radius - Inner) / (Outer - Inner) * 360 * turns;
                var (x, y) = Pen.Polar(radius, angle);
                Mark(p.At(x, y, _natural ? 1.04 : 1.43, angle), Main);
            }
            p.Ring(Second, 10.8, 0.91);
            if (_natural) p.Ring(Light, 11.45, 0.23);
        }
        else
        {
            for (var j = -1; j <= 1; j++)
            {
                var strip = p.At(0, 0, 1, motif == 2 ? 0 : 90).At(0, j * 7.9);
                Zig(strip.At(0, 0, 1.83));
                for (var i = -7; i <= 7; i++)
                {
                    Mark(strip.At(i * 1.6, -2.81), Second);
                    if (_busy) Mark(strip.At(i * 1.6, 2.81), Main);
                }
            }
        }
    }

    private void Mark(Pen p, string ink)
    {
        var h = 0.56 - 0.18 * _round;
        p.Curve(ink, 0.68 + 0.2 * _round, (0, -h / 2), (0, 0), (0, 0), (0, h / 2));
        if (_fine) p.Dot(Light, -0.11, -0.18, 0.13);
    }

    private void Zig(Pen p)
    {
        for (var i = -3; i < 3; i++)
            p.Line(Main, _natural ? 0.35 : 0.56, (i * 2, -0.78), (i * 2 + 1, 0.78), (i * 2 + 2, -0.78));
    }
}
