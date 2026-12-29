using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal sealed partial class PatternReader
{
    private Alphabet Alphabet(Field root, MotifEntry[] motifs, Lazy<Motif[]> drawings)
    {
        var settings = root.Optional("layout") ?? default;
        if (root.Has("layout"))
            root["layout"].Only("arrangement", "repeatVariety", "bandVariety", "band", "rays", "close", "edgeToEdge",
                "checks", "pairs", "pairFirst", "focus", "calm", "central", "sharp", "side", "woven", "outlined");
        // Older files still declare these fields. Validate them on input, but
        // the size and rhythm now come from the selected composition plan.
        settings.Optional("arrangement")?.EnumValue<PatternArrangement>();
        settings.Optional("repeatVariety")?.Int(1, 5);
        settings.Optional("bandVariety")?.Int(1, 5);
        settings.Optional("band")?.OneOf("chevrons", "collar", "sea");
        settings.Optional("rays")?.OneOf("carved", "wedges");
        foreach (var flag in new[] { "close", "edgeToEdge", "checks", "pairs", "pairFirst" })
            settings.Flag(flag);

        var all = Enumerable.Range(0, motifs.Length).ToArray();
        int[] Indices(Field f)
        {
            var indices = f.Items(1).Select(i => i.Int(0, motifs.Length - 1)).ToArray();
            if (indices.Distinct().Count() != indices.Length) throw f.Error("duplicate motif index");
            return indices;
        }
        var focus = new Dictionary<PatternScheme, int[]>();
        if (settings.Optional("focus") is { } map)
        {
            foreach (var name in map.Keys())
            {
                if (!Enum.TryParse<PatternScheme>(name, out var scheme) || !Enum.IsDefined(scheme))
                    throw map.Error($"unknown scheme '{name}'");
                focus.Add(scheme, Indices(map[name]));
            }
        }
        var calm = settings.Has("calm") ? Indices(settings["calm"]) : all;
        foreach (var figure in motifs.Select(m => m.Info.Figure).Distinct().Where(f => f != PatternFigure.Any))
        {
            if (!calm.Any(i => motifs[i].Info.Figure == figure))
                throw settings.Error($"calm needs a {figure} motif");
        }

        var pen = root["pen"].OneOf("stitch", "weave", "bead", "brush", "glaze", "carve", "print", "cut", "wax");
        var counted = pen is "stitch" or "weave" or "bead";
        return new Alphabet
        {
            Order = root.Optional("order")?.Int(0, int.MaxValue) ?? int.MaxValue,
            Pen = pen,
            Entries = motifs,
            Drawings = drawings,
            Notes = _terms.Values.Select(t => t.Label).ToArray(),
            Palettes = Paints(root["palettes"], counted),
            Natural = root.Has("naturalPalettes") ? Paints(root["naturalPalettes"], counted) : null,
            Managed = root.Has("managedPalettes") ? Paints(root["managedPalettes"], counted) : null,
            Calm = calm,
            Central = settings.Has("central") ? Indices(settings["central"]) : [],
            Sharp = all.Take(settings.Optional("sharp")?.Int(1, motifs.Length) ?? motifs.Length).ToArray(),
            Side = settings.Flag("side"),
            Woven = settings.Flag("woven"),
            Outlined = settings.Flag("outlined"),
            Focus = focus,
        };
    }

    private static Paint[] Paints(Field field, bool counted) => field.Items(1).Select(p =>
    {
        p.Only("ground", "main", "second", "accent", "line", "_comment");
        string Color(string role)
        {
            var hex = p[role].Text();
            try { PatternGenerator.ValidateColor(hex); }
            catch (ArgumentException) { throw p[role].Error("expected #RRGGBB"); }
            return hex.ToLowerInvariant();
        }
        var paint = new Paint(Color("ground"), Color("main"), Color("second"), Color("accent"), Color("line"));
        if (paint.Ground == paint.Main) throw p.Error("ground and main must be different");
        if (counted) CheckTints(p, paint);
        return paint;
    }).ToArray();

    // Roles can meet across a repeat or exchange places between adjacent tiles.
    // Check the palette before contrast correction can disguise a blended edge.
    private static void CheckTints(Field field, Paint paint)
    {
        var colors = paint.Colors.Distinct(StringComparer.Ordinal).Select(hex => new Swatch(hex)).ToArray();
        foreach (var color in colors)
        {
            var tint = color.Views[0].Lab;
            if (tint.L < 0.7) continue;
            foreach (var first in colors)
            {
                var dark = first.Views[0].Lab;
                if (dark.L >= tint.L) continue;
                foreach (var last in colors)
                {
                    var light = last.Views[0].Lab;
                    if (light.L <= tint.L || light.L - dark.L < 0.25) continue;
                    var fraction = (tint.L - dark.L) / (light.L - dark.L);
                    var blend = new Lab(tint.L, dark.A + fraction * (light.A - dark.A), dark.B + fraction * (light.B - dark.B));
                    if (tint.Distance(blend) <= 0.05)
                        throw field.Error($"pale tint {color.Hex} between {first.Hex} and {last.Hex} in counted work");
                }
            }
        }
    }
}
