using System.Text;

namespace Prerender;

internal static class Ukraine
{
    // Longitude and latitude from the approved map (ukraine.py), in their original order.
    private static readonly (double Longitude, double Latitude)[] Border =
    [
        (31.79, 52.10), (32.16, 52.06), (32.41, 52.29), (32.72, 52.24), (33.75, 52.34),
        (34.39, 51.77), (34.14, 51.57), (34.22, 51.26), (35.02, 51.21), (35.38, 50.77),
        (35.36, 50.58), (36.10, 50.44), (36.63, 50.23), (37.39, 50.38), (38.01, 49.92),
        (38.59, 49.93), (39.20, 49.85), (40.07, 49.60), (40.08, 49.31), (39.67, 48.78),
        (39.90, 48.23), (39.74, 47.90), (38.77, 47.83), (38.26, 47.55), (38.22, 47.10),
        (37.43, 47.02), (36.76, 46.70), (35.82, 46.65), (34.96, 46.27), (34.82, 46.05),
        (35.02, 45.65), (35.51, 45.38), (36.53, 45.47), (36.40, 45.10), (36.10, 45.00),
        (35.45, 44.98), (34.97, 44.79), (34.45, 44.62), (34.22, 44.45), (33.78, 44.36),
        (33.38, 44.56), (33.55, 45.03), (32.90, 45.33), (32.45, 45.33), (32.63, 45.52),
        (33.59, 45.85), (33.55, 46.08), (32.30, 46.13), (31.80, 46.28), (32.00, 46.50),
        (31.50, 46.58), (30.95, 46.58), (30.80, 46.42), (30.45, 46.05), (29.75, 45.60),
        (29.60, 45.29), (29.15, 45.42), (28.68, 45.24), (28.23, 45.49), (28.49, 45.60),
        (28.66, 45.94), (28.93, 46.26), (28.86, 46.44), (29.07, 46.52), (29.17, 46.38),
        (29.76, 46.35), (30.02, 46.42), (29.84, 46.53), (29.91, 46.67), (29.56, 46.93),
        (29.42, 47.35), (29.05, 47.51), (29.12, 47.85), (28.67, 48.12), (28.26, 48.16),
        (27.52, 48.47), (26.86, 48.37), (26.62, 48.22), (26.20, 48.00), (25.95, 47.97),
        (25.21, 47.80), (24.87, 47.72), (24.40, 47.95), (23.76, 47.99), (23.14, 48.10),
        (22.88, 47.95), (22.64, 48.15), (22.09, 48.42), (22.28, 48.83), (22.56, 49.09),
        (22.78, 49.03), (22.67, 49.55), (23.43, 50.31), (23.92, 50.42), (24.03, 50.71),
        (23.62, 51.50), (24.01, 51.62), (24.55, 51.89), (25.33, 51.91), (26.34, 51.83),
        (27.45, 51.59), (28.24, 51.57), (28.62, 51.43), (28.99, 51.60), (29.25, 51.37),
        (30.16, 51.45), (30.56, 51.27), (30.62, 51.82), (30.93, 52.04),
    ];

    private static readonly (double Longitude, double Latitude)[] Dnipro =
    [
        (30.56, 51.35), (30.50, 50.95), (30.56, 50.45), (30.90, 50.05), (31.45, 49.75),
        (32.06, 49.45), (32.70, 49.15), (33.40, 49.05), (34.20, 48.72), (35.05, 48.47),
        (35.15, 47.85), (34.55, 47.55), (33.85, 47.45), (33.37, 46.77), (32.62, 46.62),
        (32.00, 46.50),
    ];

    private const double Stitch = 11.1;

    internal static (double X, double Y) Project(double longitude, double latitude) =>
        (178 + (longitude - 22) * 55.5, 100 + (52.4 - latitude) * 83.5);

    internal static string Stitches()
    {
        var water = RiverCells();
        var land = new StringBuilder();
        var river = new StringBuilder();
        var outline = Border.Select(point => Project(point.Longitude, point.Latitude)).ToArray();
        for (var row = 0; row * Stitch < 850; row++)
        {
            var y = (row + 0.5) * Stitch;
            var start = 0;
            StringBuilder? run = null;
            for (var column = 0; column * Stitch < 1296; column++)
            {
                var x = (column + 0.5) * Stitch;
                var next = !Inside(outline, x, y) ? null : water.Contains((column, row)) ? river : land;
                if (next != run)
                {
                    run?.Append($"M{start} {row}h{column - start}");
                    start = column;
                    run = next;
                }
            }
        }

        // Keep the mask in map units. WebKit can round a one-unit pattern away on small screens.
        return $"""
            <defs>
              <pattern id="cross" width="{Stitch}" height="{Stitch}" patternUnits="userSpaceOnUse">
                <path d="M2 2L9.1 9.1M9.1 2L2 9.1" stroke="white" stroke-width="2.3" stroke-linecap="square"/>
              </pattern>
              <pattern id="coarse" width="{Stitch * 2}" height="{Stitch * 2}" patternUnits="userSpaceOnUse">
                <path d="M4 4L18.2 18.2M18.2 4L4 18.2" stroke="white" stroke-width="4" stroke-linecap="square"/>
              </pattern>
              <mask id="small-stitches"><rect width="1296" height="850" fill="url(#coarse)"/></mask>
              <mask id="stitches"><rect width="1296" height="850" fill="url(#cross)"/></mask>
            </defs>
            <g fill="none">
              <g transform="scale({Stitch}) translate(0 .5)" shape-rendering="crispEdges">
                <path stroke="#f3b9bf" d="{land}"/>
                <path stroke="#7fb4ea" d="{river}"/>
              </g>
            </g>
            """;
    }

    private static bool Inside((double X, double Y)[] outline, double x, double y)
    {
        var inside = false;
        var (a, b) = outline[^1];
        foreach (var (c, d) in outline)
        {
            if ((b > y) != (d > y) && x < (c - a) * (y - b) / (d - b) + a)
            {
                inside = !inside;
            }

            (a, b) = (c, d);
        }

        return inside;
    }

    private static HashSet<(int Column, int Row)> RiverCells()
    {
        var cells = new HashSet<(int, int)>();
        for (var i = 1; i < Dnipro.Length; i++)
        {
            var (a, b) = Dnipro[i - 1];
            var (c, d) = Dnipro[i];
            for (var step = 0; step <= 40; step++)
            {
                var (x, y) = Project(a + (c - a) * step / 40, b + (d - b) * step / 40);
                cells.Add(((int)(x / Stitch), (int)(y / Stitch)));
            }
        }

        return cells;
    }
}
