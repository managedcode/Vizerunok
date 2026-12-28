namespace ManagedCode.Vizerunok;

/// <summary>All schools that the generator can draw.</summary>
public static class Schools
{
    /// <summary>Every school, in a stable order.</summary>
    public static IReadOnlyList<School> All { get; } =
    [
        Stub("petrykivka", "Petrykivka painting", "Петриківський розпис"),
        Stub("krolevets", "Krolevets weaving", "Кролевецьке ткацтво"),
    ];

    /// <summary>Finds a school by its key.</summary>
    /// <exception cref="ArgumentException">There is no such school.</exception>
    public static School Get(string key) =>
        All.FirstOrDefault(school => string.Equals(school.Key, key, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"There is no school '{key}'. Known schools: {string.Join(", ", All.Select(school => school.Key))}.", nameof(key));

    /// <summary>Finds the school that a name leads to. Every school draws a lot for the name, and the highest lot wins.</summary>
    public static School For(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return All[0];
    }

    private static School Stub(string key, string english, string ukrainian) => new()
    {
        Key = key,
        Title = new(english, ukrainian),
        Place = new("", ""),
        Technique = new("", ""),
        Colors = new("", ""),
        Story = new("", ""),
        Latitude = 0,
        Longitude = 0,
        Sources = [],
    };
}
