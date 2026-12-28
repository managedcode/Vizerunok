namespace ManagedCode.Vizerunok.Drawing;

internal static partial class Painted
{
    private delegate void Motif(Pen pen, Paint paint, Seed seed);

    private sealed record SchoolArt(Motif Main, Motif? Side = null, int Border = 0);
    private static readonly Dictionary<string, SchoolArt> Art = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = new(PetrykivkaMain, PetrykivkaSide),
        ["kosiv"] = new(KosivMain, KosivSide, 1),
        ["samchykivka"] = new(SamchykivkaMain, SamchykivkaSide, 3),
        ["trypillia"] = new(TrypilliaMain, TrypilliaSide, 3),
        ["ornek"] = new(OrnekMain, OrnekSide, 2),
        ["yavoriv"] = new(YavorivMain, YavorivSide, 2),
        ["sorokoklyn"] = new(SorokoklynMain, SorokoklynSide, 1),
        ["opishnia"] = new(OpishniaMain, OpishniaSide, 3),
        ["vytynanka"] = new(VytynankaMain, VytynankaSide, 1),
        ["ruzha"] = new(RuzhaMain, RuzhaSide, 1),
        ["bubnivka"] = new(BubnivkaMain, BubnivkaSide, 2),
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
        if (Motifs.Schools[school].Whole) return Stamp.Compose(scene, school, paint, options);
        var art = Art[school];
        var sewn = art.Side is null;
        var calm = options.Calm >= 0.5;
        var main = DrawMotif(school, name, scene.Design, options, scene.Notes, side: false);
        if (options.Shape == PatternShape.Tile || (school == "boiko" && options.Shape == PatternShape.Cover))
        {
            scene.Add(main, paint, scene.Width / 2, scene.Height / 2, scene.Width / 24d * (sewn ? 1 : 0.98));
            return scene.Finish(new("one motif filling the square", "один мотив на весь квадрат"));
        }

        var side = school == "boiko" && !(calm && options.Shape == PatternShape.Card) ? main : DrawMotif(school, name, scene.Design, options, scene.Notes, side: true);
        if (options.Shape == PatternShape.Card)
        {
            scene.Add(side, paint, 12, 12, flip: !sewn, clip: sewn);
            scene.Add(side, paint, 60, 12, clip: sewn);
            scene.Add(main, paint, 36, 12, clip: sewn);
            return scene.Finish(new("a central motif between two side panels", "центральний мотив і два бічні"));
        }
        if (options.Shape == PatternShape.Strip)
        {
            for (var i = 0; i < 18; i++)
            {
                scene.Add(i % 2 == 0 ? main : side, paint, i * 24 + (sewn || i % 2 == 0 ? 12 : 12.5), 12, clip: sewn);
            }
            return scene.Finish(new("a band of alternating motifs", "смуга з двома мотивами, що чергуються"));
        }
        if (sewn)
        {
            scene.Add(main, paint, 36, 36, 2, clip: true);
            for (var i = 0; i < 6; i++)
            {
                var t = 6 + 12 * i;
                foreach (var edge in new[] { 6, 66 })
                {
                    scene.Add(side, paint, t, edge, 0.5, clip: true);
                    if (i is > 0 and < 5) scene.Add(side, paint, edge, t, 0.5, clip: true);
                }
            }
            return scene.Finish(new("a broad centre framed by twenty small squares", "великий центральний мотив в обрамленні з двадцяти малих квадратів"));
        }

        if (school == "vytynanka")
        {
            foreach (var y in new[] { 15.5, 58 })
            {
                scene.Add(side, paint, 56.78, y, 0.72);
                scene.Add(side, paint, 15.22, y, 0.72, true);
            }
            scene.Add(main, paint, 36, 36, 1.75);
        }
        else
        {
            // Reflect the second diagonal. Four identical turned branches
            // would give the frame a direction of rotation.
            foreach (var turn in new[] { 45, 135, 225, 315 })
            {
                var mirror = turn is 135 or 315;
                var (x, y) = T.Rotate(19 + 11.5 * 0.95, 0, turn);
                scene.Add(side, paint, 36 + x, 36 + y, 0.95, mirror, mirror ? turn + 180 : turn);
            }
            scene.Add(main, paint, 36, 36, 1.85);
        }

        var border = Border(art.Border, options.EffectiveRoundness, calm);
        for (var i = 0; i < 4; i++) scene.Add(border, paint, 36, 36, turn: i * 90, size: 72);
        return scene.Finish(new("a painted border with four corner motifs", "розписана облямівка й чотири кутові мотиви"));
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

    internal static bool HasBorder(string school) => Art.TryGetValue(school, out var art) && art.Side is not null;

    internal static string Border(string school, double roundness, bool calm) => Border(Art[school].Border, roundness, calm);

    private static string Border(int style, double roundness, bool calm)
    {
        var canvas = new Canvas(roundness);
        var c = Paint.Roles;
        canvas.Add($"fill=\"{c.Line}\"", "M-36 -36h66v6h-66z");
        var edge = new Pen(canvas, 0, 0);
        var count = calm ? 8 : 12;
        var step = 66d / count;
        for (var index = 0; index < count; index++)
        {
            var x = -33 + index * step;
            const double Y = -33;
            switch (style)
            {
                case 0:
                    edge.Petal(index % 2 == 1 ? c.Main : c.Second, 90, -2, 2.4, 1.6, true, x, Y);
                    if (!calm) edge.Dot(c.Accent, x + step / 2, Y, 0.7);
                    break;
                case 1:
                    edge.Polygon(index % 2 == 1 ? c.Main : c.Accent, (x - 2.2, Y + 1.9), (x + 2.2, Y + 1.9), (x, Y - 1.9));
                    break;
                case 2:
                    edge.Dot(index % 2 == 1 ? c.Second : c.Accent, x, Y, 1.6);
                    break;
                default:
                    x = -36 + (index + 0.5) * step;
                    edge.Curve(c.Accent, 0.8, (x - step / 2, Y), (x - step / 4, Y - 3.4), (x + step / 4, Y + 3.4), (x + step / 2, Y));
                    break;
            }
        }
        return canvas.Body();
    }
}
