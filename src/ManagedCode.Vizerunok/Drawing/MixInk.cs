using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Drawing;

internal static class MixInk
{
    // A ceramic outline and the main thread of a counted design both need
    // silhouette contrast. Put them on the same ink before fitting the palette.
    internal static string Apply(string body, School school, School lead, Paint paint, bool twoTone = false)
    {
        var shape = Scene.Outlined(school) ? 4 : 1;
        var ink = Scene.Outlined(lead) ? 4 : 1;
        var colors = paint.Colors;
        var mask = Scene.Mask(body);
        if (mask.Area[shape] == 0) shape = Enumerable.Range(1, 4).MaxBy(i => mask.Area[i]);

        Span<char> roles = ['0', '1', '2', '3', '4'];
        if (twoTone || colors.All(c => c == paint.Ground || c == colors[ink]))
        {
            var bits = TwoTone(mask, shape);
            for (var i = 1; i < roles.Length; i++)
                roles[i] = (bits & (1 << i)) == 0 ? '0' : (char)('0' + ink);
        }
        else
        {
            if (shape == ink) return body;
            (roles[shape], roles[ink]) = (roles[ink], roles[shape]);
        }

        return string.Create(body.Length, (body, map: new string(roles)), static (result, state) =>
        {
            state.body.CopyTo(result);
            while (result.IndexOf('@') is >= 0 and var at)
            {
                result[at + 1] = state.map[result[at + 1] - '0'];
                result = result[(at + 2)..];
            }
        });
    }

    // With only one ink, use the cloth itself for cuts. Try the eight ways
    // to assign the three remaining roles, saving as many visible joins as
    // possible. Break ties in favour of an even balance of cloth and ink.
    private static int TwoTone(Contacts mask, int shape)
    {
        var best = 0;
        var score = (Joins: -1, Balance: 0);
        var total = mask.Area.Sum();
        for (var bits = 2; bits < 32; bits += 2)
        {
            if ((bits & (1 << shape)) == 0) continue;
            var area = 0;
            var joins = 0;
            for (var i = 1; i < 5; i++)
            {
                if ((bits & (1 << i)) == 0) continue;
                area += mask.Area[i];
                for (var j = 0; j < 5; j++)
                {
                    if ((bits & (1 << j)) == 0 && (mask.Pairs & Contacts.Bit(i, j)) != 0) joins++;
                }
            }
            var candidate = (joins, Math.Min(area, total - area));
            if (candidate.CompareTo(score) <= 0) continue;
            score = candidate;
            best = bits;
        }
        return best;
    }
}
