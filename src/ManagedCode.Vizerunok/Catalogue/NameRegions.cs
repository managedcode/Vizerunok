using System.Text.Json;

namespace ManagedCode.Vizerunok;

internal static class NameRegions
{
    internal sealed record Entry(string[] Oblasts, LocalizedText Why, Uri Source, LocalizedText Title);
    internal static readonly Dictionary<string, Entry> Names = Load();

    private static Dictionary<string, Entry> Load()
    {
        using var stream = typeof(NameRegions).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.names.json")!;
        return Read(stream);
    }

    private enum Priority { Alias, FirstEnglish, Ukrainian }

    internal static Dictionary<string, Entry> Read(Stream stream)
    {
        using var document = JsonDocument.Parse(stream, new JsonDocumentOptions { AllowDuplicateProperties = false });
        var root = new Field(document.RootElement, "names.json");
        var sources = root["sources"];
        var references = sources.Keys().ToDictionary(key => key, key =>
        {
            var source = sources[key];
            var url = source["url"].Link();
            if (url.Scheme != Uri.UriSchemeHttps) throw source.Error("expected HTTPS");
            var title = source["title"];
            return (Url: url, Title: new LocalizedText(title["en"].Text(), title["uk"].Text()));
        }, StringComparer.Ordinal);
        // An everywhere spelling can win a tie too. Keep those winners until the index is complete.
        var winners = new Dictionary<string, (Priority Priority, string Owner, Entry? Region)>(StringComparer.Ordinal);
        foreach (var item in root["names"].Items())
        {
            var oblasts = item["oblasts"].Items(1).Select(o => o.Text()).ToArray();
            if (!oblasts.All(OblastCodes.Known) || oblasts.Distinct(StringComparer.Ordinal).Count() != oblasts.Length)
                throw item.Error("unknown or repeated oblast");
            _ = item["strength"].OneOf("statistic", "study", "tradition");
            var reference = references[item["source"].Text()];
            var why = item["why"];
            var entry = new Entry(oblasts, new(why["en"].Text(), why["uk"].Text()), reference.Url, reference.Title);
            Register(item, entry);
        }
        foreach (var item in root["everywhere"].Items())
        {
            if (item.Value.ValueKind != JsonValueKind.String) _ = references[item["source"].Text()];
            Register(item, null);
        }
        return winners.Where(pair => pair.Value.Region is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value.Region!, StringComparer.Ordinal);

        void Register(Field item, Entry? entry)
        {
            if (item.Value.ValueKind == JsonValueKind.String)
            {
                Add(item, VariantPriority(item));
                return;
            }

            Add(item["uk"], Priority.Ukrainian);
            var first = true;
            foreach (var spelling in item["en"].Items())
            {
                Add(spelling, first ? Priority.FirstEnglish : Priority.Alias);
                first = false;
            }
            foreach (var variant in item.Optional("variants")?.Items() ?? [])
                Add(variant, VariantPriority(variant));

            static Priority VariantPriority(Field spelling) =>
                spelling.Text().EnumerateRunes().Any(Pattern.IsCyrillicLetter) ? Priority.Ukrainian : Priority.Alias;

            void Add(Field spelling, Priority priority)
            {
                var key = Lettering.Fold(spelling.Text());
                if (winners.TryGetValue(key, out var previous))
                {
                    if (priority == Priority.Ukrainian && previous.Priority == priority && previous.Owner != item.Path)
                        throw spelling.Error($"duplicate Ukrainian spelling '{key}' also in {previous.Owner}");
                    if (priority <= previous.Priority) return;
                }
                winners[key] = (priority, item.Path, entry);
            }
        }
    }

    private static readonly School[] Historical = Schools.Matching(PatternFigure.Any).OrderBy(s => s.Key, StringComparer.Ordinal).ToArray();
    private static readonly Dictionary<char, School[]> ByInitial = Historical
        .SelectMany(s => Initials(s.Title.Ukrainian).Distinct(), (school, initial) => (initial, school))
        .GroupBy(pair => pair.initial).ToDictionary(group => group.Key, group => group.Select(pair => pair.school).ToArray());

    private static IEnumerable<char> Initials(string title)
    {
        for (var i = 0; i < title.Length; i++)
        {
            if (!char.IsLetter(title[i])) continue;
            var first = i;
            var letters = 0;
            while (i < title.Length && (char.IsLetter(title[i]) || title[i] is '’' or '\''))
            {
                if (char.IsLetter(title[i])) letters++;
                i++;
            }
            if (letters >= 3) yield return char.ToUpperInvariant(title[first]);
        }
    }

    internal static (IReadOnlyList<School> Schools, IReadOnlyDictionary<string, PatternHomeland> Homes) Choose(Lettering name)
    {
        var count = (name.Sum % 15 * 4 % 15) switch
        {
            < 3 => 1,
            < 6 => 2,
            < 10 => 3,
            < 13 => 4,
            _ => 5,
        };
        var chosen = new List<School>(count);
        var homes = new Dictionary<string, PatternHomeland>(StringComparer.Ordinal);
        var split = name.Signs.TakeWhile(s => s.NameIndex == 0 && (s.Typed.Length == 0 || !char.IsWhiteSpace(s.Typed[0]))).Count();
        var first = new Word(name.Signs.Take(split));
        var second = new Word(name.Signs.Skip(split));

        if (Names.TryGetValue(name.Lookup, out var entry))
        {
            foreach (var code in entry.Oblasts)
            {
                var regional = Historical.Where(s => s.Oblasts.Contains(code, StringComparer.Ordinal)).ToArray();
                if (regional.Length == 0) continue;
                Add(regional[(first.Index + 2L * first.Length) % regional.Length],
                    new(code, null, regional.Length, entry.Why, entry.Source, entry.Title));
                break;
            }
        }

        // The lead depends only on the first word. Partners alternate between
        // words, continuing round the other word if one runs out of matches.
        if (chosen.Count == 0 && !Visit(first)) Fallback(first.Index);
        var next = second;
        while (chosen.Count < count)
        {
            var other = next == first ? second : first;
            if (Visit(next)) next = other;
            else if (!Visit(other)) Fallback(first.Index + second.Index + chosen.Count);
        }
        return (chosen.AsReadOnly(), homes.AsReadOnly());

        bool Visit(Word word)
        {
            // A common letter may have only one or two designs. Give partners at
            // least twelve slots so those designs do not turn up in every name.
            // If all letters pass, try again without empty slots before falling back.
            var minimum = chosen.Count == 0 || second.Length > 0 ? 0 : 12;
            do
            {
                for (var i = 0; i < word.Letters.Length; i++)
                {
                    var (letter, position) = word.Letters[word.Cursor % word.Letters.Length];
                    var round = word.Cursor++ / word.Letters.Length;
                    if (!ByInitial.TryGetValue(letter, out var matches)) continue;
                    var choices = Remaining(matches);
                    if (choices.Length == 0) continue;
                    var slots = Math.Max(minimum, choices.Length);
                    var slot = (word.Index + (long)Drawing.Rosettes.Alphabet.Length * position + round) % slots;
                    if (slot >= choices.Length) continue;
                    Add(choices[slot], new(null, letter, choices.Length));
                    return true;
                }
                if (minimum == 0) return false;
                minimum = 0;
            } while (true);
        }

        void Fallback(long index)
        {
            var pool = Remaining(Historical);
            Add(pool[index % pool.Length], new(null, null, pool.Length));
        }

        School[] Remaining(School[] pool) => pool.Where(s => !homes.ContainsKey(s.Key)).ToArray();

        void Add(School school, PatternHomeland home)
        {
            chosen.Add(school);
            homes.Add(school.Key, home);
        }
    }

    private sealed class Word
    {
        internal Word(IEnumerable<PatternLetter> signs)
        {
            var letters = new List<(char, int)>();
            var seen = new HashSet<char>();
            foreach (var sign in signs)
            {
                if (sign.Letter is not { } letter) continue;
                if (!sign.IsDigit && sign.Typed.Length != 0 && seen.Add(letter)) letters.Add((letter, Length));
                // Weight the sum by letter position so anagrams can differ.
                Length++;
                Index += (Length + 1L) * sign.Number;
            }
            Letters = [.. letters];
        }

        internal (char Letter, int Position)[] Letters { get; }
        internal int Length { get; }
        internal long Index { get; }
        internal int Cursor { get; set; }
    }
}
