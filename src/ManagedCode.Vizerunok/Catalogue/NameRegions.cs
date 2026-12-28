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

    internal static (School School, PatternHomeland Homeland) Choose(Lettering name)
    {
        var pool = Schools.Matching(PatternFigure.Any).OrderBy(s => s.Key, StringComparer.Ordinal).ToArray();
        if (Names.TryGetValue(name.Lookup, out var entry))
        {
            foreach (var code in entry.Oblasts)
            {
                var regional = pool.Where(s => s.Oblasts.Contains(code, StringComparer.Ordinal)).ToArray();
                if (regional.Length != 0)
                    return (Pick(regional), new(code, null, regional.Length, entry.Why, entry.Source, entry.Title));
            }
        }

        foreach (var sign in name.Signs)
        {
            if (sign.NameIndex != 0 || sign.Letter is not { } letter || sign.IsDigit) continue;
            var matches = pool.Where(s => char.ToUpperInvariant(s.Title.Ukrainian[0]) == letter).ToArray();
            if (matches.Length != 0) return (Pick(matches), new(null, letter, matches.Length));
        }
        return (Pick(pool), new(null, null, pool.Length));

        School Pick(School[] choices) => choices[name.Index(choices.Length)];
    }
}
