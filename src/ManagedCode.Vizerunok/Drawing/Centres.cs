namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private int Companion(int i) => Count == 1 ? 0 : 1 + i % (Count - 1);

    private LocalizedText Frame()
    {
        var centre = 11.3 - Grid * 0.23 + Calm * 0.36;
        Place(0, 12, 12, centre);
        var n = Grid + 2;
        var size = Math.Min(4.25, 18d / n);
        for (var i = 0; i < n; i++)
        {
            var t = 4 + 16d * i / (n - 1);
            var corner = i == 0 || i == n - 1;
            var role = corner ? Companion(0) : Companion(1);
            foreach (var edge in new[] { 4, 20 })
            {
                Place(role, t, edge, corner ? size : size * 0.68, t > 12);
                if (!corner) Place(Companion(2), edge, t, size * 0.68, edge > 12);
            }
        }
        Trim(p =>
        {
            for (var i = 0; i < 4; i++)
            {
                var edge = p.At(12, 12, 1, 90 * i);
                edge.Line(Ink, 0.44, (-11.2, -11.2), (11.2, -11.2));
                if (Calm < 0.75)
                    for (var j = -10; j <= 10; j++)
                        edge.Rhombus((j + _phase) % 2 == 0 ? "@2" : Ink, 0.26, j, -10.45);
            }
        });
        return new("a central medallion with four matching corners inside a patterned frame",
            "центральний медальйон і чотири однакові кутові мотиви в облямівці");
    }

    private LocalizedText Rings()
    {
        var rays = Grid switch
        {
            1 => 6,
            2 => 8,
            3 when Lead == "sorokoklyn" => new Seed(Lead + "/wedges/" + _name).Pick(8, 12, 16),
            3 when Lead is "rizba" or "mosiazh" => _phase % 3 == 0 ? 8 : 12,
            3 => _phase % 3 == 0 ? 10 : 12,
            4 => 16,
            6 => 20,
            _ => 24,
        };
        const double Radius = 8.85;
        Place(0, 12, 12, 8.86 + 0.16 * (_phase % 4) + 0.12 * Calm);
        var size = Math.Min(3, 37d / rays);
        for (var i = 0; i < rays; i++)
        {
            var angle = 360 * i / rays;
            var (x, y) = Pen.Polar(Radius, angle);
            Place(Companion(i), 12 + x, 12 + y, size * (i % 2 == 0 ? 1 : 0.76), i % 2 == 1, angle);
        }
        Trim(p =>
        {
            var c = p.At(12, 12);
            c.Ring(Ink, 11.23, 0.46);
            c.Ring(Ink, 6.86, 0.31);
            if (Calm < 0.75) c.Ring("@2", 10.77, 0.21);
            for (var i = 0; i < rays; i++)
            {
                var s = c.At(0, 0, 1, (i + 0.5) * 360 / rays);
                var color = (i + _phase) % 2 == 0 ? Ink : "@2";
                if (Lead == "sorokoklyn")
                {
                    var half = 6d / rays;
                    s.Polygon(color, (-half, -10.42), (half, -10.42), (0, -7.24));
                }
                else s.Petal(color, 0, 7.24, 10.47, 5d / rays, true);
            }
        });
        return new($"a central disc encircled by {rays} rays and a rim",
            $"диск у центрі, навколо якого розходяться промені ({rays}), і обідок");
    }

    private LocalizedText Tree()
    {
        Place(0, 12, 11.5, 10.8 + 0.22 * (_phase % 5));
        for (var side = -1; side <= 1; side += 2)
        {
            Place(Companion(0), 12 + 8.8 * side, 12.65, 5.3, side > 0);
            Place(Companion(1), 12 + 7.7 * side, 5.35, 3.9, side > 0);
            Place(Companion(2), 12 + 7.7 * side, 18.5, 3.25, side > 0);
        }
        Trim(p =>
        {
            foreach (var y in new[] { 1.8, 22.2 })
            {
                p.Line(Ink, 0.3, (1, y), (23, y));
                var count = Grid + _phase % 3;
                for (var j = -count; j <= count; j++)
                    p.Rhombus(Ink, j % 2 == 0 ? 0.82 : 0.54, 12 + j * 10d / count, y);
            }
            foreach (var y in new[] { 3.9, 19.65 })
                p.Rhombus(Ink, 1.04, 12, y);
        });
        return new("an upright centre flanked by mirrored pairs", "центр і дзеркальні пари обабіч вертикальної осі");
    }

    private LocalizedText Fold()
    {
        if (Grid <= 4 && _schools.Count == 1 && Lead is "vytynanka" or "krolevets" or "bereg")
            return Tree();

        var rows = Math.Max(Count, Grid);
        var span = Grid switch { 1 => 16, 2 => 18, _ => 20 };
        var margin = (24 - span) / 2d;
        var pitch = (double)span / rows;
        for (var side = -1; side <= 1; side += 2)
        {
            for (var row = 0; row < rows; row++)
            {
                var x = row == rows / 2 ? 6.5 : 6;
                var y = margin + (row + 0.5) * pitch;
                var main = row == rows / 2;
                var role = main ? 0 : Companion(row < rows / 2 ? row : row - 1);
                Place(role, 12 + x * side, y, main ? Math.Min(8.7, pitch * 1.24) : Math.Min(5.5, pitch * 0.68), side > 0);
            }
        }
        Trim(p =>
        {
            p.Line(Ink, 0.46, (12, margin), (12, 24 - margin));
            for (var i = 0; i <= rows; i++)
            {
                var y = margin + i * pitch;
                p.Rhombus(Ink, 0.98, 12, y);
                p.Rhombus("@0", 0.39, 12, y);
                if (i == rows) continue;
                foreach (var sign in new[] { -1, 1 })
                {
                    var width = i == rows / 2 ? 1.7 : 3.08;
                    p.Petal((i + _phase) % 2 == 0 ? Ink : "@2", sign * 53, 0, width, 0.57, true, 12, y + pitch * 0.72);
                    if (Calm < 0.5 && rows <= 4)
                        p.Dot(Ink, 12 + sign * 9.5, y, 0.38);
                }
            }
        });
        return new("paired motifs reflected across an upright stem", "пари мотивів, дзеркально відбитих обабіч стебла");
    }
}
