using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

internal abstract class LetterCloth
{
    internal abstract int Columns { get; }
    internal abstract bool Closes { get; }
    internal abstract void Write(StringBuilder defs, StringBuilder svg, string prefix, string[] colors, int width, int height);

    private static readonly string[] Stitches = Enumerable.Range(0, 81)
        .Select(i => FormattableString.Invariant($"M{i % 9} {i / 9}h1v1h-1z")).ToArray();

    protected static Dictionary<(int Number, bool Digit), string> Symbols(StringBuilder defs, string prefix,
        IEnumerable<PatternLetter> signs, string main, string vowel, string accent, string detail)
    {
        var symbols = new Dictionary<(int Number, bool Digit), string>();
        foreach (var sign in signs)
        {
            var key = (sign.Number, sign.IsDigit);
            if (symbols.ContainsKey(key)) continue;
            var id = prefix + "s" + symbols.Count.ToString(CultureInfo.InvariantCulture);
            symbols.Add(key, id);
            var body = sign.IsDigit ? accent : sign.IsVowel ? vowel : main;
            var heart = sign.IsVowel || body != main ? main : detail;
            var stamp = new Canvas();
            for (var role = '1'; role <= '2'; role++)
            {
                var paint = $"fill=\"{(role == '1' ? body : heart)}\"";
                for (var i = 0; i < sign.Sign.Length; i++)
                {
                    if (sign.Sign[i] == role)
                        stamp.Add(paint, Stitches[i]);
                }
            }
            defs.Append($"<g id=\"{id}\" transform=\"translate(-4 -4)\">").Append(stamp.Body()).Append("</g>");
        }
        return symbols;
    }
}

internal sealed class LetterField : LetterCloth
{
    internal const double Border = 24d / 5;
    private const int Period = 20;
    private const int Half = Period / 2;
    private const int Edge = 7; // Two one-stitch rails and the five stitches of the end rosettes.
    private const int Left = Period / 4;
    private const int Right = Left + Half;
    private readonly PatternLetter[][] _straight;
    private readonly PatternLetter[][] _offset;
    private readonly int _across;
    private readonly int _rows;

    internal override int Columns => _straight[0].Length;

    internal LetterField(Lettering name, int aspect, bool tile)
    {
        var first = name.Signs.Count(s => s.NameIndex == 0);
        var second = name.Signs.Count - first;
        var length = Math.Max(first, second);
        // Prefer an exact rectangle, then the least padding. On wide cloth
        // a short block can repeat several times across the same row.
        // A low picture gets two rows of large signs, a square three or four.
        var (least, usual, most) = aspect == 1 ? (4, 6, 7) : (10 * aspect / 3, 4 * aspect, 14 * aspect / 3);
        var minimum = length < least ? 4 : least;
        var columns = length <= 7 ? length : Enumerable.Range(minimum, most - minimum + 1)
            .Where(c => Across(c) >= least)
            .OrderBy(c => Padding(length, c))
            .ThenBy(c => Math.Abs(0.6 * c / aspect - Lines(length, c)))
            .First();
        _across = Across(columns);
        _straight = Block(0, first);
        if (name.Paired)
            _offset = Block(first, second);
        else if (length <= 7)
            _offset = [[.. _straight[0][(columns / 2)..], .. _straight[0][..(columns / 2)]]];
        else
        {
            // Shift by half a block, rounded down to a whole line.
            var half = _straight.Length / 2;
            _offset = [.. _straight[half..], .. _straight[..half]];
        }

        // There is one fewer half-drop row between the two rails.
        var fit = (int)Math.Round(0.6 * _across / aspect - (double)Edge / Period);
        if (tile && !name.Paired) fit -= fit % _straight.Length;
        _rows = Math.Max(fit, Math.Max(_straight.Length, name.Paired ? _offset.Length + 1 : 2));

        int Across(int c) => c * Math.Min(most / c, (usual + c / 2) / c);
        static int Lines(int count, int c) => (count + c - 1) / c;
        static int Padding(int count, int c) => Lines(count, c) * c - count;

        PatternLetter[][] Block(int start, int count)
        {
            var empty = new PatternLetter("", null, 0, false, false, Rosettes.Cross, name.Signs[start].NameIndex);
            return name.Signs.Skip(start).Take(count).Concat(Enumerable.Repeat(empty, Padding(count, columns)))
                .Chunk(columns).ToArray();
        }
    }

    internal override bool Closes => _across % Columns == 0 && _rows >= _straight.Length &&
        _straight.Concat(_offset).All(row => row.Length == Columns);

    internal static string[] Inks(string[] colors) =>
        colors.Skip(1).Where(c => c != colors[0]).Distinct(StringComparer.Ordinal).ToArray();

    internal override void Write(StringBuilder defs, StringBuilder svg, string prefix, string[] colors, int width, int height)
    {
        var ink = Inks(colors);
        var main = ink[0];
        var vowel = ink.Length >= 3 ? ink[1] : main;
        var lattice = ink.Length >= 3 ? ink[2] : ink[^1];
        var accent = colors[3] == colors[0] ? lattice : colors[3];
        var detail = ink.Length == 1 ? colors[0] : ink[1];
        var across = Period * _across;
        var down = Period * _rows;
        var margin = height / 5d;
        var dx = width / (double)across;
        var dy = (height - 2 * margin) / (down + Edge);

        var symbols = Symbols(defs, prefix, _straight.Concat(_offset).SelectMany(row => row), main, vowel, accent, detail);

        // Each cell has one complete straight diamond. Its staggered neighbours
        // share the diagonals. Wrap stitches across the sides, never at the rails.
        var grid = new Canvas();
        var between = new Canvas();
        var ends = new Canvas();
        for (var step = 2; step < Half - 1; step++)
        {
            Stitch(grid, lattice, Left + step, step);
            Stitch(grid, lattice, Left - step, step);
            Stitch(grid, lattice, Left + step, Period - step);
            Stitch(grid, lattice, Left - step, Period - step);
        }
        Tips(grid, Left, Half);
        Tips(between, Right, 0);
        Crossing(grid, Right, Half);
        Crossing(between, Left, 0);
        Crossing(ends, Left, 0);
        for (var y = 0; y < 4; y++)
            for (var x = y - 3; x <= 3 - y; x++)
                Stitch(ends, lattice, Right + x, y);
        Band("grid", grid);
        Band("between", between);
        Band("ends", ends);
        Text("first", _straight, Left);
        Text("second", _offset, Right);

        svg.Append(CultureInfo.InvariantCulture, $"<g shape-rendering=\"crispEdges\" transform=\"translate(0 {margin:R}) scale({dx:R} {dy:R})\">");
        svg.Append(CultureInfo.InvariantCulture, $"<path fill=\"{main}\" d=\"M0 0h{across}v1H0zM0 {down + Edge - 1}h{across}v1H0z\"/>");
        Use(svg, "ends", 0, Edge / 2);
        for (var row = 0; row < _rows; row++)
        {
            var y = Edge / 2 + Period * row;
            Use(svg, "grid", 0, y);
            Use(svg, Line("first", row % _straight.Length), 0, y + Half);
            if (row + 1 == _rows) break;
            Use(svg, "between", 0, y + Period);
            Use(svg, Line("second", row % _offset.Length), 0, y + Period);
        }
        svg.Append(CultureInfo.InvariantCulture, $"<use href=\"#{prefix}ends\" transform=\"translate(0 {down + Edge / 2 + 1}) scale(1 -1)\"/></g>");

        static void Stitch(Canvas tile, string fill, int x, int y) =>
            tile.Add($"fill=\"{fill}\"", FormattableString.Invariant($"M{(x + Period) % Period} {y}h1v1h-1z"));

        void Tips(Canvas tile, int x, int y)
        {
            // The outermost sign stitches are four steps from the centre.
            // Leave step five bare on all four sides.
            for (var direction = -1; direction <= 1; direction += 2)
            {
                Stitch(tile, lattice, x + direction * 7, y);
                Stitch(tile, lattice, x + direction * 6, y - 1);
                Stitch(tile, lattice, x + direction * 6, y + 1);
                Stitch(tile, lattice, x, y + direction * 7);
                Stitch(tile, lattice, x - 1, y + direction * 6);
                Stitch(tile, lattice, x + 1, y + direction * 6);
            }
        }

        void Crossing(Canvas tile, int x, int y)
        {
            Stitch(tile, accent, x, y);
            for (var i = -2; i <= 2; i++)
            {
                var j = 2 - Math.Abs(i);
                Stitch(tile, accent, x + i, y + j);
                if (j != 0) Stitch(tile, accent, x + i, y - j);
            }
        }

        void Band(string id, Canvas tile)
        {
            defs.Append($"<g id=\"{prefix}{id}Cell\">").Append(tile.Body()).Append("</g>");
            defs.Append($"<g id=\"{prefix}{id}\">");
            for (var x = 0; x < across; x += Period) Use(defs, id + "Cell", x, 0);
            defs.Append("</g>");
        }

        static string Line(string id, int row) => id + row.ToString(CultureInfo.InvariantCulture);

        void Text(string id, PatternLetter[][] lines, int center)
        {
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                defs.Append($"<g id=\"{prefix}{Line(id, i)}\">");
                for (var j = 0; j < _across; j++)
                {
                    var sign = line[j % line.Length];
                    var symbol = symbols[(sign.Number, sign.IsDigit)];
                    defs.Append(CultureInfo.InvariantCulture, $"<use href=\"#{symbol}\" x=\"{j * Period + center}\"/>");
                }
                defs.Append("</g>");
            }
        }

        void Use(StringBuilder output, string id, int x, int y) =>
            output.Append(CultureInfo.InvariantCulture, $"<use href=\"#{prefix}{id}\" x=\"{x}\" y=\"{y}\"/>");
    }
}
