namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private LocalizedText Field()
    {
        var step = 24d / Grid;
        var columns = Length * Grid;
        var arrangement = _options.Arrangement!.Value;
        for (var row = 0; row < Grid; row++)
        {
            var brick = arrangement == PatternArrangement.Brick && row % 2 == 1;
            for (var col = 0; col < columns; col++)
            {
                var odd = col % 2 == 1;
                var checker = arrangement == PatternArrangement.Checkerboard;
                var mirror = arrangement == PatternArrangement.Mirror;
                var alternate = checker ? (col + row) % 2 == 1 : mirror ? row % 2 == 1 : odd;
                var role = Count switch
                {
                    1 => 0,
                    2 when Grid == 3 => (col + row) % 3 == 0 ? 0 : 1,
                    2 => alternate ? 1 : 0,
                    _ when Grid == 3 => (col + row) % 3 == 0 ? 0 : Count == 4 && row == 1 && col % 3 == 1 ? 3 : (col + row) % 3,
                    _ when Grid == 1 => col % (Count == 4 ? 6 : Count) % Count,
                    _ when mirror && Grid >= 4 => row % 2 + 2 * ((Grid == 6 ? Math.Min(col % 6, 5 - col % 6) : col) / 2 % 2),
                    _ => (alternate ? 1 : 0) + (mirror ? col : row) % 2 * 2,
                };
                if (role == Count) role = 0;
                var close = Lead is "plakhta" or "kots" or "sorokoklyn";
                var breadth = 0.85 + 0.02 * (_phase % 5);
                var secondary = 0.68 - Calm * 0.12;
                var size = step * (close && _schools.Count == 1 ? 0.99 : (checker ? !alternate : role == 0) ? breadth : secondary);
                if (Lead == "kots" && Count == 1 && !checker && arrangement != PatternArrangement.Brick) size = step;
                if (checker && alternate && (Count == 1 || role == 0)) size = step * 0.54;
                var y = (row + 0.5) * step;
                Place(role, (col + (brick ? 0 : 0.5)) * step, y, size, mirror && odd);
                // The halves at x=0 and x=width are translations of the same stamp.
                if (brick && col == 0) Place(role, Length * 24, y, size);
            }
        }
        var rule = arrangement switch
        {
            PatternArrangement.Brick => new LocalizedText("alternate rows shifted by half a cell", "кожен другий ряд зсунуто на пів клітинки"),
            PatternArrangement.Mirror => new("neighbours reflected in pairs", "сусідні клітинки попарно віддзеркалено"),
            PatternArrangement.Checkerboard => new("a checkerboard rhythm", "клітинки чергуються в шаховому порядку"),
            _ => new("straight rows", "клітинки вишикувано в рівні ряди"),
        };
        return new($"a repeating grid of {columns} × {Grid} cells with {rule.English}",
            $"сітка з {columns} × {Grid} клітинок, {rule.Ukrainian}");
    }

    private LocalizedText Rows()
    {
        if (CoastalScene) return Sea();
        if (Length == 1 && Grid == 3 && _schools.Count == 1)
        {
            if (Lead == "boiko") return Chevrons();
            if (Lead == "kryvulka" && Count == 1) return Collar();
        }

        if (Grid == 1)
        {
            // The card is one phrase. Six phrases close the long border.
            var phrases = Length == 1 ? 1 : Length / 3;
            var width = Length * 24d / phrases;
            for (var i = 0; i < phrases; i++)
            {
                var x = (i + 0.5) * width;
                var size = Length == 1 ? 9 : 18;
                Place(0, x, 12, size);
                for (var side = -1; side <= 1; side += 2)
                {
                    Place(Count == 3 && side == 1 ? 2 : 1, x + width * (Count == 4 ? 0.28 : 0.31) * side, 12, size * (Count == 4 && Length == 1 ? 0.45 : 0.61), side == 1);
                    if (Count == 4) Place(side < 0 ? 2 : 3, x + width * 0.44 * side, 12, width * 0.09, side == 1);
                }
            }
        }
        else
        {
            var pitch = 24d / Grid;
            for (var row = 0; row < Grid; row++)
            {
                var rank = Math.Min(row, Grid - row - 1);
                var main = rank == (Grid - 1) / 2;
                var cells = main ? Grid : Grid * 2;
                var y = (row + 0.5) * pitch;
                for (var i = 0; i < cells * Length; i++)
                {
                    var lane = i % cells;
                    var middle = Math.Abs(lane * 2 + 1 - cells) < 2;
                    var role = main ? middle || Count == 1 ? 0 : 1 :
                        Count == 1 ? 0 : 1 + (Math.Min(lane, cells - 1 - lane) + rank + _phase) % (Count - 1);
                    if (Grid == 2) role = (row * 2 + i % 2) % Count;
                    var size = pitch * (main ? role == 0 ? 0.97 : 0.72 : 0.38);
                    if (Grid == 2) size = pitch * (role == 0 ? 0.69 : 0.53);
                    if (Grid == 3 && Length == 1)
                    {
                        y = main ? 12 : row == 0 ? 3.55 : 20.45;
                        size = main ? middle ? 11.6 : 4.65 : 3.25;
                    }
                    var x = (i + 0.5) * 24 / cells;
                    if (Grid == 3 && Length == 1 && main && !middle) x = lane == 0 ? 3 : 21;
                    Place(role, x, y, size, lane >= (cells + 1) / 2);
                }
            }
        }
        for (var i = 0; i < Length; i++) Trim(Rails, 12 + i * 24);
        return new("a horizontal band with a repeating centre between two narrow borders",
            "горизонтальна смуга з повторюваними мотивами між двома вузькими облямівками");
    }

    private void Rails(Pen p)
    {
        var inset = Grid == 1 ? 1.15 : 2.4 / Grid;
        foreach (var sign in new[] { -1, 1 })
        {
            var y = 12 + sign * (12 - inset);
            p.Ribbon(Ink, y - 0.18, 0.36);
            if (Grid == 3 && Length == 1 && Lead != "boiko")
                p.Ribbon(Ink, 12 + sign * 6.35 - 0.12, 0.24);
            if (Calm < 0.75 && Grid <= 4)
            {
                var ticks = 8 + 2 * (_phase % 4);
                for (var i = 0; i < ticks; i++)
                    p.Rhombus((i + _phase) % 2 == 0 ? Ink : "@2", 0.42, (i + 0.5) * 24 / ticks, y);
            }
        }
    }
}
