namespace ManagedCode.Vizerunok.Drawing;

internal static class Painted
{
    internal static DrawingResult Draw(School school, string name, PatternOptions options)
    {
        var scene = new Scene(school, name, options);
        var key = school.Key + "/" + name;
        var paint = new Seed(key).Next(scene.Paints.Length);
        if (school.Art.Whole)
        {
            Labels.Abstract(scene.Notes, school, scene.Design.Main);
            var body = Abstract.Tile(school, scene.Design.Main, options.EffectiveRoundness, options.Calm, natural: true);
            scene.Add(body, paint, 12, 12);
            return scene.Finish(new("a single square", "один квадрат"));
        }

        var main = DrawMotif(school, name, scene.Design, options, scene.Notes, side: false);
        scene.Add(main, paint, 12, 12, !school.Art.Side ? 1 : 0.98);
        return scene.Finish(new("one motif filling the square", "один мотив на весь квадрат"));
    }

    internal static string DrawMotif(School school, string name, Design design, PatternOptions options, List<LocalizedText> notes, bool side)
    {
        var art = school.Art;
        var index = side ? design.Side : design.Main;
        var motif = art.Draw[index];
        if (motif.Choices.Count == 0)
        {
            Labels.Abstract(notes, school, index);
            return Abstract.Tile(school, index, options.EffectiveRoundness, options.Calm, natural: true);
        }

        var canvas = new Canvas(options.EffectiveRoundness, side ? options.Calm : 0);
        var seed = new Seed(school.Key + "/" + name + (side ? "/side" : "/main"));
        var choice = motif.Choices.GetValueOrDefault(side ? "Side" : options.Figure.ToString()) ?? motif.Choices["Any"];
        var variant = motif.Variants[choice.Select(seed)];
        variant.Picture.Render(canvas, options.Calm, true, art.Pen);
        foreach (var note in variant.Notes)
            if (!notes.Contains(note)) notes.Add(note);
        return canvas.Body();
    }
}
