using System.CommandLine;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using SkiaSharp;
using Svg;
using Svg.Model;
using Svg.Skia;

namespace ManagedCode.Vizerunok.Cli;

internal static class PictureConverter
{
    internal static Command Command()
    {
        var input = new Argument<string>("source");
        var output = new Argument<string>("destination");
        var width = new Option<int?>("--width") { Description = "PNG width in pixels. Keep the SVG aspect ratio." };
        var convert = new Command("convert", "Render SVG to PNG or trace PNG pixel runs into SVG paths.") { input, output, width };
        convert.SetAction(result => Convert(result.GetRequiredValue(input), result.GetRequiredValue(output), result.GetValue(width)));
        return convert;
    }

    private static void Convert(string input, string output, int? width)
    {
        var png = Path.GetExtension(output).Equals(".png", StringComparison.OrdinalIgnoreCase);
        if (!Path.GetExtension(input).Equals(png ? ".svg" : ".png", StringComparison.OrdinalIgnoreCase)
            || !png && !Path.GetExtension(output).Equals(".svg", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose .svg to .png or .png to .svg.");
        if (width is <= 0 || !png && width.HasValue)
            throw new ArgumentException("Use a positive --width for PNG output only.");

        using var source = File.OpenRead(input);
        // Keep existing files intact, including a generator's original SVG.
        var temp = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(output))!, Path.GetRandomFileName());
        var destination = new FileStream(temp, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (destination)
            {
                if (png) Render(source, destination, width);
                else Trace(source, destination);
            }
            File.Move(temp, output);
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static void CheckDimensions(int width, int height)
    {
        if (width <= 0 || height <= 0 || (long)width * height > 16_777_216)
            throw new InvalidDataException("Use a nonempty image up to 16,777,216 pixels.");
    }

    private static void Render(Stream source, Stream destination, int? width)
    {
        using var svg = new SKSvg();
        var options = new SvgDocumentLoadOptions
        {
            ProcessingMode = SvgProcessingMode.SecureStatic,
            ExternalResources = SvgExternalResourcePolicy.Disabled,
        };
        SKPicture picture;
        try
        {
            picture = svg.Load(source, new SvgParameters(null, null, null, options))
                ?? throw new InvalidDataException("Could not read the SVG.");
        }
        catch (Exception ex) when (ex is XmlException or SvgProcessingLimitException or FormatException)
        {
            throw new InvalidDataException("Invalid SVG: " + ex.Message, ex);
        }
        var bounds = picture.CullRect;
        if (!(bounds.Width > 0 && bounds.Height > 0 && float.IsFinite(bounds.Width) && float.IsFinite(bounds.Height)))
            throw new InvalidDataException("The SVG needs a nonempty viewport.");
        var w = width ?? (int)Math.Ceiling(bounds.Width);
        var height = width.HasValue ? Math.Max(1, Math.Round(w * (double)bounds.Height / bounds.Width)) : Math.Ceiling(bounds.Height);
        var h = height <= int.MaxValue ? (int)height : 0;
        CheckDimensions(w, h);
        using var image = new SKBitmap(w, h);
        using var canvas = new SKCanvas(image);
        canvas.Clear(SKColors.Transparent);
        canvas.Scale(w / bounds.Width, h / bounds.Height);
        canvas.Translate(-bounds.Left, -bounds.Top);
        canvas.DrawPicture(picture);
        if (!image.Encode(destination, SKEncodedImageFormat.Png, 100))
            throw new InvalidDataException("Could not encode the PNG.");
    }

    private static void Trace(Stream source, Stream destination)
    {
        using var codec = SKCodec.Create(source, out var status);
        if (status != SKCodecResult.Success || codec.EncodedFormat != SKEncodedImageFormat.Png) throw new InvalidDataException("Expected a PNG.");
        var width = codec.Info.Width;
        var height = codec.Info.Height;
        CheckDimensions(width, height);
        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        using var bitmap = new SKBitmap(info);
        if (codec.GetPixels(info, bitmap.GetPixels()) != SKCodecResult.Success)
            throw new InvalidDataException("Could not decode the PNG.");
        using var svg = new StreamWriter(destination, new UTF8Encoding(false), 16384, leaveOpen: true);
        svg.Write(FormattableString.Invariant($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\" shape-rendering=\"crispEdges\">"));
        var pixels = MemoryMarshal.Cast<byte, SKColor>(bitmap.GetPixelSpan());
        // Group equal runs by paint. Flush in chunks so photos with many
        // different colours never require holding the whole SVG in memory.
        var paths = new Dictionary<SKColor, StringBuilder>();
        var runs = 0;
        for (var y = 0; y < height; y++)
        {
            var row = pixels.Slice(y * width, width);
            for (var x = 0; x < width;)
            {
                var color = row[x];
                var end = x + 1;
                while (end < width && row[end] == color) end++;
                if (color.Alpha != 0)
                {
                    if (!paths.TryGetValue(color, out var path)) paths.Add(color, path = new());
                    path.Append(CultureInfo.InvariantCulture, $"M{x} {y}h{end - x}v1H{x}z");
                    if (++runs == 16384) Flush();
                }
                x = end;
            }
        }
        Flush();
        svg.Write("</svg>");

        void Flush()
        {
            foreach (var (color, path) in paths)
            {
                svg.Write(FormattableString.Invariant($"<path fill=\"#{color.Red:x2}{color.Green:x2}{color.Blue:x2}\""));
                if (color.Alpha < 255) svg.Write(FormattableString.Invariant($" fill-opacity=\"{color.Alpha / 255d:0.######}\""));
                svg.Write(" d=\"");
                svg.Write(path);
                svg.Write("\"/>");
            }
            paths.Clear();
            runs = 0;
        }
    }
}
