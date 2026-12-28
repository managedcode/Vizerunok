#:project ../src/ManagedCode.Vizerunok/ManagedCode.Vizerunok.csproj
#:property PublishAot=false

// Reproduce the 0.7 -> 0.8 comparison without touching either checkout's fixtures.
// From the repository root with .NET 10, use a temporary directory with 400 MB free.
//
// tmp=$(mktemp -d)
// git archive 951fe2a66a16 | tar -xf - -C "$tmp"
// cp tests/ComparePictures.cs "$tmp/tests/"
// dotnet run --file "$tmp/tests/ComparePictures.cs" -c Release -- record "$tmp/svg"
// dotnet run --file tests/ComparePictures.cs -c Release -- compare "$tmp/svg"

using System.Text;
using ManagedCode.Vizerunok;

if (args.Length != 2 || args[0] is not ("record" or "compare"))
{
    Console.Error.WriteLine("Choose record or compare and supply a directory for the original SVGs.");
    return 2;
}

var record = args[0] == "record";
var folder = args[1];
if (record) Directory.CreateDirectory(folder);
var keys = Schools.All.Select(s => s.Key).ToArray();
int[] grids = [1, 2, 3, 4, 6, 8];
var differences = 0;
var pictures = 0;
for (var i = 0; i < 2000; i++)
{
    var name = FormattableString.Invariant($"{(i % 2 == 0 ? "Ірина" : "Solomiia")} {i}");
    for (var j = 0; j < grids.Length; j++)
    {
        var mix = i % 11 == 0 && j != 1;
        var grid = grids[(i + j) % grids.Length];
        var options = new PatternOptions
        {
            Schools = mix ? [keys[i % 36], keys[(i + 7) % 36]] : null,
            School = !mix && i % 5 != 0 ? keys[i % 36] : null,
            Shape = j switch { 0 => PatternShape.Tile, 1 => PatternShape.Card, 2 => PatternShape.Strip, _ => PatternShape.Cover },
            Scheme = j == 0 ? null : (PatternScheme)(j - 1),
            Style = (PatternStyle)((i / 36 + j + i) % 2),
            Theme = (PatternTheme)((i + i / 36 + j * 7) % 24),
            Calm = (i * 17 + j * 31) % 101 / 100d,
            Roundness = (i * 11 + j * 5) % 101 / 100d,
            Grid = j switch
            {
                0 => null,
                2 when grid == 1 => 2,
                5 when grid % 2 == 1 => 2,
                _ => grid,
            },
            Figure = (PatternFigure)((i / 36 + j) % 4),
        };
        var pattern = PatternGenerator.Generate(name, options);
        var path = Path.Combine(folder, FormattableString.Invariant($"{i}-{j}.svg"));
        var svg = Encoding.UTF8.GetBytes(pattern.Svg);
        if (record)
        {
            using var stream = File.Open(path, FileMode.CreateNew);
            stream.Write(svg);
        }
        else if (!svg.AsSpan().SequenceEqual(File.ReadAllBytes(path)))
        {
            Console.Error.WriteLine($"{path} differs for {name}, {pattern.School.Key}, {options.Shape}, {options.Style}.");
            differences++;
        }
        pictures++;
    }
}
Console.WriteLine(record ? $"Recorded {pictures} SVGs." : $"Compared {pictures} SVGs, {differences} differences.");
return differences == 0 ? 0 : 1;
