using static ManagedCode.Vizerunok.PatternScheme;

namespace ManagedCode.Vizerunok.Drawing;

// Choose the rule before drawing a single mark. Neither the pen nor the palette
// takes part in the choice. See the composition notes in docs/Schools.md.
internal sealed partial class Composition
{
    internal static PatternOptions Resolve(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        if (options.Shape == PatternShape.Tile && options.Scheme is null && options.Arrangement is null &&
            options.Grid is null && options.Variety is null) return options;

        var lead = schools[0];
        var seed = new Seed(lead.Key + "/structure/" + name);
        var square = options.Shape is PatternShape.Tile or PatternShape.Cover;
        var choices = lead.Schemes;
        var scheme = options.Scheme ?? (options.Arrangement.HasValue ? Repeat :
            !square ? Bands : options.Grid.HasValue || options.Shape == PatternShape.Tile ? Repeat :
            choices[seed.Next(choices.Count)]);
        if (!square && scheme is not (Bands or Repeat))
            throw new ArgumentException("Cards and strips accept bands or repeat.", nameof(options));
        if (scheme != Repeat && options.Arrangement.HasValue)
            throw new ArgumentException("Arrangement requires a repeat.", nameof(options));
        var grid = options.Grid ?? (scheme == Repeat ? 4 : square ? 3 : 1);
        var arrangement = options.Arrangement;
        if (scheme == Repeat)
        {
            arrangement ??= grid % 2 != 0 ? PatternArrangement.Straight : lead.Art.Layout.Arrangement;
            if (grid % 2 != 0 && arrangement != PatternArrangement.Straight)
                throw new ArgumentException("Use straight for an odd grid so the repeat closes.", nameof(options));
        }
        var variety = options.Variety ?? Math.Max(schools.Count, scheme switch
        {
            Repeat => lead.Art.Layout.RepeatVariety,
            Bands when square && lead.Art.Layout.BandVariety is { } count => count,
            Bands when options.Shape == PatternShape.Card => 3,
            Bands when options.Shape == PatternShape.Strip => 2,
            _ => options.Calm >= 0.75 ? 2 : 3,
        });
        if (variety < schools.Count)
            throw new ArgumentException("Allow at least one motif per school in a mix.", nameof(options));
        if (scheme == Repeat)
        {
            var cells = grid * grid * (square ? 1 : options.Shape == PatternShape.Card ? 3 : 18);
            if (cells < schools.Count)
                throw new ArgumentException("A mixed repeat needs at least one cell per school.", nameof(options));
            variety = Math.Min(variety, cells);
        }

        return options with { Scheme = scheme, Grid = grid, Variety = variety, Arrangement = arrangement };
    }

    private readonly Scene _scene;
    private readonly PatternOptions _options;
    private readonly IReadOnlyList<School> _schools;
    private readonly string _name;
    private readonly int _paint;
    private readonly int _phase;
    private readonly List<LocalizedText>[] _notes;
    private readonly List<(int Owner, int Index)> _motifs = [];
    private readonly Dictionary<int, string> _bodies = [];
    private School Lead => _schools[0];
    private Layout Layout => Lead.Art.Layout;
    private int Grid => _options.Grid!.Value;
    private int Count => _motifs.Count;
    private double Calm => _options.Calm;
    private int Length => _scene.Width / _scene.Height;
    private int Unit => _scene.Height / 24;
    private string Ink => Scene.Outlined(Lead) ? "@4" : "@1";

    private Composition(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        _schools = schools;
        _name = name;
        _options = options;
        _scene = new Scene(Lead, name, options);
        _notes = schools.Select(_ => new List<LocalizedText>()).ToArray();
        _phase = new Seed(Lead.Key + "/accent/" + name).Next(12);
        var seed = new Seed(Lead.Key + "/" + name, separator: options.Style == PatternStyle.Natural ? ':' : '#');
        if (options.Style == PatternStyle.Abstract) seed.Skip(3);
        _paint = seed.Next(_scene.Paints.Length);
        SelectMotifs();
    }

    private void SelectMotifs()
    {
        var pool = new List<(int Owner, int Index)>();
        for (var i = 0; i < _schools.Count; i++)
        {
            var key = _schools[i];
            var design = i == 0 ? _scene.Design : Design.Choose(key, _name, Calm >= 0.5, _options.Figure);
            var allowed = key.Art.Allowed(_options.Figure, Calm >= 0.5);
            var choices = new[] { design.Main, design.Side, design.Detail }.Concat(allowed).Distinct().ToList();
            if (_schools.Count == 1 && Length == 1)
            {
                // Pick a suitable focus only within the requested figure's alphabet.
                // Keep directional birds for pairs and reserve broad shapes for discs.
                var preferred = Layout.Focus.GetValueOrDefault(_options.Scheme!.Value) ?? [];
                if (choices.FindIndex(preferred.Contains) is > 0 and var first)
                    (choices[0], choices[first]) = (choices[first], choices[0]);
                if (Layout.PairFirst && _options.Scheme == Axis && choices.IndexOf(0) is > 1 and var bird)
                    (choices[1], choices[bird]) = (choices[bird], choices[1]);
            }
            _motifs.Add((i, choices[0]));
            pool.AddRange(choices.Skip(1).Select(m => (i, m)));
        }
        _motifs.AddRange(pool.Take(_options.Variety!.Value - _motifs.Count));
    }

    internal static DrawingResult Draw(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        var piece = new Composition(schools, name, options);
        var layout = options.Scheme switch
        {
            Repeat => piece.Field(),
            Bands => piece.Rows(),
            Medallion => piece.Frame(),
            Radial => piece.Rings(),
            Axis => piece.Fold(),
            _ => throw new ArgumentOutOfRangeException(nameof(options)),
        };
        for (var i = 0; i < schools.Count; i++)
        {
            if (schools.Count == 1) piece._scene.Notes.AddRange(piece._notes[i]);
            else piece._scene.Notes.Add(Labels.Credit(schools[i], piece._notes[i]));
        }
        return piece._scene.Finish(layout, schools);
    }

    private string Body(int role)
    {
        var (owner, index) = _motifs[role];
        var key = _schools[owner];
        var natural = _options.Style == PatternStyle.Natural;
        var paint = _scene.Paints[_paint];
        var notes = _notes[owner];
        string body;
        if (CoastalScene)
        {
            Labels.Abstract(notes, key, index);
            var canvas = new Canvas(_options.EffectiveRoundness);
            key.Art.Draw[index].Render(canvas, Calm, natural, key.Art.Pen, "coast");
            body = canvas.Body();
        }
        else if (natural && !key.Art.Whole && Grid < 6)
        {
            var choice = _scene.Design with { Main = index, Side = index };
            var side = role >= _schools.Count && role == 1;
            var variation = role < _schools.Count || side ? _name : FormattableString.Invariant($"{_name}/motif/{index}");
            var details = new List<LocalizedText>();
            body = Painted.DrawMotif(key, variation, choice, _options, details, side);
            // Some natural pens reuse a single silhouette for two related
            // entries. Use its indexed outline if it has already been placed.
            var mapped = MixInk.Apply(body, key, Lead, paint);
            if (_bodies.ContainsValue(mapped))
            {
                Labels.Abstract(notes, key, index);
                body = Abstract.Tile(key, index, _options.EffectiveRoundness, Calm, natural: true);
            }
            else
            {
                notes.AddRange(details.Except(notes).ToArray());
                return mapped;
            }
        }
        else
        {
            Labels.Abstract(notes, key, index);
            var calm = Math.Max(Calm, Grid >= 6 ? 1 : Grid == 4 ? 0.55 : 0);
            if (key.Art.Layout.Checks || Grid >= 6)
            {
                var form = key.Art.Layout.Checks ? (role % 2 == 1 ? "odd" : "even") : "small";
                var canvas = new Canvas(_options.EffectiveRoundness);
                key.Art.Draw[index].Render(canvas, calm, natural, key.Art.Pen, form);
                body = canvas.Body();
            }
            else body = Abstract.Tile(key, index, _options.EffectiveRoundness, calm, natural);
            if (key.Art.Draw[index].Cut(calm) && paint.Main == paint.Line)
                body = body.Replace("@4", "@0", StringComparison.Ordinal);
        }
        return MixInk.Apply(body, key, Lead, paint);
    }

    // One coordinate system for all shapes. Each unit is 24 high, even on a cover.
    private void Place(int role, double x, double y, double size, bool mirror = false, int turn = 0)
    {
        role %= Count;
        if (!_bodies.TryGetValue(role, out var body)) _bodies.Add(role, body = Body(role));
        _scene.Add(body, _paint, Unit * x, Unit * y, Unit * size / 24, mirror, turn, clip: true);
    }

    private void Trim(Action<Pen> draw, double x = 12)
    {
        var canvas = new Canvas(_options.EffectiveRoundness);
        draw(new Pen(canvas, -12, -12));
        _scene.Add(canvas.Body(), _paint, Unit * x, Unit * 12, Unit, trim: true);
    }
}
