using System.Text.Json;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

/// <summary>All schools that the generator can draw.</summary>
public static class Schools
{
    internal static readonly Dictionary<string, LocalizedText[]> Motifs = new(StringComparer.Ordinal);

    /// <summary>Every school, in a stable order.</summary>
    public static IReadOnlyList<School> All { get; } = Read();

    /// <summary>Finds a school by its key.</summary>
    /// <exception cref="ArgumentException">There is no such school.</exception>
    public static School Get(string key) =>
        All.FirstOrDefault(school => string.Equals(school.Key, key, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"There is no school '{key}'. Known schools: {string.Join(", ", All.Select(school => school.Key))}.", nameof(key));

    internal static IReadOnlyList<School>? Requested(PatternOptions options)
    {
        if (options.Schools is not { } keys) return options.School is null ? null : [Get(options.School)];
        if (keys.Count is < 1 or > 3)
            throw new ArgumentException("Choose one to three schools.", nameof(options));

        var schools = keys.Select(Get).ToArray();
        if (options.School is { } single && (schools.Length != 1 || schools[0] != Get(single)))
            throw new ArgumentException("School and Schools disagree. Use Schools alone for a mix.", nameof(options));
        for (var i = 1; i < schools.Length; i++)
        {
            if (Array.IndexOf(schools, schools[i]) != i)
                throw new ArgumentException($"Repeated school '{schools[i].Key}'. Choose different schools.", nameof(options));
        }

        if (schools.Length == 3 && string.CompareOrdinal(schools[1].Key, schools[2].Key) > 0)
            (schools[1], schools[2]) = (schools[2], schools[1]);
        return Array.AsReadOnly(schools);
    }

    /// <summary>Finds the school that a name leads to. Every school draws a lot for the name, and the highest lot wins.</summary>
    public static School For(string name) => Choose(NameKey.Normalize(name), All);

    private static readonly Dictionary<PatternFigure, IReadOnlyList<School>> ByFigure =
        Enum.GetValues<PatternFigure>().ToDictionary(figure => figure, figure => figure == PatternFigure.Any
            ? All
            : All.Where(s => Drawing.Motifs.Schools[s.Key].Count(figure) >= 2).ToArray());

    internal static IReadOnlyList<School> Matching(PatternFigure figure) => ByFigure[figure];

    // Highest unsigned big-endian prefix of SHA-256(UTF8(key + "/" + name)).
    // A tie goes to the ordinally earlier key, independent of catalogue order.
    internal static School Choose(string normalized, IReadOnlyList<School> schools)
    {
        var winner = schools[0];
        ulong best = 0;
        foreach (var candidate in schools)
        {
            var score = Seed.Score(candidate.Key + "/" + normalized);
            if (score > best || (score == best && string.CompareOrdinal(candidate.Key, winner.Key) < 0))
            {
                winner = candidate;
                best = score;
            }
        }

        return winner;
    }

    private static System.Collections.ObjectModel.ReadOnlyCollection<School> Read()
    {
        using var stream = typeof(Schools).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.Data.Facts.json")!;
        using var facts = JsonDocument.Parse(stream);
        var schools = new List<School>();
        foreach (var item in facts.RootElement.GetProperty("traditions").EnumerateObject())
        {
            var data = item.Value;
            LocalizedText Text(string key) => new(data.GetProperty(key).GetProperty("en").GetString()!, data.GetProperty(key).GetProperty("uk").GetString()!);
            var motifs = data.GetProperty("motifs").EnumerateArray().ToArray();
            var names = Array.ConvertAll(motifs, MotifName);
            schools.Add(new School
            {
                Key = item.Name,
                Title = Text("title"),
                Place = Text("place"),
                Technique = Text("technique"),
                Colors = Text("colors"),
                Story = Text("story"),
                MotifNames = Array.AsReadOnly(names),
                Latitude = data.GetProperty("lat").GetDouble(),
                Longitude = data.GetProperty("lon").GetDouble(),
                Sources = Array.AsReadOnly(data.GetProperty("sources").EnumerateArray().Select(s => new Uri(s.GetProperty("url").GetString()!)).ToArray()),
            });
            Motifs[item.Name] = motifs.Select((m, i) => new LocalizedText(
                $"{names[i].English}. {m.GetProperty("description").GetProperty("en")}",
                $"«{names[i].Ukrainian}». {m.GetProperty("description").GetProperty("uk")}")).ToArray();
        }

        return schools.AsReadOnly();
    }

    private static LocalizedText MotifName(JsonElement motif)
    {
        var name = motif.GetProperty("translit").GetString()!;
        var meaning = motif.GetProperty("en").GetString()!;
        var english = meaning switch
        {
            "Volyn star" => $"{name}, the {meaning}",
            "Saint Nicholas" or "S-shaped spiral" => $"{name} ({meaning})",
            _ when name == meaning => name,
            _ => $"{name} ({meaning.ToLowerInvariant()})",
        };
        return new(english, motif.GetProperty("uk").GetString()!);
    }
}
