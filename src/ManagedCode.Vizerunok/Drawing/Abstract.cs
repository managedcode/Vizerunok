namespace ManagedCode.Vizerunok.Drawing;

internal static class Abstract
{
    private static readonly Cache<(Alphabet School, int Motif, double Round, double Calm, bool Natural, string Form, bool Split, bool HeavyThread), string> Tiles = new(1024);

    internal static string Tile(string school, int index, double roundness, double calm, bool natural = false) =>
        Tile(Schools.Get(school), index, roundness, calm, natural);

    internal static string Tile(School school, int index, double roundness, double calm, bool natural = false, string form = "tile", bool split = false, bool heavyThread = false)
    {
        // Counted cells in the same picture have identical paths for every
        // calmness. Small and full tiles often select the same drawing.
        var motif = school.Art.Draw[index];
        if (!natural && motif.Pictures.Count == 1 && motif.Pictures["tile"].Parts is [{ Cells: not null }])
        {
            calm = 0;
            form = "tile";
        }
        return Tiles.Get((school.Art, index, roundness, calm, natural, form, split, heavyThread), static key =>
        {
            var canvas = new Canvas(key.Round) { SplitStitches = key.Split, HeavyThread = key.HeavyThread };
            key.School.Draw[key.Motif].Render(canvas, key.Calm, key.Natural, key.School.Pen, key.Form);
            var body = canvas.Body();
            if (!key.Natural && key.Round == 0 && key.School.Draw[key.Motif].Pictures is { Count: 1 } pictures &&
                pictures["tile"].Parts is [{ Cells: { } cells }])
                return Scene.MeasureGrid(body, cells, key.Split);
            return Scene.Reuse(body);
        });
    }

    internal static DrawingResult Draw(School school, string name, PatternOptions options)
    {
        var scene = new Scene(school, name, options);
        var seed = new Seed(school.Key + "/" + name, separator: '#');
        seed.Skip(3);
        var paint = seed.Next(scene.Paints.Length);
        var motif = scene.Design.Main;
        Labels.Abstract(scene.Notes, school, motif);
        var body = Tile(school, motif, options.EffectiveRoundness, options.Calm);
        if (school.Art.Draw[motif].Cut(options.Calm)
            && scene.Paints[paint].Main == scene.Paints[paint].Line)
            body = body.Replace("@4", "@0", StringComparison.Ordinal);

        scene.Add(body, paint, 12, 12);
        return scene.Finish(new("a single square", "один квадрат"));
    }
}
