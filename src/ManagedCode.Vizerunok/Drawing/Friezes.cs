namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private bool CoastalScene => Layout.Band == "sea" && _schools.Count == 1 &&
        _options.Scheme == PatternScheme.Bands && Length == 1 && Grid == 3;

    private LocalizedText Sea()
    {
        var west = _phase % 2 == 0;
        Place(0, 12, 12.25, 14.4, west);
        for (var i = 1; i < Count; i++)
        {
            var net = _motifs[i].Index is 0 or 5;
            var x = i == 1 ? 2.7 : i == 2 ? 21.3 : 12;
            Place(i, x, net && i < 3 ? 15.4 : 3, 4.2, i == 2);
        }
        Trim(p =>
        {
            // The whole scene shares a single sun and horizon.
            p.Dot("@4", west ? 18.5 : 5.5, 7.3, 1.66);
            for (var j = 0; j < 3; j++)
            {
                var y = 18.3 + j * 2.25;
                var count = j == 1 ? 4 : 6;
                for (var i = 0; i < count; i++)
                {
                    var x = i * 24d / count;
                    var half = 12d / count;
                    p.Curve(j == 1 ? Ink : "@2", 1.28, (x, y + 0.39), (x + half * 0.6, y + 0.39),
                        (x + half, y - 0.6), (x + half, y - 0.6), (x + half, y - 0.6),
                        (x + half * 1.4, y + 0.39), (x + half * 2, y + 0.39));
                }
            }
        });
        return new("a seascape above three running bands of waves", "морський краєвид над трьома смугами хвиль");
    }

    private LocalizedText Collar()
    {
        Place(0, 12, 12, 21.3);
        Trim(p =>
        {
            foreach (var y in new[] { 1.13, 22.87 })
                for (var i = 0; i < 24; i++)
                    p.Dot((i + _phase) % 3 == 0 ? "@2" : Ink, 0.5 + i, y, 0.32);
        });
        return new("a broad arc of beads between two fine strings", "широка дуга з бісеру між двома тонкими низками");
    }

    private LocalizedText Chevrons()
    {
        // Match peaks at the unit boundaries. The upper and lower bands
        // take the same number of steps in the opposite direction.
        Trim(p =>
        {
            for (var i = 0; i < Count; i++)
            {
                var index = _motifs[i].Index;
                Labels.Abstract(_notes[0], Lead, index);
                var fine = _options.Style == PatternStyle.Natural;
                var peaks = index is 0 or 3 ? 2 : 3;
                for (var side = -1; side <= 1; side += 2)
                {
                    var y = 12 + side * (0.85 + 9d * i / Count);
                    var h = 3.5 / Count;
                    var ink = i == 0 ? Ink : index % 2 == 0 ? "@2" : Ink;
                    var rise = side * 4.2 / Count;
                    p.Ribbon(ink, y, side * h, peaks, rise);
                    if (fine) p.Ribbon("@0", y + side * (h - 0.18) / 2, side * 0.18, peaks, rise);
                }
            }
            Rails(p);
            for (var i = 0; i < 12; i++)
                p.Rhombus(i % 2 == 0 ? Ink : "@2", 0.55, i * 2 + 1, 12);
        });
        return new("continuous zigzags reflected across the middle band", "безперервні зигзаги, віддзеркалені обабіч середньої смуги");
    }
}
