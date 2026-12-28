using System.Xml.Linq;
using Cimbalino.Resvg;
using Sdcb.SimdCodecs.Png;

namespace Prerender;

internal sealed class ShareCard : IDisposable
{
    internal const int Width = 1200;
    internal const int Height = 630;
    private const int Margin = 60;
    private const int Size = 420;
    private const int Top = (Height - Size) / 2;
    private const int Left = Width - Margin - Size;
    // Keep the text column just inside the centered square used by messengers.
    private const int TextLeft = (Width - Height) / 2 + 26;
    private const int Measure = Left - TextLeft - 33;

    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private readonly XElement canvas = new(Svg + "svg", new XAttribute("width", Width), new XAttribute("height", Height),
        new XElement(Svg + "rect", new XAttribute("width", Width), new XAttribute("height", Height), new XAttribute("fill", "#ffb1cb")));
    private readonly ResvgFontDatabase fonts = new();
    private readonly ResvgOptions options;

    internal ShareCard(string brand)
    {
        fonts.AddFontFile("Prerender/Fonts/FixelDisplay-Black.otf");
        fonts.AddFontFile("Prerender/Fonts/FixelText-Medium.ttf");
        options = new ResvgOptions { FontDatabase = fonts };
        Draw(Edition.Icon, TextLeft - 4, Top - 4, 52);
        canvas.Add(Text(brand, TextLeft + 57, Top + 37, 37, 900));
    }

    internal void Border(string svg)
    {
        const int tile = Size / 3;
        for (var i = 0; i < 3; i++)
            Draw(svg, Top, Top + i * tile, tile);
    }

    internal void FrameTile(string svg, int column, int row, int cells)
    {
        var size = Size / (double)cells;
        Draw(svg, Left + size * column, Top + size * row, size);
    }

    internal void GridTile(string svg, int column, int row, int cells)
    {
        // Open the grid between columns, so no tile is covered by the title.
        var size = (Height - 2 * Margin) / (double)cells;
        var left = column < cells / 3 ? Margin : Width - Margin - size * cells;
        Draw(svg, left + size * column, Margin + size * row, size);
    }

    internal void Cover(string svg, int cells = 0)
    {
        var inset = cells == 0 ? 0 : Size / (double)cells;
        canvas.Add(new XElement(Svg + "rect", new XAttribute("x", Left - 12), new XAttribute("y", Top + 12),
            new XAttribute("width", Size), new XAttribute("height", Size), new XAttribute("fill", "#15100e")));
        Draw(svg, Left + inset, Top + inset, Size - 2 * inset);
    }

    private void Draw(string svg, double x, double y, double size)
    {
        var picture = XElement.Parse(svg);
        picture.SetAttributeValue("x", x);
        picture.SetAttributeValue("y", y);
        picture.SetAttributeValue("width", size);
        picture.SetAttributeValue("height", size);
        canvas.Add(picture);
    }

    internal void SchoolTitle(string title, string place)
    {
        var words = title.Split(' ');
        if (words.Length == 1)
        {
            Headline(words, place);
            return;
        }

        // Balance the title across two lines. Use a third if the type would be too small.
        var lines = Enumerable.Range(1, words.Length - 1)
            .Select(i => new[] { string.Join(' ', words[..i]), string.Join(' ', words[i..]) })
            .MinBy(pair => pair.Max(line => TextWidth(line, 900)))!;
        if (words.Length >= 3 && lines.Any(line => TextWidth(line, 900) * 56 > Measure))
            lines = [string.Join(' ', words[..^2]), words[^2], words[^1]];
        Headline(lines, place);
    }

    internal void Headline(string[] lines, string caption, bool grid = false)
    {
        var width = grid ? 430 : Measure;
        var size = Math.Min(90, width / lines.Max(line => TextWidth(line, 900)));
        var baseline = 341 - (lines.Length - 1) * size / 2;
        foreach (var line in lines)
        {
            canvas.Add(Text(line, TextLeft, baseline, size, 900));
            baseline += size;
        }
        var small = Math.Min(36, width / TextWidth(caption, 500));
        canvas.Add(Text(caption, TextLeft, Top + Size - 8, small, 500));
    }

    private static XElement Text(string text, int x, double y, double size, int weight) =>
        new(Svg + "text", new XAttribute("x", x), new XAttribute("y", y), new XAttribute("fill", "#15100e"),
            new XAttribute("font-family", weight >= 600 ? "Fixel Display" : "Fixel Text"), new XAttribute("font-weight", weight), new XAttribute("font-size", size),
            new XAttribute("letter-spacing", size * (weight >= 600 ? -.045 : -.015)), text);

    private double TextWidth(string text, int weight)
    {
        // Without a viewport resvg fits the document to its content. Measure in em with the same font and shaping as the card.
        var sample = new XElement(Svg + "svg", Text(text, 0, 100, 100, weight));
        using var document = ResvgDocument.Parse(sample.ToString(SaveOptions.DisableFormatting), options);
        return document.Width / 100d;
    }

    internal byte[] Encode()
    {
        using var document = ResvgDocument.Parse(canvas.ToString(SaveOptions.DisableFormatting), options);
        var image = document.Render(Width, Height, ResvgPixelFormat.Rgba8888);
        return PngWriter.Encode(image.Pixels, Width, Height, new PngWriteOptions { DiscardAlpha = true });
    }

    public void Dispose() => fonts.Dispose();
}
