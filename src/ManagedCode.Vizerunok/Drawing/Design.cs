namespace ManagedCode.Vizerunok.Drawing;

// Choose the three motif roles before style, dimensions or paints are known.
// The natural pen can have several brush or stitch variants for a single role.
internal readonly record struct Design(int Main, int Side, int Detail)
{
    internal static Design Choose(string school, string name, bool calm, PatternFigure figure = PatternFigure.Any)
        => Choose(Schools.Get(school), name, calm, figure);

    internal static Design Choose(School school, string name, bool calm, PatternFigure figure = PatternFigure.Any)
    {
        var alphabet = school.Art;
        var seed = new Seed(school.Key + "/" + name, separator: '#');
        var set = alphabet.Allowed(figure, calm);
        var n = set.Length;
        if (!calm)
        {
            var first = seed.Next(n);
            var second = (first + 1 + seed.Next(Math.Max(1, n - 1))) % n;
            var third = (second + 1 + seed.Next(Math.Max(1, n - 1))) % n;
            return new(set[first], set[second], set[third]);
        }

        seed.Skip(6);
        var a = set[seed.Next(n)];
        var rest = set.Where(i => i != a).DefaultIfEmpty(a).ToArray();
        var b = seed.Pick<int>(rest);
        var c = seed.Pick<int>(rest.Where(i => i != b).DefaultIfEmpty(a).ToArray());
        // Reserve lot 10 for the third colour even when the palette has only two.
        seed.Skip(1);
        if (!alphabet.Central.Contains(a) && !alphabet.Central.Contains(b) && !alphabet.Central.Contains(c))
        {
            var central = alphabet.Central.Intersect(set).ToArray();
            if (central.Length > 0) c = central[seed.Next(central.Length)];
        }
        return new(a, b, c);
    }
}
