using static ManagedCode.Vizerunok.PatternFigure;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed class Alphabet((Action<T> Draw, PatternFigure? Figure)[] motifs, int[] calm, int[] central,
    int[] quarter, bool woven = false, int? sharpCount = null, bool whole = false)
{
    internal Action<T>[] Draw { get; } = motifs.Select(m => m.Draw).ToArray();
    internal int[] Calm => calm;
    internal int[] Central => central;
    internal int[] Quarter => quarter;
    internal bool Woven => woven;
    internal bool Whole => whole;

    // Keep the original sharp indices and modulo even when the calm alphabet grows.
    private readonly int[] _sharp = Enumerable.Range(0, sharpCount ?? motifs.Length).ToArray();

    internal int Count(PatternFigure figure) => figure == Any ? 0 : motifs.Count(m => m.Figure == figure);

    internal int[] Allowed(PatternFigure figure, bool isCalm)
    {
        if (figure == Any || Count(figure) == 0) return isCalm ? Calm : _sharp;
        var set = isCalm ? Calm : Enumerable.Range(0, motifs.Length);
        return set.Where(i => motifs[i].Figure == figure).ToArray();
    }
}

internal static partial class Motifs
{
    internal static readonly Dictionary<string, Alphabet> Schools = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = new([(PetrFlower, Round), (PetrOnion, Round), (PetrLeaf, null), (PetrBerry, Round)],
            [0, 1, 2, 3], [0, 3], []),
        ["krolevets"] = new([(KrolBird, null), (KrolTulip, null), (KrolRhomb, Square), (KrolChev, Triangular)],
            [0, 1, 2, 3], [2], [2], woven: true),
        ["kosiv"] = new([(KosSun, Round), (KosTulip, null), (KosWave, Round)],
            [0, 1, 2], [0], []),
        ["hutsul"] = new([(HutRhomb, Square), (HutQuad, Square), (HutX, Triangular)],
            [0, 1, 2], [0, 2], [0, 2]),
        ["samchykivka"] = new([(SamEye, Round), (SamCone, null), (SamLeaf, null)],
            [0, 1, 2], [0, 2], []),
        ["trypillia"] = new([(TrySpiral, Round), (TryArcs, Round), (TrySun, Round), (TryEye, Round)],
            [0, 1, 2, 3], [0, 2, 3], [2, 3]),
        ["podillia"] = new([(PodHorn, Square), (PodTeeth, Triangular), (PodStar, Triangular)],
            [0, 1, 2], [0, 2], [0], woven: true),
        ["ornek"] = new([(OrnTulip, null), (OrnRose, Round), (OrnBadam, null)],
            [0, 1, 2], [1], []),
        ["boiko"] = new([(t => Boiko(t, 1, "agbk"), Triangular), (t => Boiko(t, 2, "akgcb"), Triangular),
            (t => Boiko(t, 2, "agbg"), Triangular), (t => Boiko(t, 1, "kcagb"), Triangular)],
            [0, 1, 2, 3], [0, 1, 2, 3], []),
        ["yavoriv"] = new([(YavWheel, Round), (YavRay, Round), (YavBranch, null)],
            [0, 1, 2], [0, 1], []),
        ["volyn"] = new([(VolStar, Triangular), (VolStar2, Triangular), (VolRing, Square), (VolOct, Triangular)],
            [0, 1, 2, 3], [0, 1, 2, 3], [], woven: true),
        ["sorokoklyn"] = new([(SorA, Triangular), (SorB, Triangular), (SorC, Triangular), (SorD, Triangular)],
            [0, 2, 3], [0, 2], [], woven: true, sharpCount: 3),
        ["borshchiv"] = new([(BorDots, Round), (BorBig, Round), (BorCol, Square)],
            [0, 1, 2], [1], []),
        ["opishnia"] = new([(OpiFlower, Round), (OpiGrape, Round), (OpiCurl, Round), (OpiGrapeSoft, Round)],
            [0, 2, 3], [0, 2], [], sharpCount: 3),
        ["polissia"] = new([(PolStep, Square), (PolStep2, Square), (PolStep3, Square), (PolStep4, Square)],
            [1, 2, 3], [1, 3], [1], woven: true, sharpCount: 3),
        ["vytynanka"] = new([(VytBird, null), (VytTree, null), (VytRose, Round)],
            [0, 1, 2], [2], []),
        ["chernihiv"] = new([(CheRh, Square), (CheStar, Triangular), (CheWave, Triangular)],
            [0, 1, 2], [0, 1, 2], [0], woven: true),
        ["ruzha"] = new([(t => Ruz(t, 8, 5.4), Triangular), (t => Ruz(t, 16, 6.6), Triangular), (t => Ruz(t, 8, 4.6, true), Round)],
            [0, 1, 2], [0, 1, 2], []),
        ["poltava"] = new([(PltFlower, null), (PltBranch, null), (PltStar, Triangular)],
            [0, 1, 2], [0, 2], []),
        ["bubnivka"] = new([(BubFlower, Round), (BubFan, null), (BubLeaf, Round)],
            [0, 1, 2], [0, 2], []),
        ["kylym"] = new([(KylMed, Square), (KylFlower, Square), (KylRh, Square)],
            [0, 2], [0, 2], [0, 2], woven: true),
        ["lemko"] = new([(t => Lem(t, 8), Round), (t => Lem(t, 12), Round), (LemPine, Round)],
            [0, 1, 2], [0, 1, 2], []),
        ["horodok"] = new([(HorMoon, Round), (HorScale, Round), (HorRing, Round), (HorZig, Triangular)],
            [0, 1, 2, 3], [0, 2], [2]),
        ["lizhnyk"] = new([(t => Liz(t, "caaggbb"), Square), (t => Liz(t, "ccaagbb"), Square),
            (t => Liz(t, "gaaccaa"), Square), (LizZig, Triangular)],
            [0, 1, 2, 3], [0, 1, 2, 3], [0, 1, 2], woven: true, sharpCount: 3),
        ["tavriia"] = Whole((stamp, i) => stamp.Tavriia(i), Square, Triangular, Round, Triangular, null, Square),
        ["ikanycha"] = Whole((stamp, i) => stamp.Ikanycha(i), Round, Round, Square, Triangular, Triangular, Square),
        ["kryvulka"] = Whole((stamp, i) => stamp.Kryvulka(i), Round, Square, Triangular, Triangular, Round, Square),
        ["rizba"] = Whole((stamp, i) => stamp.Rizba(i), Triangular, Round, Round, Square, Square, Triangular),
        ["mosiazh"] = Whole((stamp, i) => stamp.Mosiazh(i), Triangular, Round, Round, Square, Square, Triangular),
        ["plakhta"] = Whole((stamp, i) => stamp.Plakhta(i), Round, Square, Triangular, Square, Triangular, Round),
        ["kots"] = Whole((stamp, i) => stamp.Kots(i), Round, Square, Triangular, Round, Triangular, Square),
        ["panianky"] = Whole((stamp, i) => stamp.Panianky(i), Round, Triangular, Triangular, null, Round, null),
        ["bereg"] = Whole((stamp, i) => stamp.Bereg(i), Triangular, Round, Square, Square, Triangular, Round),
        ["gagauz"] = Whole((stamp, i) => stamp.Gagauz(i), Triangular, null, Round, Square, Round, Square),
        ["vybiika"] = Whole((stamp, i) => stamp.Vybiika(i), Round, Round, Square, Square, null, Round),
        ["kobolchyn"] = Whole((stamp, i) => stamp.Kobolchyn(i), Round, Square, Triangular, Round, Square, Triangular),
    };

    // These motifs have complete silhouettes. Never cut a figure into quarters or halves.
    private static Alphabet Whole(Action<Stamp, int> draw, params PatternFigure?[] figures) =>
        new(figures.Select((figure, i) => ((Action<T>)(tile => draw(tile.Stamp, i)), figure)).ToArray(),
            [.. Enumerable.Range(0, figures.Length)], [], [], whole: true);
}
