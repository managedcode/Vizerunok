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
        string[] names = ["Соломія", "Богдан", "Львів", "Соловеї", "Мрія", "Vizerunok", "Мар’яна", "ManagedCode.Core",
            "Київ", "Їжак", "Петро", "Тетяна", "X & Y", "Лада", "Софія", "O'Brien", "Καλημέρα", "Кропива",
            "Ірина", "Ганна", "Дніпро", "Полтава", "Café", "dotnet"];
        // Preserve the original fixture order and settings as the catalogue grows.
        string[] keys = ["petrykivka", "krolevets", "kosiv", "hutsul", "trypillia", "podillia", "ornek", "boiko",
            "yavoriv", "volyn", "sorokoklyn", "borshchiv", "opishnia", "polissia", "vytynanka", "chernihiv",
            "ruzha", "poltava", "bubnivka", "kylym", "lemko", "horodok", "lizhnyk", "tavriia"];
        var count = names.Length;
        for (var i = 0; i < count * 2 + 12; i++)
        {
            var index = i % count;
            yield return (names[index], new PatternOptions
            {
                School = keys[index],
                Scheme = i < count * 2 ? null : PatternScheme.Letters,
                Style = i >= count && (i < count * 2 || i >= count * 2 + 6) ? PatternStyle.Natural : PatternStyle.Abstract,
                Theme = (PatternTheme)(i % 8),
                Shape = (PatternShape)((index + i / count) % 4),
                Calm = i % 5 == 0 ? 0.6 : 0,
                Roundness = (i % 3) * 0.5,
                Color = (i - count * 2) is 1 or 7 ? "#512bd4" : null,
            });
        }

        foreach (var name in new[] { "Анастасія + Ія", "Соломія Крушельницька" })
            yield return (name, new() { School = "volyn", Scheme = PatternScheme.Letters, Shape = PatternShape.Cover });

        foreach (var school in Schools.All.Where(s => !keys.Contains(s.Key, StringComparer.Ordinal)))
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
                yield return ("Соломія", new PatternOptions { School = school.Key, Style = style, Shape = PatternShape.Cover });
        }

        foreach (var arrangement in Enum.GetValues<PatternArrangement>())
            yield return ("Ruta", new()
            {
                School = "petrykivka",
                Shape = PatternShape.Cover,
                Scheme = PatternScheme.Repeat,
                Grid = 4,
                Arrangement = arrangement,
                Variety = (int)arrangement + 1,
            });
        yield return ("Лада", new() { Schools = ["kryvulka", "vybiika"], Grid = 8, Scheme = PatternScheme.Bands });
        yield return ("Solomiia", new() { Schools = ["kryvulka", "rizba"] });
        yield return ("Соломія", new() { Schools = ["krolevets", "vytynanka"], Shape = PatternShape.Card, Theme = PatternTheme.Mono });
        yield return ("Solomiia", new() { Schools = ["petrykivka", "volyn", "rizba"], Shape = PatternShape.Cover, Style = PatternStyle.Natural });
        yield return ("Соломія", new() { Schools = ["kosiv", "hutsul", "ikanycha"], Shape = PatternShape.Strip, Style = PatternStyle.Natural, Theme = PatternTheme.KupalaNight, Calm = 0.6 });

        foreach (var name in new[] { "Тарас", "Оксана", "Ілля", "Соломія", "КС", "Ілля Коваленко", "Оксана + Тарас" })
            yield return (name, new() { Shape = PatternShape.Cover });
        yield return ("Богдан", new()
        {
            Schools = ["sniatyn-white", "obukhiv", "hutsul", "volyn", "krolevets"],
            Shape = PatternShape.Cover,
            Scheme = PatternScheme.Letters,
            Style = PatternStyle.Natural,
            Variation = 97,
        });
    }

    [Test]
    public async Task SvgHashesAreStable()
    {
        var rows = Pictures().Select(item =>
        {
            var (name, options) = item;
            var pattern = PatternGenerator.Generate(name, options);
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(pattern.Svg)));
            var selection = options.Schools is null ? options.School ?? "auto" : string.Join('+', options.Schools);
            var structure = options.Scheme is null ? "" : FormattableString.Invariant($" {options.Scheme} {options.Grid} {options.Variety} {options.Arrangement}").TrimEnd();
            var variation = options.Variation == 0 ? "" : FormattableString.Invariant($" variation {options.Variation}");
            return FormattableString.Invariant($"{hash}  {name} | {selection} {options.Style} {options.Shape} {options.Theme} {options.Color ?? "-"} {options.Roundness} {options.Calm}{structure}{variation}");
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
                .Because($"SVG changed on line {i + 1} of golden-sha256.txt. Review the picture. For a reviewed change allowed by the version policy, regenerate with VIZERUNOK_UPDATE_GOLDENS=1.");
        }
    }
}
