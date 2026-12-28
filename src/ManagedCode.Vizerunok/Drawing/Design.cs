namespace ManagedCode.Vizerunok.Drawing;

// Choose the three motif roles before style, dimensions or paints are known.
// The natural pen can have several brush or stitch variants for a single role.
internal readonly record struct Design(int Main, int Side, int Detail, int Layout)
{
    internal static Design Choose(string school, string name, bool calm)
    {
        var alphabet = Motifs.Schools[school];
        var seed = new Seed(school + "/" + name, separator: '#');
        var n = alphabet.Draw.Length;
        var a = seed.Next(n);
        var b = (a + 1 + seed.Next(n - 1)) % n;
        var c = (b + 1 + seed.Next(n - 1)) % n;
        // Lots 4 and 5 belong to colours in the prototype.
        seed.Skip(2);
        var layout = seed.Next(5);
        if (!calm) return new(a, b, c, layout);
        var set = alphabet.Calm;
        var index = seed.Next(set.Length);
        a = set[index];
        b = set[(index + 1 + seed.Next(Math.Max(1, set.Length - 1))) % set.Length];
        return new(a, b, a, seed.Next(4));
    }
}
