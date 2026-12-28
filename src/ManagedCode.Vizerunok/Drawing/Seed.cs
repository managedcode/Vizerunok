using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>A stable stream of choices for one key, with notes about what was chosen.</summary>
internal sealed class Seed(string key, List<LocalizedText>? notes = null, char separator = ':', int role = 0, PatternFigure figure = PatternFigure.Any)
{
    private int _count;

    /// <summary>The first 32 bits of the SHA-256 hash of a text.</summary>
    public static uint Hash(string text) => (uint)(Score(text) >> 32);

    internal static ulong Score(string text)
    {
        Span<byte> digest = stackalloc byte[32];
        var length = Encoding.UTF8.GetByteCount(text);
        Span<byte> bytes = length <= 512 ? stackalloc byte[length] : new byte[length];
        Encoding.UTF8.GetBytes(text, bytes);
        SHA256.HashData(bytes, digest);
        return BinaryPrimitives.ReadUInt64BigEndian(digest);
    }

    internal int Role => role;

    internal PatternFigure Figure => figure;

    internal int First { get; private set; }

    internal void Skip(int count) => _count += count;

    internal int Variant(params ReadOnlySpan<int> variants)
    {
        _count++;
        return First = variants[role];
    }

    public int Next(int limit)
    {
        var choice = (int)(Hash(string.Create(CultureInfo.InvariantCulture, $"{key}{separator}{++_count}")) % (uint)limit);
        if (_count == 1) First = choice;
        return choice;
    }

    public int Between(int low, int high) => low + Next(high - low + 1);

    public T Pick<T>(params ReadOnlySpan<T> options) => options[Next(options.Length)];

    public bool Coin() => Next(2) == 1;

    public void Say(string english, string ukrainian)
    {
        var note = new LocalizedText(english, ukrainian);
        if (notes is not null && !notes.Contains(note))
        {
            notes.Add(note);
        }
    }
}
