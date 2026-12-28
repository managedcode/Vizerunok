using System.Text;

namespace ManagedCode.Vizerunok;

// ICU is optional in the browser and absent in invariant mode. Pin the data and
// perform canonical decomposition, stable mark ordering and composition (UAX #15).
internal static class NameKey
{
    private static readonly Dictionary<int, int> Lower = [];
    private static readonly Dictionary<int, byte> Classes = [];
    private static readonly Dictionary<int, (int First, int Second)> Parts = [];
    private static readonly Dictionary<(int, int), int> Pairs = [];

    static NameKey()
    {
        using var reader = new BinaryReader(typeof(NameKey).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.Data.Unicode.bin")!);
        while (reader.BaseStream.Position < reader.BaseStream.Length)
        {
            var tag = reader.ReadByte();
            var value = reader.ReadInt32();
            if (tag == 0)
            {
                Lower[value] = reader.ReadInt32();
            }
            else if (tag == 1)
            {
                Classes[value] = reader.ReadByte();
            }
            else
            {
                var pair = (reader.ReadInt32(), reader.ReadInt32());
                Parts[value] = pair;
                if (tag == 3)
                {
                    Pairs[pair] = value;
                }
            }
        }
    }

    internal static string Normalize(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        name = name.Trim();
        if (name.AsSpan().IndexOfAnyExceptInRange((char)0, (char)127) < 0)
        {
            return name.ToLowerInvariant();
        }

        var points = new List<int>(name.Length);
        foreach (var rune in name.EnumerateRunes())
        {
            Decompose(rune.Value, points);
        }

        var starter = -1;
        var written = 0;
        var lastClass = 0;
        for (var i = 0; i < points.Count; i++)
        {
            var value = points[i];
            var order = Classes.GetValueOrDefault(value);
            if (starter >= 0 && (lastClass == 0 || lastClass < order) && Compose(points[starter], value) is > 0 and var combined)
            {
                points[starter] = combined;
                continue;
            }

            if (order == 0)
            {
                starter = written;
            }

            points[written++] = value;
            lastClass = order;
        }

        var result = new StringBuilder(name.Length);
        for (var i = 0; i < written; i++)
        {
            result.Append(new Rune(Lower.GetValueOrDefault(points[i], points[i])));
        }

        return result.ToString();
    }

    // Use the same pinned canonical decompositions in invariant WebAssembly.
    internal static Rune WithoutAccent(Rune rune)
    {
        while (Parts.TryGetValue(rune.Value, out var pair) && Classes.ContainsKey(pair.Second))
            rune = new Rune(pair.First);
        return rune;
    }

    private static void Decompose(int value, List<int> points)
    {
        if (value is >= 0xAC00 and <= 0xD7A3)
        {
            var syllable = value - 0xAC00;
            points.Add(0x1100 + syllable / 588);
            points.Add(0x1161 + syllable / 28 % 21);
            if (syllable % 28 != 0)
            {
                points.Add(0x11A7 + syllable % 28);
            }
        }
        else if (Parts.TryGetValue(value, out var pair))
        {
            Decompose(pair.First, points);
            if (pair.Second != 0)
            {
                Decompose(pair.Second, points);
            }
        }
        else
        {
            var index = points.Count;
            if (Classes.TryGetValue(value, out var order))
            {
                while (index > 0 && Classes.GetValueOrDefault(points[index - 1]) > order)
                {
                    index--;
                }
            }

            points.Insert(index, value);
        }
    }

    private static int Compose(int a, int b) => (a, b) switch
    {
        ( >= 0x1100 and <= 0x1112, >= 0x1161 and <= 0x1175) => 0xAC00 + (a - 0x1100) * 588 + (b - 0x1161) * 28,
        ( >= 0xAC00 and <= 0xD7A3, >= 0x11A8 and <= 0x11C2) when (a - 0xAC00) % 28 == 0 => a + b - 0x11A7,
        _ => Pairs.GetValueOrDefault((a, b)),
    };
}
