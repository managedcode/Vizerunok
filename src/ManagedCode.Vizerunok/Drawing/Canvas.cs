using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>Collects paths and merges neighbors that share a paint.</summary>
internal sealed class Canvas(double roundness = 0, double calm = 0)
{
    private readonly StringBuilder _body = new();
    private string? _paint;

    internal double Roundness => roundness;

    internal double Calm => calm;

    public static string Number(double value)
    {
        // Two steps keep the last digit equal on every processor and in WebAssembly.
        var rounded = Math.Round(Math.Round(value, 6), 2, MidpointRounding.AwayFromZero);
        return (rounded == 0 ? 0 : rounded).ToString("0.##", CultureInfo.InvariantCulture);
    }

    public void Add(string paint, string path)
    {
        if (paint != _paint)
        {
            Close();
            _body.Append("<path ").Append(paint).Append(" d=\"");
            _paint = paint;
        }

        _body.Append(path);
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
