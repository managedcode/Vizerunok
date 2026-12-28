using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

/// <summary>All schools that the generator can draw.</summary>
public static class Schools
{
    /// <summary>Every school, in a stable order.</summary>
    public static IReadOnlyList<School> All { get; } = PatternReader.Embedded();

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

    /// <summary>Finds the historical school with the highest score for a name. Use <see cref="Get"/> for a modern design.</summary>
    public static School For(string name) => Choose(NameKey.Normalize(name), All);

    private static readonly Dictionary<PatternFigure, IReadOnlyList<School>> ByFigure =
        Enum.GetValues<PatternFigure>().ToDictionary(figure => figure, figure => Candidates(All, figure));

    internal static IReadOnlyList<School> Candidates(IEnumerable<School> schools, PatternFigure figure) =>
        schools.Where(s => s.Group == PatternGroup.Historical && (figure == PatternFigure.Any || s.Art.Count(figure) >= 2)).ToArray();

    internal static IReadOnlyList<School> Matching(PatternFigure figure) => ByFigure[figure];

    internal static IReadOnlyList<School> Matching(PatternOptions options)
    {
        if (options.Subject == PatternSubject.Any && options.Mix == PatternMix.One) return Matching(options.Figure);
        return All.Where(s => (options.Mix == PatternMix.Free || s.Group == PatternGroup.Historical) &&
            (options.Subject == PatternSubject.Any
                ? options.Figure == PatternFigure.Any || s.Art.Count(options.Figure) > 0
                : s.Motifs.Any(m => m.Subject == options.Subject))).ToArray();
    }

    internal static IReadOnlyList<School> Leads(PatternOptions options, IReadOnlyList<School> pool)
    {
        if (options.Figure == PatternFigure.Any || options.Subject == PatternSubject.Any) return pool;
        var both = pool.Where(s => s.Motifs.Any(m => m.Subject == options.Subject && m.Figure == options.Figure)).ToArray();
        return both.Length == 0 ? pool : both;
    }

    internal static IReadOnlyList<School> Select(string name, PatternOptions options, School? lead = null)
    {
        var pool = Matching(options);
        lead ??= Choose(name, Leads(options, pool), options.Mix == PatternMix.Free);
        if (options.Mix == PatternMix.One) return [lead];

        var seed = new Seed(lead.Key + "/partners/" + name);
        var blend = options.Mix == PatternMix.Blend;
        var count = blend ? options.Styles ?? 2 + seed.Next(2) : 1 + seed.Next(3);
        if (options.Grid == 1 && options.Shape is PatternShape.Cover or PatternShape.Tile &&
            options.Scheme is null or PatternScheme.Repeat && !blend) count = 1;
        if (options.Grid == 2 && options.Arrangement is PatternArrangement.Straight or PatternArrangement.Mirror or PatternArrangement.Brick &&
            (!blend || options.Styles is null)) count = Math.Min(2, count);

        static bool Counted(School school) => school.Art.Pen is "stitch" or "weave" or "bead";
        var partners = pool.Where(s => s != lead).ToList();
        var chosen = new List<School>();
        while (chosen.Count < count - 1 && partners.Count > 0)
        {
            var family = blend && seed.Next(3) != 0 ? partners.FindAll(s => Counted(s) == Counted(lead)) : [];
            var choices = family.Count > 0 ? family : partners;
            var partner = choices[seed.Next(choices.Count)];
            chosen.Add(partner);
            partners.Remove(partner);
        }
        return Array.AsReadOnly<School>([lead, .. chosen.OrderBy(s => s.Key, StringComparer.Ordinal)]);
    }

    // Highest unsigned big-endian prefix of SHA-256(UTF8(key + "/" + name)).
    // A tie goes to the ordinally earlier key, independent of catalogue order.
    internal static School Choose(string normalized, IReadOnlyList<School> schools, bool includeModern = false)
    {
        School? winner = null;
        ulong best = 0;
        foreach (var candidate in schools)
        {
            if (!includeModern && candidate.Group != PatternGroup.Historical) continue;
            var score = Seed.Score(candidate.Key + "/" + normalized);
            if (winner is null || score > best || (score == best && string.CompareOrdinal(candidate.Key, winner.Key) < 0))
            {
                winner = candidate;
                best = score;
            }
        }

        return winner ?? throw new InvalidOperationException("No historical school matches the requested figure.");
    }
}
