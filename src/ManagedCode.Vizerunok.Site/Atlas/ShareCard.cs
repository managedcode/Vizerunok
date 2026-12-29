using System.Xml.Linq;
using Cimbalino.Resvg;
using Sdcb.SimdCodecs.Png;

namespace Atlas;

/// <summary>
/// The picture that a messenger shows next to a link. The words stand on a white square in the middle of
/// the ornament, so a square crop keeps them whole.
/// </summary>
internal sealed class ShareCard : IDisposable
{
    internal const int Width = 1200;
    internal const int Height = 630;
    private const int Panel = 466;
    private const int Left = (Width - Panel) / 2;
    private const int Top = (Height - Panel) / 2;
    private const int Inset = 34;
    private const int Measure = Panel - 2 * Inset;

    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";
    private readonly XElement canvas = new(Svg + "svg", new XAttribute("width", Width), new XAttribute("height", Height));
    private readonly ResvgFontDatabase fonts = new();
    private readonly ResvgOptions options;

    internal ShareCard()
    {
        fonts.AddFontFile("Atlas/Fonts/FixelDisplay-Black.otf");
        fonts.AddFontFile("Atlas/Fonts/FixelText-Medium.ttf");
        options = new ResvgOptions { FontDatabase = fonts };
    }

    /// <summary>Lays rows of tiles over the whole card, mirrored about its middle.</summary>
    internal void Cover(int rows, Func<int, int, string> tile)
    {
        var size = Height / rows;
        var columns = Width / size / 2 + 1;
        for (var row = 0; row < rows; row++)
            for (var column = -columns; column <= columns; column++)
                Draw(tile(column + columns, row), (Width - size) / 2 + column * size, row * size, size);
    }

    /// <summary>Writes the title between the brand and a caption. The first page has the brand itself as its title.</summary>
    internal void Words(string? brand, string title, string caption)
    {
        canvas.Add(new XElement(Svg + "rect", new XAttribute("x", Left), new XAttribute("y", Top),
            new XAttribute("width", Panel), new XAttribute("height", Panel), new XAttribute("fill", "#ffffff")));
        if (brand is null) Draw(Edition.Icon, Left + Inset - 10, Top + Inset - 10, 120);
        else
        {
            Draw(Edition.Icon, Left + Inset - 4, Top + Inset - 6, 46);
            canvas.Add(Text(brand, Left + Inset + 48, Top + Inset + 29, 32, 900));
        }

        var words = title.Split(' ');
        var (size, lines) = Splits(words).Select(split => (Math.Min(92, Math.Min(Measure / split.Max(line => TextWidth(line, 900)), 262d / split.Length)), split))
            .MaxBy(option => option.Item1);
        var baseline = Top + Panel / 2 + 22 - (lines.Length - 1) * size * .48 + size * .3;
        foreach (var line in lines)
        {
            canvas.Add(Text(line, Left + Inset, baseline, size, 900));
            baseline += size * .96;
        }

        canvas.Add(Text(caption, Left + Inset, Top + Panel - Inset - 2, Math.Min(27, Measure / TextWidth(caption, 500)), 500));
    }

    // Every way to break the words into lines, up to four.
    private static IEnumerable<string[]> Splits(string[] words) =>
        from mask in Enumerable.Range(0, 1 << (words.Length - 1))
        let lines = words.Skip(1).Select((word, i) => ((mask >> i & 1) == 1 ? "\n" : " ") + word).Aggregate(words[0], string.Concat).Split('\n')
        where lines.Length <= 4
        select lines;

    private void Draw(string svg, double x, double y, double size)
    {
        var picture = XElement.Parse(svg);
        picture.SetAttributeValue("x", x);
        picture.SetAttributeValue("y", y);
        picture.SetAttributeValue("width", size);
        picture.SetAttributeValue("height", size);
        canvas.Add(picture);
    }

    private static XElement Text(string text, double x, double y, double size, int weight) =>
        new(Svg + "text", new XAttribute("x", x), new XAttribute("y", y), new XAttribute("fill", "#15100e"),
            new XAttribute("font-family", weight >= 600 ? "Fixel Display" : "Fixel Text Medium"), new XAttribute("font-weight", weight), new XAttribute("font-size", size),
            new XAttribute("letter-spacing", size * (weight >= 600 ? -.04 : -.01)), text);

    private double TextWidth(string text, int weight)
    {
        // Without a viewport resvg fits the document to its content. Measure in em with the same font and shaping as the card.
        var sample = new XElement(Svg + "svg", Text(text, 0, 100, 100, weight));
        using var document = ResvgDocument.Parse(sample.ToString(SaveOptions.DisableFormatting), options);
        // resvg skips a text whose font it does not find, so a wrong name must stop the build.
        return document.Width > 0 ? document.Width / 100d : throw new InvalidOperationException($"No font drew \"{text}\" on the share card.");
    }

    internal byte[] Encode()
    {
        using var document = ResvgDocument.Parse(canvas.ToString(SaveOptions.DisableFormatting), options);
        var image = document.Render(Width, Height, ResvgPixelFormat.Rgba8888);
        return PngWriter.Encode(image.Pixels, Width, Height, new PngWriteOptions
        {
            // Flat inks fit a palette, and messengers skip a preview that is heavier than 300 KB.
            DiscardAlpha = true,
            Quantize = new PngQuantizeOptions { MaxColors = 256, Dither = false },
        });
    }

    /// <summary>A small picture of a square drawing, quick to show by the hundred.</summary>
    internal static byte[] Thumbnail(string svg, int size)
    {
        var picture = XElement.Parse(svg);
        picture.SetAttributeValue("width", size);
        picture.SetAttributeValue("height", size);
        using var document = ResvgDocument.Parse(picture.ToString(SaveOptions.DisableFormatting));
        var image = document.Render(size, size, ResvgPixelFormat.Rgba8888);
        return PngWriter.Encode(image.Pixels, size, size, new PngWriteOptions
        {
            DiscardAlpha = true,
            Quantize = new PngQuantizeOptions { MaxColors = 48, Dither = false },
        });
    }

    public void Dispose() => fonts.Dispose();
}
