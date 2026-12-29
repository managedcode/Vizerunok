using System.Text.Json;

namespace ManagedCode.Vizerunok;

// Parse into the same typed model for embedded resources, CLI validation and previews.
// Keep the filename and path as we descend so a contributor can fix a specific cell.
internal readonly record struct Field(JsonElement Value, string Path)
{
    internal InvalidDataException Error(string message) => new($"{Path}: {message}");

    internal Field this[string key] => Value.ValueKind == JsonValueKind.Object && Value.TryGetProperty(key, out var item)
        ? new(item, $"{Path}.{key}") : throw Error($"missing {key}");

    internal bool Has(string key) => Value.ValueKind == JsonValueKind.Object && Value.TryGetProperty(key, out _);
    internal bool IsNull => Value.ValueKind == JsonValueKind.Null;
    internal Field? Optional(string key) => Value.ValueKind == JsonValueKind.Object &&
        Value.TryGetProperty(key, out var item) && item.ValueKind != JsonValueKind.Null ? new(item, $"{Path}.{key}") : null;

    internal string Text() => Value.ValueKind == JsonValueKind.String && Value.GetString() is { } s && !string.IsNullOrWhiteSpace(s)
        ? s : throw Error("expected non-empty text");

    internal string Key()
    {
        var key = Text();
        return key.Length <= 64 && key[0] is >= 'a' and <= 'z' && key.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-')
            ? key : throw Error("use a lowercase key starting with a letter, with digits or hyphens");
    }

    internal string OneOf(params ReadOnlySpan<string> choices)
    {
        var text = Text();
        return choices.Contains(text) ? text : throw Error($"choose {string.Join(", ", choices.ToArray())}");
    }

    internal T EnumValue<T>() where T : struct, Enum => Enum.TryParse<T>(Text(), true, out var item) &&
        Enum.IsDefined(item) && char.IsAsciiLetter(Text()[0]) ? item : throw Error($"choose {string.Join(", ", Enum.GetNames<T>())}");

    internal bool Flag(string key, bool fallback = false) => !Has(key) ? fallback : this[key].Boolean();

    internal bool Boolean() => Value.ValueKind is JsonValueKind.True or JsonValueKind.False
        ? Value.GetBoolean() : throw Error("expected true or false");

    internal int Int(int min, int max) => Value.ValueKind == JsonValueKind.Number &&
        Value.TryGetInt32(out var n) && n >= min && n <= max ? n : throw Error($"expected an integer from {min} to {max}");

    internal double Number(double min = -1000, double max = 1000) => Value.ValueKind == JsonValueKind.Number &&
        Value.TryGetDouble(out var n) && n >= min && n <= max ? n : throw Error($"expected a number from {min} to {max}");

    // Drawing coordinates dominate the catalogue. Materialize the path of a
    // coordinate only for an error, keeping diagnostics identical for folders.
    internal double[] Numbers(int min = 0, int max = 10000, double limit = 1000)
    {
        if (Value.ValueKind != JsonValueKind.Array || Value.GetArrayLength() < min || Value.GetArrayLength() > max)
            throw Error($"expected an array with {min} to {max} items");
        var result = new double[Value.GetArrayLength()];
        var index = 0;
        foreach (var item in Value.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Number || !item.TryGetDouble(out var value) || value < -limit || value > limit)
                throw new Field(item, $"{Path}[{index}]").Error($"expected a number from {-limit} to {limit}");
            result[index++] = value;
        }
        return result;
    }

    internal Uri Link() => Uri.TryCreate(Text(), UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https" &&
        uri.Host.Length > 0 && uri.UserInfo.Length == 0 ? uri : throw Error("expected an absolute HTTP or HTTPS URL");

    internal IEnumerable<Field> Items(int min = 0, int max = 10000)
    {
        if (Value.ValueKind != JsonValueKind.Array || Value.GetArrayLength() < min || Value.GetArrayLength() > max)
            throw Error($"expected an array with {min} to {max} items");
        var i = 0;
        foreach (var item in Value.EnumerateArray()) yield return new(item, $"{Path}[{i++}]");
    }

    internal IEnumerable<string> Keys()
    {
        if (Value.ValueKind != JsonValueKind.Object) throw Error("expected an object");
        foreach (var prop in Value.EnumerateObject()) yield return prop.Name;
    }

    internal void Only(params ReadOnlySpan<string> allowed)
    {
        foreach (var key in Keys())
            if (!allowed.Contains(key)) throw this[key].Error("unknown field");
    }

    internal LocalizedText Bilingual(params ReadOnlySpan<string> extra)
    {
        foreach (var key in Keys())
            if (key is not ("en" or "uk") && !extra.Contains(key)) throw this[key].Error("unknown field");
        var en = this["en"].Text();
        var uk = this["uk"].Text();
        static bool Ukrainian(char c) => "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯабвгґдеєжзиіїйклмнопрстуфхцчшщьюя".Contains(c);
        if (!en.Any(char.IsAsciiLetter) || en.Any(c => char.IsLetter(c) && c is >= '\u0400' and <= '\u052f'))
            throw this["en"].Error("use English, without Cyrillic");
        if (!uk.Any(Ukrainian) || uk.Any(c => char.IsLetter(c) && !Ukrainian(c)))
            throw this["uk"].Error("use Ukrainian, without foreign letters");
        return new(en, uk);
    }
}
