namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    // Walk back through the companions, e.g. A B C B for four rows.
    private int Stripe(int index)
    {
        if (Count == 1) return 0;
        var period = 2 * (Count - 1);
        var position = index % period;
        return Math.Min(position, period - position);
    }

    private void Field()
    {
        var step = 24d / Grid;
        var columns = Width * Grid / 24;
        var arrangement = _options.Arrangement;
        var checker = arrangement == PatternArrangement.Checkerboard;
        for (var row = 0; row < Grid; row++)
        {
            var shifted = arrangement == PatternArrangement.Brick && row % 2 == 1;
            var y = (row + 0.5) * step;
            for (var col = 0; col < columns; col++)
            {
                // Keep the original three diagonals of a 2 by 2 checker
                // unless four distinct schools need a cell each.
                var role = checker
                    ? (_schools.Count > columns + Grid - 1 ? row * columns + col : row + col) % Count
                    : Stripe(Grid == 1 ? col : row);
                var flip = checker ? Count == 1 && (row + col) % 2 == 1 :
                    arrangement == PatternArrangement.Mirror && col % 2 == 1;
                Place(role, (col + (shifted ? 0 : 0.5)) * step, y, step, flip);
                if (shifted && col == 0) Place(role, Width, y, step);
            }
        }

        for (var row = 0; row <= Grid; row++)
        {
            if (checker || arrangement == PatternArrangement.Brick || Changes(row, Grid))
                Horizontal(row * step);
        }
        if (checker || Grid == 1)
        {
            for (var col = 0; col <= columns; col++)
                if (checker || Changes(col, columns)) Vertical(col * step);
        }

        bool Changes(int at, int length) => Stripe((at + length - 1) % length) != Stripe(at % length);
    }

    private void Rows()
    {
        const int A = 0, B = 1, C = 2;
        ReadOnlySpan<(int Role, int Size)> bands = (Grid, Count >= 3) switch
        {
            (1, _) when Count == 1 => [(A, 24)],
            (1 or 2, false) => [(B, 6), (A, 12), (B, 6)],
            (1 or 2, true) => [(C, 3), (B, 3), (A, 12), (B, 3), (C, 3)],
            (3, false) => [(B, 4), (A, 8), (A, 8), (B, 4)],
            (3, true) => [(C, 4), (B, 4), (A, 8), (B, 4), (C, 4)],
            (4, false) => [(B, 6), (A, 6), (A, 6), (B, 6)],
            (4, true) => [(C, 3), (B, 3), (A, 6), (A, 6), (B, 3), (C, 3)],
            (6, false) => [(B, 4), (A, 4), (A, 4), (A, 4), (A, 4), (B, 4)],
            (6, true) => [(C, 4), (B, 4), (A, 4), (A, 4), (B, 4), (C, 4)],
            (8, false) => [(B, 6), (A, 3), (A, 3), (A, 3), (A, 3), (B, 6)],
            (8, true) => [(C, 3), (B, 6), (A, 3), (A, 3), (B, 6), (C, 3)],
            _ => throw new InvalidOperationException(),
        };
        var top = 0;
        for (var row = 0; row < bands.Length; row++)
        {
            var (role, size) = bands[row];
            if (row > 0 && (bands[row - 1].Size != size || Count > 1 && bands[row - 1].Role != role))
                Horizontal(top);
            for (var col = 0; col < Width / size; col++)
            {
                var alternate = role + 3 < Count && col % 2 == 1;
                Place(alternate ? role + 3 : role, (col + 0.5) * size, top + size / 2d, size);
            }
            top += size;
        }
    }
}
