namespace ManagedCode.Vizerunok.Drawing;

// At six or eight cells across a few stitches can be a whole petal or bead.
// Keep the identifying outline and remove hatching, piercings and highlights.
internal sealed partial class Stamp
{
    internal static string Small(string key, int index, double roundness, bool natural)
    {
        var canvas = new Canvas(roundness);
        var p = new Pen(canvas, 0, 0);
        switch (key)
        {
            case "kryvulka":
                for (var row = 0; row < 3; row++)
                {
                    var n = row + 2;
                    var arc = p.At(0, -9);
                    for (var j = -n; j <= n; j++)
                        arc.Dot((Math.Abs(j) + index + row) % 3 == 0 ? Second : Main,
                            Pen.Polar(6 + row * 4.1, 180 + j * 50d / n), natural ? 1.53 : 1.88);
                }
                for (var j = -1; j <= 1; j++)
                {
                    var (x, y) = Pen.Polar(18.5, 180 + j * 24);
                    p.At(0, -9).Rhombus(Main, index % 2 == 0 ? 2.4 : 1.86, x, y);
                }
                break;
            case "rizba" when index is not (1 or 2):
                for (var i = 0; i < 4; i++)
                {
                    var tooth = p.At(0, 0, 1, i * 90);
                    tooth.Polygon(Main, (0, -11), (-5, -5), (5, -5));
                    if (natural) tooth.Line(Ground, 0.84, (0, -9), (0, -5));
                }
                p.Dot(Second, 0, 0, 2.2 + index * 0.38);
                break;
            case "mosiazh" when index is 3 or 4:
                p.Rhombus(Main, 11);
                p.Dot(Ground, 0, 0, 5);
                p.Dot(Second, 0, 0, index == 3 ? 2 : 3.4);
                break;
            case "rizba" or "mosiazh":
                var rays = index == 1 ? 6 : index == 2 ? 8 : index == 0 ? 10 : 12;
                p.Ring(Main, 10.5, natural ? 1 : 1.8);
                Star(p, Main, rays, 9.2, 4.1);
                p.Dot(Ground, 0, 0, 2.1);
                break;
            case "kobolchyn":
                if (index is 0 or 3) p.Spiral(Main, natural ? 1.45 : 2.12, 0, 0, 10.8, index == 0 ? 1.5 : 2);
                else if (index is 1 or 4)
                {
                    for (var i = 0; i < 4; i++) p.Dot(Main, Pen.Polar(7, i * 90), natural ? 2.3 : 3);
                    p.Ring(Second, 3.2, index == 1 ? 1 : 2);
                }
                else
                {
                    var stripe = p.At(0, 0, 1, index == 2 ? 0 : 90);
                    for (var j = -1; j <= 1; j++)
                        stripe.At(0, 6 * j).Line(Main, natural ? 1.6 : 2.2, (-10, 2), (-5, -2), (0, 2), (5, -2), (10, 2));
                }
                break;
            case "vybiika" when index is 1 or 2 or 3:
                for (var i = -1; i <= 1; i++)
                {
                    if (index == 2) p.Line(Main, 1.5, (i * 7 - 3.2, -11), (i * 7 - 3.2, 11));
                    for (var j = -1; j <= 1; j++)
                        if (index == 3) p.Rhombus(Main, 2.85, 7 * i, 7 * j);
                        else p.Dot(Main, 7 * i, 7 * j, natural ? 1.52 : 2.1);
                }
                break;
            default:
                return Abstract.Tile(key, index, roundness, 1, natural && key is not ("kots" or "vybiika"));
        }
        return canvas.Body();
    }
}
