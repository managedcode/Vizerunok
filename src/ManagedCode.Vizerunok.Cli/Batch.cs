using System.Buffers;
using System.Globalization;
using System.IO.Pipelines;
using System.Text;
using System.Text.Json;

namespace ManagedCode.Vizerunok.Cli;

internal static class Batch
{
    internal static async Task RunAsync(string input, string? directory, PatternLanguage? language, Stream stdin, TextWriter output, CancellationToken token)
    {
        using var file = input == "-" ? null : File.OpenRead(input);
        var files = directory is null ? null : new PictureFiles(directory);
        var reader = PipeReader.Create(file ?? stdin, new StreamPipeReaderOptions(leaveOpen: true));
        var index = 0;
        if (files is null)
        {
            output.Write('[');
        }

        var pending = new List<(BatchItem Item, PatternOptions Options)>();
        var groups = new Dictionary<string, IEnumerator<Pattern>>(StringComparer.Ordinal);
        try
        {
            await RequireArrayAsync(reader, token);
            await foreach (var item in JsonSerializer.DeserializeAsyncEnumerable(reader, CliJson.Context.BatchItem, token))
            {
                if (string.IsNullOrWhiteSpace(item?.Name))
                {
                    throw new ArgumentException("A name is required");
                }

                var options = Program.Options(item.School, item.Shape, item.Theme, item.Color, item.CssClass,
                    item.Style, item.Roundness, item.Calm, item.Figure, item.Schools, item.Harmony, item.Ground,
                    item.Scheme, item.Grid, item.Variety, item.Arrangement, item.Subject, item.Mix, item.Styles, item.Invent, item.Variation);
                // Only a group needs lookahead. Buffer requests from the first group onward,
                // never rendered pictures, so interleaved groups keep the input order.
                if (item.Group is null && pending.Count == 0)
                {
                    Write(item, PatternGenerator.Generate(item.Name, options));
                }
                else
                {
                    pending.Add((item, options));
                }
                index++;
            }

            index -= pending.Count;
            var members = pending.Where(r => r.Item.Group is not null).ToLookup(r => r.Item.Group!, StringComparer.Ordinal);
            foreach (var (item, options) in pending)
            {
                token.ThrowIfCancellationRequested();
                if (item.Group is not { } group)
                {
                    Write(item, PatternGenerator.Generate(item.Name!, options));
                }
                else
                {
                    if (!groups.TryGetValue(group, out var patterns))
                    {
                        patterns = PatternGenerator.GenerateGroup(members[group].Select(r =>
                            (r.Item.Name!, (PatternOptions?)r.Options))).GetEnumerator();
                        groups.Add(group, patterns);
                    }
                    patterns.MoveNext();
                    Write(item, patterns.Current);
                }
                index++;
            }
        }
        catch (JsonException ex)
        {
            // The serializer reads ahead and reports paths relative to the current buffer.
            var path = ex.Path ?? "";
            var end = path.IndexOf(']');
            if (end > 2 && path.StartsWith("$[", StringComparison.Ordinal)
                && int.TryParse(path.AsSpan(2, end - 2), CultureInfo.InvariantCulture, out var offset))
            {
                index += offset;
                path = path[(end + 1)..];
            }

            var field = path.TrimStart('$', '.');
            var detail = field.Length == 0 ? "" : $" in '{field}'";
            throw new InvalidDataException($"Invalid JSON at batch index {index}{detail}", ex);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException($"Batch index {index}: {ex.Message}", ex);
        }
        finally
        {
            foreach (var patterns in groups.Values) patterns.Dispose();
            await reader.CompleteAsync();
            if (files is null)
            {
                output.WriteLine(']');
            }
        }

        void Write(BatchItem item, Pattern pattern)
        {
            var selected = item.Language is null ? language ?? pattern.DefaultLanguage
                : Program.Choice<PatternLanguage>(item.Language, "language");
            if (files is not null)
            {
                files.Write(pattern, selected);
                return;
            }

            var explanation = new LocalizedText(pattern.Explain(PatternLanguage.English), pattern.Explain(PatternLanguage.Ukrainian));
            var result = new BatchResult(item.Id, item.Name!, pattern.School.Key, pattern.Options.Figure.ToString().ToLowerInvariant(),
                item.Group, pattern.Options.Roundness.GetValueOrDefault(), pattern.Svg, selected.ToString().ToLowerInvariant(),
                explanation, new(pattern.Accessibility.Passes),
                pattern.Options.Scheme?.ToString().ToLowerInvariant(), pattern.Options.Grid, pattern.Options.Variety,
                pattern.Options.Arrangement?.ToString().ToLowerInvariant(),
                Program.Key(pattern.Options.Subject), Program.Key(pattern.Options.Mix), pattern.Options.Styles, pattern.Options.Invent, pattern.IsSeamless, pattern.Options.Variation,
                pattern.Schools.Count > 1 ? pattern.Schools.Select(s => s.Key).ToArray() : null);
            var json = JsonSerializer.Serialize(result, CliJson.Context.BatchResult);
            if (index > 0) output.Write(',');
            output.Write(json);
        }
    }

    // DeserializeAsyncEnumerable treats a top-level null like an empty array.
    private static async Task RequireArrayAsync(PipeReader reader, CancellationToken token)
    {
        var read = await reader.ReadAtLeastAsync(3, token);
        var cursor = new SequenceReader<byte>(read.Buffer);
        cursor.IsNext(Encoding.UTF8.Preamble, advancePast: true);
        while (true)
        {
            cursor.AdvancePastAny(" \t\n\r"u8);
            var found = cursor.TryPeek(out var first);
            reader.AdvanceTo(cursor.Position);
            if (found || read.IsCompleted)
            {
                if (first != '[')
                {
                    throw new InvalidDataException("Expected a JSON array");
                }

                return;
            }

            read = await reader.ReadAsync(token);
            cursor = new SequenceReader<byte>(read.Buffer);
        }
    }
}
