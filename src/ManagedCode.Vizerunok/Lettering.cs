using System.Globalization;
using System.Text;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal sealed record Lettering(IReadOnlyList<PatternLetter> Signs, string Lookup)
{
    internal int Sum { get; } = Signs.Sum(s => s.Number);
    internal int BorderIndex(int count) => (Signs.TakeWhile(s => s.NameIndex == 0).Sum(s => s.Number) - 1) % count;
    internal bool Paired => Signs[^1].NameIndex == 1;

    // The SVG identity must depend only on what was sewn, including the
    // difference between a digit and the letter with the same rosette.
    internal string Key => string.Concat(Signs.Select(s =>
        (s.NameIndex == 1 ? "/" : "") + (s.IsDigit ? (char)('0' + s.Number - 1) : s.Letter ?? '-')));

    private const string Latin = "АБЦДЕФҐГІЙКЛМНОПКРСТУВВХИЗ";
    private static readonly (string Sound, string Letters)[] Sounds =
    [
        ("shch", "Щ"), ("zgh", "ЗГ"), ("zh", "Ж"), ("kh", "Х"), ("ts", "Ц"), ("ch", "Ч"), ("sh", "Ш"),
        ("ya", "Я"), ("ia", "Я"), ("yu", "Ю"), ("iu", "Ю"), ("ye", "Є"), ("ie", "Є"), ("yi", "Ї"),
    ];

    internal static Lettering Read(string name)
    {
        var parts = name.Split(['+', '&'], 3, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) parts = [name.Trim()];
        var signs = new List<PatternLetter>();
        for (var row = 0; row < Math.Min(2, parts.Length); row++)
            ReadRow(parts[row], row, signs);
        return new(signs.AsReadOnly(), Fold(parts[0].Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries)[0]));
    }

    // Index spellings independently of transliteration. For example, a Latin
    // spelling and its Ukrainian equivalent may both be listed in one record.
    internal static string Fold(string name)
    {
        var result = new StringBuilder();
        foreach (var rune in NameKey.Normalize(name).EnumerateRunes())
            if (!Mark(rune)) result.Append(Base(rune));
        return result.ToString();
    }

    private static bool Mark(Rune rune) => Rune.GetUnicodeCategory(rune) is
        UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark or UnicodeCategory.SpacingCombiningMark;

    private static Rune Base(Rune rune) => rune.Value switch
    {
        'ї' or 'й' or 'ё' or 'ў' => rune,
        'ł' => new('l'),
        'ø' => new('o'),
        'đ' or 'ð' => new('d'),
        'ı' => new('i'),
        'ħ' => new('h'),
        _ => NameKey.WithoutAccent(rune),
    };

    private static void ReadRow(string name, int row, List<PatternLetter> signs)
    {
        var start = signs.Count;
        var text = new StringBuilder();
        var offsets = new List<int>();
        // Keep the original UTF-16 spans for digraphs and combining accents.
        for (var i = 0; i < name.Length;)
        {
            var from = i;
            var rune = At(i);
            i += rune.Utf16SequenceLength;
            if (Mark(rune)) continue;
            // Preserve a decomposed Hangul syllable as one letter as well.
            if (rune.Value is >= 0x1100 and <= 0x1112 && i < name.Length && name[i] is >= '\u1161' and <= '\u1175')
            {
                i++;
                if (i < name.Length && name[i] is >= '\u11a8' and <= '\u11c2') i++;
            }
            while (i < name.Length && Mark(At(i))) i += At(i).Utf16SequenceLength;
            var point = i - from == 1 && rune.IsAscii ? Rune.ToLowerInvariant(rune)
                : Rune.IsWhiteSpace(rune) ? rune : Rune.GetRuneAt(NameKey.Normalize(name[from..i]), 0);
            point = Base(point);
            offsets.Add(from);
            if (!point.IsBmp) offsets.Add(from);
            text.Append(point);
        }
        offsets.Add(name.Length);

        var folded = text.ToString();
        var hasLetter = false;
        for (var i = 0; i < folded.Length;)
        {
            var from = i;
            var point = Rune.GetRuneAt(folded, i);
            i += point.Utf16SequenceLength;
            if (Rune.IsWhiteSpace(point) || point.Value is '-' or 0x2010 or 0x2011)
            {
                signs.Add(new(name[offsets[from]..offsets[i]], null, 0, false, false, Rosettes.Cross, row));
                continue;
            }
            var digit = Rune.IsDigit(point);
            if (!digit && (!Rune.IsLetter(point) || point.Value is 0x02bc or 0x02bb)) continue;
            hasLetter = true;
            var letters = digit ? Rosettes.Alphabet[(int)Rune.GetNumericValue(point)].ToString() : Translate(point);
            if (point.IsAscii)
            {
                foreach (var (sound, replacement) in Sounds)
                {
                    if (!folded.AsSpan(from).StartsWith(sound, StringComparison.Ordinal)) continue;
                    letters = replacement;
                    i = from + sound.Length;
                    break;
                }
            }
            foreach (var letter in letters)
            {
                var typed = name[offsets[from]..offsets[i]];
                if (letters == "ЗГ") typed = letter == 'З' ? name[offsets[from]..offsets[from + 1]] : name[offsets[from + 1]..offsets[i]];
                Add(typed, letter, digit);
            }
        }
        if (hasLetter) return;

        signs.RemoveRange(start, signs.Count - start);
        var hash = Seed.Hash(NameKey.Normalize(name));
        for (var i = 0; i < 3; i++)
        {
            Add("", Rosettes.Alphabet[(int)(hash % 33)], false);
            hash /= 33;
        }

        Rune At(int index) => Rune.TryGetRuneAt(name, index, out var value) ? value : Rune.ReplacementChar;

        void Add(string typed, char letter, bool digit)
        {
            var index = Rosettes.Alphabet.IndexOf(letter);
            signs.Add(new(typed, letter, index + 1, !digit && Rosettes.Vowels.Contains(letter), digit, Rosettes.Signs[index], row));
        }
    }

    private static string Translate(Rune point)
    {
        var upper = Rune.ToUpperInvariant(point);
        if (upper.IsBmp && Rosettes.Alphabet.Contains((char)upper.Value)) return upper.ToString();
        return point.Value switch
        {
            >= 'a' and <= 'z' => Latin[point.Value - 'a'].ToString(),
            'ß' => "СС",
            'æ' => "АЕ",
            'œ' => "ОЕ",
            'þ' => "Т",
            'ы' => "И",
            'э' => "Е",
            'ё' => "Є",
            'ъ' => "Ь",
            'ў' => "В",
            _ => Rosettes.Alphabet[point.Value % 33].ToString(),
        };
    }
}
