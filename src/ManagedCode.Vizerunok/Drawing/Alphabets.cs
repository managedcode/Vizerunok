namespace ManagedCode.Vizerunok.Drawing;

internal readonly record struct MotifEntry(PatternMotif Info, LocalizedText Label);

internal sealed class Alphabet
{
    internal int Order { get; init; }
    internal required MotifEntry[] Entries { get; init; }
    internal required Lazy<Motif[]> Drawings { get; init; }
    internal Motif[] Draw => Drawings.Value;
    internal required LocalizedText[] Notes { get; init; }
    internal required int[] Calm { get; init; }
    internal required int[] Central { get; init; }
    internal required int[] Sharp { get; init; }
    internal required Dictionary<PatternScheme, int[]> Focus { get; init; }
    internal required string Pen { get; init; }
    internal required Paint[] Palettes { get; init; }
    internal Paint[]? Natural { get; init; }
    internal Paint[]? Managed { get; init; }
    internal bool Woven { get; init; }
    internal bool Side { get; init; }
    internal bool Whole => Draw.All(m => m.Choices.Count == 0);
    internal bool Outlined { get; init; }

    internal int Count(PatternFigure figure) => figure == PatternFigure.Any ? 0 : Entries.Count(m => m.Info.Figure == figure);

    // A named school may have no match. Its own geometric motifs then make
    // the quietest companions. Keep a requested subject even outside the calm set.
    internal static int Rank(PatternMotif motif, PatternOptions options)
    {
        if (options.Subject == PatternSubject.Any) return 0;
        if (motif.Subject != options.Subject) return motif.Subject == PatternSubject.Geometric ? 2 : 3;
        return options.Figure == PatternFigure.Any || motif.Figure == options.Figure ? 0 : 1;
    }

    internal int[] Allowed(PatternFigure figure, bool isCalm)
    {
        if (figure == PatternFigure.Any || Count(figure) == 0) return isCalm ? Calm : Sharp;
        var set = isCalm ? Calm : Enumerable.Range(0, Entries.Length);
        return set.Where(i => Entries[i].Info.Figure == figure).ToArray();
    }
}
