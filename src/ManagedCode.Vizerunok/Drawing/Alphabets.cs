namespace ManagedCode.Vizerunok.Drawing;

internal sealed record Layout(PatternArrangement Arrangement, int RepeatVariety, int? BandVariety, string? Band,
    string? Rays, bool Close, bool EdgeToEdge, bool Checks, bool Pairs, bool PairFirst,
    Dictionary<PatternScheme, int[]> Focus);

internal sealed class Alphabet
{
    internal int Order { get; init; }
    internal required Motif[] Draw { get; init; }
    internal required LocalizedText[] Notes { get; init; }
    internal required int[] Calm { get; init; }
    internal required int[] Central { get; init; }
    internal required int[] Sharp { get; init; }
    internal required Layout Layout { get; init; }
    internal required string Pen { get; init; }
    internal required Paint[] Palettes { get; init; }
    internal Paint[]? Natural { get; init; }
    internal Paint[]? Managed { get; init; }
    internal bool Woven { get; init; }
    internal bool Side { get; init; }
    internal bool Whole => Draw.All(m => m.Choices.Count == 0);
    internal bool Outlined { get; init; }

    internal int Count(PatternFigure figure) => figure == PatternFigure.Any ? 0 : Draw.Count(m => m.Info.Figure == figure);

    internal int[] Allowed(PatternFigure figure, bool isCalm)
    {
        if (figure == PatternFigure.Any || Count(figure) == 0) return isCalm ? Calm : Sharp;
        var set = isCalm ? Calm : Enumerable.Range(0, Draw.Length);
        return set.Where(i => Draw[i].Info.Figure == figure).ToArray();
    }
}
