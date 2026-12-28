using System.Text.Json;
using ManagedCode.Vizerunok;

namespace Prerender;

/// <summary>
/// The map of Ukraine in its internationally recognized borders, with Crimea, drawn from the
/// oblast outlines in oblasts.json (Natural Earth, public domain, simplified for the web).
/// </summary>
internal static class Ukraine
{
    internal sealed record Oblast(string Code, string Short, string Full, double X, double Y, string Detailed, string Small,
        (double Longitude, double Latitude)[] Ring, Point[] Outline);

    internal readonly record struct Point(double X, double Y);

    /// <summary>One ornament as a piece of cloth: its share of the oblast and the middle of that share.</summary>
    internal sealed record Patch(string Path, Point Centre);

    private static readonly Dictionary<PatternLanguage, Oblast[]> Loaded = [];

    /// <summary>The lines between neighbouring oblasts.</summary>
    internal static string Seams { get; private set; } = "";

    internal static (double X, double Y) Project(double longitude, double latitude) =>
        (178 + (longitude - 22) * 55.5, 100 + (52.4 - latitude) * 83.5);

    internal static Oblast[] Oblasts(PatternLanguage language)
    {
        if (Loaded.TryGetValue(language, out var oblasts)) return oblasts;
        var uk = language == PatternLanguage.Ukrainian;
        using var data = JsonDocument.Parse(File.ReadAllText("Prerender/oblasts.json"));
        oblasts = [.. data.RootElement.GetProperty("oblasts").EnumerateArray().Select(o => new Oblast(
            o.GetProperty("code").GetString()!,
            o.GetProperty(uk ? "uk" : "en").GetString()!,
            o.GetProperty(uk ? "fullUk" : "fullEn").GetString()!,
            o.GetProperty("x").GetDouble(), o.GetProperty("y").GetDouble(),
            o.GetProperty("d").GetString()!, o.GetProperty("s").GetString()!,
            [.. o.GetProperty("ring").EnumerateArray().Select(p => (p[0].GetDouble(), p[1].GetDouble()))],
            [.. o.GetProperty("outline").EnumerateArray().Select(p => new Point(p[0].GetDouble(), p[1].GetDouble()))]))];
        Seams = data.RootElement.GetProperty("seams").GetString()!;
        return Loaded[language] = oblasts;
    }

    /// <summary>The oblast whose outline contains the point, or null for a point at sea or abroad.</summary>
    internal static Oblast? At(PatternLanguage language, double longitude, double latitude) =>
        Oblasts(language).FirstOrDefault(o => Inside(o.Ring, longitude, latitude));

    /// <summary>
    /// Shares an oblast between its ornaments. The shares start from the real places and then even out,
    /// so that ornaments from neighbouring villages all get a piece large enough to see and to click.
    /// </summary>
    internal static Patch[] Share(Oblast oblast, IReadOnlyList<Point> places)
    {
        var ring = oblast.Outline.Select(p => (p.X, p.Y)).ToArray();
        var inside = new List<Point>();
        for (var y = oblast.Outline.Min(p => p.Y); y < oblast.Outline.Max(p => p.Y); y += 3)
            for (var x = oblast.Outline.Min(p => p.X); x < oblast.Outline.Max(p => p.X); x += 3)
                if (Inside(ring, x, y)) inside.Add(new(x, y));

        // Places that nearly coincide are first moved apart along the line that joins them.
        var centres = places.Select((p, i) => new Point(p.X + i * .01, p.Y - i * .013)).ToArray();
        for (var round = 0; round < 24; round++)
        {
            var sums = new (double X, double Y, int Count)[centres.Length];
            foreach (var p in inside)
            {
                var own = Nearest(centres, p);
                sums[own] = (sums[own].X + p.X, sums[own].Y + p.Y, sums[own].Count + 1);
            }

            for (var i = 0; i < centres.Length; i++)
                if (sums[i].Count > 0) centres[i] = new(sums[i].X / sums[i].Count, sums[i].Y / sums[i].Count);
        }

        return [.. centres.Select((centre, i) =>
        {
            var piece = oblast.Outline.ToList();
            foreach (var other in centres.Where((_, j) => j != i)) piece = Cut(piece, centre, other);
            var path = centres.Length == 1 ? oblast.Detailed
                : "M" + string.Join("L", piece.Select(p => $"{p.X:0.#} {p.Y:0.#}")) + "Z";
            return new Patch(path, centre);
        })];
    }

    /// <summary>Moves buttons apart, and off the names of the oblasts, as little as needed.</summary>
    internal static Point[] Spread(Point[] places, (Point At, double Half)[] names, double gap)
    {
        var spots = places.ToArray();
        for (var round = 0; round < 200; round++)
            for (var i = 0; i < spots.Length; i++)
            {
                for (var j = 0; j < spots.Length; j++)
                {
                    var far = Math.Sqrt(Distance(spots[i], spots[j]));
                    if (i == j || far >= gap) continue;
                    var (x, y) = far < .1 ? (1, 0) : ((spots[i].X - spots[j].X) / far, (spots[i].Y - spots[j].Y) / far);
                    spots[i] = new(spots[i].X + x * (gap - far) / 4, spots[i].Y + y * (gap - far) / 4);
                }

                foreach (var (at, half) in names)
                {
                    var (x, y) = (spots[i].X - at.X, spots[i].Y - at.Y);
                    var over = gap / 2 + 7 - Math.Abs(y);
                    if (Math.Abs(x) < half + gap / 2 && over > 0) spots[i] = new(spots[i].X, spots[i].Y + (y < 0 ? -over : over) / 4);
                }
            }

        return spots;
    }

    private static int Nearest(Point[] centres, Point p)
    {
        var best = 0;
        for (var i = 1; i < centres.Length; i++)
            if (Distance(centres[i], p) < Distance(centres[best], p)) best = i;
        return best;
    }

    private static double Distance(Point a, Point b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);

    // Keeps the part of the outline that is nearer to the first point than to the second.
    private static List<Point> Cut(List<Point> outline, Point near, Point far)
    {
        double Side(Point p) => Distance(p, far) - Distance(p, near);
        var kept = new List<Point>();
        for (var i = 0; i < outline.Count; i++)
        {
            var (from, to) = (outline[i], outline[(i + 1) % outline.Count]);
            var (a, b) = (Side(from), Side(to));
            if (a >= 0) kept.Add(from);
            if (a >= 0 == b >= 0) continue;
            var t = a / (a - b);
            kept.Add(new(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t));
        }

        return kept;
    }

    /// <summary>A small silhouette for the locator on an ornament page, with one oblast filled.</summary>
    internal static string Locator(PatternLanguage language, string? code)
    {
        var oblasts = Oblasts(language);
        var all = string.Concat(oblasts.Select(o => o.Small));
        var here = oblasts.FirstOrDefault(o => o.Code == code)?.Small ?? "";
        return $"""
            <svg viewBox="130 60 1100 760" aria-hidden="true">
              <path class="shore" d="{all}"/>
              <path class="plain" d="{all}"/>
              <path class="here" d="{here}"/>
            </svg>
            """;
    }

    private static bool Inside((double Longitude, double Latitude)[] ring, double x, double y)
    {
        var inside = false;
        var (a, b) = ring[^1];
        foreach (var (c, d) in ring)
        {
            if ((b > y) != (d > y) && x < (c - a) * (y - b) / (d - b) + a) inside = !inside;
            (a, b) = (c, d);
        }

        return inside;
    }
}
