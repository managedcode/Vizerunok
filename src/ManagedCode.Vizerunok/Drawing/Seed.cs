using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

/// <summary>A stable stream of choices for one key.</summary>
internal sealed class Seed(string key, char separator = ':')
{
    private int _count;

    /// <summary>The first 32 bits of the SHA-256 hash of a text.</summary>
    public static uint Hash(string text) => (uint)(Score(text) >> 32);

    internal static ulong Score(string text)
    {
        Span<byte> digest = stackalloc byte[32];
        var length = Encoding.UTF8.GetByteCount(text);
        var bytes = length <= 512 ? stackalloc byte[length] : new byte[length];
        Encoding.UTF8.GetBytes(text, bytes);
        SHA256.HashData(bytes, digest);
        return BinaryPrimitives.ReadUInt64BigEndian(digest);
    }

    internal void Skip(int count) => _count += count;

    public int Next(int limit) =>
        (int)(Hash(string.Create(CultureInfo.InvariantCulture, $"{key}{separator}{++_count}")) % (uint)limit);

    public T Pick<T>(params ReadOnlySpan<T> options) => options[Next(options.Length)];
}
