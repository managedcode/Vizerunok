namespace ManagedCode.Vizerunok.Drawing;

internal static partial class Painted
{
    private delegate void Motif(Pen pen, Paint paint, Seed seed);

    private sealed record SchoolArt(Motif Main, Motif? Side = null);
    private static readonly Dictionary<string, SchoolArt> Art = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = new(PetrykivkaMain, PetrykivkaSide),
        ["kosiv"] = new(KosivMain, KosivSide),
        ["samchykivka"] = new(SamchykivkaMain, SamchykivkaSide),
        ["trypillia"] = new(TrypilliaMain, TrypilliaSide),
        ["ornek"] = new(OrnekMain, OrnekSide),
        ["yavoriv"] = new(YavorivMain, YavorivSide),
        ["sorokoklyn"] = new(SorokoklynMain, SorokoklynSide),
        ["opishnia"] = new(OpishniaMain, OpishniaSide),
        ["vytynanka"] = new(VytynankaMain, VytynankaSide),
        ["ruzha"] = new(RuzhaMain, RuzhaSide),
        ["bubnivka"] = new(BubnivkaMain, BubnivkaSide),
        ["lemko"] = new(LemkoMain, LemkoSide),
        ["krolevets"] = new(Stitched.Krolevets),
        ["hutsul"] = new(Stitched.Hutsul),
        ["podillia"] = new(Stitched.Podillia),
        ["boiko"] = new(Stitched.Boiko),
        ["volyn"] = new(Stitched.Volyn),
        ["borshchiv"] = new(Stitched.Borshchiv),
        ["polissia"] = new(Stitched.Polissia),
        ["chernihiv"] = new(Stitched.Chernihiv),
        ["poltava"] = new(Stitched.Poltava),
        ["kylym"] = new(Stitched.Kylym),
        ["horodok"] = new(Stitched.Horodok),
        ["lizhnyk"] = new(Stitched.Lizhnyk),
    };

    internal static DrawingResult Draw(string school, string name, PatternOptions options)
    {
        var scene = new Scene(school, name, options);
        var key = school + "/" + name;
        var paint = new Seed(key).Next(scene.Paints.Length);
        if (Motifs.Schools[school].Whole)
        {
            Labels.Abstract(scene.Notes, school, scene.Design.Main);
            var body = Abstract.Tile(school, scene.Design.Main, options.EffectiveRoundness, options.Calm, natural: true);
            scene.Add(body, paint, 12, 12);
            return scene.Finish(new("a single square", "один квадрат"));
        }

        var main = DrawMotif(school, name, scene.Design, options, scene.Notes, side: false);
        scene.Add(main, paint, 12, 12, Art[school].Side is null ? 1 : 0.98);
        return scene.Finish(new("one motif filling the square", "один мотив на весь квадрат"));
    }

    internal static string DrawMotif(string school, string name, Design design, PatternOptions options, List<LocalizedText> notes, bool side)
    {
        var art = Art[school];
        var canvas = new Canvas(options.EffectiveRoundness, side ? options.Calm : 0);
        var figure = side || Motifs.Schools[school].Count(options.Figure) == 0 ? PatternFigure.Any : options.Figure;
        var seed = new Seed(school + "/" + name + (side ? "/side" : "/main"), notes,
            role: side ? design.Side : design.Main, figure: figure);
        var pen = new Pen(canvas, side && art.Side is not null ? -11.5 : 0, 0);
        (side ? art.Side ?? art.Main : art.Main)(pen, Paint.Roles, seed);
        Labels.Natural(notes, school, side, seed.First);
        return canvas.Body();
    }

}
