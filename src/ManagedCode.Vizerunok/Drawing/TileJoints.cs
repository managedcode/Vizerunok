using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Drawing;

internal static class TileJoints
{
    private static readonly Cache<string, string> Joined = new(512);

    internal static (string Body, double Calm) Tile(DrawnMotif motif, PatternOptions options, double size, bool heavyThread = false)
    {
        if (motif.Invented) return (Kaleidoscope.Source(motif, options), options.Calm);
        var index = motif.Number - 1;
        var school = motif.School;
        var natural = options.Style == PatternStyle.Natural;
        var heavy = heavyThread && natural && school.Art.Pen == "stitch";
        var round = options.EffectiveRoundness;
        var calm = Math.Max(options.Calm, size <= 3 ? 1 : size <= 4 ? 0.55 : 0);
        var body = Abstract.Tile(school, index, round, calm, natural, size <= 3 ? "small" : "tile", heavyThread: heavy);
        if (Scene.Mask(body).Seamless) return (body, calm);

        // A simplified version may have lost one end of a stroke. Go back to
        // the complete motif before deciding where to cut the repeat.
        if (size <= 3 || calm > 0)
        {
            calm = 0;
            body = Abstract.Tile(school, index, round, calm, natural, heavyThread: heavy);
            if (Scene.Mask(body).Seamless) return (body, calm);
        }
        if (school.Art.Draw[index].Pictures["tile"].Parts.Any(p => p.Cells is not null))
        {
            // The first and last stitches in a period are neighbours, not
            // duplicates. Cut through the first stitch and wrap its other half.
            body = Abstract.Tile(school, index, round, calm, natural, split: true, heavyThread: heavy);
            if (Scene.Mask(body).Seamless) return (body, calm);
        }
        return (Scene.Mask(body).Closes ? body : Joined.Get(body, Join), calm);
    }

    // Ink that stops at the cut has nothing to continue. Paint it once more
    // across the edge, only where it runs straight through, and one mask
    // sample short of its ends: a bar must never stick out of the drawing.
    private static readonly Cache<(Contacts Mask, double Width), string> Overlaps = new(2048);

    internal static string Overlap(Contacts mask, double width) =>
        Overlaps.Get((mask, width), static key =>
        {
            var canvas = new Canvas();
            var half = key.Width;
            for (var axis = 0; axis < 2; axis++)
            {
                var edge = key.Mask.StraightEdge(axis == 1);
                var step = 24d / edge.Length;
                for (var i = 0; i < edge.Length;)
                {
                    var next = i + 1;
                    while (next < edge.Length && edge[next] == edge[i]) next++;
                    var from = step * i - 12 + (i == 0 ? 0 : step);
                    var to = step * next - 12 - (next == edge.Length ? 0 : step);
                    if (edge[i] != Contacts.Slanted && from < to)
                    {
                        for (var side = -12; side <= 12; side += 24)
                        {
                            if (axis == 1) Bar(edge[i], side - half, from, side + half, to);
                            else Bar(edge[i], from, side - half, to, side + half);
                        }
                    }
                    i = next;
                }
            }
            return canvas.Body();

            void Bar(byte ink, double x, double y, double right, double bottom) =>
                canvas.Add($"fill=\"{Part.Inks[ink]}\"", FormattableString.Invariant($"M{x:0.###} {y:0.###}H{right:0.###}V{bottom:0.###}H{x:0.###}z"));
        });

    // A mended sample can part two halves of a line beside it, so look again.
    // Copy the whole edge only where the lines do not find each other.
    private static string Join(string body)
    {
        var mask = Contacts.Rasterize(body);
        var joined = body;
        for (var i = 0; i < 4; i++)
        {
            // Each repair only appends paths. Paint the new bars over the
            // previous mask and inspect the edges without recounting its area.
            var bars = WrapInk(mask, exact: false);
            joined += bars;
            mask.Paint(bars);
            if (mask.Closes()) return joined;
        }
        return body + WrapInk(Contacts.Rasterize(body), exact: true);
    }

    // Continue the ink of a cut curve on the opposite edge. Only the outer
    // sample of the indexed mask belongs to the join. Keep the interior paths
    // intact, and give the four copies of the shared corner the same colour.
    private static string WrapInk(Contacts.Mask mask, bool exact)
    {
        const int N = Contacts.Mask.N;
        const int Last = N - 1;
        const double Step = 24d / N;
        var canvas = new Canvas();
        var tile = new T(canvas, 0, 0);
        var corner = First(First(mask[0, 0], mask[Last, 0]), First(mask[0, Last], mask[Last, Last]));
        for (var side = 0; side <= Last; side += Last)
        {
            Wrap(side, vertical: false);
            Wrap(side, vertical: true);
        }
        return canvas.Body();

        static byte First(byte a, byte b) => a == 0 ? b : a;

        void Wrap(int side, bool vertical)
        {
            byte At(int edge, int i) => vertical ? mask[edge, i] : mask[i, edge];
            byte Ink(int i)
            {
                if (!exact && mask.Meets(i, vertical)) return 0;
                var ink = i is 0 or Last ? corner : First(At(0, i), At(Last, i));
                return ink == At(side, i) ? (byte)0 : ink;
            }

            var start = vertical ? 1 : 0;
            var end = vertical ? Last : N;
            while (start < end)
            {
                var ink = Ink(start);
                var next = start + 1;
                while (next < end && Ink(next) == ink) next++;
                if (ink != 0)
                {
                    var x = side * Step - 12;
                    var y = start * Step - 12;
                    var length = (next - start) * Step;
                    if (vertical) tile.Bar(Part.Inks[ink], x, y, Step, length);
                    else tile.Bar(Part.Inks[ink], y, x, length, Step);
                }
                start = next;
            }
        }
    }
}
