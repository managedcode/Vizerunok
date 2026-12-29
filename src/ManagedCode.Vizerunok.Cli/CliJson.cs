using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ManagedCode.Vizerunok.Cli;

internal sealed record BatchItem(string? Name, string? School, string? Shape, string? Theme,
    string? Color, string? CssClass, JsonElement? Id, string? Style, double? Roundness, double Calm, string? Figure, string? Group,
    string? Language, string[]? Schools, string? Harmony, string? Ground,
    string? Scheme, int? Grid, int? Variety, string? Arrangement, string? Subject, string? Mix, int? Styles, bool? Invent, int Variation);

internal sealed record BatchResult(JsonElement? Id, string Name, string School, string Figure, string? Group, double Roundness, string Svg,
    string Language, LocalizedText Explanation, AccessibilitySummary Accessibility,
    string? Scheme, int? Grid, int? Variety, string? Arrangement, string Subject, string Mix, int? Styles, bool? Invent, bool Seamless, int Variation,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string[]? Schools);

internal sealed record AccessibilitySummary(bool Passes);

internal sealed record SchoolRow(string Key, string Title, string Place, string Group);

internal sealed record PaletteRow(string Primary, string Harmony, string Ground, string Background, string Main,
    string Second, string Accent, string Outline, bool Adjusted, string Description);

internal sealed record StyleCheck(string Style, Dictionary<string, double?> Contrast, Dictionary<string, double> ColorDifference, bool Passes);

internal sealed record CheckRow(string School, string Theme, Dictionary<string, double?> Contrast, bool Passes, StyleCheck[] Styles);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(BatchItem))]
[JsonSerializable(typeof(BatchResult))]
[JsonSerializable(typeof(SchoolRow[]))]
[JsonSerializable(typeof(PaletteRow[]))]
[JsonSerializable(typeof(CheckRow[]))]
internal sealed partial class CliJson : JsonSerializerContext
{
    internal static CliJson Context { get; } = new(new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    });
}
