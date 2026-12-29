namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private void Frame(int border)
    {
        var medallion = _options.Scheme == PatternScheme.Medallion;
        var size = (24d - 2 * border) / Grid;
        for (var row = 0; row < Grid; row++)
        {
            for (var col = 0; col < Grid; col++)
            {
                var role = Count == 4 && _schools.Count < 4 && (row + col) % 2 == 1 ? 3 : 0;
                Place(role, border + (col + 0.5) * size, border + (row + 0.5) * size,
                    size, medallion && col % 2 == 1);
            }
        }

        var turn = medallion && TurnBorder;
        var near = border / 2;
        var far = 24 - near;
        for (var at = near; at <= far; at += border)
        {
            var corner = at == near || at == far;
            var role = corner && Count >= 3 ? 2 : 1;
            var splitCorners = corner && Count == 5;
            Place(splitCorners && at == far ? 4 : role, at, near, border);
            Place(splitCorners && at == near ? 4 : role, at, far, border, turn: turn && !corner ? 180 : 0);
            if (corner) continue;
            var side = _schools.Count >= 4 || Count == 5 ? 3 : 1;
            Place(side, far, at, border, turn: turn ? 90 : 0);
            Place(side, near, at, border, turn: turn ? 270 : 0);
        }
        // Continue a turning border's corner dividers through both cuts.
        if (turn)
        {
            Horizontal(border);
            Horizontal(24 - border);
            Vertical(border);
            Vertical(24 - border);
            return;
        }
        Horizontal(border, border - 0.15);
        Horizontal(24 - border, border - 0.15);
        Vertical(border, border);
        Vertical(24 - border, border);
    }

    private void Runner()
    {
        // An odd runner needs one unpaired column. A half-width centre
        // leaves room for an integer number of complete rows on both axes.
        var border = Grid % 2 == 0 ? 4 : 6;
        var size = (24d - 2 * border) / Grid;
        for (var row = 0; row < 24 / size; row++)
        {
            var role = Count >= 3 && row % 2 == 1 ? 2 : 0;
            if (Count >= 3 && row > 0) Horizontal(row * size, border);
            for (var col = 0; col < Grid; col++)
                Place(role, border + (col + 0.5) * size, (row + 0.5) * size, size, col >= (Grid + 1) / 2);
        }

        var turn = TurnBorder ? 90 : 0;
        for (var y = border / 2; y < 24; y += border)
        {
            var slot = y / border;
            var role = Count == 5 && slot % 3 == 2 ? 4 :
                (_schools.Count >= 4 || Count == 5) && slot % 2 == 1 ? 3 : 1;
            Place(role, border / 2, y, border, turn: turn);
            Place(role, 24 - border / 2, y, border, turn: turn);
        }
        Vertical(border);
        Vertical(24 - border);
    }
}
