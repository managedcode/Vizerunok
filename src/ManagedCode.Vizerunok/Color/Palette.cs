using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Color;

internal sealed record Palette(Paint Original, string[] Colors, AccessibilityResult[] Results)
{
    private static readonly Cache<(Paint Paint, int Pairs, int Order, bool Threads, bool FixedGround), Palette> Cache = new(4096);
    private static readonly Cache<string, Swatch> Samples = new(8192);

    internal static Paint[] Brand(string color)
    {
        var hex = color.ToLowerInvariant();
        var brand = new Swatch(hex);
        var lab = brand.Views[0].Lab;
        var light = brand.Views.Min(v => v.Luminance) >= 0.18;
        var main = lab.At(light ? 0.14 : 0.98);
        return [
            new(hex, main, lab.At(0.48), lab.At(0.75), main),
            new(lab.At(light ? 0.23 : 0.95, 0.5), hex, lab.At(0.68), lab.At(0.39), hex),
            new(lab.At(light ? 0.08 : 1), hex, lab.At(0.53), lab.At(0.8), hex),
        ];
    }

    internal static Palette Resolve(Paint paint, Contacts contacts, bool outlined, bool threads = false, bool fixedGround = false)
    {
        var roles = new[] { 1, 2, 3, 4 };
        var shape = outlined ? 4 : 1;
        if (threads) shape = 1;
        if (contacts.Area[shape] == 0 || paint.Colors[shape] == paint.Ground)
        {
            shape = roles.Where(i => paint.Colors[i] != paint.Ground).MaxBy(i => contacts.Area[i]);
        }

        // Keep the ground fixed. Reserve contrast for the silhouette first, then
        // fit details in decreasing order of visible area. Equal roles stay equal.
        var order = 0;
        foreach (var role in roles.OrderBy(i => i == shape ? int.MaxValue : threads ? -i : contacts.Area[i]))
        {
            order = order * 10 + role;
        }

        return Cache.Get((paint, contacts.Pairs, order, threads, fixedGround),
            static key => Fit(key.Paint, key.Pairs, key.Order, key.Threads, key.FixedGround));
    }

    private static Palette Fit(Paint paint, int pairs, int order, bool threads, bool fixedGround)
    {
        var original = paint.Colors;
        var colors = new Swatch[5];
        var shape = order % 10;
        var indices = new List<int> { 0 };
        while (order > 0)
        {
            var next = order % 10;
            if (!indices.Exists(i => original[i] == original[next])) indices.Add(next);
            order /= 10;
        }

        // Fold contacts of aliases into the representative role.
        for (var i = 0; i < 5; i++)
        {
            for (var j = 0; j < i; j++)
            {
                if ((pairs & Contacts.Bit(i, j)) != 0)
                {
                    pairs |= Contacts.Bit(indices.Find(role => original[role] == original[i]), indices.Find(role => original[role] == original[j]));
                }
            }
        }

        colors[0] = Get(original[0]);
        if (!Place(1))
        {
            // Mid-tone paper can leave too little room for four distinct
            // silhouette inks. Move the paper only for a school or theme.
            // A requested primary ground stays exact, with the usual shape
            // contrast and full pairwise colour check for its details.
            if (threads && !fixedGround)
            {
                var lab = colors[0].Views[0].Lab;
                colors[0] = Get(lab.At(lab.L < 0.6 ? 0.32 : 0.88));
            }
            else threads = false;
            if (!Place(1)) throw new InvalidOperationException("Could not separate the colours of the motif.");
        }
        for (var i = 0; i < 5; i++) colors[i] = colors[indices.Find(role => original[role] == original[i])];
        var results = new AccessibilityResult[5];
        for (var v = 0; v < results.Length; v++)
        {
            var contrast = colors[0].Views[v].Contrast(colors[shape].Views[v]);
            if (threads)
            {
                foreach (var role in indices.Skip(1))
                    contrast = Math.Min(contrast, colors[0].Views[v].Contrast(colors[role].Views[v]));
            }
            var delta = double.PositiveInfinity;
            for (var i = 0; i < 5; i++)
            {
                for (var j = 0; j < i; j++)
                {
                    if ((pairs & Contacts.Bit(i, j)) == 0 || colors[i].Hex == colors[j].Hex) continue;
                    delta = Math.Min(delta, colors[i].Views[v].Lab.Distance(colors[j].Views[v].Lab));
                }
            }

            if (double.IsInfinity(delta)) delta = 0;
            results[v] = new((ColorVision)v, contrast, delta, contrast >= AccessibilityReport.MinimumShapeContrast && delta >= AccessibilityReport.MinimumColorDifference);
        }

        return new(paint, colors.Select(c => c.Hex).ToArray(), results);

        static Swatch Get(string hex) => Samples.Get(hex, static s => new Swatch(s));

        bool Place(int step)
        {
            if (step == indices.Count) return true;
            var role = indices[step];
            var swatch = Get(original[role]);
            var lab = swatch.Views[0].Lab;
            for (var i = 0; i <= 202; i++)
            {
                var l = lab.L + ((i + 1) / 2) * (i % 2 == 1 ? -0.01 : 0.01);
                if (i != 0 && (l < -0.00999 || l > 1.00999)) continue;
                var candidate = i == 0 ? swatch : Get(lab.At(Math.Clamp(l, 0, 1)));
                if (!Allowed(candidate, step, role)) continue;
                colors[role] = candidate;
                if (Place(step + 1)) return true;
            }

            return false;
        }

        bool Allowed(Swatch swatch, int step, int role)
        {
            for (var j = 0; j < step; j++)
            {
                var other = indices[j];
                var touches = (pairs & Contacts.Bit(other, role)) != 0;
                for (var v = 0; v < 5; v++)
                {
                    var x = swatch.Views[v];
                    var y = colors[other].Views[v];
                    if (j == 0 && (threads || step == 1) && x.Contrast(y) < AccessibilityReport.MinimumShapeContrast) return false;
                    if (touches && x.Lab.Distance(y.Lab) < AccessibilityReport.MinimumColorDifference) return false;
                }
            }

            return true;
        }
    }
}
