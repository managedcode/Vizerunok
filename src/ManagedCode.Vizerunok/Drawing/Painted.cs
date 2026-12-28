namespace ManagedCode.Vizerunok.Drawing;

internal static partial class Painted
{
    private static void Berries(Pen pen, string color, string light, double x, double y, double size)
    {
        foreach (var (bx, by) in new (double, double)[] { (0, 0), (1.9, 0.5), (-1.7, 0.9), (0.3, 2), (0.9, -1.8), (-1.2, -1.3) })
        {
            pen.Dot(color, x + bx * size, y + by * size, size);
        }
        foreach (var (bx, by) in new (double, double)[] { (0, 0), (1.9, 0.5), (0.3, 2) })
        {
            pen.Dot(light, x + (bx - 0.25) * size, y + (by - 0.25) * size, size * 0.3);
        }
    }

    private static void CombBranch(Pen pen, string leaf, string vein, double length, int pairs, double width)
    {
        pen.Curve(vein, 0.5, (0, 0), (length * 0.3, -3.2), (length * 0.7, 2.6), (length, -0.6));
        for (var index = 0; index < pairs; index++)
        {
            var t = (index + 0.5) / pairs;
            var (x, y) = (length * t, -3.2 * 3 * t * (1 - t) * (1 - t) + 2.6 * 3 * t * t * (1 - t) - 0.6 * t * t * t);
            var reach = 5.6 * (1 - 0.45 * t);
            pen.Petal(leaf, 38, 0, reach, width, true, x, y);
            pen.Petal(leaf, 142, 0, reach, width, true, x, y);
        }
    }

    private static void PetrykivkaSide(Pen pen, Paint c, Seed v)
    {
        CombBranch(pen, c.Line, c.Line, 21, v.Between(5, 6), 1.35);
        if (v.Next(2) != 0)
        {
            v.Say("clusters of kalyna (guelder rose) berries", "грона калини");
            Berries(pen, c.Main, c.Accent, 14.5, -7, 1.2);
            Berries(pen, c.Main, c.Accent, 9, 7.4, 1);
        }
        else
        {
            foreach (var (x, y, turn) in new (int, double, int)[] { (15, -7, 25), (9, 7.4, 150) })
            {
                foreach (var angle in new[] { -34, 0, 34 })
                {
                    pen.Petal(c.Main, turn + angle, 0, 4.6, 1.3, false, x, y);
                }
                pen.Dot(c.Accent, x, y, 1);
            }
        }
        foreach (var (x, y) in new (double, double)[] { (3.4, -8), (18.4, 7), (21.6, -7.6) })
        {
            pen.Dot(c.Second, x, y, 0.7);
        }
    }

    private static void SamchykivkaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1);
        if (kind == 2)
        {
            for (var index = -6; index < 7; index++)
            {
                pen.Petal(c.Line, index * 19, 4, 14.6 - Math.Abs(index) * 0.35, 1.5, true, 0, 3);
            }
            pen.Petal(c.Line, 0, -6.4, 13.4, 9.4, false, 0, 3);
            pen.Petal(c.Main, 0, -5.2, 12.2, 7.8, false, 0, 3);
            foreach (var angle in new[] { -30, 30, 0 })
            {
                pen.Petal(c.Accent, angle, -1, 10.4 - Math.Abs(angle) * 0.08, 2.2, false, 0, 4);
                pen.Petal(c.Second, angle, 1, 8.4 - Math.Abs(angle) * 0.08, 1, false, 0, 4);
            }
            for (var x = -2; x < 3; x++)
            {
                pen.Dot(c.Accent, x * 1.7, 6.6 - Math.Abs(x) * 0.5, 0.6);
            }
            return;
        }
        var (petals, thorns) = (v.Between(5, 9), v.Pick(20, 26, 32));
        for (var index = 0; index < thorns; index++)
        {
            pen.Petal(c.Line, index * 360d / thorns, 5, 11.6, 42d / thorns, true);
        }
        pen.Dot(c.Line, 0, 0, 8.8);
        var width = 27d / petals;
        if (kind != 0)
        {
            for (var index = 0; index < petals * 2; index++)
            {
                pen.Petal(index % 2 != 0 ? c.Accent : c.Main, index * 180d / petals, 2.4, 9.3, width * 0.55, index % 2 != 0);
            }
            pen.Dot(c.Line, 0, 0, 4.6);
            pen.Dot(c.Second, 0, 0, 3.9);
            for (var index = 0; index < 7; index++)
            {
                var a = (index * 60) * Math.PI / 180;
                pen.Dot(c.Accent, 2.3 * Math.Cos(a) * (index < 6 ? 1 : 0), 2.3 * Math.Sin(a) * (index < 6 ? 1 : 0), 0.6);
            }
            return;
        }
        foreach (var (color, end, share) in new (string, double, double)[] { (c.Main, 9.2, 1), (c.Accent, 7.6, 0.62), (c.Second, 5.6, 0.3) })
        {
            for (var index = 0; index < petals; index++)
            {
                pen.Petal(color, index * 360d / petals, 1.6, end, width * share);
            }
        }
        pen.Dot(c.Line, 0, 0, 2.6);
        pen.Dot(c.Accent, 0, 0, 1.6);
    }

    private static void SamchykivkaSide(Pen pen, Paint c, Seed v)
    {
        pen.Curve(c.Line, 0.9, (0, 0), (6, -6), (12, 6), (19, -1));
        var items = new (int, double, int)[] { (4, -1.6, 10), (6, -0.4, 170), (11, 1.4, 20), (13, 1.2, 160) };
        for (var index = 0; index < items.Length; index++)
        {
            var (x, y, angle) = items[index];
            foreach (var step in new[] { -1, 0, 1 })
            {
                pen.Petal(c.Line, angle + step * 26, 0, 6.6, 1.5, true, x, y);
            }
            pen.Petal(index % 2 != 0 ? c.Main : c.Accent, angle, 1.2, 5, 0.8, true, x, y);
        }
        foreach (var angle in new[] { 45, 90, 135 })
        {
            pen.Petal(c.Main, angle, 0, 4.4, 1.6, false, 18, -1);
        }
        pen.Dot(c.Accent, 18.4, -1, 1.1);
    }

    private static void KosivRosette(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(1, 2, 0);
        if (kind == 2)
        {
            pen.Curve(c.Line, 0.9, (0, 11), (0, 6), (0, 4), (0, 0));
            foreach (var flip in new[] { -1, 1 })
            {
                var half = pen.At(0, 0, 1, 0, flip);
                half.Leaf(c.Line, c.Second, 62, 0, 11.4, 3.4, 0, 9);
                half.Leaf(c.Line, c.Main, 34, 0, 13, 3.6, 0, 3);
                half.Leaf(c.Line, c.Accent, 98, 1, 8.4, 2.2, 0, 2);
            }
            pen.Leaf(c.Line, c.Second, 0, 0, 13.4, 3.8, 0, 3);
            foreach (var step in new[] { 3, 5, 7 })
            {
                pen.Curve(c.Line, 0.4, (-1.2, 3 - step), (0, 2 - step), (0, 2 - step), (1.2, 3 - step));
            }
            return;
        }
        var arms = v.Pick(6, 8, 10);
        pen.Dot(c.Line, 0, 0, 11);
        pen.Dot(c.Ground, 0, 0, 10.3);
        if (kind != 0)
        {
            for (var index = 0; index < arms * 2; index++)
            {
                pen.Leaf(c.Line, index % 2 != 0 ? c.Second : c.Main, index * 180d / arms, 3, 10.4, 17d / arms);
            }
            pen.Dot(c.Line, 0, 0, 4.4);
            pen.Dot(c.Accent, 0, 0, 3.7);
            for (var index = 0; index < arms / 2; index++)
            {
                pen.Petal(c.Line, index * 720d / arms, 0.5, 3.2, 0.8, true);
            }
            return;
        }
        var (count, rim) = (arms * v.Pick(2, 3), v.Next(2));
        for (var index = 0; index < count; index++)
        {
            var color = index % 2 != 0 ? c.Second : c.Main;
            if (rim != 0)
            {
                pen.Petal(color, index * 360d / count, 10.2, 7.4, 48d / count, true);
            }
            else
            {
                var a = (index * 360d / count) * Math.PI / 180;
                pen.Dot(color, 8.8 * Math.Cos(a), 8.8 * Math.Sin(a), Math.Min(1.2, 22d / count));
            }
        }
        pen.Dot(c.Line, 0, 0, 7.4);
        pen.Dot(c.Accent, 0, 0, 6.8);
        var inner = v.Next(2) != 0 ? c.Second : c.Main;
        for (var index = 0; index < arms; index++)
        {
            pen.Leaf(c.Line, inner, index * 360d / arms, 0.6, 6.6, 12d / arms);
        }
        pen.Dot(c.Line, 0, 0, 1.7);
        pen.Dot(c.Ground, 0, 0, 1);
    }

    private static void KosivSide(Pen pen, Paint c, Seed v)
    {
        pen.Curve(c.Line, 0.7, (0, 0), (5, -7), (12, 7), (20, 0));
        foreach (var (x, y, angle) in new (double, double, int)[] { (4.6, -2.4, 0), (6.6, -1.2, 180), (13, 2, 0), (15, 1.8, 180) })
        {
            pen.Petal(c.Line, angle, 0, 7.6, 2.7, true, x, y);
            pen.Petal(angle != 0 ? c.Main : c.Second, angle, 0.8, 6.4, 1.8, true, x, y);
            var sign = angle == 0 ? -1 : 1;
            foreach (var step in new[] { 2.2, 3.6, 5 })
            {
                pen.Curve(c.Line, 0.35, (x - 1, y + sign * step), (x, y + sign * (step + 0.7)), (x, y + sign * (step + 0.7)), (x + 1, y + sign * step));
            }
        }
        foreach (var (x, y) in new (double, double)[] { (10, -7), (10, 8), (20.4, -5.4) })
        {
            pen.Dot(c.Line, x, y, 1.5);
            pen.Dot(c.Accent, x, y, 0.9);
        }
    }

    private static void OpishniaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(1, 0, 2, 0);
        if (kind == 0)
        {
            var shift = v.Next(3);
            var items = v.Pick<int[]>([4, 4, 3, 2, 1], [3, 4, 3, 2, 1], [4, 3, 4, 3, 2]);
            for (var row = 0; row < items.Length; row++)
            {
                var size = items[row];
                for (var index = 0; index < size; index++)
                {
                    var (x, y) = ((index - (size - 1) / 2d) * 3.9, -2.8 + row * 3.2);
                    pen.Dot(c.Line, x, y, 2.05);
                    pen.Dot((row * shift + index) % 2 != 0 ? c.Main : c.Second, x, y, 1.6);
                    pen.Dot(c.Ground, x - 0.5, y - 0.5, 0.45);
                }
            }
            foreach (var flip in new[] { -1, 1 })
            {
                foreach (var angle in new[] { 38, 68, 98 })
                {
                    pen.At(0, -4.6, 1, 0, flip).Leaf(c.Line, c.Accent, angle, 0, 10.4, 2.3);
                }
            }
            return;
        }
        if (kind == 1)
        {
            var petals = v.Between(6, 9);
            for (var index = 0; index < petals; index++)
            {
                pen.Leaf(c.Line, index % 2 != 0 || petals % 2 != 0 ? c.Main : c.Second, index * 360d / petals, 3, 11, 24d / petals, 0, 0, false);
                pen.Dot(c.Accent, Pen.Polar(9.8, (index + 0.5) * 360 / petals), 0.8);
            }
            pen.Dot(c.Line, 0, 0, 4.4);
            pen.Dot(c.Accent, 0, 0, 3.7);
            pen.Spiral(c.Line, 0.8, 0, 0, 2.6, 1.75);
            return;
        }
        var (commas, mirror) = (v.Pick(6, 8), v.Pick(-1, 1));
        for (var index = 0; index < commas; index++)
        {
            var arm = pen.At(0, 0, 1, index * 360d / commas, index % 2 == 0 ? mirror : -mirror);
            arm.Curve(c.Line, 2.9, (0, -3.6), (3.6, -5), (4.6, -8.2), (1.6, -9.4));
            arm.Curve(index % 2 != 0 && commas % 2 == 0 ? c.Main : c.Second, 1.9, (0, -3.6), (3.6, -5), (4.6, -8.2), (1.6, -9.4));
        }
        pen.Dot(c.Line, 0, 0, 3.8);
        pen.Dot(c.Accent, 0, 0, 3);
        pen.Dot(c.Line, 0, 0, 1.2);
    }

    private static void OpishniaSide(Pen pen, Paint c, Seed v)
    {
        pen.Spiral(c.Line, 1.1, 6, 1, 5.4, 1.75, 180);
        pen.Curve(c.Line, 1.1, (0.6, 1), (0.6, 12), (14, 8), (19, -4));
        pen.Spiral(c.Line, 1.1, 16, -4.6, 3.6, 1.5, 10, -1);
        foreach (var (x, y, angle) in new (double, double, int)[] { (10.5, 7.4, 190), (13.6, 5.4, 150), (13.4, 2.4, 10), (3, 8.4, 230) })
        {
            pen.Petal(c.Main, angle, 0, 5, 1.6, false, x, y);
            pen.Petal(c.Accent, angle, 1, 3.8, 0.7, false, x, y);
        }
        foreach (var (x, y) in new (double, double)[] { (8.6, -8), (11.6, -6.6), (5.4, -8.2) })
        {
            pen.Dot(c.Second, x, y, 0.9);
        }
    }

    private static void BubnivkaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1);
        if (kind == 2)
        {
            foreach (var flip in new[] { -1, 1 })
            {
                var half = pen.At(0, 0, 1, 0, flip);
                half.Leaf(c.Line, c.Accent, 104, 0, 10.4, 2.6, 0, 6, false);
                half.Leaf(c.Line, c.Main, 58, 0, 13.4, 4, 0, 6, false);
                half.Leaf(c.Line, c.Second, 28, 0, 15.4, 4, 0, 6, false);
            }
            pen.Leaf(c.Line, c.Main, 0, 0, 16.4, 4.2, 0, 6, false);
            foreach (var angle in new[] { -58, -28, 0, 28, 58 })
            {
                pen.Petal(c.Line, angle, 4, 9.4, 0.7, true, 0, 6);
            }
            pen.Dot(c.Line, 0, 7, 2.6);
            pen.Dot(c.Accent, 0, 7, 1.7);
            return;
        }
        var fans = v.Between(5, 8);
        var size = 25d / fans;
        foreach (var (color, radius, reach) in new (string, double, double)[] { (c.Line, size, 10.9 - size), (c.Main, size * 0.85, 10.8 - size), (c.Ground, size * 0.6, 10.3 - size), (c.Second, size * 0.42, 10.2 - size) })
        {
            for (var index = 0; index < fans; index++)
            {
                var a = (index * 360d / fans - 90) * Math.PI / 180;
                pen.Dot(color, reach * Math.Cos(a), reach * Math.Sin(a), radius);
            }
        }
        pen.Dot(c.Line, 0, 0, 5.4);
        pen.Dot(c.Accent, 0, 0, 4.6);
        if (kind != 0)
        {
            for (var index = 0; index < fans; index++)
            {
                var a = ((index + 0.5) * 360 / fans - 90) * Math.PI / 180;
                pen.Dot(c.Line, 3.1 * Math.Cos(a), 3.1 * Math.Sin(a), 0.8);
            }
            pen.Spiral(c.Main, 0.8, 0, 0, 1.9, 1.5);
            return;
        }
        for (var index = 0; index < fans * 2; index++)
        {
            pen.Petal(c.Line, index * 180d / fans, 1.4, 4.4, 0.7, true);
        }
        pen.Dot(c.Main, 0, 0, 1.5);
    }

    private static void BubnivkaSide(Pen pen, Paint c, Seed v)
    {
        pen.Curve(c.Line, 0.9, (0, 3), (6, 8), (10, -6), (18, 0));
        foreach (var (angle, color) in new[] { (-50, c.Main), (50, c.Main), (0, c.Second) })
        {
            pen.Petal(c.Line, angle + 60, 0, 9.4, 3.2, false, 11.4, 1.6);
            pen.Petal(color, angle + 60, 0.8, 8.2, 2.1, false, 11.4, 1.6);
        }
        foreach (var (x, y, angle) in new (double, double, int)[] { (4, 5, -10), (6.4, 4.4, 200) })
        {
            pen.Petal(c.Line, angle, 0, 7.6, 1.9, true, x, y);
            pen.Petal(c.Accent, angle, 1, 5.8, 0.9, true, x, y);
        }
    }

    private static void YavorivMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1);
        if (kind == 2)
        {
            var rays = v.Pick(8, 10, 12);
            for (var index = 0; index < rays; index++)
            {
                pen.Petal(c.Line, (index + 0.5) * 360 / rays, 3, 11.2, 13d / rays);
            }
            for (var index = 0; index < rays; index++)
            {
                pen.Petal(index % 2 != 0 ? c.Second : c.Main, index * 360d / rays, 1, 11, 18d / rays, true);
            }
            pen.Dot(c.Line, 0, 0, 3);
            pen.Dot(c.Ground, 0, 0, 2.2);
            pen.Dot(c.Main, 0, 0, 1);
            return;
        }
        var leaves = v.Pick(10, 12, 14, 16);
        var lean = v.Pick(0, 24);
        for (var index = 0; index < leaves; index++)
        {
            var a = (index * 360d / leaves - 90) * Math.PI / 180;
            pen.Petal(index % 2 != 0 ? c.Main : c.Line, index * 360d / leaves + (index % 2 == 0 ? lean : -lean), 0, 5.2, 20d / leaves, false, 6 * Math.Cos(a), 6 * Math.Sin(a));
        }
        pen.Dot(c.Line, 0, 0, 6.6);
        for (var index = 0; index < 16; index++)
        {
            var a = (index * 22.5) * Math.PI / 180;
            pen.Dot(c.Ground, 5.7 * Math.Cos(a), 5.7 * Math.Sin(a), 0.5);
        }
        pen.Dot(c.Ground, 0, 0, 4.9);
        var points = v.Pick(5, 6, 8);
        for (var index = 0; index < points; index++)
        {
            pen.Petal(index % 2 != 0 && points != 5 ? c.Second : c.Main, index * 360d / points, 0, 4.8, 8d / points, kind == 0);
        }
        pen.Dot(c.Line, 0, 0, 1);
    }

    private static void YavorivSide(Pen pen, Paint c, Seed v)
    {
        pen.Curve(c.Line, 0.6, (0, 0), (7, 0), (14, 0), (20, 0));
        for (var index = 0; index < 6; index++)
        {
            var x = 2 + index * 3;
            foreach (var (angle, color) in index % 2 != 0 ? new[] { (32, c.Main), (148, c.Line) } : new[] { (32, c.Line), (148, c.Main) })
            {
                pen.Petal(color, angle, 0.4, 7.4 - index * 0.6, 1.4, false, x, 0);
            }
        }
        pen.Petal(c.Second, 90, 0, 4, 1.4, false, 19, 0);
        foreach (var x in new[] { 4, 11, 18 })
        {
            pen.Dot(c.Second, x + 1, -8.6, 0.8);
            pen.Dot(c.Second, x + 1, 8.6, 0.8);
        }
    }

    private static void TrypilliaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1, 2);
        if (kind == 0)
        {
            var (turns, start, winding) = (v.Pick(1.75, 2.25, 2.75), v.Pick(0, 90, 180, 270), v.Pick(-1, 1));
            pen.Spiral(c.Main, 2.1, 0, 0, 9.8, turns, start, winding);
            pen.Dot(c.Accent, 0, 0, 1);
            return;
        }
        if (kind == 1)
        {
            var teeth = v.Pick(8, 10, 12);
            for (var index = 0; index < teeth; index++)
            {
                pen.Petal(c.Main, index * 360d / teeth, 6.4, 11.4, 22d / teeth, true);
            }
            pen.Ring(c.Main, 6, 1.4);
            pen.Ring(c.Second, 3.9, 0.7);
            pen.Dot(c.Accent, 0, 0, 2.2);
            return;
        }
        var (pair, direction) = (pen.At(0, 0, 1, v.Pick(0, 45, 90, 135), v.Pick(-1, 1)), v.Next(2));
        foreach (var side in new[] { -1, 1 })
        {
            var half = pair.At(0, 0, 1, 0, side);
            half.Spiral(c.Main, 1.9, 5.1, 0, 5, 1.75, 180);

            foreach (var angle in direction != 0 ? new[] { 45, 135 } : new[] { 30, 0, 150 })
            {
                half.Petal(c.Second, angle, 6.4, 11.4, 1.2, true);
            }
        }
    }

    private static void TrypilliaSide(Pen pen, Paint c, Seed v)
    {
        pen.Spiral(c.Main, 1.7, 7, 2, 5.4, 1.75, 200);
        pen.Curve(c.Main, 1.7, (2, 0.3), (3, -9), (11, -10), (14, -4));
        pen.Spiral(c.Main, 1.7, 17, -1, 3.8, 1.5, 200, -1);
        for (var step = 0; step < 3; step++)
        {
            pen.Curve(c.Second, 0.5, (8, 10.4 - step * 1.4), (12, 9.6 - step * 1.4), (16, 8.6 - step * 1.4), (21, 10.4 - step * 1.4));
        }
        pen.Dot(c.Accent, 7, 2, 0.9);
    }

    private static void SorokoklynMain(Pen pen, Paint c, Seed v)
    {
        var sides = v.Pick(6, 8);
        var radii = new[] { 11.4, 7.2, 3.4 };
        var colors = new[] { c.Main, c.Second, c.Accent, c.Line };
        var offset = v.Next(4);
        (double, double) point(double r, double angle) => Pen.Polar(r, angle * 360 / sides);
        for (var index = 0; index < sides; index++)
        {
            var (outer, nxt, middle) = (point(radii[0], index), point(radii[0], index + 1), point(radii[1], index + 0.5));
            pen.Polygon(colors[offset % 4], outer, nxt, middle);
            pen.Polygon(colors[(offset + 1 + index % 2) % 4], outer, middle, point(radii[1] * 0.62, index));
            pen.Polygon(colors[(offset + 2 - index % 2) % 4], nxt, middle, point(radii[1] * 0.62, index + 1));
            pen.Polygon(colors[(offset + 3) % 4], middle, point(radii[1] * 0.62, index), point(radii[1] * 0.62, index + 1));
        }
        pen.Dot(c.Ground, 0, 0, radii[2]);
        for (var index = 0; index < sides; index++)
        {
            pen.Polygon(index % 2 != 0 ? c.Line : c.Main, (0, 0), point(radii[2], index), point(radii[2], index + 1));
        }
    }

    private static void SorokoklynSide(Pen pen, Paint c, Seed v)
    {
        var colors = new[] { c.Main, c.Second, c.Accent, c.Line };
        var offset = v.Next(4);
        for (var column = 0; column < 3; column++)
        {
            var x = 1 + column * 7;
            var items = new (double, double)[] { (-10.6, -3.6), (-3.6, 3.6), (3.6, 10.6) };
            for (var row = 0; row < items.Length; row++)
            {
                var (top, bottom) = items[row];
                var middle = (top + bottom) / 2;
                pen.Polygon(colors[(offset + column + row) % 4], (x, top), (x + 7, top), (x + 3.5, middle));
                pen.Polygon(colors[(offset + column + row + 1) % 4], (x, bottom), (x + 7, bottom), (x + 3.5, middle));
            }
        }
    }

    private static void RuzhaMain(Pen pen, Paint c, Seed v)
    {
        var (rays, rim, heart) = (v.Pick(8, 8, 6, 10), v.Next(3), v.Next(3));
        if (v.Figure == PatternFigure.Round) rim = 0;
        if (v.Figure == PatternFigure.Triangular && rim == 0) rim = 1;
        static (double, double) point(double r, double angle) => Pen.Polar(r, angle);
        var step = 360d / rays;
        if (rim == 0)
        {
            pen.Ring(c.Accent, 10.6, 0.8);
        }
        else
        {
            for (var index = 0; index < rays; index++)
            {
                pen.Dot(c.Accent, point(rim == 1 ? 10 : 9.4, (index + 0.5) * step), 1);
            }
        }
        var (length, waist) = (rim == 0 ? 10 : 11.2, v.Pick(4, 5));
        for (var index = 0; index < rays; index++)
        {
            var angle = index * step;
            pen.Polygon(c.Main, (0, 0), point(length, angle), point(waist, angle + (double)step / 2));
            pen.Polygon(c.Second, (0, 0), point(length, angle), point(waist, angle - (double)step / 2));
        }
        if (rim != 1)
        {
            for (var index = 0; index < rays; index++)
            {
                pen.Petal(c.Line, (index + 0.5) * step, waist + 0.6, rim == 0 ? 9 : 8.4, 1.1, true);
            }
        }
        if (heart != 0)
        {
            pen.Dot(c.Line, 0, 0, 2.6);
            pen.Dot(c.Accent, 0, 0, heart == 1 ? 1.7 : 0.9);
        }
    }

    private static void RuzhaSide(Pen pen, Paint c, Seed v)
    {
        for (var index = 0; index < 3; index++)
        {
            var cell = pen.At(1 + index * 7, 0);
            cell.Curve(c.Main, 1.7, (0, 5), (0, -5), (6, -7), (6, -0.6), (6, 3), (2.6, 3), (2.8, 0));
            cell.Curve(c.Main, 1.7, (0, 5), (2, 9), (6.4, 9), (7, 5));
            cell.Dot(c.Accent, 3.6, -8.8, 0.8);
            cell.Petal(c.Second, 0, 0, 3, 1, true, 3.6, 11.4);
        }
    }

    private static void LemkoMain(Pen pen, Paint c, Seed v)
    {
        var (kind, rays) = (v.Variant(1, 2, 0), v.Pick(8, 10, 12));
        var step = 360d / rays;
        if (kind == 0)
        {
            (rays, step) = (8, 45);
            for (var index = 0; index < rays; index++)
            {
                var arm = pen.At(0, 0, 1, index * step);
                arm.Petal(index % 2 != 0 ? c.Main : c.Second, 0, 1.4, 11.4, 0.9);
                foreach (var y in new[] { -5, -7.8 })
                {
                    foreach (var angle in new[] { -52, 52 })
                    {
                        arm.Petal(c.Main, angle, 0.5, 3.2, 0.65, false, 0, y);
                    }
                }
            }
            pen.Dot(c.Accent, 0, 0, 1.6);
            return;
        }
        foreach (var (color, start, end, width, shift) in new (string, double, double, double, double)[] { (c.Main, 4.4, 11.4, 1.25, 0), (c.Second, 2, 6.4, 0.95, kind == 1 ? 0.5 : 0) })
        {
            for (var index = 0; index < rays; index++)
            {
                if (kind == 2 && color == c.Main)
                {
                    pen.Petal(color, index * step, end, start + 1.4, width);
                }
                else
                {
                    pen.Petal(color, (index + shift) * step, start, end - 0.6 * (kind == 2 ? 1 : 0), width);
                }
            }
        }
        pen.Dot(c.Accent, 0, 0, 1.7);
        var beads = v.Pick(c.Line, c.Accent);
        for (var index = 0; index < rays; index++)
        {
            var a = ((index + 0.5) * step - 90) * Math.PI / 180;
            pen.Dot(beads, 9.6 * Math.Cos(a), 9.6 * Math.Sin(a), 0.75);
        }
    }

    private static void LemkoSide(Pen pen, Paint c, Seed v)
    {
        foreach (var (x, flip) in new (double, int)[] { (5, 1), (14.6, -1) })
        {
            var sprig = pen.At(x, 0, 1, flip > 0 ? 0 : 180);
            sprig.Petal(c.Main, 0, -8, 9.4, 1.1);
            foreach (var y in new[] { 6, 2, -2 })
            {
                foreach (var angle in new[] { -48, 48 })
                {
                    sprig.Petal(y == 2 ? c.Second : c.Main, angle, 0.8, 5.8, 1, false, 0, y);
                }
            }
        }
        foreach (var y in new[] { -9, 0, 9 })
        {
            pen.Dot(c.Accent, 20.4, y, 0.8);
        }
    }

    private static void OrnekMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1);
        if (kind == 0)
        {
            foreach (var (angle, width) in new (int, double)[] { (-34, 3.4), (34, 3.4) })
            {
                pen.Petal(c.Main, angle, 0, 16, width, true, 0, 7);
            }
            pen.Petal(c.Second, 0, 0, 15, 3.4, true, 0, 7);
            pen.Petal(c.Accent, 0, 2, 11, 1.5, true, 0, 7);
            foreach (var flip in new[] { -1, 1 })
            {
                var leaf = pen.At(0, 6, 1, 0, flip);
                leaf.Curve(c.Line, 1.1, (0, 4), (5, 4), (9, 2), (9.6, -3.4));
                leaf.Petal(c.Line, 96, 1, 9, 1.8, true, 0, 1.6);
            }
        }
        else
        {
            if (kind == 1)
            {
                for (var index = -3; index < 4; index++)
                {
                    pen.Petal(index % 2 != 0 ? c.Main : c.Second, index * 24, 1, 14.4, 2.4, false, 0, 6);
                    pen.Petal(c.Accent, index * 24, 2, 9.4, 0.7, true, 0, 6);
                }
                pen.Polygon(c.Line, (-3.2, 4), (3.2, 4), (2, 10.6), (-2, 10.6));
                foreach (var flip in new[] { -1, 1 })
                {
                    pen.At(0, 8, 1, 0, flip).Petal(c.Line, 72, 1, 10, 1.7, true);
                }
            }
            else
            {
                for (var index = 0; index < 8; index++)
                {
                    pen.Petal(c.Main, index * 45 + 22.5, 3, 11.2, 3.4);
                }
                for (var index = 0; index < 8; index++)
                {
                    pen.Petal(c.Second, index * 45 + 22.5, 3, 9.4, 2);
                }
                pen.Dot(c.Line, 0, 0, 5.6);
                foreach (var angle in new[] { -30, 30, 0 })
                {
                    pen.Petal(angle != 0 ? c.Accent : c.Ground, angle, 0, 8, 1.7, true, 0, 4);
                }
            }
        }
    }

    private static void OrnekSide(Pen pen, Paint c, Seed v)
    {
        pen.Curve(c.Line, 0.9, (0, 2), (5, -9), (13, 10), (20, -3));
        foreach (var (x, y, angle) in new (double, double, int)[] { (6.4, -3.6, 28), (14.6, 3.2, 200) })
        {
            var tip = pen.At(x, y, 1, angle);
            tip.Petal(c.Main, 0, 0, 9, 3.4);
            tip.Petal(c.Ground, 0, 1.6, 7.6, 2);
            tip.Petal(c.Accent, 0, 2.6, 6.8, 1.1);
        }
        foreach (var (x, y, angle) in new (double, double, int)[] { (3, -2.4, 200), (10, 0.4, 20), (10.6, 1, 215), (18, 0.4, 100) })
        {
            pen.Petal(c.Second, angle, 0, 5.4, 1.5, true, x, y);
        }
    }

    private static void VytynankaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 0, 1);
        if (kind != 0)
        {
            var (folds, cut) = (v.Pick(8, 10, 12), v.Next(3));
            for (var index = 0; index < folds; index++)
            {
                var a = (index * 360d / folds - 90) * Math.PI / 180;
                pen.Dot(c.Main, 9 * Math.Cos(a), 9 * Math.Sin(a), 24d / folds);
            }
            pen.Dot(c.Main, 0, 0, 9.2);
            for (var index = 0; index < folds; index++)
            {
                var angle = index * 360d / folds;
                if (cut == 0)
                {
                    pen.Petal(c.Ground, angle, 4.6, 8.6, 11d / folds);
                    pen.Petal(c.Ground, angle + 180d / folds, 1.6, 4.4, 6d / folds, true);
                }
                else
                {
                    if (cut == 1)
                    {
                        pen.Petal(c.Ground, angle, 9.6, 3.4, 10d / folds);
                        pen.Dot(c.Ground, 3 * Math.Cos((angle) * Math.PI / 180), 3 * Math.Sin((angle) * Math.PI / 180), 5d / folds);
                    }
                    else
                    {
                        pen.Petal(c.Ground, angle, 2, 10.2, 8d / folds, true);
                        pen.Petal(c.Main, angle, 5, 8.4, 4d / folds, true);
                    }
                }
                pen.Petal(c.Ground, angle + 180d / folds, 6.2, 10.4, 7d / folds, true);
            }
            pen.Dot(c.Accent, 0, 0, 1.2);
            return;
        }
        var (crown, middle, low) = (v.Next(2), v.Next(3), v.Next(3));
        pen.Polygon(c.Main, (-0.8, 10), (0.8, 10), (0.5, -8), (-0.5, -8));
        pen.Polygon(c.Main, (-4.4, 11), (4.4, 11), (2.6, 7.6), (-2.6, 7.6));
        foreach (var angle in crown != 0 ? new[] { -40, 0, 40 } : new[] { -64, -32, 0, 32, 64 })
        {
            pen.Petal(c.Main, angle, 0, 5.6, crown != 0 ? 1.9 : 1.1, true, 0, -5.8);
        }
        if (crown != 0)
        {
            pen.Petal(c.Ground, 0, 1.4, 4.4, 0.6, true, 0, -5.8);
        }
        foreach (var flip in new[] { -1, 1 })
        {
            var half = pen.At(0, 0, 1, 0, flip);
            half.Curve(c.Main, 1, (0, 6), (4, 6), (9.6, 4), (9.4, -1));
            half.Curve(c.Main, 0.9, (0, 0), (3, 0), (5, -3), (4.8, -6));
            foreach (var angle in new int[][] { [0], [-30, 0, 30], [-45, 45] }[middle])
            {
                half.Petal(c.Main, angle, 0, 5, middle == 0 ? 2.1 : 1.3, true, 9.4, 0);
                half.Petal(c.Main, angle + 20, 0, 4.2, middle == 0 ? 1.7 : 1.1, true, 4.8, -5);
            }
            half.Petal(c.Main, 118, 0, 6.6, 1.9, false, 1.6, 0.4);
            if (low == 0)
            {
                half.Dot(c.Main, 7.6, 0.2, 1.5);
            }
            else
            {
                if (low == 1)
                {
                    half.Petal(c.Main, 60, 0, 4, 1.4, true, 6.4, 5);
                }
                else
                {
                    foreach (var (x, y) in new (double, double)[] { (3, 4.4), (5.6, 3.6), (8, 7.4) })
                    {
                        half.Dot(c.Main, x, y, 0.9);
                    }
                }
            }
            half.Petal(c.Main, 60, 0, 4, 1.2, true, 4, 9.4);
        }
    }

    private static void VytynankaSide(Pen pen, Paint c, Seed v)
    {
        var bird = pen.At(9, 1);
        bird.Petal(c.Main, 80, -6, 6.4, 3.8);
        bird.Dot(c.Main, -5.2, -3.6, 2.1);
        bird.Polygon(c.Main, (-6.4, -4.6), (-9.6, -3.4), (-6.4, -2.6));
        bird.Polygon(c.Main, (-6.6, -2.8), (-3.4, -4.4), (0, -1), (-4.6, 2.4));
        foreach (var angle in new[] { 52, 76, 100 })
        {
            bird.Petal(c.Main, angle, 3, 11.6, 1.4);
        }
        bird.Petal(c.Ground, 70, -3, 3.4, 1.5, true);
        bird.Dot(c.Ground, -5.4, -4, 0.5);
        bird.Curve(c.Main, 0.7, (-1, 3), (-1, 5), (-1, 7), (-2, 8.4));
        bird.Curve(c.Main, 0.7, (1.4, 3), (1.4, 5), (1.4, 7), (0.4, 8.4));
    }

    private static void PetrykivkaMain(Pen pen, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1, 3);
        var leaves = v.Role == 3 ? 2 : v.Next(3);
        for (var i = 0; i < 4; i++)
        {
            var a = 45 + i * 90;
            if (leaves == 0)
            {
                foreach (var d in new[] { -26, 0, 26 })
                {
                    pen.Petal(c.Line, a + d, 6, 14.6 - Math.Abs(d) * 0.09, 1.7, true);
                }
            }
            else
            {
                if (leaves == 1)
                {
                    foreach (var d in new[] { -34, -12, 12, 34 })
                    {
                        pen.Petal(c.Line, a + d, 6, 13.6 - Math.Abs(d) * 0.05, 1.2, true);
                    }
                }
                else
                {
                    pen.Petal(c.Line, a, 6, 14.8, 2.2, true);
                    foreach (var d in new[] { -30, 30 })
                    {
                        var (x, y) = (9.7 * Math.Sin((a + d) * Math.PI / 180), -9.7 * Math.Cos((a + d) * Math.PI / 180));
                        pen.Dot(c.Main, x, y, 1.1);
                    }
                }
            }
        }
        if (kind == 0)
        {
            var n = v.Between(8, 12);
            for (var i = 0; i < n; i++)
            {
                pen.Petal(c.Main, i * 360d / n, 2, 10.2, 26d / n);
            }
            for (var i = 0; i < n; i++)
            {
                pen.Petal(c.Second, i * 360d / n, 2.4, 8.6, 13d / n);
            }
            for (var i = 0; i < n; i++)
            {
                pen.Petal(c.Accent, (i + 0.5) * 360 / n, 1.5, 5.4, 8d / n, true);
            }
            pen.Dot(c.Line, 0, 0, 2.6);
            pen.Dot(c.Accent, 0, 0, 1.5);
        }
        else
        {
            if (kind == 1)
            {
                var n = v.Pick(12, 14, 16);
                foreach (var (r, w, col, sh) in new (double, double, string, double)[] { (10.4, 1.5, c.Main, 0), (7.9, 1.25, c.Second, 0.5), (5.5, 1, c.Main, 0) })
                {
                    for (var i = 0; i < n; i++)
                    {
                        pen.Petal(col, (i + sh) * 360 / n, r * 0.42, r, w);
                    }
                }
                pen.Dot(c.Accent, 0, 0, 2.7);
                for (var i = 0; i < 6; i++)
                {
                    pen.Petal(c.Line, i * 60, 0.4, 2.3, 0.5, true);
                }
            }
            else
            {
                if (kind == 2)
                {
                    foreach (var a in new[] { -70, 70, -48, 48, -25, 25, 0 })
                    {
                        pen.Petal(c.Main, a, 0, 15.4 - Math.Abs(a) * 0.05, 3.1, true, 0, 5.4);
                    }
                    foreach (var a in new[] { -52, 52, -32, 32, -12, 12 })
                    {
                        pen.Petal(c.Second, a, 1, 11.4, 1.6, true, 0, 5.4);
                    }
                    foreach (var a in new[] { -20, 0, 20 })
                    {
                        pen.Petal(c.Accent, a, 0, 7.8, 1.4, false, 0, 5.4);
                    }
                    for (var x = -3; x < 4; x++)
                    {
                        pen.Dot(c.Line, x * 1.5, 6.4 - Math.Abs(x) * 0.5, 0.75);
                    }
                }
                else
                {
                    var n = v.Pick(5, 6, 7);
                    for (var i = 0; i < n; i++)
                    {
                        pen.Petal(c.Main, i * 360d / n, 1, 10.4, 23d / n);
                        foreach (var d in new[] { -9, 0, 9 })
                        {
                            pen.Petal(c.Second, i * 360d / n + d, 3, 8.4, 0.75);
                        }
                    }
                    pen.Dot(c.Line, 0, 0, 2.9);
                    for (var i = 0; i < n * 2; i++)
                    {
                        var a = (i * 180d / n) * Math.PI / 180;
                        pen.Dot(c.Accent, 3.6 * Math.Cos(a), 3.6 * Math.Sin(a), 0.6);
                    }
                    pen.Dot(c.Accent, 0, 0, 1.6);
                }
            }
        }
    }

    private static void KosivMain(Pen pen, Paint c, Seed v)
    {
        if (v.Next(4) != 0 || v.Role != 0)
        {
            KosivRosette(pen, c, v);
            return;
        }
        for (var i = 0; i < 12; i++)
        {
            pen.Petal(c.Line, i * 30, 5, 11.8, 2.4, true);
            pen.Petal(i % 2 != 0 ? c.Main : c.Second, i * 30, 6, 10.8, 1.5, true);
        }
        pen.Dot(c.Line, 0, 0, 6.2);
        pen.Dot(c.Accent, 0, 0, 5.4);
        for (var i = 0; i < 6; i++)
        {
            pen.Petal(c.Line, i * 60, 0.5, 5, 1.5, true);
            pen.Petal(c.Main, i * 60, 1.2, 4.3, 0.9, true);
        }
    }
}
