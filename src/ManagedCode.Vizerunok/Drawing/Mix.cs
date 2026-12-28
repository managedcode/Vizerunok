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
    private readonly List<DrawnMotif> _motifs = [];
    private School Lead => _schools[0];
    private int LastPartner => _schools.Count - 1;
    private bool Natural => _options.Style == PatternStyle.Natural;

    private Mix(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        _schools = schools;
        _name = name;
        _options = options;
        _scene = new Scene(Lead, name, options);
        _notes = schools.Select(_ => new List<LocalizedText>()).ToArray();
        var seed = new Seed(Lead.Key + "/" + name, separator: Natural ? ':' : '#');
        if (!Natural) seed.Skip(3);
        _paint = seed.Next(_scene.Paints.Length);
    }

    internal static DrawingResult Draw(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        var mix = new Mix(schools, name, options);
        var layout = mix.Frame(12, 6);
        for (var i = 0; i < schools.Count; i++)
            mix._scene.Notes.Add(Labels.Credit(schools[i], mix._notes[i]));
        return mix._scene.Finish(layout, schools, [.. mix._motifs]);
    }

    private string Body(int owner, bool side)
    {
        var key = _schools[owner];
        var design = owner == 0 ? _scene.Design : Design.Choose(key, _name, _options);
        var motif = side ? design.Side : design.Main;
        var drawn = new DrawnMotif(key, motif + 1);
        if (!_motifs.Contains(drawn))
        {
            if (side) _motifs.Add(drawn);
            else _motifs.Insert(owner, drawn);
        }
        var notes = _notes[owner];
        if (Natural && !key.Art.Whole)
            return Painted.DrawMotif(key, _name, design, _options, notes, side);

        Labels.Abstract(notes, key, motif);
        var body = Abstract.Tile(key, motif, _options.EffectiveRoundness, _options.Calm, Natural);
        var paint = _scene.Paints[_paint];
        if (key.Art.Draw[motif].Cut(_options.Calm) && paint.Main == paint.Line)
            body = body.Replace("@4", "@0", StringComparison.Ordinal);
        return body;
    }

    private void Place(int owner, double x, double y, double size, bool mirror = false, bool side = false)
    {
        if (!_bodies.TryGetValue((owner, side), out var body))
        {
            body = MixInk.Apply(Body(owner, side), _schools[owner], Lead, _scene.Paints[_paint]);
            _bodies.Add((owner, side), body);
        }
        // Leave the same narrow seam even around full-bleed geometric designs.
        _scene.Add(body, _paint, x, y, size / 24 * 0.96, mirror, clip: true);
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
