using System.Security.Cryptography;
using System.Text;

namespace ManagedCode.Vizerunok.Cli;

internal sealed class PictureFiles(string directory)
{
    private readonly HashSet<string> _stems = new(StringComparer.OrdinalIgnoreCase);

    internal void Write(Pattern pattern, PatternLanguage? language) =>
        Write(pattern.Name, pattern.Options.Shape, pattern.Svg, pattern.Explain(language ?? pattern.DefaultLanguage));

    internal void Write(string name, PatternShape shape, string svg, string story)
    {
        var stem = Path.Combine(directory, NextStem(name, shape));
        Directory.CreateDirectory(directory);

        // Stage both files on the destination volume. Only publish the SVG after its story.
        var temp = Path.Combine(directory, Path.GetRandomFileName() + ".tmp");
        var text = stem + ".txt";
        var backup = temp + ".bak";
        try
        {
            File.WriteAllText(temp, svg);
            File.WriteAllText(temp + ".txt", story);
            if (File.Exists(text))
            {
                File.Replace(temp + ".txt", text, backup);
            }
            else
            {
                File.Move(temp + ".txt", text);
            }

            try
            {
                File.Move(temp, stem + ".svg", overwrite: true);
            }
            catch
            {
                if (File.Exists(backup))
                {
                    File.Move(backup, text, overwrite: true);
                }
                else
                {
                    File.Delete(text);
                }

                throw;
            }

            File.Delete(backup);
        }
        finally
        {
            File.Delete(temp);
            File.Delete(temp + ".txt");
        }
    }

    private string NextStem(string name, PatternShape shape)
    {
        var buffer = new StringBuilder();
        var bytes = 0;
        foreach (var rune in name.EnumerateRunes())
        {
            var safe = Rune.IsLetterOrDigit(rune) || rune.Value is '.' or '-' or '_' ? rune : new Rune('-');
            bytes += safe.Utf8SequenceLength;
            if (bytes > 200) // Leave space for the suffixes and extension.
            {
                break;
            }

            buffer.Append(safe);
        }

        var basis = buffer.ToString().Trim('.', '-');
        if (basis.Length == 0)
        {
            basis = "pattern";
        }

        var firstPart = basis.Split('.')[0].ToUpperInvariant();
        if (firstPart is "CON" or "PRN" or "AUX" or "NUL" or ['C', 'O', 'M', >= '0' and <= '9'] or ['L', 'P', 'T', >= '0' and <= '9'])
        {
            basis = "_" + basis;
        }

        var suffix = shape == PatternShape.Tile ? "" : "-" + shape.ToString().ToLowerInvariant();
        var stem = basis + suffix;
        if (!_stems.Add(stem))
        {
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(name)).AsSpan(0, 5));
            stem = $"{basis}-{hash}{suffix}";
            var number = _stems.Count;
            while (!_stems.Add(stem))
            {
                stem = $"{basis}-{hash}-{number++}{suffix}";
            }
        }

        return stem;
    }
}
