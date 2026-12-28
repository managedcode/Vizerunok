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
        var seed = new Seed(school + "/" + name, separator: '#');
        seed.Skip(3);
        var paint = seed.Next(scene.Paints.Length);
        var motif = scene.Design.Main;
        Labels.Abstract(scene.Notes, school, motif);
        var body = Tile(school, motif, options.EffectiveRoundness, options.Calm);
        if ((school == "ruzha" && motif == 2 || options.Calm >= 0.5 && school == "kylym")
            && scene.Paints[paint].Main == scene.Paints[paint].Line)
            body = body.Replace("@4", "@0", StringComparison.Ordinal);

        scene.Add(body, paint, 12, 12);
        return scene.Finish(new("a single square", "один квадрат"));
    }
}
