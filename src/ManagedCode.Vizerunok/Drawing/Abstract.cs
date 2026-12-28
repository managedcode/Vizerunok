namespace ManagedCode.Vizerunok.Drawing;

internal static class Abstract
{
    private static readonly Cache<(string School, int Motif, double Round, double Calm), string> Tiles = new(1024);

    internal static string Tile(string school, int index, double roundness, double calm) =>
        Tiles.Get((school, index, roundness, calm), static key =>
        {
            var canvas = new Canvas();
            Motifs.Schools[key.School].Draw[key.Motif](new T(canvas, key.Round, key.Calm));
            return canvas.Body();
        });

    internal static DrawingResult Draw(string school, string name, PatternOptions options)
    {
        var scene = new Scene(school, name, options);
        var alphabet = Motifs.Schools[school];
        var seed = new Seed(school + "/" + name, separator: '#');
        var count = alphabet.Draw.Length;
        var paints = scene.Paints.Length;
        var (a, b, c, layout) = scene.Design;
        seed.Skip(3);
        var p = seed.Next(paints);
        var q = (p + 1 + seed.Next(paints - 1)) % paints;
        var r = paints > 2 ? (q + 1) % paints : p;
        var calm = options.Calm >= 0.5;
        seed.Skip(calm ? 4 : 1);

        var radial = alphabet.Radial.Contains(a);
        var used = new HashSet<int>();
        void Place(int motif, int paint, double x, double y, double size, bool flip = false, int h = 0, int v = 0)
        {
            if (used.Add(motif)) Labels.Abstract(scene.Notes, school, motif);
            var body = Tile(school, motif, options.Roundness, options.Calm);
            // The ring is negative space when its ink matches the rays.
            if (school == "ruzha" && motif == 2 && scene.Paints[paint].Main == scene.Paints[paint].Line)
            {
                body = body.Replace("@4", "@0", StringComparison.Ordinal);
            }
            scene.Add(body, paint, x + size / 2, y + size / 2, size / (h == 0 ? 24 : 12), flip,
                h: h, v: v, clip: true, groundSize: size);
        }

        DrawingResult Crops(int columns, int rows, int size)
        {
            // A cut may magnify a detail, but must never sever a bird or tree.
            for (var j = 0; j < rows; j++)
            {
                for (var i = 0; i < columns; i++)
                {
                    var motif = seed.Next(count);
                    var paint = seed.Next(paints);
                    var h = seed.Next(2) * 2 - 1;
                    var v = seed.Next(2) * 2 - 1;
                    if (school == "vytynanka" && motif is 0 or 1)
                    {
                        h = v = 0;
                    }
                    Place(motif, paint, i * size, j * size, size, h: h, v: v);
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
                    var m = calm ? (i % 2 == 0 ? a : b) : (i % 4) switch { 1 => b, 3 => c, _ => a };
                    var paint = calm ? (i % 3) switch { 0 => p, 1 => q, _ => r } : (i % 4) switch { 0 => p, 2 => r, _ => q };
                    Place(m, paint, 24 * i, 0, 24, !calm && i % 4 == 2);
                }

                return scene.Finish(new("a band of eighteen squares", "смуга з вісімнадцяти квадратів"));
            case PatternShape.Card:
                if (!calm && layout > 2 && !alphabet.Woven) return Crops(6, 2, 12);
                if (calm && layout == 3 && radial)
                {
                    var side = seed.Next(2) * 2 - 1;
                    for (var i = 0; i < 3; i++) Place(a, i == 1 ? q : p, i * 24, 0, 24, h: i == 1 ? 1 : -1, v: side);
                    return scene.Finish(new("three close views of the same motif", "три збільшені фрагменти одного мотиву"));
                }

                if (!calm && layout % 2 != 0)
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

                var end = calm && layout == 2 ? b : a;
                Place(end, p, 0, 0, 24);
                Place(calm && layout is 1 or 2 ? a : b, q, 24, 0, 24);
                Place(end, p, 48, 0, 24, true);
                return scene.Finish(new("a row of three with mirrored ends", "три квадрати із дзеркально відбитими краями"));
        }

        if (layout == 4 && !alphabet.Woven) return Crops(4, 4, 18);
        if (layout is 0 or 4 && (school == "vytynanka" || school == "krolevets" && (b == 0 || !calm && c == 0 || calm && a == 0)))
        {
            layout = 1;
        }
        if (layout is 0 or 4)
        {
            // Only horizontal reflection, never successive quarter turns.
            for (var i = 0; i < 3; i++)
            {
                for (var j = 0; j < 3; j++)
                {
                    var rank = (i == 1 ? 1 : 0) + (j == 1 ? 1 : 0);
                    var motif = rank == 1 ? b : rank == 0 && !calm ? c : a;
                    var paint = rank == 1 ? q : rank == 0 && !calm ? r : p;
                    Place(motif, paint, i * 36 - 18, j * 36 - 18, 36, i == 2);
                }
            }

            return scene.Finish(new("a lattice extending beyond the edges", "сітка, що продовжується за краями квадрата"));
        }

        if (layout == 2)
        {
            Place(a, p, 0, 0, 48);
            (int X, int Y)[] rim = [(2, 0), (2, 1), (2, 2), (1, 2), (0, 2)];
            for (var i = 0; i < rim.Length; i++)
            {
                Place(calm || i % 2 == 0 ? b : c, i % 2 == 0 ? q : r, rim[i].X * 24, rim[i].Y * 24, 24, !calm && i < 3);
            }
            return scene.Finish(new("one large square edged by five small ones", "один великий квадрат і п’ять малих уздовж двох боків"));
        }

        if (calm)
        {
            var sign = layout == 3 && radial ? seed.Next(2) * 2 - 1 : 0;
            for (var i = 0; i < 2; i++)
            {
                for (var j = 0; j < 2; j++)
                {
                    var m = layout == 1 && i != j ? b : a;
                    var paint = i != j ? q : sign != 0 && i == 1 ? r : p;
                    Place(m, paint, i * 36, j * 36, 36, sign == 0 && i == 1, i == 0 ? sign : -sign, j == 0 ? sign : -sign);
                }
            }
            return scene.Finish(new("four squares facing one another", "чотири квадрати, обернені один до одного"));
        }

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
    }
}
