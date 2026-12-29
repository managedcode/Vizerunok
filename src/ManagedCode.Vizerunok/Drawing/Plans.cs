using static ManagedCode.Vizerunok.PatternScheme;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private readonly record struct Plan(int Grid, int Variety, PatternArrangement? Arrangement = null);

    private static readonly Plan[] Repeats =
    [
        new(3, 1, PatternArrangement.Straight), new(2, 1, PatternArrangement.Mirror),
        new(3, 2, PatternArrangement.Straight), new(4, 1, PatternArrangement.Mirror),
        new(4, 2, PatternArrangement.Mirror), new(3, 3, PatternArrangement.Straight),
        new(4, 2, PatternArrangement.Checkerboard), new(4, 3, PatternArrangement.Straight),
        new(2, 2, PatternArrangement.Straight), new(4, 2, PatternArrangement.Brick),
    ];
    private static readonly Plan[] Stripes = [new(2, 2), new(3, 3), new(3, 2), new(4, 3), new(4, 2), new(2, 3), new(6, 3)];
    private static readonly Plan[] Medallions = [new(1, 2), new(2, 2), new(1, 3), new(2, 3), new(3, 2), new(3, 3)];
    private static readonly Plan[] Rings = [new(1, 2), new(1, 3), new(2, 2), new(2, 3), new(3, 2), new(3, 3)];
    private static readonly Plan[] Runners = [new(2, 2), new(2, 3), new(3, 2), new(3, 3), new(4, 2), new(4, 3)];

    internal static int RepeatCapacity(PatternShape shape, int grid, PatternArrangement? arrangement)
    {
        var columns = grid * (shape switch { PatternShape.Card => 3, PatternShape.Strip => 18, _ => 1 });
        if (grid == 1) return columns;
        return arrangement is null or PatternArrangement.Checkerboard && grid % 2 == 0 ? grid * columns : grid;
    }

    internal static PatternOptions Resolve(IReadOnlyList<School> schools, string name, PatternOptions options)
    {
        var compose = options.Mix != PatternMix.One || options.Invent == true;
        // A tile keeps its original drawing unless the caller names a mix. Then it is the square of the same name.
        var original = options.SelectedMix is null && options.Shape == PatternShape.Tile;
        if (schools.Count <= 3 && !compose && original && options.Scheme is null && options.Arrangement is null &&
            options.Grid is null && options.Variety is null)
        {
            if (options.Subject == PatternSubject.Any || schools.Count > 1) return options;
            return options with { Scheme = Repeat, Grid = 1, Variety = 1, Arrangement = PatternArrangement.Straight };
        }

        var lead = schools[0];
        var seed = new Seed(lead.Key + "/structure/" + name);
        var square = options.Shape is PatternShape.Tile or PatternShape.Cover;
        var schemes = options.Mix == PatternMix.Free
            ? [Repeat, Bands, Medallion, Radial, Axis] : lead.Schemes;
        var scheme = options.Scheme ?? (options.Arrangement.HasValue ? Repeat :
            !square ? Bands : options.Grid.HasValue || !compose && original ? Repeat :
            schemes[seed.Next(schemes.Count)]);
        if (!square && scheme is not (Bands or Repeat))
            throw new ArgumentException("Cards and strips accept bands or repeat.", nameof(options));
        if (scheme != Repeat && options.Arrangement.HasValue)
            throw new ArgumentException("Arrangement requires a repeat.", nameof(options));

        var plans = scheme switch
        {
            Repeat => Repeats,
            Bands => Stripes,
            Medallion => Medallions,
            Radial => Rings,
            Axis => Runners,
            _ => throw new ArgumentOutOfRangeException(nameof(options)),
        };
        var requestedGrid = options.Grid ?? (scheme == Bands && !square ? 2 : (int?)null);
        var matches = plans.Where(p =>
            (options.Calm < 0.75 || p.Variety != 3) &&
            (requestedGrid is null || p.Grid == requestedGrid) &&
            (options.Variety is null || p.Variety == options.Variety) &&
            (options.Arrangement is null || p.Arrangement == options.Arrangement) &&
            (scheme != Repeat || p.Grid >= schools.Count)).ToArray();
        var plan = matches.Length == 0 ? plans[0] : seed.Pick<Plan>(matches);
        var grid = requestedGrid ?? plan.Grid;
        var variety = Math.Max(schools.Count, options.Variety ?? plan.Variety);
        if (options.Invent == true && options.Variety is null) variety = Math.Max(2, variety);
        if (grid == 1 && square && scheme == Repeat || grid == 1 && scheme == Bands && options.Variety is null && schools.Count == 1)
            variety = 1;
        var arrangement = options.Arrangement ?? plan.Arrangement;
        if (scheme == Repeat)
        {
            // Staggered rows and alternating reflections need an even period.
            if (requestedGrid is null && (grid < schools.Count || arrangement != PatternArrangement.Straight && grid % 2 == 1))
                grid = schools.Count switch { 5 => 6, 3 or 4 => 4, _ => 2 };
            if (grid % 2 == 1 && arrangement != PatternArrangement.Straight)
                throw new ArgumentException("Use straight for an odd grid so the repeat closes.", nameof(options));
            if (schools.Count > RepeatCapacity(options.Shape, grid, options.Arrangement))
                throw new ArgumentException("A mixed repeat needs one row per school or enough cells in a checkerboard.", nameof(options));
            if (grid > 1 && grid < schools.Count) arrangement = PatternArrangement.Checkerboard;
        }

        return options with { Scheme = scheme, Grid = grid, Variety = variety, Arrangement = arrangement };
    }
}
