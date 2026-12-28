namespace ManagedCode.Vizerunok.Drawing;

// A complete motif in the same 24-unit space for both styles. Keep cuts, thread
// and highlights in the indexed paths so they participate in contact checks.
internal sealed partial class Stamp(Pen pen, bool natural, double calm, double roundness)
{
    private const string Ground = "@0", Main = "@1", Second = "@2", Light = "@3", Trim = "@4";
    private readonly Pen _p = pen;
    private readonly bool _natural = natural;
    private readonly bool _busy = calm < 0.5;
    private readonly bool _fine = natural && calm < 0.5;
    private readonly double _round = roundness;

    private static void Star(Pen p, string ink, int points, double radius, double inner)
    {
        var vertices = new (double, double)[points * 2];
        for (var i = 0; i < vertices.Length; i++)
            vertices[i] = Pen.Polar(i % 2 == 0 ? radius : inner, i * 180d / points);
        p.Polygon(ink, vertices);
    }

    private static void Box(Pen p, string ink, double r) =>
        p.Polygon(ink, (-r, -r), (r, -r), (r, r), (-r, r));
}
