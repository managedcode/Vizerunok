using System.Text;
using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Drawing;

internal static class Kaleidoscope
{
    private const int N = Contacts.Mask.N;
    private const int Half = N / 2;
    private readonly record struct Window(Contacts.Mask Source, int X, int Y, bool Diagonal);
    private static readonly Cache<string, Contacts.Mask> Originals = new(128);
    private static readonly Cache<Window, int> Scores = new(2048);
    private static readonly Cache<(Alphabet Art, int Index, int X, int Y, bool Diagonal, double Round, double Calm, bool Natural), string> Grids = new(128);

    private static Part? Grid(DrawnMotif motif) =>
        motif.School.Art.Draw[motif.Number - 1].Pictures["tile"].Parts is [{ Cells: not null } grid] ? grid : null;

    internal static bool UsesWindow(DrawnMotif motif) => motif.Invented && Grid(motif) is null;

    internal static DrawnMotif TryInvent(DrawnMotif motif, PatternOptions options, Seed seed)
    {
        if (motif.Motif.Subject is PatternSubject.Animals or PatternSubject.Things) return motif;
        var grid = Grid(motif);
        var period = grid is null ? 24 : (int)Math.Sqrt(grid.Cells!.Length);
        if (period % 2 != 0) return motif;

        var source = Originals.Get(Source(motif, options), Contacts.Rasterize);
        if (motif.Motif.Subject == PatternSubject.Plants && !Balanced(source)) return motif;

        // Integer tile coordinates that also land on a stitch boundary.
        var step = 1;
        while (step * period % 24 != 0) step++;
        var side = 24 / step;
        var diagonal = grid is not null && motif.Motif.Subject == PatternSubject.Geometric && seed.Next(2) == 0;
        var start = seed.Next(side * side);
        var best = motif;
        var score = int.MinValue;
        // Walk distinct offsets, including when a coarse grid has fewer than eight.
        for (var i = 0; i < Math.Min(8, side * side); i++)
        {
            var at = (start + i * (side + 1)) % (side * side);
            var x = at % side * step;
            var y = at / side * step;
            var rank = Scores.Get(new(source, x, y, diagonal), Score);
            if (rank <= score) continue;
            best = motif with { Offset = (x, y), Diagonal = diagonal };
            score = rank;
        }
        if (!best.Invented || grid is null) return best;

        // Counted pens round the stitch corners after reflection. Verify the
        // actual paths as well as the window before accepting the new tile.
        var body = Source(best, options);
        var mask = Scene.Mask(body);
        return mask.Seamless && EnoughInk(N * N - mask.Area[0], N * N) &&
            !Contacts.Rasterize(body).Pixels.SequenceEqual(source.Pixels) ? best : motif;
    }

    internal static string Source(DrawnMotif motif, PatternOptions options)
    {
        var art = motif.School.Art;
        var index = motif.Number - 1;
        var natural = options.Style == PatternStyle.Natural;
        if (motif.Offset is not { } offset || Grid(motif) is null)
            return Abstract.Tile(motif.School, index, options.EffectiveRoundness, options.Calm, natural);
        return Grids.Get((art, index, offset.X, offset.Y, motif.Diagonal, options.EffectiveRoundness, options.Calm, natural), static key =>
        {
            var part = key.Art.Draw[key.Index].Pictures["tile"].Parts[0];
            var source = part.Cells!;
            var n = (int)Math.Sqrt(source.Length);
            var cells = new string[source.Length];
            for (var i = 0; i < cells.Length; i++)
            {
                var x = Fold(i % n, n);
                var y = Fold(i / n, n);
                if (key.Diagonal && x > y) (x, y) = (y, x);
                cells[i] = source[(y + key.Y * n / 24) % n * n + (x + key.X * n / 24) % n];
            }
            var canvas = new Canvas(key.Round);
            new Picture([part with { Cells = cells }]).Render(canvas, key.Calm, key.Natural, key.Art.Pen);
            return canvas.Body();
        });
    }

    private static int Fold(int i, int n) => Math.Min(i, n - 1 - i);

    // Keep upright plants whole. Compare the weight of the silhouette above
    // and below the centre, allowing both rosettes and opposing sprays.
    private static bool Balanced(Contacts.Mask mask)
    {
        const int Side = 12;
        Span<int> weight = stackalloc int[Side * Side];
        weight.Clear();
        for (var y = 0; y < N; y++)
            for (var x = 0; x < N; x++)
                if (mask[x, y] != 0) weight[y * Side / N * Side + x * Side / N]++;
        var total = 0;
        var mirror = 0;
        var turn = 0;
        for (var i = 0; i < weight.Length; i++)
        {
            total += weight[i];
            mirror += Math.Abs(weight[i] - weight[(Side - 1 - i / Side) * Side + i % Side]);
            turn += Math.Abs(weight[i] - weight[weight.Length - 1 - i]);
        }
        return Math.Min(mirror, turn) * 4 <= total;
    }

    private static bool EnoughInk(int ink, int area) => ink * 100 >= 25 * area && ink * 100 <= 78 * area;

    private static int Score(Window window)
    {
        // Score one quadrant. Empty squares crossing a fold can be twice as
        // wide as those inside the window. Penalise those and lone flecks.
        Span<byte> quarter = stackalloc byte[Half * Half];
        var ink = 0;
        var changed = false;
        for (var y = 0; y < Half; y++)
        {
            for (var x = 0; x < Half; x++)
            {
                var a = window.Diagonal && x > y ? y : x;
                var b = window.Diagonal && x > y ? x : y;
                var value = window.Source[(a + window.X * N / 24) % N, (b + window.Y * N / 24) % N];
                quarter[y * Half + x] = value;
                if (value != 0) ink++;
                changed |= value != window.Source[x, y] || value != window.Source[N - 1 - x, y] ||
                    value != window.Source[x, N - 1 - y] || value != window.Source[N - 1 - x, N - 1 - y];
            }
        }
        if (!changed || !EnoughInk(ink, quarter.Length)) return int.MinValue;

        var empty = 0;
        var specks = 0;
        Span<int> squares = stackalloc int[Half + 1];
        squares.Clear();
        for (var y = 0; y < Half; y++)
        {
            var previous = 0;
            for (var x = 0; x < Half; x++)
            {
                var i = y * Half + x;
                var above = squares[x + 1];
                var gap = 0;
                if (quarter[i] == 0)
                {
                    gap = 1 + Math.Min(previous, Math.Min(squares[x], above));
                    var corner = (x == gap - 1 || x == Half - 1) && (y == gap - 1 || y == Half - 1);
                    empty = Math.Max(empty, corner ? 2 * gap : gap);
                }
                else if (x > 0 && x < Half - 1 && y > 0 && y < Half - 1 &&
                    (quarter[i - 1] | quarter[i + 1] | quarter[i - Half] | quarter[i + Half]) == 0) specks++;
                previous = above;
                squares[x + 1] = gap;
            }
        }
        if (empty > N / 3 || specks > 12) return int.MinValue;
        return -Math.Abs(ink - quarter.Length / 2) - empty * 40 - specks * 120;
    }

    // Preserve the original curves. Clip one period, wrap it at the offset,
    // then reflect the window in both centre lines of the stamp.
    internal static void Write(StringBuilder output, string id, (int X, int Y) offset)
    {
        output.Append($"<svg id=\"{id}q\" x=\"-12.06\" y=\"-12.06\" width=\"12.12\" height=\"12.12\" overflow=\"hidden\">");
        for (var y = -offset.Y; y < 12; y += 24)
        {
            for (var x = -offset.X; x < 12; x += 24)
                output.Append(FormattableString.Invariant($"<use href=\"#{id}s\" x=\"{x}\" y=\"{y}\"/>"));
        }
        output.Append($"</svg><g id=\"{id}\"><use href=\"#{id}q\"/><use href=\"#{id}q\" transform=\"scale(-1 1)\"/>");
        output.Append($"<use href=\"#{id}q\" transform=\"scale(1 -1)\"/><use href=\"#{id}q\" transform=\"scale(-1 -1)\"/></g>");
    }
}
