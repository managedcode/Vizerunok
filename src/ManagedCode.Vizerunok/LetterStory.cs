using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal static partial class Story
{
    private static readonly string[] LetterNames =
    [
        "A", "B", "V", "H", "G", "D", "E", "Ye", "Zh", "Z", "Y", "I", "Yi", "Yot", "K", "L", "M",
        "N", "O", "P", "R", "S", "T", "U", "F", "Kh", "Ts", "Ch", "Sh", "Shch", "soft sign", "Yu", "Ya",
    ];

    private static void Letters(Pattern pattern, PatternLanguage language, Action<string> line)
    {
        var uk = language == PatternLanguage.Ukrainian;
        var schools = pattern.Schools;
        var name = OneLine(pattern.Name);
        var count = schools.Count;
        var single = count == 1;
        string QuoteTitle(School school) => uk ? $"«{school.Title.Ukrainian.Replace('«', '„').Replace('»', '“')}»"
            : $"“{school.Title.English.Replace('“', '‘').Replace('”', '’')}”";
        if (single)
        {
            line(uk ? $"Усе ім’я «{name}» тримає один орнамент." : $"One ornament holds the whole name “{name}” together.");
        }
        else
        {
            var crafts = schools.Select(s => s.Craft.In(language).ToLowerInvariant()).Distinct(StringComparer.Ordinal).ToList();
            var lands = schools.Select(s => s.Region.In(language)).Distinct(StringComparer.Ordinal).ToList();
            var list = Join(crafts.Count >= 2 && crafts.All(c => c.Length <= 24) ? crafts : lands, uk);
            var number = count switch
            {
                2 => uk ? "два орнаменти" : "two ornaments",
                3 => uk ? "три орнаменти" : "three ornaments",
                4 => uk ? "чотири орнаменти" : "four ornaments",
                _ => uk ? "п’ять орнаментів" : "five ornaments",
            };
            line(uk ? $"В імені «{name}» зустрілися {number} — {list}."
                    : $"The name “{name}” brings together {number} — {list}.");
        }
        foreach (var school in schools)
        {
            var home = pattern.Homelands.GetValueOrDefault(school.Key);
            var prefix = home?.Letter is char letter
                ? (uk ? letter.ToString() : LetterNames[Rosettes.Alphabet.IndexOf(letter)]) + " — " : "";
            var association = home?.Why is { } why ? $" {why.In(language)}*" : "";
            line($"{prefix}{QuoteTitle(school)}, {school.Region.In(language)}. {Sentence(school.Description.In(language))}{association}");
        }
        line(pattern.Drawing.Layout.In(language));

        if (Distance(schools) is { } far)
            line(uk ? $"Найдалі одне від одного на мапі — «{far.A.Label.Ukrainian}» і «{far.B.Label.Ukrainian}», близько {far.Km} км навпростець."
                    : $"The two farthest points on the map, {far.A.Label.English} and {far.B.Label.English}, are about {far.Km} km apart.");
        if (Oldest(schools) is { } oldest)
            line(uk ? $"Найраніше датоване свідчення — {QuoteTitle(oldest.School)}, не пізніше {Year(oldest.Year, uk)}."
                    : $"The earliest record here is for {QuoteTitle(oldest.School)}. It dates to {Year(oldest.Year, uk)} or earlier.");

        for (var i = 0; i < pattern.Motifs.Count; i++)
        {
            var drawn = pattern.Motifs[i];
            var motif = drawn.Motif;
            var where = i switch
            {
                _ when single => uk ? "На облямівці" : "Along the border",
                0 => uk ? "У центрі" : "In the centre",
                _ when i == count - 1 => uk ? "По краях" : "At the edges",
                1 => uk ? "Одразу за знаками" : "Just beyond the signs",
                2 => uk ? "У наступній парі смуг" : "In the next pair of bands",
                _ => uk ? "У передостанніх смугах" : "One band in from each edge",
            };
            var label = drawn.School.Label.In(language);
            if (!single) where += uk ? $" — «{label}»" : $" — {label}";
            if (drawn.Invented) where += uk ? " · Віддзеркалений фрагмент" : " · Mirrored fragment";
            if (motif.Name is { } title)
                line(uk ? $"{where}, мотив «{title.Ukrainian}»." : $"{where}, the motif “{title.English}”.");
            else
            {
                line($"{where}. {Sentence(motif.Description.In(language))}");
            }
        }
    }

    private static string Sentence(string text)
    {
        var end = text.IndexOf(". ", StringComparison.Ordinal);
        return end < 0 ? text : text[..(end + 1)];
    }
}
