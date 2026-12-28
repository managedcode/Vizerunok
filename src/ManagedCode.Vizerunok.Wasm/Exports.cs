using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using ManagedCode.Vizerunok;

internal static unsafe class Exports
{
    // One synchronous worker owns the buffer. A call replaces its UTF-8 input with
    // a count and length-prefixed UTF-8 strings. A negative count signals an error.
    private static byte* _buffer;
    private static int _capacity;

    [UnmanagedCallersOnly(EntryPoint = "reserve")]
    public static byte* Reserve(int size) => Buffer(size);

    private static byte* Buffer(int size)
    {
        if (size > _capacity)
        {
            _buffer = (byte*)NativeMemory.Realloc(_buffer, (nuint)size);
            _capacity = size;
        }
        return _buffer;
    }

    [UnmanagedCallersOnly(EntryPoint = "invoke")]
    public static byte* Invoke(int length)
    {
        try
        {
            // An empty request lists schools. Generate accepts the existing worker argument array.
            if (length == 0)
                return Write([.. Schools.All.SelectMany(s => new[] { s.Key, s.Title.English, s.Title.Ukrainian })]);

            ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)length, (uint)_capacity);
            var reader = new Utf8JsonReader(new ReadOnlySpan<byte>(_buffer, length));
            using var request = JsonDocument.ParseValue(ref reader);
            var args = request.RootElement;
            return Write(Generate(args[0].GetString()!, args[1].GetString()!, args[2].GetString()!,
                args[3].GetString()!, args[4].GetString()!, args[5].GetDouble(), args[6].GetDouble(),
                args[7].GetString()!, args[8].GetString()!, args[9].GetBoolean()));
        }
        catch (Exception error)
        {
            return Write([error.Message], failed: true);
        }
    }

    private static byte* Write(string[] values, bool failed = false)
    {
        var size = 4 + values.Sum(value => 4 + Encoding.UTF8.GetByteCount(value));
        var output = new Span<byte>(Buffer(size), size);
        BinaryPrimitives.WriteInt32LittleEndian(output, failed ? -1 : values.Length);
        output = output[4..];
        foreach (var value in values)
        {
            var length = Encoding.UTF8.GetBytes(value, output[4..]);
            BinaryPrimitives.WriteInt32LittleEndian(output, length);
            output = output[(4 + length)..];
        }
        return _buffer;
    }

    private static string[] Generate(string name, string school, string shape, string style, string figure,
        double roundness, double calm, string theme, string color, bool ukrainian)
    {
        var options = new PatternOptions
        {
            School = school.Length == 0 || school.Contains('+') ? null : school,
            Schools = school.Contains('+') ? school.Split('+') : null,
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
}
