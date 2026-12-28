namespace ManagedCode.Vizerunok.Drawing;

internal static class Rosettes
{
    internal const string Alphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";
    internal const string Vowels = "АЕЄИІЇОУЮЯ";
    internal static readonly string Cross = string.Create(81, 0, static (cells, _) =>
    {
        cells.Fill('0');
        cells[31] = cells[39] = cells[40] = cells[41] = cells[49] = '1';
    });

    internal static readonly string[] Signs = Enumerable.Range(0, Alphabet.Length).Select(Draw).ToArray();

    // Fold each cell into one octant. Four hearts, three rings and three
    // sets of tips give 36 distinct rosettes, of which the alphabet uses 33.
    private static string Draw(int index) => string.Create(81, index, static (cells, n) =>
    {
        var heart = n % 4;
        var ring = n / 4 % 3;
        var tips = n / 12;
        for (var i = 0; i < cells.Length; i++)
        {
            var x = Math.Abs(i % 9 - 4);
            var y = Math.Abs(i / 9 - 4);
            cells[i] = (Math.Max(x, y), Math.Min(x, y)) switch
            {
                (0, 0) => '2',
                (1, 0) when heart is 0 or 3 => '1',
                (1, 1) when heart != 0 => '1',
                (2, 0) when heart != 1 => '1',
                (2, 1) when ring == 1 && heart is 1 or 2 || ring == 2 && heart != 3 => '1',
                (2, 2) when heart == 1 || ring == 0 => '1',
                (2, 2) when ring == 1 && heart is 0 or 3 => '2',
                (3, 0) when ring == 1 => '2',
                (3, 1) when ring == 0 => '1',
                (3, 2) when ring == 2 || ring == 0 && heart == 1 => '1',
                (3, 3) when tips == 1 => '1',
                (4, 0) when tips == 0 => '1',
                (4, 1) when tips == 2 => '1',
                _ => '0',
            };
        }
    });
}
