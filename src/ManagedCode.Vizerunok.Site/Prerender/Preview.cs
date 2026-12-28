using System.Security.Cryptography;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private (string Url, string Alt) Preview(string path, Tradition? school)
    {
        using var card = new ShareCard(Brand);
        var (alt, sources) = school is not null ? SchoolPreview(card, school)
            : path.Length == 0 ? HomePreview(card) : HubPreview(card);

        var png = card.Encode();
        var hash = Convert.ToHexStringLower(SHA256.HashData(png))[..12];
        Write(path + "social.txt", $"{alt}\n\n{sources}\n");
        File.WriteAllBytes(Path.Combine(root, Prefix, path, "social.png"), png);
        return ($"{BaseUrl}{path}social.png?v={hash}", alt);
    }

    private (string Alt, string Sources) SchoolPreview(ShareCard card, Tradition school)
    {
        var title = school.Data.Title.In(language);
        var place = ShortPlace(school.Data.Place.In(language));
        var folder = $"pictures/{school.Key}/";
        card.Border(Svg(folder + "tile"));
        card.Cover(Svg(folder + "cover"));
        card.SchoolTitle(title, place);
        var alt = T($"{title} — {place}. A motif repeats three times to the left of the title. A square cover on the right reinterprets this tradition.",
            $"{title} — {place}. Ліворуч від назви тричі повторюється орнамент, праворуч — квадратна обкладинка за мотивами цієї традиції.");
        return (alt, Pair(folder + "tile") + "\n\n" + Pair(folder + "cover"));
    }

    private (string Alt, string Sources) HomePreview(ShareCard card)
    {
        // Independent of the rotating examples. Keep a strong central motif inside the frame.
        var name = T("Thomas", "Олена");
        var cover = Picture("social-cover", name, PatternShape.Cover);
        var school = cover.Pattern.School;
        var title = school.Title.In(language);
        var ring = Ring();
        for (var i = 0; i < ring.Length; i++)
        {
            var (row, column) = RingCell(i, RingSide);
            card.FrameTile(Svg($"schools/{ring[i].Key}"), column, row, RingSide + 1);
        }
        card.Border(Svg($"schools/{school.Key}"));
        card.Cover(cover.Svg, RingSide + 1);
        card.Headline(HomeLines, $"{name} · {title}");
        var alt = T($"A pattern for {name} ({title}) framed by tiles from all {schools.Count} schools. A tile from the chosen school repeats on the left.",
            $"Візерунок для імені «{name}» ({title}) у рамці з орнаментів усіх шкіл. Ліворуч повторюється плитка обраної школи.");
        return (alt, Pair("social-cover") + "\n\n" + Tiles(ring));
    }

    private (string Alt, string Sources) HubPreview(ShareCard card)
    {
        var side = (int)Math.Ceiling(Math.Sqrt(schools.Count));
        for (var i = 0; i < schools.Count; i++)
            card.GridTile(Svg($"schools/{schools[i].Key}"), i % side, i / side, side);
        card.Headline(HubLines, Count, grid: true);
        var alt = T($"{HubTitle}. A mosaic of {schools.Count} pattern tiles on either side of the title, one for each school.",
            $"{HubTitle}. Обабіч заголовка — мозаїка з орнаментів усіх шкіл, по плитці від кожної.");
        return (alt, Tiles(schools.Select(s => s.Data)));
    }

    private string Svg(string stem) => File.ReadAllText(Path.Combine(root, Prefix, stem + ".svg"));
    private string Pair(string stem) => $"{BaseUrl}{stem}.svg\n{BaseUrl}{stem}.txt";
    private string Tiles(IEnumerable<School> tiles) => string.Join("\n\n", tiles.Select(s =>
        $"{s.Title.In(language)}\n{Pair($"schools/{s.Key}")}"));

    private static string ShortPlace(string place)
    {
        // Keep the first geographic phrase, dropping historical notes and long lists of regions.
        var line = place.Split([" (", " · ", ":", ";", " на "], 2, StringSplitOptions.None)[0];
        if (line.Length <= 23) return line;
        var comma = line.LastIndexOf(',', 23);
        return comma > 0 ? line[..comma] : line;
    }
}
