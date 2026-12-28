using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal static class Groups
{
    private const int Neighbours = 12;

    private sealed record Entry(string Name, School? Fixed, IReadOnlyList<School> Candidates);

    internal static Dictionary<string, School> Assign(IEnumerable<(string Key, PatternOptions Options)> requests)
    {
        // GroupBy keeps the first appearance of each normalized name, even if a later shape pins it.
        var entries = requests.GroupBy(r => r.Key, StringComparer.Ordinal).Select(group =>
        {
            var schools = group.Where(r => r.Options.School is not null).Select(r => Schools.Get(r.Options.School!)).Distinct().ToArray();
            if (schools.Length > 1) throw new ArgumentException($"Conflicting schools for '{group.Key}'");
            var figures = group.Select(r => r.Options.Figure).Where(f => f != PatternFigure.Any).Distinct().ToArray();
            if (schools.Length == 0 && figures.Length > 1) throw new ArgumentException($"Conflicting figures for '{group.Key}'");
            return new Entry(group.Key, schools.FirstOrDefault(), Schools.Matching(figures.FirstOrDefault()));
        }).ToArray();

        return entries.Length <= Schools.All.Count ? AssignOnce(entries) : AssignNeighbours(entries);
    }

    // Group lots use the prototype's separator, independent of the name-only school draw.
    private static ulong Lot(Entry entry, School school) => Seed.Score(school.Key + "|" + entry.Name);

    private static Dictionary<string, School> AssignOnce(Entry[] entries)
    {
        var result = new Dictionary<string, School>(StringComparer.Ordinal);
        var used = new HashSet<School>();
        foreach (var entry in entries)
        {
            if (entry.Fixed is not { } school) continue;
            result.Add(entry.Name, school);
            used.Add(school);
        }

        // Draw restricted pools first so an unrestricted name cannot take their last school.
        var lots = from entry in entries
                   where entry.Fixed is null
                   from school in entry.Candidates
                   orderby entry.Candidates.Count, Lot(entry, school) descending,
                       school.Key descending, entry.Name descending
                   select (entry.Name, School: school);
        foreach (var (name, school) in lots)
        {
            if (!result.ContainsKey(name) && used.Add(school)) result.Add(name, school);
        }
        // A figure can have fewer schools than there are names asking for it.
        foreach (var entry in entries)
        {
            if (!result.ContainsKey(entry.Name)) result.Add(entry.Name, entry.Candidates.MaxBy(s => Lot(entry, s))!);
        }
        return result;
    }

    private static Dictionary<string, School> AssignNeighbours(Entry[] entries)
    {
        var result = new Dictionary<string, School>(StringComparer.Ordinal);
        var last = new Dictionary<School, int>();
        for (var i = 0; i < entries.Length; i++)
        {
            var entry = entries[i];
            var school = entry.Fixed ?? entry.Candidates.MaxBy(candidate =>
            {
                var age = Math.Min(Neighbours + 1, i - last.GetValueOrDefault(candidate, -Neighbours - 1));
                // Leave room for explicit schools just ahead of this name as well.
                for (var j = i + 1; j <= i + Neighbours && j < entries.Length; j++)
                {
                    if (entries[j].Fixed == candidate) age = Math.Min(age, j - i);
                }
                return (age, Lot(entry, candidate));
            })!;
            result.Add(entry.Name, school);
            last[school] = i;
        }
        return result;
    }
}
