namespace ManagedCode.Vizerunok.Drawing;

internal static class Labels
{
    // Indices point into each school's documented motifs. A drawing without a
    // counterpart in the sources gets a description of its geometry only.
    private static readonly Dictionary<string, int[]> References = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = [1, 0, 3, 2],
        ["krolevets"] = [-1, -1, 0, -1],
        ["kosiv"] = [0, 0, -1],
        ["hutsul"] = [-1, -1, 0],
        ["samchykivka"] = [0, 0, 0],
        ["trypillia"] = [0, 2, -1, -1],
        ["podillia"] = [1, 3, 4],
        ["ornek"] = [1, 0, 3],
        ["boiko"] = [0, 0, 0, 0],
        ["yavoriv"] = [3, 4, 0],
        ["volyn"] = [0, 1, 3, 0],
        ["sorokoklyn"] = [0, 0, 0, 0],
        ["borshchiv"] = [0, 3, 0],
        ["opishnia"] = [0, 1, -1, 1],
        ["polissia"] = [1, 1, 1, 1],
        ["vytynanka"] = [3, 0, 2],
        ["chernihiv"] = [0, 1, 2],
        ["ruzha"] = [0, 2, 0],
        ["poltava"] = [3, 1, -1],
        ["bubnivka"] = [4, 0, 2],
        ["kylym"] = [-1, -1, -1],
        ["lemko"] = [2, 1, 5],
        ["horodok"] = [2, 3, 2, 1],
        ["lizhnyk"] = [0, 0, 0, -1],
    };

    internal static void Abstract(List<LocalizedText> notes, string key, int index)
    {
        var reference = References.TryGetValue(key, out var references) ? references[index] : index;
        Add(notes, reference >= 0 ? Schools.Motifs[key][reference] : (key, index) switch
        {
            ("krolevets", 0) => new("A bird with a stepped tail stands on a narrow band.", "Птах зі східчастим хвостом стоїть на вузькій смужці."),
            ("krolevets", 1) => new("A tulip opens between two leaves.", "Між двома листками розкривається тюльпан."),
            ("krolevets", _) => new("Zigzags run in parallel rows.", "Зигзаги лягають рівними рядами."),
            ("lizhnyk", _) => new("Two colours alternate in broad zigzag bands.", "Дві барви чергуються в широких зигзагоподібних смугах."),
            ("kosiv", _) => new("Dark lines trace pairs of waves.", "Темні лінії окреслюють парні хвилі."),
            ("hutsul", 0) => new("One diamond fits inside the next.", "Ромби вкладено один в один."),
            ("hutsul", _) => new("Four diamonds surround a fifth.", "Чотири ромби оточують п’ятий."),
            ("trypillia", 2) => new("Rays spread from a sun disc.", "Від сонячного диска розходяться промені."),
            ("trypillia", _) => new("Two sets of semicircles meet along a straight line.", "Дві низки півкіл сходяться на прямій лінії."),
            ("opishnia", _) => new("Dark rings frame a circle.", "Коло обведене темними кільцями."),
            ("poltava", _) => new("A small star nestles inside a larger one.", "У великій зірці сховалася менша."),
            ("kylym", 1) => new("A stylised flower takes shape in steps.", "Східці складаються у квітку."),
            ("kylym", 2) => new("Stepped bands form a diamond.", "Східчасті смуги утворюють ромб."),
            _ => new("A medallion grows outwards in steps.", "Медальйон розростається сходинками від середини."),
        });
    }

    internal static void Natural(List<LocalizedText> notes, string key, bool side, int choice)
    {
        int reference = (key, side) switch
        {
            ("petrykivka", false) => choice == 2 ? 0 : 1,
            ("petrykivka", true) => 3,
            ("krolevets", _) => choice == 3 ? 0 : 4,
            ("hutsul", _) when choice == 2 => 2,
            ("samchykivka", _) => 0,
            ("kosiv", false) => 0,
            ("trypillia", false) when choice == 1 => -1,
            ("trypillia", _) => 0,
            ("podillia", _) => 0,
            ("ornek", false) => choice == 1 ? 4 : 1,
            ("ornek", true) => 3,
            ("boiko", _) => 0,
            ("yavoriv", false) => choice == 2 ? 1 : 3,
            ("yavoriv", true) => 0,
            ("volyn", _) => 1,
            ("sorokoklyn", _) => 0,
            ("borshchiv", _) => 0,
            ("opishnia", false) => choice == 0 ? 1 : 0,
            ("opishnia", true) => 3,
            ("polissia", _) => 1,
            ("vytynanka", false) => choice == 0 ? 0 : 2,
            ("vytynanka", true) => 3,
            ("chernihiv", _) => 0,
            ("ruzha", false) => 0,
            ("poltava", _) => choice == 0 ? 1 : -1,
            ("bubnivka", false) => choice == 2 ? 0 : 4,
            ("bubnivka", true) => 2,
            ("lemko", _) => side || choice == 0 ? 5 : 0,
            ("horodok", _) => 2,
            ("lizhnyk", _) => 0,
            _ => -1,
        };
        if (reference >= 0) Add(notes, Schools.Motifs[key][reference]);
        if (key == "ornek" && !side && choice == 2) Add(notes, Schools.Motifs[key][0]);
        if (key == "trypillia" && !side && choice == 1) Abstract(notes, key, 2);
        if (key == "kosiv" && side) Add(notes, new("Leaves follow a curving stem.", "Листя тягнеться вздовж вигнутого стебла."));
        if (key == "ruzha" && side) Add(notes, new("The border repeats a curling wave.", "По краю біжить хвиля з завитками."));
    }

    internal static LocalizedText Credit(School school, List<LocalizedText> notes)
    {
        // Keep the pen's descriptions of geometry, but use just the documented
        // names in place of full paragraphs about each traditional motif.
        var details = notes.Select(note =>
        {
            var index = Array.IndexOf(Schools.Motifs[school.Key], note);
            if (index < 0) return note;
            var name = school.MotifNames[index];
            return new LocalizedText(name.English, $"«{name.Ukrainian}»");
        }).Distinct().ToArray();
        string Describe(PatternLanguage language)
        {
            var texts = details.Select(d => d.In(language)).ToArray();
            var names = string.Join(", ", texts.Where(t => !t.EndsWith('.')));
            var sentences = string.Join(' ', texts.Where(t => t.EndsWith('.')));
            return names.Length == 0 ? sentences : sentences.Length == 0 ? names + "." : names + ". " + sentences;
        }
        return new($"{school.Title.English} — {Describe(PatternLanguage.English)}",
            $"{school.Title.Ukrainian} — {Describe(PatternLanguage.Ukrainian)}");
    }

    private static void Add(List<LocalizedText> notes, LocalizedText text)
    {
        if (!notes.Contains(text)) notes.Add(text);
    }
}
