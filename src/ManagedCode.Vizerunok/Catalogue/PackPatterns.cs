// Compiled by the library build with the SDK compiler. No restore or host project.
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

var options = new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
var folders = File.ReadLines(args[0]).Select(path => path.Replace('\\', '/'))
    .GroupBy(path => path.Split('/')[1], StringComparer.Ordinal).OrderBy(group => group.Key, StringComparer.Ordinal);
using var output = new MemoryStream();
using var header = new BinaryWriter(output);
header.Write(0); // Absolute offset of the compressed catalogue after the independent drawing streams.
using var catalogue = new MemoryStream();
using (var index = new Utf8JsonWriter(catalogue, options))
{
    index.WriteStartArray();
    foreach (var group in folders)
    {
        var pattern = $"patterns/{group.Key}/pattern.json";
        using var root = Read(pattern);
        if (root is null) return 1;
        using var compressed = new DeflateStream(output, CompressionLevel.SmallestSize, leaveOpen: true);
        using var drawings = new Utf8JsonWriter(compressed, options);
        index.WriteStartObject();
        index.WriteString("folder", group.Key);
        index.WriteNumber("offset", output.Position);
        index.WritePropertyName("pattern");
        root.RootElement.WriteTo(index);
        index.WriteStartObject("motifs");
        drawings.WriteStartArray();
        foreach (var file in group.Where(file => file != pattern).Order(StringComparer.Ordinal))
        {
            using var motif = Read(file);
            if (motif is null) return 1;
            index.WriteStartObject(Path.GetFileNameWithoutExtension(file));
            drawings.WriteStartObject();
            foreach (var property in motif.RootElement.EnumerateObject())
            {
                var geometry = property.Name is "drawing" or "versions" or "variants" or "choices" or "cutout" or "flatSmall";
                property.WriteTo(geometry ? drawings : index);
            }
            drawings.WriteEndObject();
            index.WriteEndObject();
        }
        drawings.WriteEndArray();
        index.WriteEndObject();
        index.WriteEndObject();
    }
    index.WriteEndArray();
}

var offset = checked((int)output.Position);
using (var compressed = new DeflateStream(output, CompressionLevel.SmallestSize, leaveOpen: true))
    catalogue.WriteTo(compressed);
output.Position = 0;
header.Write(offset);
using var destination = File.Create(args[1]);
output.WriteTo(destination);
return 0;

static JsonDocument? Read(string file)
{
    try
    {
        using var stream = File.OpenRead(file);
        var document = JsonDocument.Parse(stream, new JsonDocumentOptions { AllowDuplicateProperties = false });
        if (document.RootElement.ValueKind == JsonValueKind.Object) return document;
        document.Dispose();
        throw new JsonException("Expected a JSON object.");
    }
    catch (JsonException error)
    {
        Console.Error.WriteLine($"{file}({error.LineNumber + 1 ?? 1},{error.BytePositionInLine + 1 ?? 1}): error: {error.Message}");
        return null;
    }
}
