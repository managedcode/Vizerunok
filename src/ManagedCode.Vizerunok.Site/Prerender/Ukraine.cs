using System.Text;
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
        (double Longitude, double Latitude)[] Ring);

    private static readonly (double Longitude, double Latitude)[] Dnipro =
    [
        (30.56, 51.35), (30.50, 50.95), (30.56, 50.45), (30.90, 50.05), (31.45, 49.75),
        (32.06, 49.45), (32.70, 49.15), (33.40, 49.05), (34.20, 48.72), (35.05, 48.47),
        (35.15, 47.85), (34.55, 47.55), (33.85, 47.45), (33.37, 46.77), (32.62, 46.62),
        (32.00, 46.50),
    ];

    private static readonly Dictionary<PatternLanguage, Oblast[]> Loaded = [];

    internal static (double X, double Y) Project(double longitude, double latitude) =>
        (178 + (longitude - 22) * 55.5, 100 + (52.4 - latitude) * 83.5);

    internal static Oblast[] Oblasts(PatternLanguage language)
    {
        if (Loaded.TryGetValue(language, out var oblasts)) return oblasts;
        var uk = language == PatternLanguage.Ukrainian;
        using var data = JsonDocument.Parse(File.ReadAllText("Prerender/oblasts.json"));
        oblasts = [.. data.RootElement.EnumerateArray().Select(o => new Oblast(
            o.GetProperty("code").GetString()!,
            o.GetProperty(uk ? "uk" : "en").GetString()!,
            o.GetProperty(uk ? "fullUk" : "fullEn").GetString()!,
            o.GetProperty("x").GetDouble(), o.GetProperty("y").GetDouble(),
            o.GetProperty("d").GetString()!, o.GetProperty("s").GetString()!,
            [.. o.GetProperty("ring").EnumerateArray().Select(p => (p[0].GetDouble(), p[1].GetDouble()))]))];
        return Loaded[language] = oblasts;
    }

    /// <summary>The oblast whose outline contains the point, or null for a point at sea or abroad.</summary>
    internal static Oblast? At(PatternLanguage language, double longitude, double latitude) =>
        Oblasts(language).FirstOrDefault(o => Inside(o.Ring, longitude, latitude));

    /// <summary>The full map: a heavy coastline and border, hairline oblast borders, the Dnipro and oblast names.</summary>
    internal static string Map(PatternLanguage language, string label)
    {
        var oblasts = Oblasts(language);
        var shore = new StringBuilder();
        var land = new StringBuilder();
        var names = new StringBuilder();
        foreach (var o in oblasts)
        {
            shore.Append(o.Detailed);
            land.Append($"<path id=\"{o.Code}\" d=\"{o.Detailed}\"><title>{o.Full}</title></path>");

            // The two cities are too small for a name of their own.
            if (o.Code is not ("UA-30" or "UA-40"))
                names.Append($"<text data-for=\"{o.Code}\" x=\"{o.X:0.#}\" y=\"{o.Y + 3:0.#}\">{o.Short}</text>");
        }

        var river = "M" + string.Join("L", Dnipro.Select(p => Project(p.Longitude, p.Latitude)).Select(p => $"{p.X:0.#} {p.Y:0.#}"));
        return $"""
            <svg viewBox="130 60 1100 760" role="img" aria-label="{label}">
              <path class="shore" d="{shore}"/>
              <g class="oblasts">{land}</g>
              <path class="dnipro" d="{river}"/>
              <g class="names" aria-hidden="true">{names}</g>
            </svg>
            """;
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
