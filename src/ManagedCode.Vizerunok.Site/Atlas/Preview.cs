using System.Security.Cryptography;

namespace Atlas;

internal sealed partial class Edition
{
    private sealed record Social(string Url, string Alt);

    private Social Preview(string path, Tradition? school)
    {
        using var card = new ShareCard();
        string alt, sources;
        if (school is not null)
        {
            var title = school.Data.Title.In(language);
            var place = ShortPlace(school.Data.Place.In(language));
            string[] motifs = [.. Enumerable.Range(1, Math.Min(2, school.Data.Motifs.Count)).Select(i => $"pictures/{school.Key}/{i}")];
            card.Cover(3, (column, row) => Svg(motifs[(column + row) % motifs.Length]));
            card.Words(Brand, title, place);
            alt = T($"{title}, {place}. Motifs of this ornament cover the card.", $"{title}, {place}. Картку вкрито мотивами цього орнаменту.");
            sources = string.Join("\n\n", motifs.Select(Pair));
        }
        else
        {
            // A page about the whole atlas shows a different part of it.
            var (rows, title, caption) = path switch
            {
                "" => (3, string.Join(' ', HomeLines), Count),
                "schools/" => (5, HubTitle, Count),
                "create/" => (3, T("A pattern from your name", "Візерунок із твого імені"), T("Constructor", "Конструктор")),
                "about/" => (5, T("How we check ornaments", "Як ми перевіряємо орнаменти"), Brand),
                "terms/" => (5, T("Terms of use", "Умови користування"), Brand),
                _ => (5, T("Sources of the atlas", "Джерела атласу"), Count),
            };
            var shift = path.Length * 5;
            Tradition Tile(int column, int row) => schools[(shift + column * 7 + row * 17) % schools.Count];
            card.Cover(rows, (column, row) => Svg($"schools/{Tile(column, row).Key}"));
            card.Words(Brand, title, caption);
            alt = T($"{title}. Different ornaments of the atlas cover the card.", $"{title}. Картку вкрито різними орнаментами атласу.");
            sources = string.Join("\n\n", schools.Select(s => $"{s.Data.Title.In(language)}\n{Pair($"schools/{s.Key}")}"));
        }

        var png = card.Encode();
        var hash = Convert.ToHexStringLower(SHA256.HashData(png))[..12];
        Write(path + "social.txt", $"{alt}\n\n{sources}\n");
        File.WriteAllBytes(Path.Combine(root, Prefix, path, "social.png"), png);
        return new($"{BaseUrl}{path}social.png?v={hash}", alt);
    }

    private string Svg(string stem) => File.ReadAllText(Path.Combine(root, Prefix, stem + ".svg"));
    private string Pair(string stem) => $"{BaseUrl}{stem}.svg\n{BaseUrl}{stem}.txt";

    private static string ShortPlace(string place)
    {
        // Keep the first geographic phrase, dropping historical notes and long lists of regions.
        var line = place.Split([" (", " · ", ":", ";", " на "], 2, StringSplitOptions.None)[0];
        if (line.Length <= 30) return line;
        var comma = line.LastIndexOf(',', 30);
        return comma > 0 ? line[..comma] : line;
    }
}
