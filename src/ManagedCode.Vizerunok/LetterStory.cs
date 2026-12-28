using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal static partial class Story
{
    private static readonly string[] LetterNames =
    [
        "A", "B", "V", "H", "G", "D", "E", "Ye", "Zh", "Z", "Y", "I", "Yi", "Yot", "K", "L", "M",
        "N", "O", "P", "R", "S", "T", "U", "F", "Kh", "Ts", "Ch", "Sh", "Shch", "soft sign", "Yu", "Ya",
    ];

    private static void Letters(Pattern pattern, Lettering name, PatternLanguage language, Action<string> line)
    {
        var uk = language == PatternLanguage.Ukrainian;
        string Letter(char value) => uk ? value.ToString() : LetterNames[Rosettes.Alphabet.IndexOf(value)];
        string Sign(PatternLetter sign)
        {
            if (sign.Letter is not { } letter) return "✚";
            var label = sign.IsDigit ? sign.Typed : Letter(letter);
            return FormattableString.Invariant($"{label} ({sign.Number})");
        }
        line(uk ? "Цю сучасну абетку знаків ми придумали для Vizerunok. У давніх вишивках її не було."
                : "We made this alphabet of signs for Vizerunok. It is a modern invention.");
        line(uk ? "Кожна літера має свій номер в українській абетці й свою розетку."
                : "Each Ukrainian letter has a number in the alphabet and its own rosette.");
        line(pattern.Drawing.Layout.In(language));
        var columns = pattern.Drawing.LetterColumns;
        if (name.Paired)
            line(uk ? "Так прочитаєш перше ім’я. Друге читай у зміщених рядах, починаючи зліва в другому ряду. Перше ім’я задає облямівку й традиційні барви."
                    : "This gives you the first name. For the second, start on the left of the first staggered row and follow the staggered rows below. The first name sets the border and the traditional colours.");
        else if (name.Signs.Count > columns)
        {
            var start = (name.Signs.Count + columns - 1) / columns / 2 + 1;
            line(uk ? $"У зміщених рядах повторюються ті самі рядки, починаючи з рядка № {start}."
                    : $"The staggered rows repeat the same lines, starting at line {start}.");
        }
        else if (columns is > 1 and <= 7)
            line(uk ? "Кожен другий ряд починається із середини імені."
                    : "Every other row starts halfway through the name.");

        var padded = false;
        foreach (var part in name.Signs.GroupBy(s => s.NameIndex))
        {
            if (name.Paired)
                line(part.Key == 0 ? uk ? "Перше ім’я" : "First name" : uk ? "Друге ім’я" : "Second name");
            if (part.First().Typed.Length == 0)
                line(uk ? "Літер і цифр немає. Три знаки взято з хешу запису."
                        : "There are no letters or digits. Three signs come from the hash of the input.");
            foreach (var row in part.Chunk(columns))
            {
                padded |= row.Length < columns;
                line(string.Join(" · ", row.Select(Sign).Concat(Enumerable.Repeat("✚", columns - row.Length))));
            }
        }
        if (padded)
            line(uk ? "Хрестики після останнього знака імені доповнюють рядок. Пропусти їх."
                    : "Skip the crosses after the last sign of a name. They fill the rest of the line.");
        if (name.Signs.Any(s => s.IsDigit))
            line(uk ? "До кожної цифри додаємо один і вишиваємо відповідний знак акцентною барвою."
                    : "Add one to each digit to find its sign in the accent colour.");
        if (name.Signs.Any(s => s.Letter is null))
            line(uk ? "Хрестик у порожньому ромбі позначає пробіл або дефіс."
                    : "A cross in an empty diamond stands for a space or a hyphen.");

        if (pattern.Homeland is { } home)
        {
            if (home.Oblast is { } code)
            {
                line(home.Why!.In(language));
                line(home.Title!.In(language));
                line(home.Source!.OriginalString);
                line(uk ? $"Беремо історичні орнаменти цього краю ({code}). Їх у каталозі — {home.Candidates}."
                        : $"We count the historical designs from this region ({code}). There are {home.Candidates} in the catalogue.");
            }
            else if (home.Letter is { } initial)
            {
                var count = home.Candidates;
                line(uk ? "Беремо першу літеру імені, з якої починається хоча б одна назва орнаменту."
                        : "Try each letter in order until it matches the first letter of a Ukrainian design name.");
                line(uk ? $"На літеру «{initial}» маємо {count} {CountWord(count)}."
                        : count == 1 ? $"One historical design starts with {Letter(initial)}."
                        : $"{count} historical designs start with {Letter(initial)}.");
            }
            else
                line(uk ? $"Жодна літера не підійшла. Беремо всі історичні орнаменти ({home.Candidates})."
                        : $"No letter matched a title. All {home.Candidates} historical designs take part.");
            var position = name.Index(home.Candidates) + 1;
            var total = name.Paired ? (uk ? "Сума чисел першого імені" : "The numbers in the first name")
                                    : (uk ? "Сума чисел" : "The numbers");
            line(uk ? $"{total} — {name.Sum}. Лічимо за ключами по колу й отримуємо № {position} — «{pattern.School.Title.Ukrainian}»."
                    : $"{total} add up to {name.Sum}. Counting round the list in key order gives number {position}, {pattern.School.Title.English}.");
        }
        else
            line(uk ? $"Для облямівки обрано «{pattern.School.Title.Ukrainian}». Сума чисел — {name.Sum}."
                    : $"The chosen border is {pattern.School.Title.English}. The numbers add up to {name.Sum}.");

        var motif = pattern.Motifs[0].Number;
        line(uk ? $"За цією сумою серед мотивів для смуги обираємо мотив № {motif} з каталогу."
                : $"The same sum picks a border motif from those that form a row. Its catalogue number is {motif}.");
        var ink = LetterField.Inks(pattern.Drawing.Palettes[0].Colors);
        if (ink.Length >= 3)
            line(uk ? $"Приголосні вишито барвою {ink[0]}, голосні — {ink[1]}, сітку — {ink[2]}."
                    : $"Consonants use {ink[0]}, vowels use {ink[1]} and the lattice uses {ink[2]}.");
        else
            line(uk ? "У голосних серединка того ж кольору, що й пелюстки. У приголосних вона контрастна."
                    : "Vowels have a centre the colour of the petals. Consonants have a contrasting centre.");

        static string CountWord(int count) => count % 100 is >= 11 and <= 14 ? "орнаментів" : (count % 10) switch
        {
            1 => "орнамент",
            2 or 3 or 4 => "орнаменти",
            _ => "орнаментів",
        };
    }
}
