namespace ManagedCode.Vizerunok.Drawing;

// The lead supplies the layout and the paint lot. Each pen works in its
// original 24-unit coordinates, before the whole repeat is scaled or mirrored.
internal sealed class Mix
{
    private readonly IReadOnlyList<School> _schools;
    private readonly string _name;
    private readonly PatternOptions _options;
    private readonly Scene _scene;
    private readonly int _paint;
    private readonly Dictionary<(int Owner, bool Side), string> _bodies = [];
    private readonly List<LocalizedText>[] _notes;
    private string Lead => _schools[0].Key;
    private int LastPartner => _schools.Count - 1;
    private bool Natural => _options.Style == PatternStyle.Natural;
    private bool Calm => _options.Calm >= 0.5;

    private Mix(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        _schools = schools;
        _name = name;
        _options = options;
        _scene = new Scene(Lead, name, options);
        _notes = schools.Select(_ => new List<LocalizedText>()).ToArray();
        var seed = new Seed(Lead + "/" + name, separator: Natural ? ':' : '#');
        if (!Natural) seed.Skip(3);
        _paint = seed.Next(_scene.Paints.Length);
    }

    internal static DrawingResult Draw(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        var mix = new Mix(schools, name, options);
        var layout = options.Shape switch
        {
            PatternShape.Tile => mix.Frame(12, 6),
            PatternShape.Strip => mix.Strip(),
            PatternShape.Card => mix.Card(),
            _ => mix.Cover(),
        };
        for (var i = 0; i < schools.Count; i++)
            mix._scene.Notes.Add(Labels.Credit(schools[i], mix._notes[i]));
        return mix._scene.Finish(layout);
    }

    private string Body(int owner, bool side)
    {
        var key = _schools[owner].Key;
        var design = owner == 0 ? _scene.Design : Design.Choose(key, _name, Calm, _options.Figure);
        var notes = _notes[owner];
        if (Natural && !Motifs.Schools[key].Whole)
            return Painted.DrawMotif(key, _name, design, _options, notes, side);

        var motif = side ? design.Side : design.Main;
        Labels.Abstract(notes, key, motif);
        var body = Abstract.Tile(key, motif, _options.EffectiveRoundness, _options.Calm, Natural);
        var paint = _scene.Paints[_paint];
        if ((key == "ruzha" && motif == 2 || Calm && key == "kylym") && paint.Main == paint.Line)
            body = body.Replace("@4", "@0", StringComparison.Ordinal);
        return body;
    }

    private void Place(int owner, double x, double y, double size, bool mirror = false, bool side = false)
    {
        if (!_bodies.TryGetValue((owner, side), out var body))
        {
            body = MixInk.Apply(Body(owner, side), _schools[owner].Key, Lead, _scene.Paints[_paint]);
            _bodies.Add((owner, side), body);
        }
        // Leave the same narrow seam even around full-bleed geometric designs.
        _scene.Add(body, _paint, x, y, size / 24 * 0.96, mirror, clip: true);
    }

    private LocalizedText Strip()
    {
        for (var i = 0; i < 18; i++)
        {
            var owner = (i % 4) switch { 1 => 1, 3 => LastPartner, _ => 0 };
            Place(owner, i * 24 + 12, 12, owner == 0 ? 24 : 21, mirror: i % 4 >= 2, side: !Calm && i % 4 == 2);
        }
        return new("a band of alternating motifs", "смуга з мотивів, що чергуються");
    }

    private LocalizedText Card()
    {
        if (!Natural && !Calm && _scene.Design.Layout % 2 == 1)
        {
            Place(0, 10, 12, 20);
            Place(0, 62, 12, 20, true);
            Place(1, 28, 12, 16);
            Place(LastPartner, 44, 12, 16, true);
            return new("two motifs between mirrored ends", "два мотиви між дзеркально відбитими краями");
        }
        if (Calm)
        {
            Place(0, 36, 12, 24);
            Place(1, 12, 12, 19);
            Place(LastPartner, 60, 12, 19, true);
            return new("a central motif between two side panels", "центральний мотив і два бічні");
        }
        Place(0, 36, 12, 20);
        Place(1, 18, 12, 16);
        Place(LastPartner, 54, 12, 16, true);
        Place(0, 5, 12, 10, true, side: true);
        Place(0, 67, 12, 10, side: true);
        return new("five motifs growing larger towards the centre", "п’ять мотивів, що збільшуються до середини");
    }

    private LocalizedText Cover()
    {
        if (Natural && Painted.HasBorder(Lead))
        {
            var border = Painted.Border(Lead, _options.EffectiveRoundness, Calm);
            for (var i = 0; i < 4; i++) _scene.Add(border, _paint, 36, 36, turn: i * 90, size: 72);
            Frame(36, 15);
            return new("a painted border around a central motif and its companions", "центральний мотив і його супутники в розписаній облямівці");
        }
        if (Calm) return Frame(36, 18);
        if (Natural && !Motifs.Schools[Lead].Whole) return StitchedFrame();
        if (!Natural && (_scene.Design.Layout == 3 || Lead is "plakhta" or "mosiazh" or "kobolchyn")) return Diagonal();
        if (Natural ? Lead is "plakhta" or "kots" or "vybiika" : _scene.Design.Layout == 1) return Blocks();
        if (!Natural && _scene.Design.Layout == 2) return Rim();
        return Frame(36, 18);
    }

    private LocalizedText StitchedFrame()
    {
        Place(0, 36, 36, 48);
        for (var i = 0; i < 6; i++)
        {
            var t = 6 + 12 * i;
            var lead = i is 0 or 2 or 3 or 5;
            foreach (var edge in new[] { 6, 66 })
            {
                var owner = lead ? 0 : i == 1 ? 1 : LastPartner;
                Place(owner, t, edge, 12, i > 2, side: lead);
                if (i is > 0 and < 5) Place(i is 2 or 3 ? LastPartner : 1, edge, t, 12, edge > 36);
            }
        }
        return new("a broad centre framed by twenty small squares", "великий центральний мотив в обрамленні з двадцяти малих квадратів");
    }

    private LocalizedText Diagonal()
    {
        Place(0, 18, 18, 36);
        Place(0, 54, 54, 36, true);
        for (var i = 0; i < 2; i++)
        {
            for (var j = 0; j < 2; j++)
            {
                var corner = i == 1 && j == 0;
                Place(corner ? 0 : i == j ? 1 : LastPartner, 45 + 18 * i, 9 + 18 * j, 18, true, side: corner);
                Place(corner ? 0 : i == j ? LastPartner : 1, 27 - 18 * i, 63 - 18 * j, 18, side: corner);
            }
        }
        return new("two large squares on a diagonal and eight small ones", "два великі квадрати по діагоналі та вісім малих");
    }

    private LocalizedText Blocks()
    {
        for (var y = 0; y < 3; y++)
        {
            for (var x = 0; x < 3; x++)
            {
                var owner = (x + y) % 2 == 0 ? 0 : x == 1 ? 1 : LastPartner;
                Place(owner, 12 + x * 24, 12 + y * 24, owner == 0 ? 24 : 22, x > 1, side: x != 1 && y != 1);
            }
        }
        return new("nine blocks in alternating rows", "дев’ять квадратів у шаховому порядку");
    }

    private LocalizedText Rim()
    {
        Place(0, 24, 24, 48);
        Place(1, 60, 12, 24, true);
        Place(0, 60, 36, 24, true, side: true);
        Place(LastPartner, 60, 60, 24, true);
        Place(0, 36, 60, 24, side: true);
        Place(1, 12, 60, 24);
        return new("one large square edged by five small ones", "один великий квадрат і п’ять малих уздовж двох боків");
    }

    // Mirror opposite edges. The large panel and four corner repeats account
    // for half the cloth. Each partner has a whole pair of opposite edges.
    private LocalizedText Frame(int center, int step)
    {
        Place(0, center, center, 2 * step);
        foreach (var sign in new[] { -1, 1 })
        {
            var edge = center + sign * 1.5 * step;
            foreach (var direction in new[] { -1, 1 })
            {
                var inner = center + direction * 0.5 * step;
                Place(0, center + direction * 1.5 * step, edge, step, direction > 0, side: true);
                Place(1, inner, edge, step, direction > 0);
                Place(LastPartner, edge, inner, step, sign > 0);
            }
        }
        return new("a central square framed by twelve smaller motifs", "центральний квадрат в обрамленні з дванадцяти менших мотивів");
    }
}
