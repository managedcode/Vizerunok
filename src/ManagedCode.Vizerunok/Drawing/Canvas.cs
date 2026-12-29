using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>Collects paths and merges neighbors that share a paint.</summary>
internal sealed class Canvas(double roundness = 0, double calm = 0)
{
    private readonly StringBuilder _body = new();
    private string? _paint;

    // A repeated counted tile can start halfway through its first stitch.
    internal bool SplitStitches { get; init; }

    // A heavier cross keeps counted motifs visible in narrow bands.
    internal bool HeavyThread { get; init; }

    internal double Roundness => roundness;

    internal double Calm => calm;

    // Scale explicitly to preserve .NET 10 midpoint behavior on .NET 11 and WebAssembly.
    internal static double RoundCoordinate(double value) => Math.Round(Math.Round(value * 1_000_000) / 1_000_000 * 100, MidpointRounding.AwayFromZero) / 100;

    // Pens use the same hundredths across thousands of points in a tile.
    private const int Radius = 1200;
    private static readonly string[] Coordinates = Enumerable.Range(-Radius, Radius * 2 + 1)
        .Select(i => (i / 100d).ToString("0.##", CultureInfo.InvariantCulture)).ToArray();

    public static string Number(double value)
    {
        var rounded = RoundCoordinate(value);
        return rounded is >= -12 and <= 12
            ? Coordinates[Radius + (int)Math.Round(rounded * 100)]
            : rounded.ToString("0.##", CultureInfo.InvariantCulture);
    }

    public void Add(string paint, string path) => BeginPath(paint).Append(path);

    internal StringBuilder BeginPath(string paint)
    {
        if (paint != _paint)
        {
            Close();
            _body.Append("<path ").Append(paint).Append(" d=\"");
            _paint = paint;
        }

        return _body;
    }

    public string Body()
    {
        Close();
        return _body.ToString();
    }

    private void Close()
    {
        if (_paint is not null)
        {
            _body.Append("\"/>");
            _paint = null;
        }
    }
}
