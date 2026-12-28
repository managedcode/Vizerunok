using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace ManagedCode.Vizerunok.Tests;

public sealed class GoldenTests
{
    private static string GoldenFile([CallerFilePath] string source = "") =>
        Path.Combine(Path.GetDirectoryName(source)!, "golden-sha256.txt");

    private static IEnumerable<(string Name, PatternOptions Options)> Pictures()
    {
        string[] names = ["Леся", "Богдан", "Львів", "Соловеї", "Мрія", "Vizerunok", "Мар’яна", "ManagedCode.Core",
            "Київ", "Їжак", "Петро", "Тетяна", "X & Y", "Лада", "Софія", "O'Brien", "Καλημέρα", "Кропива",
            "Ірина", "Ганна", "Дніпро", "Полтава", "Café", "dotnet"];
        string[] keys = ["petrykivka", "krolevets", "kosiv", "hutsul", "samchykivka", "trypillia", "podillia",
            "ornek", "boiko", "yavoriv", "volyn", "sorokoklyn", "borshchiv", "opishnia", "polissia", "vytynanka",
            "chernihiv", "ruzha", "poltava", "bubnivka", "kylym", "lemko", "horodok", "lizhnyk"];
        for (var i = 0; i < 60; i++)
        {
            var index = i % 24;
            yield return (names[index], new PatternOptions
            {
                School = i < 48 ? keys[index] : null,
                Style = i is >= 24 and < 48 || i >= 54 ? PatternStyle.Natural : PatternStyle.Abstract,
                Theme = (PatternTheme)(i % 8),
                Shape = (PatternShape)((index + i / 24) % 4),
                Calm = i % 5 == 0 ? 0.6 : 0,
                Roundness = (i % 3) * 0.5,
                Color = i is 49 or 55 ? "#512bd4" : null,
            });
        }
    }

    [Test]
    public async Task SvgHashesAreStable()
    {
        var rows = Pictures().Select(item =>
        {
            var (name, options) = item;
            var pattern = PatternGenerator.Generate(name, options);
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(pattern.Svg)));
            return FormattableString.Invariant($"{hash}  {name} | {options.School ?? "auto"} {options.Style} {options.Shape} {options.Theme} {options.Color ?? "-"} {options.Roundness} {options.Calm}");
        }).ToArray();

        var path = Path.Combine(AppContext.BaseDirectory, "golden-sha256.txt");
        if (Environment.GetEnvironmentVariable("VIZERUNOK_UPDATE_GOLDENS") == "1")
        {
            path = GoldenFile();
            File.WriteAllText(path, string.Join('\n', rows) + "\n");
        }
        var expected = File.ReadAllLines(path);
        await Assert.That(expected.Length).IsEqualTo(rows.Length);
        for (var i = 0; i < rows.Length; i++)
        {
            await Assert.That(rows[i]).IsEqualTo(expected[i])
                .Because($"SVG changed on line {i + 1} of golden-sha256.txt. Review the picture. Only for a deliberate major version, regenerate with VIZERUNOK_UPDATE_GOLDENS=1.");
        }
    }
}
