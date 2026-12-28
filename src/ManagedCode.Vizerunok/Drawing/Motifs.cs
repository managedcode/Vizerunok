namespace ManagedCode.Vizerunok.Drawing;

internal static partial class Motifs
{
    private static void PetrFlower(T t)
    {
        foreach (var x in new[] { 45, 135, 225, 315 })
        {
            t.Lens(k, x, 5, 16.4, 3.4);
        }
        for (var i = 0; i < 8; i++)
        {
            t.Drop(a, i * 45 + 22.5, 2, 12, 3.35);
        }
        for (var i = 0; i < 8; i++)
        {
            t.Drop(b, i * 45 + 22.5, 3, 9.6, 1.35);
        }
        t.Dot(k, 3.5);
        t.Dot(c, 2);
    }

    private static void PetrOnion(T t)
    {
        t.Y = 12;
        foreach (var x in new[] { -78, 78 })
        {
            t.Drop(k, x, 0, 13, 3);
        }
        foreach (var x in new[] { -52, 52, -26, 26, 0 })
        {
            t.Drop(a, x, 0, 21.5 - Math.Abs(x) * 0.06, 4.4);
        }
        foreach (var x in new[] { -39, 39, -13, 13 })
        {
            t.Drop(b, x, 0, 15.6, 2.4);
        }
        foreach (var x in new[] { -26, 26, 0 })
        {
            t.Drop(c, x, 0, 10, 2.2);
        }
        t.Y = 0;
        t.Half(k, 4.6, 0, 0, 12);
    }

    private static void PetrLeaf(T t)
    {
        foreach (var (y, l) in new (int, double)[] { (12, 13), (6, 13.6), (0, 12.6), (-6, 9.4) })
        {
            t.Y = y;
            foreach (var u in new[] { -1, 1 })
            {
                t.Lens(u > 0 ? k : a, u * 52, 0, l, 2.7);
            }
        }
        t.Y = 0;
        t.Lens(b, 0, 3.5, 12, 2.6);
    }

    private static void PetrBerry(T t)
    {
        for (var x = 0; x < 360; x += 90)
        {
            t.Lens(k, x, 0, 12, 3);
        }
        foreach (var u in new[] { -1, 1 })
        {
            foreach (var v in new[] { -1, 1 })
            {
                t.Dot(a, 5, 6.6 * u, 6.6 * v);
                t.Dot(b, 1.5, 6.6 * u + 1.3, 6.6 * v - 1.3);
            }
        }
        t.Dot(c, 2.3);
    }

    private static void KrolBird(T t)
    {
        t.Bar(a, -12, 10, 24, 2);
        for (var i = 0; i < 3; i++)
        {
            var x = -0.2 - 4.2 * i;
            t.Poly(b, (x, 2), (x - 2.9, 2), (x - 14.9, -10), (x - 12, -10));
        }
        t.Poly(a, (-12, 1.2), (-1, 1.2), (2.6, -2.4), (2.6, -6), (6, -9.4), (9.4, -6), (12, -6), (9.4, -3.4), (9.4, 1.2), (3.4, 7.2), (-6, 7.2));
        t.Poly(c, (6, -9.4), (3.2, -12), (3.2, -8.4), (4.3, -7.7));
        t.Poly(c, (6, -9.4), (6.6, -12), (9.2, -9.4), (7.6, -7.8));
        // The small eye must survive the calm pen's area cutoff.
        if (t.Calm >= 0.5) t.Raw(g, T.SoftPath([(6, -6.85), (7.25, -5.6), (6, -4.35), (4.75, -5.6)], t.Roundness));
        else t.Rh(g, 1.25, 6, -5.6);
        t.Rh(g, 2.7, 1.6, 2.4);
        t.Rh(c, 1.1, 1.6, 2.4);
        foreach (var x in new[] { -2d, 2.4 })
        {
            t.Bar(a, x, 7, 1.7, 3);
        }
    }

    private static void KrolTulip(T t)
    {
        t.Bar(a, -1.3, 2, 2.6, 10);
        t.Poly(a, (-7, -10), (-3.6, -6.6), (0, -12), (3.6, -6.6), (7, -10), (7, -2.6), (0, 4.4), (-7, -2.6));
        t.Rh(g, 2.8, 0, -2.4);
        t.Rh(a, 1.2, 0, -2.4);
        t.Mirror(a, (1.3, 12), (12, 1.3), (12, 5.6), (5.6, 12));
        t.Mirror(a, (12, -12), (12, -4), (8.6, -7.4), (8.6, -12));
    }

    private static void KrolRhomb(T t)
    {
        t.Rh(a, 12);
        t.Rh(g, 8.4);
        t.Rh(a, 5.4);
        t.Rh(g, 2.2);
        t.Corners(a, 8);
        t.Corners(g, 4.4);
    }

    private static void KrolChev(T t)
    {
        foreach (var y in new[] { -12, -4, 4, 12 })
        {
            t.Poly(a, (-12, y), (-6, y - 6), (0, y), (6, y - 6), (12, y), (12, y + 4), (6, y - 2), (0, y + 4), (-6, y - 2), (-12, y + 4));
        }
    }

    private static void HutRhomb(T t)
    {
        t.Corners(k, 12);
        t.Corners(a, 8);
        t.Corners(c, 4);
        foreach (var (col, r) in new (string, double)[] { (g, 12), (b, 10), (k, 7.4), (a, 5.4), (c, 2.7) })
        {
            t.Rh(col, r);
        }
    }

    private static void HutQuad(T t)
    {
        var items = new[] { (-1, -1), (1, 1), (1, -1), (-1, 1) };
        for (var i = 0; i < items.Length; i++)
        {
            var (u, v) = items[i];
            var x = i < 2 ? a : b;
            foreach (var (col, r) in new (string, double)[] { (x, 6), (k, 4), (c, 2.4) })
            {
                t.Rh(col, r, 6 * u, 6 * v);
            }
        }
        t.Rh(c, 6);
        t.Rh(k, 4);
        t.Rh(a, 2.4);
        foreach (var (x, y) in new[] { (0, -12), (0, 12), (-12, 0), (12, 0) })
        {
            t.Rh(c, 6, x, y);
            t.Rh(k, 4, x, y);
            t.Rh(b, 2.4, x, y);
        }
    }

    private static void HutX(T t)
    {
        for (var i = 0; i < 3; i++)
        {
            var col = i == 0 ? a : i == 1 ? b : c;
            var r = 4 + i * 4;
            t.Fold8(col, (0, -r), (12 - r, -12), (12 - r + 2.6, -12), (0, -r + 2.6));
        }
        t.Rh(c, 1.6);
    }

    private static void VolStar(T t)
    {
        t.Corners(b, 7);
        t.Star(a, a, 12, 5);
        t.Rh(g, 1.9);
    }

    private static void VolStar2(T t)
    {
        t.Star(a, b, 12, 5.6);
        t.Rh(c, 2.6);
    }

    private static void VolRing(T t)
    {
        t.Rh(a, 12);
        t.Rh(g, 9.6);
        t.Star(b, a, 7.2, 3);
        t.Corners(b, 9);
        t.Corners(g, 5);
    }

    private static void VolOct(T t)
    {
        t.Poly(a, (-5, -12), (5, -12), (12, -5), (12, 5), (5, 12), (-5, 12), (-12, 5), (-12, -5));
        t.Star(g, g, 10, 4.2);
        t.Rh(b, 2.6);
        t.Corners(b, 7);
    }

    private static void BorDots(T t)
    {
        var items = new[] { (-1, -1), (1, 1), (1, -1), (-1, 1) };
        for (var i = 0; i < items.Length; i++)
        {
            var (u, v) = items[i];
            var x = i < 2 ? a : b;
            t.Dot(x, 5.5, 6 * u, 6 * v);
            t.Rh(g, 3, 6 * u, 6 * v);
            t.Rh(c, 1.6, 6 * u, 6 * v);
        }
        t.Rh(c, 2.1);
        foreach (var (x, y) in new[] { (0, -12), (0, 12), (12, 0), (-12, 0), (12, 12), (-12, 12), (12, -12), (-12, -12) })
        {
            t.Rh(c, 2.1, x, y);
        }
    }

    private static void BorBig(T t)
    {
        t.Dot(a, 11.6);
        t.Star(g, g, 10.6, 4.4);
        t.Rh(c, 3);
        t.Corners(c, 5.2);
    }

    private static void BorCol(T t)
    {
        foreach (var (x, col) in new[] { (-8, a), (0, b), (8, a) })
        {
            foreach (var y in new[] { -12, -4, 4, 12 })
            {
                t.Rh(col, 4, x, y + (x == 0 ? 4 : 0));
                t.Rh(g, 1.5, x, y + (x == 0 ? 4 : 0));
            }
        }
    }

    private static void PodHorn(T t)
    {
        t.Rh(a, 8.4);
        t.Rh(g, 5.4);
        t.Rh(b, 3);
        foreach (var rr in new[] { 0, 90, 180, 270 })
        {
            t.Poly(a, Rotate(-1.3, -7, rr), Rotate(-1.3, -12, rr), Rotate(-6.6, -12, rr), Rotate(-6.6, -6.4, rr), Rotate(-4.2, -6.4, rr), Rotate(-4.2, -9.6, rr), Rotate(4.2, -9.6, rr), Rotate(4.2, -6.4, rr), Rotate(6.6, -6.4, rr), Rotate(6.6, -12, rr), Rotate(1.3, -12, rr), Rotate(1.3, -7, rr));
        }
        t.Corners(c, 4.6);
    }

    private static void PodTeeth(T t)
    {
        t.Sq(a, 12);
        for (var i = -3; i < 3; i++)
        {
            foreach (var rr in new[] { 0, 90, 180, 270 })
            {
                t.Poly(g, Rotate(i * 4, -12, rr), Rotate(i * 4 + 4, -12, rr), Rotate(i * 4 + 2, -8.4, rr));
            }
        }
        t.Rh(g, 8.6);
        t.Star(b, b, 6.4, 2.7);
        t.Rh(c, 1.6);
    }

    private static void PodStar(T t)
    {
        t.Star(a, b, 12, 5);
        t.Rh(c, 2.6);
        t.Corners(c, 6);
    }

    private static void PolStep4(T t)
    {
        t.Cells(8, (x, y) => Role("aaagbga"[x + y]));
        t.Rh(g, 4.5);
    }

    private static void LizZig(T t)
    {
        foreach (var (y, color) in new[] { (-12, b), (-4, a), (4, b), (12, a) })
        {
            t.Poly(color, (-12, y), (0, y - 8), (12, y), (12, y + 5), (0, y - 3), (-12, y + 5));
        }
    }

    private static void PolStep(T t)
    {
        t.Cells(12, (x, y) => (x + y) switch { <= 2 or 6 => g, 3 or 7 => b, _ => a });
        t.Rh(a, 4);
    }

    private static void PolStep2(T t)
    {
        t.Cells(8, (x, y) =>
        {
            if (t.Calm == 0 && y == 3) return a;
            if (t.Calm > 0 && x + y == 6) return a;
            return x + y == 3 ? b : g;
        });
        t.Rh(a, 6);
    }

    private static void PolStep3(T t)
    {
        t.Cells(8, (x, y) => (x + y) switch
        {
            1 or 4 => g,
            3 => x is 0 or 3 ? g : b,
            _ => a,
        });
    }

    private static void CheRh(T t)
    {
        t.Rh(a, 12);
        t.Rh(g, 10);
        t.Rh(b, 8.2);
        for (var x = -2; x < 3; x++)
        {
            for (var y = -2; y < 3; y++)
            {
                if (Math.Abs(x) + Math.Abs(y) <= 2 && (x + y) % 2 == 0)
                {
                    t.Rh(a, 1.75, x * 2, y * 2);
                }
            }
        }
        t.Corners(b, 9);
        t.Corners(a, 6.6);
        t.Corners(g, 4.4);
    }

    private static void CheStar(T t)
    {
        t.Corners(b, 7);
        t.Star(a, b, 12, 5);
        t.Rh(g, 2.4);
        t.Rh(a, 1.1);
    }

    private static void CheWave(T t)
    {
        foreach (var (y, col) in new[] { (-12, b), (-4, a), (4, b), (12, a) })
        {
            t.Poly(col, (-12, y), (0, y - 8), (12, y), (12, y + 4), (0, y - 4), (-12, y + 4));
        }
    }

    private static void PltBranch(T t)
    {
        t.Poly(a, (-4, -12), (1.6, -12), (7.6, -6), (1.6, 0), (7.6, 6), (1.6, 12), (-4, 12), (2, 6), (-4, 0), (2, -6));
        foreach (var y in new[] { -12, 0, 12 })
        {
            t.Rh(y == 0 ? b : c, 4.6, -8.4, y + 6);
        }
        foreach (var y in new[] { -12, 0, 12 })
        {
            t.Rh(y == 0 ? c : b, 4.4, 10.6, y);
            t.Rh(g, 1.8, 10.6, y);
        }
        foreach (var y in new[] { -6, 6 })
        {
            t.Rh(g, 1.9, -8.4, y);
        }
    }

    private static void PltFlower(T t)
    {
        for (var i = 0; i < 4; i++)
        {
            t.Lens(b, 45 + i * 90, 2, 16.5, 3.6);
            t.Lens(a, i * 90, 0, 12, 4.2);
            t.Lens(g, i * 90, 3.4, 9.6, 1.5);
        }
        t.Rh(c, 2);
    }

    private static void PltStar(T t)
    {
        t.Corners(c, 8);
        t.Star(a, a, 12, 5);
        t.Star(b, b, 7, 2.9);
        t.Rh(g, 1.2);
    }

    private static void KylMed(T t)
    {
        string[] rings = [k, c, a, a, k, b, b, g, g, g];
        t.Cells(12, (x, y) => rings[(int)Math.Round(double.Hypot(x + 0.5, y + 0.5) * 1.05 - 0.4)]);
    }

    private static void KylRh(T t)
    {
        string[] rings = [c, k, a, a, k, b, b, g, c, a, k];
        t.Cells(12, (x, y) => rings[x + y]);
    }

    private static void HorMoon(T t)
    {
        for (var rr = 0; rr < 360; rr += 90)
        {
            var (x, y) = Rotate(0, -6, rr);
            t.Half(rr % 180 == 0 ? a : b, 6, rr, x, y);
        }
        t.Rh(c, 2.6);
        t.Arcs(c, 3.2);
    }

    private static void HorRing(T t)
    {
        for (var rr = 0; rr < 360; rr += 90)
        {
            var (x, y) = Rotate(0, -12, rr);
            t.Half(rr % 180 == 0 ? a : b, 9, rr + 180, x, y, 4.6);
        }
        t.Rh(c, 3);
    }

    private static void HorZig(T t)
    {
        t.Poly(a, (-12, -3), (-6, 3), (0, -3), (6, 3), (12, -3), (12, 1.4), (6, 7.4), (0, 1.4), (-6, 7.4), (-12, 1.4));
        foreach (var x in new[] { -6, 6 })
        {
            t.Half(b, 5.4, 180, x, -12);
        }
        foreach (var x in new[] { -12, 0, 12 })
        {
            t.Half(b, 5.4, 0, x, 12);
            t.Half(c, 2.2, 0, x, 12);
        }
        foreach (var x in new[] { -6, 6 })
        {
            t.Half(c, 2.2, 180, x, -12);
        }
    }

    private static void KosSun(T t)
    {
        t.Dot(k, 11.8);
        t.Dot(b, 10.7);
        t.Outline(k, 0.9);
        for (var i = 0; i < 12; i++)
        {
            t.Lens(i % 2 != 0 ? a : c, i * 30, 3, 10.4, 2);
        }
        t.Dot(b, 3.4);
        t.Ink = null;
        t.Dot(k, 1.4);
        t.Corners(a, 4.6);
    }

    private static void KosTulip(T t)
    {
        t.Outline(k, 1.1);
        t.Y = 12;
        foreach (var x in new[] { -68, 68 })
        {
            t.Lens(a, x, 0, 16.5, 3.8);
        }
        foreach (var x in new[] { -34, 34 })
        {
            t.Lens(b, x, 0, 22.5, 4.6);
        }
        t.Lens(a, 0, 0, 23.4, 5);
        t.Lens(c, 0, 3, 16.5, 2.2);
        t.Y = 0;
    }

    private static void KosWave(T t)
    {
        foreach (var (r, col) in new (double, string)[] { (12, k), (10.8, a), (7.8, k), (6.7, c), (3.8, k), (2.8, b) })
        {
            t.Dot(col, r, -12, 12);
            t.Dot(col, r, 12, -12);
        }
        foreach (var (r, col) in new[] { (5, k), (4, b) })
        {
            t.Dot(col, r, -5.6, -5.6);
            t.Dot(col, r, 5.6, 5.6);
        }
    }

    private static void SamEye(T t)
    {
        for (var i = 0; i < 16; i++)
        {
            t.Lens(k, i * 22.5 + 11.25, 5, i % 4 is 0 or 3 ? 12 : 14.6, 1.8);
        }
        for (var i = 0; i < 8; i++)
        {
            t.Drop(a, i * 45, 1.5, 10.4, 3.4);
        }
        for (var i = 0; i < 8; i++)
        {
            t.Drop(c, i * 45, 1.5, 8.2, 2);
            t.Lens(b, i * 45, 3, 6.8, 0.9);
        }
        t.Dot(k, 2.9);
        t.Dot(c, 1.7);
    }

    private static void SamCone(T t)
    {
        t.Y = 12;
        foreach (var x in new[] { -82, 82, -62, 62, -42, 42 })
        {
            t.Lens(k, x, 0, Math.Abs(x) < 80 ? 17.4 : 13, 2.2);
        }
        t.Lens(k, 0, 0, 24, 9.6);
        t.Lens(a, 0, 1.6, 22.6, 7.8);
        foreach (var x in new[] { -22, 22, 0 })
        {
            t.Lens(c, x, 1.5, 15.6 - Math.Abs(x) * 0.1, 2.5);
        }
        t.Lens(b, 0, 3, 12.4, 1.4);
        t.Y = 0;
        t.Corners(b, 5);
    }

    private static void SamLeaf(T t)
    {
        for (var i = 0; i < 4; i++)
        {
            t.Lens(k, 45 + i * 90, 0, 16.8, 4.6);
            t.Lens(i % 2 != 0 ? a : b, 45 + i * 90, 2.4, 14.6, 2.5);
            t.Lens(k, i * 90, 0, 12, 2.6);
        }
        t.Dot(k, 3.4);
        t.Dot(c, 2);
    }

    private static void TryArcs(T t)
    {
        foreach (var (r, col) in new (double, string)[] { (21, a), (17.4, g), (13.8, b), (10.2, g), (6.6, a), (3, c) })
        {
            t.Dot(col, r, -12, 12);
        }
    }

    private static void TrySun(T t)
    {
        for (var i = 0; i < 12; i++)
        {
            t.Lens(a, i * 30, 7, i % 3 == 0 ? 12 : 14, 1.7);
        }
        t.Dot(a, 8);
        t.Dot(g, 6.2);
        t.Dot(b, 4.6);
        t.Dot(c, 2);
    }

    private static void OrnTulip(T t)
    {
        t.Y = 12;
        foreach (var x in new[] { -74, 74 })
        {
            t.Lens(k, x, 0, 14, 3);
        }
        foreach (var x in new[] { -30, 30 })
        {
            t.Lens(a, x, 0, 23, 5);
        }
        t.Lens(b, 0, 0, 22.6, 5.4);
        t.Lens(c, 0, 2, 16, 2.4);
        t.Y = 0;
    }

    private static void OrnRose(T t)
    {
        for (var i = 0; i < 8; i++)
        {
            t.Drop(a, i * 45, 2, 12, 3.9);
            t.Drop(b, i * 45, 4, 10, 2);
        }
        t.Dot(k, 5);
        foreach (var x in new[] { -34, 34 })
        {
            t.Lens(c, x, -3.6, 4, 1.4);
        }
        t.Lens(g, 0, -3.6, 4.4, 1.3);
        t.Arcs(k, 3.4);
    }

    private static void YavWheel(T t)
    {
        t.Dot(k, 12);
        t.Dot(g, 10.4);
        for (var i = 0; i < 6; i++)
        {
            t.Lens(a, i * 60, 0, 10.2, 2.55);
            t.Lens(b, i * 60 + 30, 4.6, 10, 1.5);
        }
        t.Dot(c, 1.8);
        t.Arcs(a, 3.6);
    }

    private static void YavRay(T t)
    {
        for (var i = 0; i < 16; i++)
        {
            t.Drop((i % 4) switch { 0 => k, 2 => b, _ => a }, i * 22.5, 2.4, i % 4 == 0 ? 12 : i % 2 != 0 ? 12.6 : 15.4, 1.75);
        }
        t.Dot(k, 3.6);
        t.Dot(c, 2.2);
    }

    private static void YavBranch(T t)
    {
        foreach (var y in new[] { 12, 7.2, 2.4, -2.4 })
        {
            t.Y = y;
            foreach (var u in new[] { -1, 1 })
            {
                t.Drop(u > 0 ? a : k, u * 48, 0, 13.4 - (12 - y) * 0.16, 1.9);
            }
        }
        t.Y = 0;
        t.Drop(b, 0, -1, 12, 2.3);
    }

    private static void SorB(T t)
    {
        var s = new[] { a, b, c, k };
        for (var i = 0; i < 4; i++)
        {
            for (var j = 0; j < 4; j++)
            {
                var (x, y) = (-12 + i * 6, -12 + j * 6);
                var (m, n) = (Math.Min(i, 3 - i), Math.Min(j, 3 - j));
                var u = i < 2 ? 1 : -1;
                var v = j < 2 ? 1 : -1;
                var q = new[] { (x, y), (x + 6, y), (x + 6, y + 6), (x, y + 6) };
                var o = (u > 0) == (v > 0) ? 0 : 1;
                t.Poly(s[(m + n) % 4], q[o], q[o + 1], q[(o + 2) % 4]);
                t.Poly(s[(m + n + 2) % 4], q[(o + 2) % 4], q[(o + 3) % 4], q[o]);
            }
        }
    }

    private static void SorC(T t)
    {
        t.Fold8(a, (0, -12), (12, -12), (6, -6));
        t.Fold8(b, (0, -12), (6, -6), (0, -6));
        t.Fold8(c, (0, -6), (6, -6), (0, 0));
        t.Rh(k, 3.2);
    }

    private static void SorD(T t)
    {
        for (var angle = 0; angle < 360; angle += 90)
        {
            t.Poly(angle % 180 == 0 ? a : b, Rotate(-12.2, -12, angle), Rotate(12.2, -12, angle), Rotate(0, -1, angle));
        }
        t.Rh(c, 3.4);
    }

    private static void OpiFlower(T t)
    {
        t.Outline(k, 1.1);
        for (var i = 0; i < 8; i++)
        {
            t.Drop(i % 2 != 0 ? a : b, i * 45, 2, i % 2 == 0 ? 11.4 : 14, 3.5);
        }
        t.Dot(c, 4);
        t.Ink = null;
        t.Dot(k, 1.7);
    }

    private static void OpiGrape(T t)
    {
        t.Outline(k, 1.1);
        foreach (var (x, y) in new (int, double)[] { (-8, -7.6), (0, -7.6), (8, -7.6), (-4, -0.8), (4, -0.8), (0, 6) })
        {
            t.Dot(t.Calm > 0 || y < -5 ? a : y < 3 ? b : c, 3.9, x, y);
        }
        t.Y = 12;
        foreach (var x in new[] { -62, 62 })
        {
            t.Lens(b, x, 1, 13, 3);
        }
        t.Y = 0;
    }

    private static void OpiGrapeSoft(T t)
    {
        foreach (var (x, y) in new (int, double)[] { (-8, -7.4), (0, -7.4), (8, -7.4), (-4, -0.6), (4, -0.6), (0, 6.2) })
        {
            t.Dot(a, 3.7, x, y);
            t.Dot(c, 1.1, x + 1.1, y - 1.1);
        }
        t.Y = 12;
        t.Lens(b, -64, 1.5, 13, 3.4);
        t.Lens(b, 64, 1.5, 13, 3.4);
        t.Y = 0;
    }

    private static void OpiCurl(T t)
    {
        foreach (var (r, col) in new (double, string)[] { (11.6, k), (10.4, a), (7.6, k), (6.4, c), (3.4, k), (2.2, g) })
        {
            t.Dot(col, r);
        }
        for (var i = 0; i < 4; i++)
        {
            t.Outline(k, 1);
            t.Lens(b, 45 + i * 90, 11, 17, 2.4);
            t.Ink = null;
        }
    }

    private static void BubFlower(T t)
    {
        t.Outline(k, 1.2);
        for (var i = 0; i < 6; i++)
        {
            var (x, y) = Rotate(0, -7, i * 60);
            t.Dot(a, 4.4, x, y);
        }
        t.Ink = null;
        for (var i = 0; i < 6; i++)
        {
            var (x, y) = Rotate(0, -7.6, i * 60);
            t.Dot(c, 2.2, x, y);
        }
        t.Outline(k, 1.2);
        t.Dot(b, 4.6);
        t.Ink = null;
        t.Dot(k, 1.8);
        t.Arcs(b, 3.6);
    }

    private static void BubFan(T t)
    {
        t.Outline(k, 1.2);
        t.Y = 12;
        foreach (var (x, col) in new[] { (-72, a), (72, a), (-48, b), (48, b), (-24, a), (24, a), (0, c) })
        {
            t.Drop(col, x, 0, Math.Abs(x) < 40 ? 22 : Math.Abs(x) < 60 ? 17.6 : 13, 3.9);
        }
        t.Y = 0;
        t.Half(k, 5, 0, 0, 12);
    }

    private static void BubLeaf(T t)
    {
        t.Outline(k, 1.2);
        for (var i = 0; i < 4; i++)
        {
            t.Lens(b, 45 + i * 90, 1, 16.4, 4.4);
            t.Lens(a, i * 90, 1, 11.6, 3.2);
        }
        if (t.Calm >= 0.5)
        {
            t.Ink = null;
            for (var i = 0; i < 4; i++) t.Lens(g, i * 90, 4, 10, 1.6);
        }
        t.Dot(c, 3);
    }

    private static void LemPine(T t)
    {
        for (var i = 0; i < 4; i++)
        {
            var angle = i * 90;
            t.Drop(a, angle, 2, 12, 1.7);
            foreach (var u in new[] { -1, 1 })
            {
                if (u > 0)
                {
                    t.Drop(b, angle + u * 45, 1.5, 15.6, 1.9);
                }
                t.Drop(a, angle + u * 22, 5, 12.8, 1.35);
            }
        }
        t.Dot(c, 2.6);
    }

    private static void VytRose(T t)
    {
        for (var i = 0; i < 8; i++)
        {
            t.Drop(a, i * 45 + 22.5, 0, 12.6, 4.4);
        }
        for (var i = 0; i < 8; i++)
        {
            t.Lens(g, i * 45 + 22.5, 3.6, 10.6, 1.4);
            t.Lens(g, i * 45, 2.4, 7.4, 0.8);
        }
        t.Dot(c, 2);
    }
}
