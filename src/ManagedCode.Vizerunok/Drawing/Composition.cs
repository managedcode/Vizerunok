using static ManagedCode.Vizerunok.PatternScheme;

namespace ManagedCode.Vizerunok.Drawing;

// All layouts work in units of 1/24 of the canvas height. A cover's SVG
// viewBox is three times as large, but its cells and rails scale together.
internal sealed partial class Composition
{
    private readonly Scene _scene;
    private readonly PatternOptions _options;
    private readonly IReadOnlyList<School> _schools;
    private readonly int _paint;
    private readonly LetterCloth? _field;
    private readonly List<DrawnMotif> _motifs = [];
    private readonly Canvas _rails = new();
    private School Lead => _schools[0];
    private int Grid => _options.Grid!.Value;
    private int Count => _motifs.Count;
    private int Width => 24 * _scene.Width / _scene.Height;
    private int Unit => _scene.Height / 24;
    private string Ink => Scene.Outlined(Lead) ? "@4" : "@1";

    private Composition(IReadOnlyList<School> schools, string name, PatternOptions options, Lettering? lettering)
    {
        _schools = schools;
        _options = options;
        _scene = new Scene(Lead, name, options);
        if (lettering is not null && schools.Count == 1)
        {
            _field = new LetterField(lettering, Width / 24, options.Shape == PatternShape.Tile);
            var motifs = Enumerable.Range(1, Lead.Motifs.Count).Select(i => new DrawnMotif(Lead, i)).ToArray();
            var across = motifs.Where(RunsAcross).ToArray();
            if (across.Length == 0 || options.Variation != 0 && across.Length == 1) across = motifs;
            _motifs.Add(across[(lettering.BorderIndex(across.Length) + options.Variation) % across.Length]);
            return;
        }
        if (lettering is not null)
            _field = new LetterBands(lettering, schools.Count, options.Variation);
        var seed = new Seed(Lead.Key + "/" + name, separator: options.Style == PatternStyle.Natural ? ':' : '#');
        if (options.Style == PatternStyle.Abstract) seed.Skip(3);
        _paint = seed.Next(_scene.Paints.Length);
        SelectMotifs(name);
    }

    // The test uses the lead's first palette and the abstract pen, regardless
    // of the name, requested ink and style. Keep only the decision.
    private static readonly Cache<(Alphabet Lead, Alphabet Art, int Number, double Size, double Calm), bool> Silhouettes = new(4096);

    private void SelectMotifs(string name)
    {
        var rest = new List<DrawnMotif>();
        foreach (var school in _schools)
        {
            var art = school.Art;
            var candidates = _options.Subject == PatternSubject.Any ? art.Allowed(_options.Figure, _options.Calm >= 0.5)
                : Enumerable.Range(0, art.Draw.Length);
            var choices = candidates.OrderBy(i => Alphabet.Rank(school.Motifs[i], _options))
                .ThenByDescending(i => Seed.Score(FormattableString.Invariant($"{school.Key}/motif/{i}/{name}")))
                .Select(i => new DrawnMotif(school, i + 1)).ToList();
            var first = choices[0];
            var preferred = choices.TakeWhile(m => Rank(m) == Rank(first)).ToList();
            if (school == Lead && _options.Scheme is Medallion or Radial)
            {
                var focus = art.Focus.GetValueOrDefault(_options.Scheme.Value) ?? [];
                first = preferred.Find(m => focus.Contains(m.Number - 1))
                    ?? preferred.Find(m => art.Central.Contains(m.Number - 1)) ?? first;
            }
            else if (_field is LetterBands bands)
            {
                // Judge the small silhouette on the lead's first traditional
                // palette so changing colour or pen never swaps a motif.
                var size = bands.Sizes[Count];
                bool Clear(DrawnMotif candidate) =>
                    Silhouettes.Get((Lead.Art, school.Art, candidate.Number, size, _options.Calm), (Lead, candidate), static (key, state) =>
                    {
                        var paint = key.Lead.Palettes[0];
                        var colors = paint.Colors;
                        var sample = new PatternOptions { Calm = key.Calm };
                        var body = Body(state.candidate, key.Size, sample, paint, state.Lead, bands: true);
                        var area = Scene.Mask(body).Area;
                        var ink = 0;
                        for (var i = 1; i < area.Length; i++)
                            if (colors[i] != colors[0]) ink += area[i];
                        var coverage = (double)ink / area.Sum();
                        return coverage is >= 0.22 and <= 0.7;
                    });
                first = preferred.Find(m => (school == Lead || RunsAcross(m)) && Clear(m))
                    ?? preferred.Find(Clear) ?? first;
            }
            else if (_motifs.Count == 1)
            {
                first = preferred.Find(RunsAcross) ?? first;
            }
            _motifs.Add(first);
            choices.Remove(first);
            rest.AddRange(choices);
        }
        if (_motifs.Count == 1 && _options.Variety > 1 && rest.Count > 0 &&
            rest.Find(m => Rank(m) == Rank(rest[0]) && RunsAcross(m)) is { } border)
        {
            _motifs.Add(border);
            rest.Remove(border);
        }
        if (_options.Variety is int variety) _motifs.AddRange(rest.OrderBy(Rank).Take(variety - Count));

        int Rank(DrawnMotif motif) => Alphabet.Rank(motif.Motif, _options);
    }

    // Judge direction on the original tile, independently of colour and pen.
    private static bool RunsAcross(DrawnMotif motif) => TileEdges(motif).Horizontal;

    private static readonly Cache<(Alphabet Art, int Index), (bool Horizontal, bool Vertical)> Directions = new(2048);

    internal static (bool Horizontal, bool Vertical) TileEdges(DrawnMotif motif) =>
        Directions.Get((motif.School.Art, motif.Number - 1), motif.School, static (key, school) =>
        {
            // On a sharp, unsplit grid each border stitch covers at least two
            // mask samples. Direction needs only the four outer rows of cells.
            if (key.Art.Draw[key.Index].Pictures["tile"].Parts is [{ Cells: { } cells }])
            {
                var n = (int)Math.Sqrt(cells.Length);
                var left = false;
                var right = false;
                var top = false;
                var bottom = false;
                for (var i = 0; i < n; i++)
                {
                    left |= cells[i * n] != "@0";
                    right |= cells[i * n + n - 1] != "@0";
                    top |= cells[i] != "@0";
                    bottom |= cells[^(i + 1)] != "@0";
                }
                return (left && right, top && bottom);
            }
            var mask = Scene.Mask(Abstract.Tile(school, key.Index, 0, 0));
            return (mask.Horizontal, mask.Vertical);
        });

    private bool TurnBorder
    {
        get
        {
            var border = _motifs[Count > 1 ? 1 : 0];
            return border.Motif.Subject == PatternSubject.Geometric && TileEdges(border) is { Horizontal: true, Vertical: false };
        }
    }

    internal static DrawingResult Draw(IReadOnlyList<School> schools, string name, PatternOptions options, Lettering? lettering)
    {
        var piece = new Composition(schools, name, options, lettering);
        switch (options.Scheme)
        {
            case Letters when piece._field is LetterBands bands: piece.NameRows(bands); break;
            case Letters: piece.Borders(); break;
            case Repeat: piece.Field(); break;
            case Bands: piece.Rows(); break;
            case Medallion: piece.Frame(4); break;
            case Radial: piece.Frame(6); break;
            case Axis: piece.Runner(); break;
            default: throw new ArgumentOutOfRangeException(nameof(options));
        }
        return piece.Finish(name);
    }

    private void Borders()
    {
        const double Size = LetterField.Border;
        for (var column = 0; column < Width * 5 / 24; column++)
        {
            var x = (column + 0.5) * Size;
            Place(0, x, Size / 2, Size);
            Place(0, x, 24 - Size / 2, Size);
        }
        // The field owns the two rails along its inside edges.
        _lines.Add(new(false, Steps(Size), 0, Steps(Width)));
        _lines.Add(new(false, Steps(24 - Size), 0, Steps(Width)));
    }

    private DrawingResult Finish(string name)
    {
        var roles = _cells.Select(c => c.Role).Distinct().Order().ToArray();
        if (_options.Invent == true && roles.Length > 1)
        {
            var seed = new Seed(Lead.Key + "/invent/" + name);
            var first = seed.Next(roles.Length);
            var remaining = Math.Min(roles.Length - 1, 1 + seed.Next(2));
            for (var i = 0; i < roles.Length && remaining > 0; i++)
            {
                var role = roles[(first + i) % roles.Length];
                _motifs[role] = Kaleidoscope.TryInvent(_motifs[role], _options, seed);
                if (_motifs[role].Invented) remaining--;
            }
        }

        var bodies = new Dictionary<(int Role, double Size), string>();
        var forms = new Dictionary<(int Role, double Size), Color.Contacts>();
        foreach (var cell in _cells)
        {
            var key = (cell.Role, cell.Size);
            if (!bodies.TryGetValue(key, out var body))
                bodies.Add(key, body = Body(_motifs[cell.Role], cell.Size, _options, _scene.Paints[_paint], Lead, _field is LetterBands));
            var motif = _motifs[cell.Role];
            var contacts = _scene.Add(body, _paint, Unit * cell.X, Unit * cell.Y, Unit * cell.Size / 24,
                cell.Mirror, cell.Turn, clip: true, window: Kaleidoscope.UsesWindow(motif) ? motif.Offset : null);
            forms[key] = contacts;
        }
        var seamless = (_field?.Closes ?? true) && forms.Values.All(f => f.Closes) && CheckJoints(forms, repair: true);
        if (!seamless) throw new InvalidOperationException("The repeat has an open joint.");
        var rails = _rails.Body();
        if (rails.Length > 0) _scene.Add(rails, _paint, 12 * Unit, 12 * Unit, Unit, trim: true);

        var used = roles.Select(role => _motifs[role]).ToArray();
        foreach (var school in _schools)
        {
            var notes = new List<LocalizedText>();
            foreach (var motif in used.Where(m => m.School == school && !m.Invented))
                Labels.Abstract(notes, school, motif.Number - 1);
            if (notes.Count == 0) continue;
            if (_schools.Count == 1) _scene.Notes.AddRange(notes);
            else _scene.Notes.Add(Labels.Credit(school, notes));
        }
        return _scene.Finish(Story.Layout(_options, used.Length), _schools, used, seamless, _field);
    }

    private static string Body(DrawnMotif motif, double size, PatternOptions options, Paint paint, School lead, bool bands)
    {
        var school = motif.School;
        var index = motif.Number - 1;
        var (body, calm) = TileJoints.Tile(motif, options, size, heavyThread: bands);
        if (school.Art.Draw[index].Cut(calm) && paint.Main == paint.Line)
            body = body.Replace("@4", "@0", StringComparison.Ordinal);
        return MixInk.Apply(body, school, lead, paint, twoTone: bands && size <= 1.5);
    }

    private void Place(int role, double x, double y, double size, bool mirror = false, int turn = 0)
    {
        if (role >= Count) role = 0;
        _cells.Add(new(role, x, y, size, mirror, turn));
    }

    // Split a rail on a repeat boundary between the two adjoining copies.
    private void Horizontal(double y, double inset = 0) =>
        Line(false, y, inset, Width - inset);

    private void Vertical(double x, double inset = 0) =>
        Line(true, x, inset, 24 - inset);

    private void Rail(double left, double top, double right, double bottom) =>
        _rails.Add($"fill=\"{Ink}\"", $"M{Canvas.Number(left - 12)} {Canvas.Number(top - 12)}H{Canvas.Number(right - 12)}V{Canvas.Number(bottom - 12)}H{Canvas.Number(left - 12)}z");
}
