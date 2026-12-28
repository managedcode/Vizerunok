namespace ManagedCode.Vizerunok.Drawing;

internal static class Abstract
{
    private static readonly Cache<(string School, int Motif, double Round, double Calm, bool Natural), string> Tiles = new(1024);

    internal static string Tile(string school, int index, double roundness, double calm, bool natural = false) =>
        Tiles.Get((school, index, roundness, calm, natural), static key =>
        {
            var canvas = new Canvas(key.Round);
            Motifs.Schools[key.School].Draw[key.Motif](new T(canvas, key.Round, key.Calm, key.Natural));
            return canvas.Body();
        });

    internal static DrawingResult Draw(string school, string name, PatternOptions options)
    {
        var scene = new Scene(school, name, options);
        var alphabet = Motifs.Schools[school];
        var seed = new Seed(school + "/" + name, separator: '#');
        var paints = scene.Paints.Length;
        var (a, b, c, layout) = scene.Design;
        seed.Skip(3);
        var p = seed.Next(paints);
        var q = (p + 1 + seed.Next(paints - 1)) % paints;
        var r = paints > 2 ? (q + 1) % paints : p;
        var calm = options.Calm >= 0.5;
        seed.Skip(calm ? 4 : 1);
        if (calm && paints > 2)
        {
            var remaining = Enumerable.Range(0, paints).Where(i => i != p && i != q).ToArray();
            r = seed.Pick<int>(remaining);
        }

        var guided = options.Figure != PatternFigure.Any && alphabet.Count(options.Figure) > 0;
        var used = new HashSet<int>();
        void Place(int motif, int paint, double x, double y, double width, bool flip = false, Window? window = null)
        {
            if (used.Add(motif)) Labels.Abstract(scene.Notes, school, motif);
            var body = Tile(school, motif, options.EffectiveRoundness, options.Calm);
            // Leave a gap between rings if the outline would merge into the main colour.
            if ((school == "ruzha" && motif == 2 || calm && school == "kylym")
                && scene.Paints[paint].Main == scene.Paints[paint].Line)
            {
                body = body.Replace("@4", "@0", StringComparison.Ordinal);
            }
            var box = window ?? Window.Full;
            var scale = width / box.Width;
            scene.Add(body, paint, x + width / 2, y + box.Height * scale / 2, scale, flip,
                clip: true, fill: true, window: window);
        }

        DrawingResult Crops(int columns, int rows, int size)
        {
            var allowed = alphabet.Allowed(options.Figure, false);
            for (var j = 0; j < rows; j++)
            {
                for (var i = 0; i < columns; i++)
                {
                    var motif = seed.Pick<int>(allowed);
                    if (i == columns - 1 && j == rows - 1 && used.Count == 1 && allowed.Length > 1 && used.Contains(motif))
                    {
                        motif = allowed.First(m => m != motif);
                    }
                    var paint = seed.Next(paints);
                    var h = seed.Next(2) * 2 - 1;
                    var v = seed.Next(2) * 2 - 1;
                    var crop = guided ? alphabet.Quarter.Contains(motif) : school != "vytynanka" || motif > 1;
                    Place(motif, paint, i * size, j * size, size, window: crop ? Window.Edge(h, v) : null);
                }
            }

            return scene.Finish(new("a patchwork of enlarged details", "мозаїка зі збільшених фрагментів"));
        }

        switch (options.Shape)
        {
            case PatternShape.Tile:
                Place(a, p, 0, 0, 24);
                return scene.Finish(new("a single square", "один квадрат"));
            case PatternShape.Strip:
                for (var i = 0; i < 18; i++)
                {
                    var m = calm ? (i % 3) switch { 0 => a, 1 => b, _ => c } : (i % 4) switch { 1 => b, 3 => c, _ => a };
                    var paint = calm ? (i % 3) switch { 0 => p, 1 => q, _ => r } : (i % 4) switch { 0 => p, 2 => r, _ => q };
                    Place(m, paint, 24 * i, 0, 24, !calm && i % 4 == 2);
                }

                return scene.Finish(new("a band of eighteen squares", "смуга з вісімнадцяти квадратів"));
            case PatternShape.Card:
                if (calm) return CalmCard();
                if (layout > 2 && !alphabet.Woven && !alphabet.Whole) return Crops(6, 2, 12);
                if (layout % 2 != 0)
                {
                    Place(a, p, 0, 0, 24);
                    Place(a, p, 48, 0, 24, true);
                    for (var i = 0; i < 2; i++)
                    {
                        for (var j = 0; j < 2; j++)
                        {
                            var odd = i != j;
                            Place(odd ? b : c, odd ? q : r, 24 + i * 12, j * 12, 12, i == 1);
                        }
                    }
                    return scene.Finish(new("four small squares between two large ones", "чотири малі квадрати між двома великими"));
                }

                Place(a, p, 0, 0, 24);
                Place(b, q, 24, 0, 24);
                Place(a, p, 48, 0, 24, true);
                return scene.Finish(new("a row of three with mirrored ends", "три квадрати із дзеркально відбитими краями"));
        }

        if (calm) return CalmCover();
        if (alphabet.Whole && (layout == 3 || school is "plakhta" or "mosiazh" or "kobolchyn"))
        {
            // A band of thumbnail crops loses the texture of a collar or a carpet.
            // Keep the main panel large and repeat its companions at half size.
            Place(a, p, 0, 0, 36);
            Place(a, p, 36, 36, 36, true);
            for (var i = 0; i < 2; i++)
            {
                for (var j = 0; j < 2; j++)
                {
                    var (motif, paint) = i == j ? (b, q) : (c, r);
                    Place(motif, paint, 36 + i * 18, j * 18, 18, true);
                    Place(motif, paint, i * 18, 36 + j * 18, 18);
                }
            }
            return scene.Finish(new("two large squares on a diagonal and eight small ones", "два великі квадрати по діагоналі та вісім малих"));
        }
        if (layout == 4 && !alphabet.Woven && !alphabet.Whole) return Crops(4, 4, 18);
        if (layout is 0 or 4)
        {
            if (guided ? alphabet.Quarter.Contains(c) && alphabet.Central.Contains(b)
                : !alphabet.Whole && school != "vytynanka" && !(school == "krolevets" && (b == 0 || c == 0)))
            {
                return Lattice(a, b, c);
            }
            layout = 1;
        }
        if (layout == 2) return Rim();

        if (layout == 1)
        {
            for (var i = 0; i < 4; i++)
            {
                for (var j = 0; j < 4; j++)
                {
                    var rank = Math.Min(i, 3 - i) + Math.Min(j, 3 - j);
                    Place(rank == 0 ? a : rank == 1 ? b : c, rank == 0 ? p : rank == 1 ? q : r, i * 18, j * 18, 18, i > 1);
                }
            }
            return scene.Finish(new("a mirrored quilt of sixteen squares", "шістнадцять квадратів із дзеркальною симетрією"));
        }

        foreach (var y in new[] { 0, 60 })
        {
            for (var i = 0; i < 6; i++) Place(b, q, i * 12, y, 12, i > 2);
            for (var i = 0; i < 12; i++) Place(c, r, i * 6, y == 0 ? 12 : 54, 6);
        }
        Place(a, p, 0, 18, 36);
        Place(a, p, 36, 18, 36, true);
        return scene.Finish(new("a mirrored pair between narrow bands", "дзеркальна пара між вузькими смугами"));

        DrawingResult Lattice(int centre, int edge, int corner)
        {
            // Reflect the right corners. Successive quarter turns form a pinwheel.
            for (var i = 0; i < 3; i++)
            {
                for (var j = 0; j < 3; j++)
                {
                    var rank = (i == 1 ? 1 : 0) + (j == 1 ? 1 : 0);
                    var motif = rank == 1 ? edge : rank == 0 ? corner : centre;
                    var paint = rank == 1 ? q : rank == 0 ? r : p;
                    Place(motif, paint, i * 36 - 18, j * 36 - 18, 36, i == 2);
                }
            }
            return scene.Finish(new("a lattice extending beyond the edges", "сітка, що продовжується за краями квадрата"));
        }

        DrawingResult Rim()
        {
            Place(a, p, 0, 0, 48);
            (int X, int Y)[] rim = [(2, 0), (2, 1), (2, 2), (1, 2), (0, 2)];
            for (var i = 0; i < rim.Length; i++)
            {
                Place(i % 2 == 0 ? b : c, i % 2 == 0 ? q : r, rim[i].X * 24, rim[i].Y * 24, 24, !calm && i < 3);
            }
            return scene.Finish(new("one large square edged by five small ones", "один великий квадрат і п’ять малих уздовж двох боків"));
        }

        (int First, int Last) Companions(int centre)
        {
            var others = new[] { a, b, c }.Where(m => m != centre).Distinct().ToArray();
            return (others.Length > 0 ? others[0] : centre, others.Length > 1 ? others[1] : centre);
        }

        DrawingResult CalmCard()
        {
            int[] roles = [a, b, c];
            var middle = roles.FirstOrDefault(layout == 4 ? alphabet.Quarter.Contains : alphabet.Central.Contains, -1);
            if (layout == 0 || middle < 0)
            {
                Place(a, p, 0, 0, 24);
                Place(b, q, 24, 0, 24);
                Place(c, r, 48, 0, 24, true);
                return scene.Finish(new("a row of three squares", "три квадрати в ряд"));
            }

            var (first, last) = Companions(middle);
            if (layout == 1)
            {
                Place(middle, p, 0, 0, 12, window: Window.Edge(1, 0));
                Place(first, q, 12, 0, 24);
                Place(last, r, 36, 0, 24, true);
                Place(middle, p, 60, 0, 12, window: Window.Edge(-1, 0));
                return scene.Finish(new("two squares between matching halves", "два квадрати між половинками одного мотиву"));
            }
            if (layout == 4)
            {
                Place(first, q, 0, 0, 24);
                seed.Skip(paints > 2 ? 1 : 2);
                Place(middle, p, 24, 0, 24, window: Window.Edge(seed.Coin() ? -1 : 1, 1));
                Place(last, r, 48, 0, 24);
                return scene.Finish(new("a magnified quarter between two squares", "збільшена чверть мотиву між двома квадратами"));
            }

            Place(middle, p, layout == 2 ? 0 : 24, 0, 48, window: Window.Middle);
            var x = layout == 2 ? 48 : 0;
            if (last == middle)
            {
                Place(first, q, x, 0, 24);
            }
            else
            {
                // Both companions fit beside the enlarged motif without cutting either one.
                Place(first, q, x, 0, 12);
                Place(last, r, x + 12, 0, 12);
                Place(last, r, x, 12, 12);
                Place(first, q, x + 12, 12, 12);
            }
            return scene.Finish(new("a wide detail beside a square panel", "широкий фрагмент поруч із квадратним панно"));
        }

        DrawingResult CalmCover()
        {
            int[] roles = [a, b, c];
            var quarter = roles.FirstOrDefault(alphabet.Quarter.Contains, -1);
            var middle = roles.FirstOrDefault(alphabet.Central.Contains, -1);
            if (layout == 0 && quarter >= 0)
            {
                // Only a quarter survives at the corners and half a tile along each edge.
                var (first, last) = Companions(quarter);
                if (alphabet.Central.Contains(first)) return Lattice(last, first, quarter);
                if (alphabet.Central.Contains(last)) return Lattice(first, last, quarter);
            }
            if (layout == 1 && quarter >= 0)
            {
                var fourth = Enumerable.Range(0, paints).FirstOrDefault(i => i != p && i != q && i != r, p);
                Place(a, p, 0, 0, 36);
                Place(b, q, 36, 0, 36);
                Place(c, r, 0, 36, 36);
                Place(quarter, fourth, 36, 36, 36, window: Window.Edge(-1, -1));
                return scene.Finish(new("three squares and one enlarged quarter", "три квадрати й одна збільшена чверть мотиву"));
            }
            if (layout is 0 or 2 || middle < 0) return Rim();
            if (layout == 4)
            {
                Place(middle, p, 0, 0, 72);
                return scene.Finish(new("one motif filling the square", "один мотив на весь квадрат"));
            }

            var (left, right) = Companions(middle);
            Place(middle, p, 0, 0, 72, window: Window.Middle);
            Place(left, q, 0, 36, 36);
            Place(right, r, 36, 36, 36);
            return scene.Finish(new("a wide detail above two squares", "широкий фрагмент над двома квадратами"));
        }
    }
}
