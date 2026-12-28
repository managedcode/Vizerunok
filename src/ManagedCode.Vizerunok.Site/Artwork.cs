using ManagedCode.Vizerunok;

internal sealed record Artwork(string Svg, string Text, Pattern Pattern)
{
    internal static Artwork Draw(string name, PatternOptions options, PatternLanguage language, bool badge = false)
    {
        var pattern = PatternGenerator.Generate(name, options);
        var svg = badge ? PatternGenerator.GenerateBadge(name, options: options) : pattern.Svg;
        var text = pattern.Explain(language);
        var command = text.IndexOf("\nvizerunok generate ", StringComparison.Ordinal);
        if (command >= 0)
        {
            var end = text.IndexOf(" -- ", command, StringComparison.Ordinal);
            var line = text[command..end].Replace("--language both", $"--language {language.ToString().ToLowerInvariant()}", StringComparison.Ordinal);
            if (badge) line = line.Replace("vizerunok generate ", "vizerunok badge ", StringComparison.Ordinal);
            text = string.Concat(text.AsSpan(0, command), line, text.AsSpan(end));
        }

        // English motif notes also include the original name in parentheses.
        if (language == PatternLanguage.English)
        {
            var lines = text.Split('\n');
            for (var i = 1; i < lines.Length && !lines[i].StartsWith("vizerunok ", StringComparison.Ordinal); i++)
            {
                var start = lines[i].IndexOf(" (", StringComparison.Ordinal);
                if (start < 0) continue;
                var end = lines[i].IndexOf(").", start, StringComparison.Ordinal);
                if (end > start && lines[i].AsSpan(start, end - start).ContainsAnyInRange('\u0400', '\u04ff'))
                    lines[i] = lines[i].Remove(start, end - start + 1);
            }
            text = string.Join('\n', lines);
        }
        return new(svg, text, pattern);
    }
}
