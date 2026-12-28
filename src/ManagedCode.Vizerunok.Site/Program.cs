using System.IO.Compression;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using ManagedCode.Vizerunok;

[SupportedOSPlatform("browser")]
internal static partial class Program
{
    private static void Main() { }

    [JSExport]
    [return: JSMarshalAs<JSType.Array<JSType.String>>]
    internal static string[] Generate(string name, string school, string shape, string style,
        double roundness, double calm, string theme, string color, bool ukrainian)
    {
        var options = new PatternOptions
        {
            School = school.Length == 0 ? null : school,
            Shape = shape == "badge" ? PatternShape.Tile : Enum.Parse<PatternShape>(shape, true),
            Style = Enum.Parse<PatternStyle>(style, true),
            Roundness = roundness,
            Calm = calm,
            Theme = Enum.Parse<PatternTheme>(theme, true),
            Color = color.Length == 0 ? null : color,
        };
        var pattern = PatternGenerator.Generate(name, options);
        var svg = shape == "badge" ? PatternGenerator.GenerateBadge(name, options: options) : pattern.Svg;
        var language = ukrainian ? PatternLanguage.Ukrainian : PatternLanguage.English;
        return [svg, pattern.School.Key, pattern.Explain(language), .. pattern.Accessibility.Results.Select(result =>
            FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
    }

    [JSExport]
    [return: JSMarshalAs<JSType.Array<JSType.String>>]
    internal static string[] Describe(string school, bool ukrainian)
    {
        var item = Schools.Get(school);
        var language = ukrainian ? PatternLanguage.Ukrainian : PatternLanguage.English;
        return [item.Place.In(language), item.Story.In(language), item.Technique.In(language),
            item.Colors.In(language), string.Join(" · ", item.MotifNames.Select(m => m.In(language))),
            .. item.Sources.Select(uri => uri.AbsoluteUri)];
    }

    // One download keeps both files even when the browser blocks consecutive downloads.
    [JSExport]
    [return: JSMarshalAs<JSType.Array<JSType.Number>>]
    internal static byte[] Bundle(string stem, string svg, string story)
    {
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(zip, stem + ".svg", svg);
            Write(zip, stem + ".txt", story);
        }

        return buffer.ToArray();

        static void Write(ZipArchive zip, string file, string content)
        {
            using var writer = new StreamWriter(zip.CreateEntry(file, CompressionLevel.NoCompression).Open());
            writer.Write(content);
        }
    }
}
