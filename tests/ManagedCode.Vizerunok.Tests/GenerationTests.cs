using System.Security.Cryptography;
using System.Text;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class GenerationTests
{
    [Test]
    public async Task AutomaticLettersReplayWithTheirChosenSchools()
    {
        // The catalogue grows, so no test may depend on the school that a name happens to get.
        foreach (var name in new[] { "Lviv", "Лада", "Київ", "Ілля Коваленко", "Данило", "Тарас", "Ілля", "Марія + Тарас" })
        {
            var tile = PatternGenerator.Generate(name);
            await Assert.That(tile.School.Group).IsEqualTo(PatternGroup.Historical);
            await Assert.That(tile.Motifs.Any(m => m.Invented)).IsFalse();
            var keys = tile.Schools.Select(s => s.Key).ToArray();
            await Assert.That(PatternGenerator.Generate(name, new() { Schools = keys, Scheme = PatternScheme.Letters }).Svg).IsEqualTo(tile.Svg);
        }
    }

    [Test]
    public async Task ExplicitSchoolTilesKeepTheirBytes()
    {
        foreach (var (name, school, expected) in new[]
        {
            ("Lviv", "yavoriv", "4a1fc9a810d7630a794f27428613c3c4014c8b256586128d65d323d7ef058bbb"),
            ("Лада", "opishnia", "bec941a6e01385aaff3dc2252ffe869ca43ae7fa6bd6b0521e658b56505dc903"),
            ("Київ", "hutsul", "cb792db4ee31666fa522f1b52be962f2d8756532b616066cc56f9b1831bba910"),
        })
        {
            var tile = PatternGenerator.Generate(name, new() { School = school });
            await Assert.That(tile.School.Group).IsEqualTo(PatternGroup.Historical);
            await Assert.That(tile.Motifs.Single().Invented).IsFalse();
            await Assert.That(Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(tile.Svg)))).IsEqualTo(expected);
        }
    }

    [Test]
    public async Task EveryHistoricalSchoolClosesAcrossAllSchemesAndGrids()
    {
        var invented = 0;
        var stars = 0;
        foreach (var school in Schools.All.Where(s => s.Group == PatternGroup.Historical))
        {
            foreach (var scheme in Enum.GetValues<PatternScheme>().Where(s => s != PatternScheme.Letters))
            {
                foreach (var grid in new[] { 1, 2, 3, 4, 6, 8 })
                {
                    foreach (var invent in new[] { false, true })
                    {
                        var pattern = PatternGenerator.Generate("Рута", new()
                        {
                            School = school.Key,
                            Shape = PatternShape.Cover,
                            Scheme = scheme,
                            Grid = grid,
                            Invent = invent,
                        });
                        if (!pattern.IsSeamless || !pattern.Accessibility.Passes || pattern.Motifs.All(m => m.Invented))
                            throw new InvalidOperationException($"Open, unreadable or missing a whole motif: {pattern.Options}");
                        foreach (var motif in pattern.Motifs.Where(m => m.Invented))
                        {
                            if (!invent || motif.Motif.Subject is PatternSubject.Animals or PatternSubject.Things)
                                throw new InvalidOperationException($"Unexpected fragment: {school.Key}/{motif.Number}");
                            invented++;
                            if (!motif.Diagonal) continue;
                            stars++;
                            var mask = Color.Contacts.Rasterize(Kaleidoscope.Source(motif, pattern.Options));
                            for (var y = 0; y < Color.Contacts.Mask.N; y++)
                                for (var x = 0; x < y; x++)
                                    if (mask[x, y] != mask[y, x]) throw new InvalidOperationException("Asymmetric star.");
                        }
                    }
                }
            }
        }
        await Assert.That(invented).IsGreaterThan(100);
        await Assert.That(stars).IsGreaterThan(10);
    }

    [Test]
    [Arguments(PatternMix.One)]
    [Arguments(PatternMix.Blend)]
    [Arguments(PatternMix.Free)]
    public async Task NumberedCoversRepeatWithTheSameSettings(PatternMix mix)
    {
        var pictures = new HashSet<ulong>();
        var options = new PatternOptions { Mix = mix, Shape = PatternShape.Cover };
        for (var i = 0; i < 400; i++)
        {
            var pattern = PatternGenerator.Surprise(options);
            if (!pattern.IsSeamless || !pattern.Accessibility.Passes || !pattern.Name.StartsWith("№ ", StringComparison.Ordinal) ||
                pattern.Motifs.All(m => m.Invented) || pattern.Schools.Any(s => !pattern.Motifs.Any(m => m.School == s)) ||
                mix == PatternMix.Blend && pattern.Schools.Count is < 2 or > 5 ||
                mix != PatternMix.Free && pattern.Schools.Any(s => s.Group != PatternGroup.Historical))
                throw new InvalidOperationException($"Invalid {mix} surprise {pattern.Name}");
            if (i < 10)
            {
                await Assert.That(PatternGenerator.Generate(pattern.Name, options).Svg).IsEqualTo(pattern.Svg);
                await Assert.That(PatternGenerator.Generate(pattern.Name, pattern.Options).Svg).IsEqualTo(pattern.Svg);
            }

            // Ignore the per-name id prefix. Count the visible drawings.
            var start = pattern.Svg.IndexOf("id=\"", StringComparison.Ordinal) + 4;
            pictures.Add(Seed.Score(pattern.Svg.Replace(pattern.Svg.Substring(start, 17), "v", StringComparison.Ordinal)));
        }
        await Assert.That(pictures.Count).IsGreaterThanOrEqualTo(380);
    }

    [Test]
    public async Task SubjectWinsOverShapeAndMissingSubjectsAreExplained()
    {
        foreach (var subject in Enum.GetValues<PatternSubject>().Skip(1))
        {
            foreach (var figure in Enum.GetValues<PatternFigure>())
            {
                foreach (var mix in Enum.GetValues<PatternMix>())
                {
                    var options = new PatternOptions { Mix = mix, Subject = subject, Figure = figure, Styles = 3, Invent = true, Calm = 1 };
                    var pattern = PatternGenerator.Generate("123", options);
                    var main = pattern.Motifs[0].Motif;
                    await Assert.That(main.Subject).IsEqualTo(subject);
                    if (figure != PatternFigure.Any && pattern.School.Motifs.Any(m => m.Subject == subject && m.Figure == figure))
                        await Assert.That(main.Figure).IsEqualTo(figure);
                    await Assert.That(pattern.Schools.All(s => s.Motifs.Any(m => m.Subject == subject))).IsTrue();
                    if (mix == PatternMix.Blend) await Assert.That(pattern.Schools.Count).IsEqualTo(3);
                }
            }
        }
        var group = PatternGenerator.GenerateGroup([
            ("123", new() { Mix = PatternMix.Blend, Styles = 3, Figure = PatternFigure.Triangular }),
            ("123", new() { Shape = PatternShape.Card }),
        ]).ToArray();
        await Assert.That(group[0].Schools.Count).IsEqualTo(3);
        await Assert.That(group[0].Schools.SequenceEqual(group[1].Schools)).IsTrue();
        await Assert.That(group[0].Motifs.All(m => m.Motif.Figure == PatternFigure.Triangular)).IsTrue();
        var missing = PatternGenerator.Generate("123", new() { School = "kots", Subject = PatternSubject.Animals });
        await Assert.That(missing.Explain()).Contains("This school has none");
        await Assert.That(missing.Explain(PatternLanguage.Ukrainian)).Contains("У цієї школи таких немає");
    }

    [Test]
    public async Task FreeCreditsTheSourceAndRespectsAnExplicitPalette()
    {
        var free = new PatternOptions { Shape = PatternShape.Cover, Mix = PatternMix.Free, Invent = true };
        var pattern = PatternGenerator.Generate("№ 18", free with { Schools = ["askania", "vybiika", "vytynanka"] });
        await Assert.That(pattern.Motifs.Any(m => m.Offset.HasValue)).IsTrue();
        await Assert.That(pattern.Explain()).Contains("This motif is invented").And.Contains("free fantasy");
        await Assert.That(pattern.Explain().Any(c => c is >= '\u0400' and <= '\u052f')).IsFalse();
        await Assert.That(pattern.Explain(PatternLanguage.Ukrainian)).Contains("Цей мотив вигаданий").And.Contains("вільна фантазія");
        var pinned = free with { Schools = ["boiko", "volyn"], Theme = PatternTheme.Traditional, Invent = false };
        var whole = PatternGenerator.Generate("№ 18", pinned);
        await Assert.That(whole.Motifs.All(m => !m.Invented)).IsTrue();
        await Assert.That(whole.Drawing.Palettes.Single().Original).IsIn(Palettes.For("boiko", pinned));
        var mono = PatternGenerator.Generate("№ 18", pinned with { Theme = PatternTheme.Mono });
        await Assert.That(mono.Drawing.Palettes.Single().Colors.All(c => c is "#000000" or "#ffffff")).IsTrue();
    }
}
