using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

// Only the tiles move away from their places, in the 1296 × 850 design space.
internal readonly record struct Layout(int X, int Y, bool Above = false)
{
    internal static Layout For(string key) => key switch
    {
        "horodok" => new(196, 72, Above: true),
        "volyn" => new(345, 72, Above: true),
        "polissia" => new(494, 72, Above: true),
        "chernihiv" => new(650, 72, Above: true),
        "krolevets" => new(905, 40, Above: true),
        "yavoriv" => new(62, 150),
        "boiko" => new(62, 300),
        "lemko" => new(62, 440),
        "hutsul" => new(130, 592),
        "kosiv" => new(262, 628),
        "lizhnyk" => new(394, 664),
        "borshchiv" => new(470, 470),
        "samchykivka" => new(500, 206),
        "ruzha" => new(612, 290),
        "vytynanka" => new(545, 610),
        "podillia" => new(690, 590),
        "bubnivka" => new(676, 440),
        "trypillia" => new(760, 216),
        "poltava" => new(912, 196),
        "opishnia" => new(1062, 276),
        "kylym" => new(806, 430),
        "petrykivka" => new(985, 430),
        "ornek" => new(1090, 706),
        "sorokoklyn" => new(1226, 706),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "Missing tile position"),
    };

    internal static string Places()
    {
        var svg = new StringBuilder();
        var places = Schools.All.Where(school => school.Key != "sorokoklyn")
            .GroupBy(school => (school.Longitude, school.Latitude));
        foreach (var place in places)
        {
            var (x, y) = Ukraine.Project(place.Key.Longitude, place.Key.Latitude);
            svg.Append($"<g transform=\"translate({x:0.##} {y:0.##})\">");
            foreach (var school in place)
            {
                var tile = For(school.Key);
                // The straight route to Kosiv would run through the Lizhnyk diamond.
                var bend = school.Key == "kosiv" ? "h-8l-8 9" : "";
                svg.Append($"<path id=\"to-{school.Key}\" d=\"M0 0{bend}L{tile.X - x:0.##} {tile.Y - y:0.##}\"/>");
            }

            svg.Append("<use href=\"#diamond\"/></g>");
        }

        return svg.ToString();
    }
}
