namespace ManagedCode.Vizerunok.Drawing;

// Keep the original seed sequence for plain tiles and their mixed frames.
internal readonly record struct Design(int Main, int Side)
{
    internal static Design Choose(School school, string name, PatternOptions options)
    {
        if (options.Subject == PatternSubject.Any) return Choose(school, name, options.Calm >= 0.5, options.Figure);
        var order = Enumerable.Range(0, school.Motifs.Count)
            .OrderBy(i => Alphabet.Rank(school.Motifs[i], options))
            .ThenByDescending(i => Seed.Score(FormattableString.Invariant($"{school.Key}/motif/{i}/{name}"))).ToArray();
        return new(order[0], order[1]);
    }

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
            return new(set[first], set[second]);
        }

        seed.Skip(6);
        var a = set[seed.Next(n)];
        var rest = set.Where(i => i != a).DefaultIfEmpty(a).ToArray();
        return new(a, seed.Pick<int>(rest));
    }
}
