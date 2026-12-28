namespace ManagedCode.Vizerunok.Drawing;

// A complete motif in the same 24-unit space for both styles. Keep cuts, thread
// and highlights in the indexed paths so they participate in contact checks.
internal sealed partial class Stamp(Pen pen, bool natural, double calm, double roundness)
{
    private const string Ground = "@0", Main = "@1", Second = "@2", Light = "@3", Trim = "@4";
    private readonly Pen _p = pen;
    private readonly bool _natural = natural;
    private readonly bool _busy = calm < 0.5;
    private readonly bool _fine = natural && calm < 0.5;
    private readonly double _round = roundness;

    internal static DrawingResult Compose(Scene scene, string school, int paint, PatternOptions options)
    {
        var (main, side, detail, _) = scene.Design;
        void Place(int index, double x, double y, double scale = 1, bool mirror = false)
        {
            Labels.Abstract(scene.Notes, school, index);
            var body = Abstract.Tile(school, index, options.EffectiveRoundness, options.Calm, natural: true);
            scene.Add(body, paint, x, y, scale, mirror, clip: true);
        }

        switch (options.Shape)
        {
            case PatternShape.Tile:
                Place(main, 12, 12);
                return scene.Finish(new("a single square", "один квадрат"));
            case PatternShape.Strip:
                for (var i = 0; i < 18; i++) Place(i % 2 == 0 ? main : side, 12 + 24 * i, 12);
                return scene.Finish(new("a band of alternating motifs", "смуга з двома мотивами, що чергуються"));
            case PatternShape.Card:
                Place(side, 12, 12);
                Place(main, 36, 12);
                Place(side, 60, 12, mirror: true);
                return scene.Finish(new("three motifs with mirrored ends", "три мотиви із дзеркально відбитими краями"));
        }

        if (school is "kryvulka" or "kobolchyn" or "rizba" or "mosiazh" || options.Calm >= 0.5)
        {
            Place(main, 36, 36, 3);
            return scene.Finish(new("one motif filling the square", "один мотив на весь квадрат"));
        }

        if (school is "plakhta" or "kots" or "vybiika")
        {
            for (var row = 0; row < 3; row++)
            {
                for (var col = 0; col < 3; col++)
                {
                    var index = row == 1 && col == 1 ? main : (row + col) % 2 == 0 ? detail : side;
                    Place(index, 12 + 24 * col, 12 + 24 * row);
                }
            }
            return scene.Finish(new("nine blocks in alternating rows", "дев’ять квадратів у шаховому порядку"));
        }

        if (school is "panianky" or "gagauz")
        {
            // Reserve the middle for the requested figure. The corners form
            // mirrored pairs, with a different scale from the centre.
            Place(main, 36, 36, 1.68);
            foreach (var x in new[] { 8, 64 })
            {
                Place(side, x, 12, 0.65, x > 36);
                Place(side, x, 60, 0.65, x > 36);
                Place(detail, x, 36, 0.55, x > 36);
            }
            Place(detail, 36, 7.5, 0.62);
            Place(detail, 36, 64.5, 0.62);
            return scene.Finish(new("a central figure surrounded by eight smaller ones", "центральний мотив в оточенні восьми менших"));
        }

        Place(main, 36, 36, 2);
        for (var i = 0; i < 6; i++)
        {
            Place(i % 2 == 0 ? side : detail, 6 + i * 12, 6, 0.5);
            Place(i % 2 == 0 ? detail : side, 6 + i * 12, 66, 0.5, true);
        }
        return scene.Finish(new("a large motif between two bands", "великий мотив між двома смугами"));
    }

    private static void Star(Pen p, string ink, int points, double radius, double inner)
    {
        var vertices = new (double, double)[points * 2];
        for (var i = 0; i < vertices.Length; i++)
            vertices[i] = Pen.Polar(i % 2 == 0 ? radius : inner, i * 180d / points);
        p.Polygon(ink, vertices);
    }

    private static void Box(Pen p, string ink, double r) =>
        p.Polygon(ink, (-r, -r), (r, -r), (r, r), (-r, r));
}
