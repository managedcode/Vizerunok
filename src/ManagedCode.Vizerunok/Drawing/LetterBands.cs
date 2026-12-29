using System.Globalization;
using System.Text;

namespace ManagedCode.Vizerunok.Drawing;

internal sealed partial class Composition
{
    private void NameRows(LetterBands bands)
    {
        var top = 0d;
        for (var role = Count - 1; role > 0; role--)
        {
            Row(role, top);
            top += bands.Sizes[role];
            Row(role, 24 - top);
            Horizontal(top);
            Horizontal(24 - top);
        }
        var centre = 12 - bands.Sizes[0] / 2;
        Horizontal(centre);
        Horizontal(24 - centre);
        Row(0, centre);

        void Row(int role, double y)
        {
            var size = bands.Sizes[role];
            var across = (int)Math.Round(Width / size);
            for (var column = 0; column < across; column++)
                Place(role, (column + 0.5) * size, y + size / 2, size);
        }
    }
}

internal sealed class LetterBands : LetterCloth
{
    private readonly PatternLetter?[] _row;
    internal double[] Sizes { get; }
    private double Margin => Sizes.Skip(1).Sum();
    private double Band => (24 - Sizes[0]) / 2 - Margin;

    internal LetterBands(Lettering name, int count, int variation)
    {
        // Each height divides the width into whole square tiles. Leave the
        // space between the centre and the first partner for a row of signs.
        Sizes = (count, variation % 2) switch
        {
            (2, 0) => [12, 4],
            (2, _) => [8, 6],
            (3, 0) => [8, 4, 2],
            (3, _) => [8, 2, 4],
            (4, 0) => [6, 3, 1.5, 2.4],
            (4, _) => [6, 2.4, 3, 1.5],
            (5, 0) => [6, 2, 1.5, 2, 1.5],
            (5, _) => [6, 1.5, 2, 1.5, 2],
            _ => throw new ArgumentOutOfRangeException(nameof(count)),
        };
        var row = new List<PatternLetter?>();
        foreach (var sign in name.Signs)
        {
            if (sign.NameIndex == 1 && row.Count != 0 && row[^1]?.NameIndex == 0) row.Add(null);
            row.Add(sign.Letter is null && string.IsNullOrWhiteSpace(sign.Typed) ? null : sign);
        }
        _row = [.. row];
    }

    internal override int Columns => _row.Length;
    internal override bool Closes => Band > 0 && Sizes.All(size => Math.Abs(24 / size - Math.Round(24 / size)) < 1e-8);

    internal override void Write(StringBuilder defs, StringBuilder svg, string prefix, string[] colors, int width, int height)
    {
        var ink = LetterField.Inks(colors);
        var symbols = Symbols(defs, prefix, _row.OfType<PatternLetter>(), ink[0], ink.Length >= 3 ? ink[1] : ink[0],
            ink[^1], ink.Length == 1 ? colors[0] : ink[1]);
        var space = Band * height / 24;
        var copies = Math.Max(1, (int)Math.Round(width / (space * Columns)));
        var pitch = (double)width / (copies * Columns);
        var scale = Math.Min(space / 12, pitch / 11);
        defs.Append($"<g id=\"{prefix}name\">");
        for (var i = 0; i < Columns; i++)
        {
            if (_row[i] is not { } sign) continue;
            var id = symbols[(sign.Number, sign.IsDigit)];
            defs.Append(CultureInfo.InvariantCulture, $"<use href=\"#{id}\" transform=\"translate({(i + 0.5) * pitch:R} 0) scale({scale:R}) translate(-.5 -.5)\"/>");
        }
        defs.Append("</g>");
        var y = (Margin + Band / 2) * height / 24;
        for (var i = 0; i < copies; i++)
        {
            var x = i * Columns * pitch;
            svg.Append(CultureInfo.InvariantCulture, $"<use href=\"#{prefix}name\" x=\"{x:R}\" y=\"{y:R}\"/><use href=\"#{prefix}name\" x=\"{x:R}\" y=\"{height - y:R}\"/>");
        }
    }
}
