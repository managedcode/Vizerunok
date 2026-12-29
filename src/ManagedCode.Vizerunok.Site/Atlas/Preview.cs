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
            var region = school.Data.Region.In(language);
            string[] motifs = [.. Enumerable.Range(1, Math.Min(2, school.Data.Motifs.Count)).Select(i => $"pictures/{school.Key}/{i}")];
            card.Cover(3, (column, row) => Drawing(motifs[(column + row) % motifs.Length]));
            card.Words(Brand, title, region);
            alt = T($"{title}, {region}. Motifs of this ornament cover the card.", $"{title}, {region}. Картку вкрито мотивами цього орнаменту.");
            sources = string.Join("\n\n", motifs.Select(Pair));
        }
        else
        {
            // A page about the whole atlas shows a different part of it.
            var (title, caption) = path switch
            {
                "" => (Brand, T("Ukrainian ornaments and patterns", "Українські орнаменти й патерни")),
                "schools/" => (HubTitle, Count),
                "kinds/" => (T("Shirts, carpets, pysanky and more", "Вишиванки, килими, писанки та інше"), Count),
                "patterns/" => (T("Seamless Ukrainian patterns", "Безшовні українські патерни"), T("Free SVG and PNG", "SVG і PNG безплатно")),
                "create/" => (T("Ukrainian pattern generator", "Генератор візерунків"), T("From a name or by hand", "З імені або власноруч")),
                "about/" => (T("How we check ornaments", "Як ми перевіряємо орнаменти"), Brand),
                "faq/" => (T("How a name becomes a pattern", "Як ім’я стає візерунком"), Brand),
                "terms/" => (T("Terms of use", "Умови користування"), Brand),
                _ => (T("Sources of the atlas", "Джерела атласу"), Count),
            };
            var shift = Array.IndexOf(["", "schools/", "create/", "about/", "terms/", "sources/", "kinds/", "patterns/", "faq/"], path) * 9;
            Tradition Tile(int column, int row) => schools[(shift + column * 7 + row * 17) % schools.Count];
            card.Cover(3, (column, row) => Drawing($"schools/{Tile(column, row).Key}"));
            card.Words(path.Length == 0 ? null : Brand, title, caption);
            alt = T($"{title}. Different ornaments of the atlas cover the card.", $"{title}. Картку вкрито різними орнаментами атласу.");
            sources = string.Join("\n\n", schools.Select(s => $"{s.Data.Title.In(language)}\n{Pair($"schools/{s.Key}")}"));
        }

        var png = card.Encode();
        var hash = Convert.ToHexStringLower(SHA256.HashData(png))[..12];
        Write(path + "social.txt", $"{alt}\n\n{sources}\n");
        File.WriteAllBytes(Path.Combine(root, Prefix, path, "social.png"), png);
        return new($"{BaseUrl}{path}social.png?v={hash}", alt);
    }

    // Both languages take the same drawings, so their cards differ only in the words.
    private string Drawing(string stem) => File.ReadAllText(Path.Combine(root, stem + ".svg"));
    private string Pair(string stem) => $"{BaseUrl}{stem}.svg\n{BaseUrl}{stem}.txt";
}
