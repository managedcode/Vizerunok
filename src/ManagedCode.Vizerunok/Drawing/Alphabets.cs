namespace ManagedCode.Vizerunok.Drawing;

internal sealed record Alphabet(Action<T>[] Draw, int[] Calm, int[] Radial, bool Woven);

internal static partial class Motifs
{
    internal static readonly Dictionary<string, Alphabet> Schools = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = new([PetrFlower, PetrOnion, PetrLeaf, PetrBerry], [1, 2, 3], [3], false),
        ["krolevets"] = new([KrolBird, KrolTulip, KrolRhomb, KrolChev], [0, 1, 2, 3], [], true),
        ["kosiv"] = new([KosSun, KosTulip, KosWave], [1, 2], [], false),
        ["hutsul"] = new([HutRhomb, HutQuad, HutX], [0], [], false),
        ["samchykivka"] = new([SamEye, SamCone, SamLeaf], [1, 2], [], false),
        ["trypillia"] = new([TrySpiral, TryArcs, TrySun, TryEye], [1, 3], [1], false),
        ["podillia"] = new([PodHorn, PodTeeth, PodStar], [2], [], true),
        ["ornek"] = new([OrnTulip, OrnRose, OrnBadam], [0, 2], [], false),
        ["boiko"] = new([t => Boiko(t, 1, "agbk"), t => Boiko(t, 2, "akgcb"), t => Boiko(t, 2, "agbg"), t => Boiko(t, 1, "kcagb")], [0, 2, 3], [], false),
        ["yavoriv"] = new([YavWheel, YavRay, YavBranch], [1, 2], [], false),
        ["volyn"] = new([VolStar, VolStar2, VolRing, VolOct], [0, 1, 3], [], true),
        ["sorokoklyn"] = new([SorA, SorB, SorC], [0], [], true),
        ["borshchiv"] = new([BorDots, BorBig, BorCol], [0, 1], [1], false),
        ["opishnia"] = new([OpiFlower, OpiGrape, OpiCurl], [2], [2], false),
        ["polissia"] = new([PolStep, PolStep2, PolStep3], [1], [], true),
        ["vytynanka"] = new([VytBird, VytTree, VytRose], [0, 1], [], false),
        ["chernihiv"] = new([CheRh, CheStar, CheWave], [1, 2], [], true),
        ["ruzha"] = new([t => Ruz(t, 8, 5.4), t => Ruz(t, 16, 6.6), t => Ruz(t, 8, 4.6, true)], [2], [], false),
        ["poltava"] = new([PltFlower, PltBranch, PltStar], [0, 1], [0], false),
        ["bubnivka"] = new([BubFlower, BubFan, BubLeaf], [0, 1, 2], [0, 2], false),
        ["kylym"] = new([KylMed, KylFlower, KylRh], [0], [], true),
        ["lemko"] = new([t => Lem(t, 8), t => Lem(t, 12), LemPine], [0], [0], false),
        ["horodok"] = new([HorMoon, HorScale, HorRing, HorZig], [0, 1, 2], [0, 2], false),
        ["lizhnyk"] = new([t => Liz(t, "caaggbb"), t => Liz(t, "ccaagbb"), t => Liz(t, "gaaccaa")], [0, 1, 2], [], true),
    };
}
