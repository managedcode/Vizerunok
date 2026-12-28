using static ManagedCode.Vizerunok.Drawing.Pen;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>Motifs of embroidery and weaving, built from straight edges, steps, and half-moons.</summary>
internal static class Stitched
{
    // Half figures from woven towels. The left column is the axis of symmetry.
    private static readonly (string English, string Ukrainian, string[] Rows)[] Figures =
    [
        ("a tree of life with tulips", "дерево життя з тюльпанами",
        [
            "1...........", "11.1........", "1111........", "1111...1....", "111..1.1.1..", "11...11111..", "1....11211..", "111..11111..", "1.....111...",
            "11.....1....", "111...111...", "1211.11.11..", "111...111...", "11...11.....", "1...11......", "11111.......", "1221........", "1111........",
        ]),
        ("two peacocks at a tree", "два павичі біля деревця",
        [
            "1...........", "11..1.1.....", "111..1......", "1...111.....", "11.11211....", "111..111....", "1....111...1", "11...1111.11", "111.11111111",
            "1...1111111.", "11..11111111", "111.1111111.", "1....111111.", "11....1111..", "111....11...", "1......1....", "11....111...", "111.........",
        ]),
        ("two roosters at a tree", "два півні біля деревця",
        [
            "1.......111.", "11..1.1.1111", "111.111...11", "1..11211..11", "11..111..111", "111..11.111.", "1...1111111.", "11.11111111.", "111.1111111.",
            "1...111111..", "11..111111..", "111..1111...", "1.....11....", "11....1.1...", "111...1.1...", "1....11.11..", "11..........", "111.........",
        ]),
        ("a chain of rhombuses with branches", "ланцюг ромбів із гілками",
        [
            "1......1....", "11....111...", "111..11211..", "1111..111...", "11.1...1....", "1...1.1.....", "1....1......", "11..1.......", "11111.......",
            "11111.......", "11..1.......", "1....1......", "1...1.1.....", "11.1...1....", "1111..111...", "111..11211..", "11....111...", "1......1....",
        ]),
    ];

    public static void Krolevets(Pen p, Paint c, Seed v)
    {
        var (english, ukrainian, rows) = Figures[v.Variant(v.Pick(1, 2), 0, 3, 3)];
        v.Say(english, ukrainian);
        var edge = v.Next(3);
        p.Cells(12, (x, y, row) =>
        {
            if (y == 11)
            {
                return c.Main;
            }

            if (y >= 9)
            {
                return edge switch
                {
                    0 => y == 10 && x % 4 < 2 ? c.Second : null,
                    1 => (x + y) % 2 == 0 ? c.Second : null,
                    _ => y == 10 ? (x % 3 != 1 ? c.Second : null) : null,
                };
            }

            return rows[row + 9][x] switch { '1' => c.Main, '2' => c.Ground, _ => null };
        });
    }

    public static void Hutsul(Pen p, Paint c, Seed v)
    {
        string[] threads = v.Coin() ? [c.Main, c.Second, c.Accent, c.Line] : [c.Line, c.Accent, c.Main, c.Second];
        var shift = v.Next(4);
        string Thread(int index) => threads[(index + shift) % 4];
        switch (v.Variant(0, 1, 2))
        {
            case 0:
                v.Say("nested rhombuses with teeth, set close together without empty cloth", "вкладені ромби із зубцями, щільно, без порожнього полотна");
                p.Corners(Thread(0), 11);
                p.Corners(c.Ground, 8.6);
                p.Corners(Thread(1), 7.2);
                p.Corners(Thread(2), 3.8);
                p.Rhombus(Thread(2), 11.4);
                p.Rhombus(c.Ground, 9.4);
                Teeth(p, Thread(1), 8.2, 3, -1.9);
                p.Rhombus(Thread(3), 5.6);
                p.Rhombus(c.Ground, 3.9);
                p.Rhombus(Thread(0), 2.4);
                break;
            case 1:
                v.Say("a field of small rhombuses", "поле з дрібних ромбів");
                foreach (var (x, y) in new[] { (-6, -6), (6, -6), (-6, 6), (6, 6) })
                {
                    var cell = p.At(x, y, 0.5);
                    cell.Rhombus(Thread((x + y) / 12 == 0 ? 0 : 1), 11.4);
                    cell.Rhombus(c.Ground, 7.6);
                    cell.Rhombus(Thread(2), 5);
                }

                p.Rhombus(Thread(3), 5);
                p.Rhombus(c.Ground, 3.2);
                p.Rhombus(Thread(1), 1.7);
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    p.At(0, 0, 1, angle).Polygon(Thread(3), (-5, -12), (5, -12), (0, -7));
                    p.At(0, 0, 1, angle).Polygon(Thread(0), (-2.4, -12), (2.4, -12), (0, -9.6));
                }

                break;
            default:
                v.Say("spruce branches that grow from a small rhombus", "«смерічки», що ростуть із маленького ромба");
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    var branch = p.At(0, 0, 1, angle);
                    for (var step = 0; step < 4; step++)
                    {
                        var tip = -2.2 - (step * 2.4);
                        var reach = 12 + tip - 0.1;
                        branch.Polygon(Thread(step), (0, tip), (reach, tip - reach), (Math.Max(0, reach - 1.6), -12), (0, Math.Max(-12, tip - 1.6)), (-Math.Max(0, reach - 1.6), -12), (-reach, tip - reach));
                    }
                }

                p.Rhombus(Thread(2), 2.2);
                break;
        }
    }

    public static void Podillia(Pen p, Paint c, Seed v)
    {
        p.Corners(c.Accent, v.Pick(4, 5));
        var finish = v.Role == 0 ? 1 : v.Role == 1 ? 2 : 0;
        var r = finish == 0 ? 8.6 : 7.4;
        if (finish == 0)
        {
            v.Say("a rhombus with rays", "ромб із промінцями");
            Teeth(p, c.Main, r, 4, 2.3);
        }
        else
        {
            v.Say(finish == 1 ? "a rhombus with ram's horns" : "a rhombus with rakes", finish == 1 ? "ромб із «баранячими рогами»" : "ромб із «грабельками»");
            foreach (var angle in new[] { 0, 90, 180, 270 })
            {
                var arm = p.At(0, 0, 1, angle);
                arm.Line(c.Main, 1.3, (0, -r), (0, -10.4));
                if (finish == 1)
                {
                    arm.Line(c.Main, 1.3, (-1.7, -7.9), (-3.7, -7.9), (-3.7, -10.7), (3.7, -10.7), (3.7, -7.9), (1.7, -7.9));
                }
                else
                {
                    arm.Line(c.Main, 1.3, (-3.2, -9.2), (3.2, -9.2));
                    arm.Line(c.Main, 1.3, (-3.2, -9.2), (-3.2, -11.2));
                    arm.Line(c.Main, 1.3, (3.2, -9.2), (3.2, -11.2));
                }
            }
        }

        p.Rhombus(c.Main, r);
        p.Rhombus(c.Ground, r - 1.7);
        switch (v.Role == 2 ? 2 : v.Next(3))
        {
            case 0:
                v.Say("a field with a seed in every quarter", "«засіяне поле» із зерном у кожній чверті");
                p.Rhombus(c.Second, r - 2.7);
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    p.At(0, 0, 1, angle).Rhombus(c.Ground, 1.25, 0, -(r - 2.7) / 2);
                }

                break;
            case 1:
                p.Rhombus(c.Second, r - 2.7);
                p.Rhombus(c.Ground, r - 4.2);
                p.Rhombus(c.Accent, r - 5.3);
                break;
            default:
                v.Say("a rozha star in the middle", "рожа посередині");
                Rose(p.At(0, 0, 0.42), c.Second, c.Second, 4, 4.4);
                break;
        }
    }

    public static void Boiko(Pen p, Paint c, Seed v)
    {
        var (peaks, bands) = (v.Pick(1, 2, 3), v.Pick(4, 6, 8));
        v.Say($"The {bands} bands follow the pleats. Each has {peaks} {(peaks == 1 ? "peak" : "peaks")}.",
            $"Узор на брижах утворюють смуги. Їх {bands}, у кожній {(peaks == 1 ? "одна вершина" : peaks == 2 ? "дві вершини" : "три вершини")}.");
        string[] threads = [c.Main, c.Ground, c.Second, c.Accent];
        var (shift, thin) = (v.Next(4), v.Coin());
        var (step, half) = (24.0 / bands, 12.0 / peaks);
        var height = Math.Min(half, 9);
        for (var band = -(int)Math.Ceiling(height / step); band < bands; band++)
        {
            var top = -12 + (band * step);
            Zigzag(threads[(((band % 4) + 4) + shift) % 4], top);
            if (thin)
            {
                Zigzag(threads[(((band % 4) + 4) + shift + 2) % 4], top + (step * 0.42));
                Zigzag(threads[(((band % 4) + 4) + shift) % 4], top + (step * 0.62));
            }
        }

        void Zigzag(string color, double top)
        {
            var points = new List<(double X, double Y)>();
            for (var index = 0; index <= peaks * 2; index++)
            {
                points.Add((-12 + (index * half), Math.Clamp(top + (index % 2 == 0 ? height : 0), -12, 12)));
            }

            // Lines above the tile start inside it, so cut them at the edge instead of bending them.
            if (top < -12)
            {
                points.Clear();
                for (var index = 0; index <= peaks * 2; index++)
                {
                    var (px, py) = (-12 + (index * half), top + (index % 2 == 0 ? height : 0));
                    if (index % 2 == 1)
                    {
                        var cut = (-12 - top) / height * half;
                        points.Add((px - cut, -12));
                        points.Add((px + cut, -12));
                    }
                    else
                    {
                        points.Add((px, py));
                    }
                }
            }
            else if (top + height > 12)
            {
                points.Clear();
                var reach = (12 - top) / height * half;
                for (var index = 1; index < peaks * 2; index += 2)
                {
                    var px = -12 + (index * half);
                    p.Polygon(color, (px - reach, 12), (px, top), (px + reach, 12));
                }

                return;
            }

            p.Polygon(color, [.. points, (12, 12), (-12, 12)]);
        }
    }

    public static void Volyn(Pen p, Paint c, Seed v)
    {
        var kind = v.Variant(0, 2, 1, 0);
        switch (kind)
        {
            case 0:
                p.Corners(c.Second, v.Pick(3.5, 5));
                Rose(p, c.Main, v.Coin() ? c.Main : c.Second, 5, 6);
                p.Rhombus(c.Accent, 1.8);
                break;
            case 1:
                v.Say("A large diamond frames the flower.", "Квітку обрамляє великий ромб.");
                p.Corners(c.Main, 11);
                p.Corners(c.Ground, 9.2);
                p.Corners(c.Second, v.Pick(5, 7));
                Rose(p.At(0, 0, 0.72), c.Main, c.Second, 4.4, 5.4);
                break;
            default:
                v.Say("Each petal is split in two.", "Кожну пелюстку поділено навпіл.");
                p.Corners(c.Accent, v.Pick(3.5, 5));
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    var quarter = p.At(0, 0, 1, angle);
                    foreach (var side in new[] { -1, 1 })
                    {
                        var half = quarter.At(0, 0, 1, 0, side);
                        half.Polygon(c.Main, (0.45, -1), (5.2, -5.8), (0.45, -6.6));
                        half.Polygon(c.Second, (5.2, -5.8), (5.2, -11.4), (0.45, -6.6));
                    }
                }

                break;
        }
    }

    public static void Borshchiv(Pen p, Paint c, Seed v)
    {
        var (first, second, tone) = (v.Next(3), v.Next(3), v.Coin());
        if (v.Figure == PatternFigure.Round) first = second = 0;
        if (v.Figure == PatternFigure.Square) first = second = 1;
        v.Say("a fine diamond lattice", "дрібна ромбічна сітка");
        if (first == 0 || second == 0) v.Say("eight-petalled flowers", "восьмипелюсткові квіти");
        foreach (var (x, y) in new[] { (-6, -6), (6, -6), (-6, 6), (6, 6) })
        {
            var even = x == y;
            var cell = p.At(x, y, 0.5);
            var color = even == tone ? c.Main : c.Second;
            switch (even ? first : second)
            {
                case 0:
                    Rose(cell, color, color, 5, 6);
                    cell.Rhombus(c.Accent, 2.4);
                    break;
                case 1:
                    cell.Rhombus(color, 11);
                    cell.Rhombus(c.Ground, 7.6);
                    cell.Rhombus(c.Accent, 4.6);
                    break;
                default:
                    cell.Fold(color, (1, 1), (10.6, 1), (10.6, 4), (4, 10.6), (1, 10.6));
                    cell.Rhombus(c.Ground, 5.4);
                    cell.Rhombus(c.Accent, 3);
                    break;
            }
        }

        p.Rhombus(c.Accent, 1.9);
        p.Corners(c.Accent, 1.9);
        foreach (var angle in new[] { 0, 90, 180, 270 })
        {
            p.At(0, 0, 1, angle).Polygon(tone ? c.Second : c.Main, (-1.9, -12), (1.9, -12), (0, -10.1));
        }
    }

    public static void Polissia(Pen p, Paint c, Seed v)
    {
        var (core, gap, stripes) = (v.Between(0, 2), v.Between(2, 3), v.Next(3));
        v.Say("a woven rhombus with stepped edges", "тканий ромб зі сходинками");
        if (stripes > 0)
        {
            v.Say("straight bands above and below", "рівні смуги згори та знизу");
        }

        p.Cells(8, (x, y, _) =>
        {
            if (stripes > 0 && y >= 6)
            {
                return y == 7 ? c.Main : stripes == 1 ? null : x % 2 == 0 ? c.Second : null;
            }

            var d = x + y;
            var edge = stripes > 0 ? 6 : 8;
            if (d >= edge)
            {
                return d == edge + gap ? c.Second : d > edge + gap + 1 ? c.Main : null;
            }

            if (d == edge - 1 || d == edge - 2)
            {
                return c.Main;
            }

            return core != 1 && d <= core ? c.Main : d == edge - 4 ? c.Second : null;
        });
        if (core == 1) p.Rhombus(c.Main, 3);
    }

    public static void Chernihiv(Pen p, Paint c, Seed v)
    {
        var (inside, corner) = (v.Next(3), v.Next(3));
        if (v.Figure == PatternFigure.Triangular) inside = 2;
        if (v.Figure == PatternFigure.Square) inside %= 2;
        v.Say("an openwork rhombus, light as a net", "ажурний ромб, легкий, мов сітка");
        p.Rhombus(c.Main, 11.6);
        p.Rhombus(c.Ground, 10.3);
        p.Rhombus(c.Main, 9.3);
        p.Rhombus(c.Ground, 8.1);
        var count = inside == 0 ? 1 : 2;
        var spacing = inside == 0 ? 3.9 : 2.6;
        if (inside == 2)
        {
            v.Say("a rozha flower in the middle", "рожа посередині");
            Rose(p.At(0, 0, 0.5), c.Main, c.Main, 4.4, 5);
        }
        else
        {
            v.Say(inside == 0 ? "nine cut holes" : "a net of small holes", inside == 0 ? "дев'ять вирізаних віконець" : "сітка дрібних віконець");
            for (var a = -count; a <= count; a++)
            {
                for (var b = -count; b <= count; b++)
                {
                    p.Rhombus((a + b) % 2 == 0 ? c.Main : c.Second, spacing * 0.38, (a + b) * spacing / 2 * 0.98, (a - b) * spacing / 2 * 0.98);
                }
            }
        }

        p.Corners(c.Main, corner == 0 ? 4.4 : 7);
        p.Corners(c.Ground, corner == 0 ? 0.1 : 5.4);
        p.Corners(corner == 2 ? c.Second : c.Main, corner == 0 ? 0.1 : 3.2);
    }

    public static void Poltava(Pen p, Paint c, Seed v)
    {
        switch (v.Variant(2, 0, 1))
        {
            case 0:
                v.Say("the broken branch, a stem that turns", "«ламана гілка», стебло з поворотами");
                var side = v.Pick(-1, 1);
                var stem = p.At(0, 0, 1, 0, side);
                stem.Line(c.Main, 1.7, (-3, -12), (3, -6), (-3, 0), (3, 6), (-3, 12));
                foreach (var (y, turn) in new[] { (-6, 1), (0, -1), (6, 1) })
                {
                    var leaf = stem.At(3 * turn, y, 1, 0, turn);
                    leaf.Polygon(c.Second, (1.6, 0), (4.8, -3.4), (8.6, 0), (4.8, 3.4));
                    leaf.Polygon(c.Ground, (3.4, 0), (4.8, -1.4), (6.6, 0), (4.8, 1.4));
                    leaf.Rhombus(c.Main, 1.5, -6.4, 0);
                    leaf.Line(c.Main, 0.9, (-2, 0), (-5, 0));
                }

                break;
            case 1:
                v.Say("a star flower", "квітка-зірка");
                Rose(p, c.Main, c.Main, 5, 6);
                Rose(p.At(0, 0, 0.5), c.Second, c.Second, 5, 5.4);
                p.Corners(c.Second, v.Pick(3.5, 5));
                break;
            default:
                v.Say("leaves with openwork centres", "листя навхрест із прорізами");
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    var arm = p.At(0, 0, 1, angle);
                    arm.Polygon(c.Main, (0, -1.6), (3.8, -6.4), (0, -11.6), (-3.8, -6.4));
                    arm.Polygon(c.Ground, (0, -4), (1.8, -6.4), (0, -9), (-1.8, -6.4));
                    arm.Polygon(c.Second, (2.6, -2.6), (7.4, -4.2), (9, -9), (4.2, -7.4));
                }

                p.Rhombus(c.Main, 1.7);
                break;
        }
    }

    public static void Kylym(Pen p, Paint c, Seed v)
    {
        string[] threads = v.Coin() ? [c.Main, c.Accent, c.Second] : [c.Second, c.Main, c.Accent];
        var (corner, heart, teeth) = (v.Between(2, 4), v.Next(3), v.Pick(2, 3));
        v.Say("a stepped carpet medallion with a toothed edge", "східчастий килимовий медальйон із зубчастим краєм");
        p.Cells(8, (x, y, _) =>
        {
            var d = Math.Max(x, y) + (Math.Min(x, y) / 2);
            if (d > 8)
            {
                var e = 14 - x - y;
                return e < corner ? threads[1] : e == corner ? c.Line : null;
            }

            return d switch
            {
                8 => Math.Min(x, y) % teeth == 0 ? threads[0] : null,
                7 or 6 => threads[0],
                5 => c.Ground,
                4 => threads[1],
                3 => heart == 0 ? threads[1] : c.Ground,
                2 => heart == 1 ? threads[2] : c.Line,
                1 => threads[2],
                _ => heart == 2 ? c.Ground : threads[0],
            };
        });
    }

    public static void Horodok(Pen p, Paint c, Seed v)
    {
        switch (v.Variant(0, 2, 1, 2))
        {
            case 0:
                v.Say("half-moons back to back around a rhombus", "півмісяці спинками до ромба");
                foreach (var angle in new[] { 45, 135, 225, 315 })
                {
                    p.Crescent(c.Main, angle + 180, -8.4, 6.6, 0.5);
                }

                p.Rhombus(c.Second, 5.2);
                p.Rhombus(c.Ground, 3.4);
                p.Rhombus(c.Accent, 1.9);
                break;
            case 1:
                v.Say("half-moons that close into a ring", "півмісяці, що змикаються в коло");
                foreach (var angle in new[] { 0, 90, 180, 270 })
                {
                    p.Crescent(angle % 180 == 0 ? c.Main : c.Second, angle, 5.6, 5.6, 0.45);
                }

                p.Rhombus(c.Main, 4.4);
                p.Rhombus(c.Ground, 2.8);
                p.Rhombus(c.Accent, 1.6);
                p.Corners(c.Accent, 3.6);
                break;
            default:
                v.Say("a snake chain between half-moons", "«вужик» між півмісяцями");
                foreach (var x in new[] { -8, 0, 8 })
                {
                    p.At(x, -6.4).Crescent(c.Second, 0, 0, 3.8, 0.42);
                    p.At(x, 6.4).Crescent(c.Second, 180, 0, 3.8, 0.42);
                }

                p.Line(c.Main, 2, (-12, -2.6), (-8, 2.6), (-4, -2.6), (0, 2.6), (4, -2.6), (8, 2.6), (12, -2.6));
                foreach (var x in new[] { -8, 0, 8 })
                {
                    p.Rhombus(c.Accent, 1.5, x, -2);
                }

                foreach (var x in new[] { -4, 4 })
                {
                    p.Rhombus(c.Accent, 1.5, x, 2);
                }

                break;
        }
    }

    public static void Lizhnyk(Pen p, Paint c, Seed v)
    {
        string[] wool = [c.Main, c.Ground, c.Second, c.Accent];
        var (shift, steep, start) = (v.Next(4), v.Pick(1, 1, 2), v.Pick(2, 3));
        if (v.Figure == PatternFigure.Triangular) steep = 2;
        if (v.Figure == PatternFigure.Square) steep = 1;
        start = steep == 2 ? 2 : start;
        v.Say(steep == 1 ? "wide stepped rhombuses" : "tall stepped waves", steep == 1 ? "широкі східчасті ромби" : "високі східчасті хвилі");
        p.Cells(8, (x, y, _) =>
        {
            var ring = (x + y / steep) / start;
            if (ring == 0 && start == 2 && steep == 1) ring = 1;
            return wool[(ring + shift) % 4];
        });
        if (start == 2 && steep == 1) p.Rhombus(wool[shift], 3);
    }

    /// <summary>The eight-petal rose: two slanted petals in every quarter.</summary>
    public static void Rose(Pen p, string first, string second, double slant, double length)
    {
        const double Gap = 0.45;
        p.Fold(first, (Gap, Gap * 2.4), (slant, slant + (Gap * 1.4)), (slant, slant + length), (Gap, length + (Gap * 2.4)));
        p.Fold(second, (Gap * 2.4, Gap), (slant + (Gap * 1.4), slant), (slant + length, slant), (length + (Gap * 2.4), Gap));
    }

    /// <summary>Triangles along the four sides of a rhombus. A negative height turns them inward.</summary>
    private static void Teeth(Pen p, string color, double radius, int count, double height)
    {
        foreach (var angle in new[] { 0, 90, 180, 270 })
        {
            var side = p.At(0, 0, 1, angle);
            var part = 1.0 / count;
            for (var index = 0; index < count; index++)
            {
                (double X, double Y) On(double t) => (radius * t, -radius * (1 - t));
                var (from, to, tip) = (On(index * part), On((index + 1) * part), On((index + 0.5) * part));
                var push = height / Math.Sqrt(2);
                side.Polygon(color, from, (tip.X + push, tip.Y - push), to);
            }
        }
    }
}
