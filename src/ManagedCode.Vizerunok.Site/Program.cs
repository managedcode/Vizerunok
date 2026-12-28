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
    internal static string[] Generate(string name, string school, string shape, string style, string figure,
        double roundness, double calm, string theme, string color, bool ukrainian)
    {
        var options = new PatternOptions
        {
            School = school.Length == 0 ? null : school,
            Shape = shape == "badge" ? PatternShape.Tile : Enum.Parse<PatternShape>(shape, true),
            Style = Enum.Parse<PatternStyle>(style, true),
            Figure = Enum.Parse<PatternFigure>(figure, true),
            Roundness = roundness,
            Calm = calm,
            Theme = Enum.Parse<PatternTheme>(theme, true),
            Color = color.Length == 0 ? null : color,
        };
        var language = ukrainian ? PatternLanguage.Ukrainian : PatternLanguage.English;
        var art = Artwork.Draw(name, options, language, shape == "badge");
        return [art.Svg, art.Pattern.School.Key, art.Text, .. art.Pattern.Accessibility.Results.Select(result =>
            FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
    }

    [JSExport]
    [return: JSMarshalAs<JSType.Array<JSType.String>>]
    internal static string[] ListSchools() =>
        [.. Schools.All.SelectMany(s => new[] { s.Key, s.Title.English, s.Title.Ukrainian })];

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
