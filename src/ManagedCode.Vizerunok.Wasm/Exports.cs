using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ManagedCode.Vizerunok;

internal sealed record SchoolEntry(string Key, string En, string Uk, string Group);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SchoolEntry[]))]
internal sealed partial class CatalogueJson : JsonSerializerContext;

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
            // The installed editor consumes the empty request in triples.
            if (length == 0)
                return Write([.. Schools.All.SelectMany(s => new[] { s.Key, s.Title.English, s.Title.Ukrainian })]);

            ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)length, (uint)_capacity);
            var reader = new Utf8JsonReader(new ReadOnlySpan<byte>(_buffer, length));
            using var request = JsonDocument.ParseValue(ref reader);
            var args = request.RootElement;
            if (args.ValueKind == JsonValueKind.Object)
            {
                if (args.TryGetProperty("schools", out var schools) && schools.ValueKind == JsonValueKind.True)
                {
                    var entries = Schools.All.Select(s => new SchoolEntry(s.Key, s.Title.English, s.Title.Ukrainian,
                        s.Group.ToString().ToLowerInvariant())).ToArray();
                    return Write([JsonSerializer.Serialize(entries, CatalogueJson.Default.SchoolEntryArray)]);
                }
                return Write(Palettes(args.GetProperty("color").GetString()!, Language(args.GetProperty("uk").GetBoolean())));
            }
            return Write(Generate(args));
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

    private static PatternLanguage Language(bool uk) => uk ? PatternLanguage.Ukrainian : PatternLanguage.English;

    private static string[] Palettes(string color, PatternLanguage language) =>
        [.. PaletteGenerator.Generate(color).SelectMany(p => new[]
        {
            JsonNamingPolicy.KebabCaseLower.ConvertName(p.Harmony.ToString()), p.Ground.ToString().ToLowerInvariant(),
            p.Background, p.Main, p.Second, p.Accent, p.Outline, p.Describe(language),
        })];

    private static string[] Generate(JsonElement args)
    {
        // The ten-position request and its response are also used by the published worker parity gate.
        var extended = args.GetArrayLength() > 10;
        var settings = extended ? args[10] : default;
        T? Choice<T>(string key) where T : struct, Enum =>
            extended && settings.TryGetProperty(key, out var item) && item.GetString() is { Length: > 0 } value
                ? Enum.Parse<T>(value.Replace("-", "", StringComparison.Ordinal), true) : null;
        int? Number(string key) => extended && settings.TryGetProperty(key, out var item) && item.ValueKind == JsonValueKind.Number
            ? item.GetInt32() : null;

        var keys = args[1].ValueKind == JsonValueKind.Array
            ? args[1].EnumerateArray().Select(key => key.GetString()!).ToArray()
            : args[1].GetString()!.Split('+', StringSplitOptions.RemoveEmptyEntries);
        var shape = args[2].GetString()!;
        var color = args[8].GetString()!;
        var options = new PatternOptions
        {
            Schools = keys.Length == 0 ? null : keys,
            Shape = shape == "badge" ? PatternShape.Tile : Enum.Parse<PatternShape>(shape, true),
            Style = Enum.Parse<PatternStyle>(args[3].GetString()!, true),
            Figure = Enum.Parse<PatternFigure>(args[4].GetString()!, true),
            Roundness = args[5].GetDouble(),
            Calm = args[6].GetDouble(),
            Styles = Number("styles"),
            Subject = Choice<PatternSubject>("subject") ?? PatternSubject.Any,
            Invent = extended && settings.TryGetProperty("invent", out var invent) ? invent.GetBoolean() : null,
            Color = color.Length == 0 ? null : color,
            Harmony = Choice<PaletteHarmony>("harmony"),
            Ground = Choice<PaletteGround>("ground"),
            Scheme = Choice<PatternScheme>("scheme"),
            Grid = Number("grid"),
            Variation = Number("variation") ?? 0,
            Variety = Number("variety"),
            Arrangement = Choice<PatternArrangement>("arrangement"),
        };
        if (Choice<PatternMix>("mix") is { } mix) options = options with { Mix = mix };
        if (args[7].GetString() is { Length: > 0 } theme)
            options = options with { Theme = Enum.Parse<PatternTheme>(theme, true) };
        var language = Language(args[9].GetBoolean());
        var art = Artwork.Draw(args[0].GetString()!, options, language, shape == "badge");
        var pattern = art.Pattern;
        string[] fields = [art.Svg, pattern.School.Key, art.Text, .. pattern.Accessibility.Results.Select(result =>
            FormattableString.Invariant($"{result.Vision} {result.ShapeContrast:F2} {result.ColorDifference:F3} {result.Passes}"))];
        if (!extended) return fields;

        var resolved = pattern.Options;
        // The installed editor reads every field from 16 onward as a key.
        string[] summary = settings.TryGetProperty("summary", out var caption) && caption.GetBoolean()
            ? [pattern.Summary(language)] : [];
        return [.. fields, resolved.Scheme.ToString()!.ToLowerInvariant(), FormattableString.Invariant($"{resolved.Grid}"),
            FormattableString.Invariant($"{resolved.Variety}"), resolved.Arrangement.ToString()!.ToLowerInvariant(),
            string.Join(' ', pattern.Motifs.Select(m => FormattableString.Invariant($"{m.School.Key}/{m.Number}") +
                (m.Offset is { } offset ? FormattableString.Invariant($"~{offset.X},{offset.Y}") : ""))),
            pattern.IsSeamless ? "true" : "false",
            string.Join(' ', pattern.Letters.Select(Encode)), Homeland(pattern, language), .. summary,
            .. pattern.Schools.Select(s => s.Key)];
    }

    // Each base-27 digit packs three row-major cells, most significant
    // first. Escape whitespace in typed text so one sign is always one token.
    private static string Encode(PatternLetter letter)
    {
        var sign = string.Create(27, letter.Sign, static (result, cells) =>
        {
            for (var i = 0; i < result.Length; i++)
            {
                var j = 3 * i;
                var value = 9 * (cells[j] - '0') + 3 * (cells[j + 1] - '0') + cells[j + 2] - '0';
                result[i] = "0123456789abcdefghijklmnopq"[value];
            }
        });
        var kind = letter.Letter is null ? 's' : letter.IsDigit ? 'd' : letter.IsVowel ? 'v' : 'c';
        var typed = letter.Typed.Length > 0 && char.IsWhiteSpace(letter.Typed[0]) ? Uri.EscapeDataString(letter.Typed) : letter.Typed;
        return FormattableString.Invariant($"{typed}:{letter.Letter}:{letter.Number}:{kind}:{sign}");
    }

    private static string Homeland(Pattern pattern, PatternLanguage language)
    {
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer))
        {
            json.WriteStartObject();
            foreach (var (key, home) in pattern.Homelands)
            {
                json.WriteStartObject(key);
                if (home.Oblast is { } region)
                {
                    json.WriteString("region", region);
                    json.WriteString("url", home.Source!.OriginalString);
                    json.WriteString("why", home.Why!.In(language));
                }
                else if (home.Letter is char letter) json.WriteString("letter", letter.ToString());
                else json.WriteBoolean("catalogue", true);
                json.WriteEndObject();
            }
            json.WriteEndObject();
        }
        return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
    }
}
