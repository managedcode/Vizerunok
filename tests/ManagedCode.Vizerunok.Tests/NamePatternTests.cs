using System.Text.Json;
using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Tests;

public sealed class NamePatternTests
{
    private static readonly string[] Keys = ["sniatyn-white", "obukhiv", "hutsul", "volyn", "krolevets"];

    [Test]
    public async Task AllPublishedSpellingsShareTheHistoricalCatalogue()
    {
        using var stream = typeof(Pattern).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.names.json")!;
        using var json = JsonDocument.Parse(stream);
        var names = new[] { "names", "everywhere" }.SelectMany(key => json.RootElement.GetProperty(key).EnumerateArray())
            .SelectMany(Spellings).ToArray();
        var counts = new int[5];
        var frequency = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            var pattern = PatternGenerator.Generate(name);
            var schools = pattern.Schools;
            counts[schools.Count - 1]++;
            await Assert.That(schools.Count).IsEqualTo(pattern.Homelands.Count);
            await Assert.That(pattern.Motifs.Select(m => m.School).SequenceEqual(schools)).IsTrue();
            await Assert.That(pattern.IsSeamless && pattern.Accessibility.Passes).IsTrue().Because(name);
            foreach (var school in schools)
            {
                frequency[school.Key] = frequency.GetValueOrDefault(school.Key) + 1;
                await Assert.That(school.Group).IsEqualTo(PatternGroup.Historical);
                var reason = pattern.Homelands[school.Key];
                if (reason.Letter is char letter)
                {
                    await Assert.That(pattern.Letters.Any(l => l.Letter == letter)).IsTrue();
                    await Assert.That(school.Title.Ukrainian.ToUpperInvariant()).Contains(letter.ToString());
                }
            }
        }

        double[] target = [0.15, 0.20, 0.30, 0.20, 0.15];
        for (var i = 0; i < counts.Length; i++)
            await Assert.That(Math.Abs((double)counts[i] / names.Length - target[i])).IsLessThan(0.04);
        await Assert.That((double)frequency.Values.Max() / names.Length).IsLessThanOrEqualTo(0.08);

        static IEnumerable<string> Spellings(JsonElement item)
        {
            if (item.ValueKind == JsonValueKind.String) return [item.GetString()!];
            return new[] { item.GetProperty("uk").GetString()! }
                .Concat(item.GetProperty("en").EnumerateArray().Select(s => s.GetString()!))
                .Concat(item.TryGetProperty("variants", out var variants) ? variants.EnumerateArray().Select(s => s.GetString()!) : []);
        }
    }

    [Test]
    [Arguments("Ілля Коваленко")]
    [Arguments("Ілля + Коваленко")]
    [Arguments("Illia & Kovalenko")]
    public async Task TwoPartsAlternateAfterTheFirstWordsLead(string name)
    {
        var pattern = PatternGenerator.Generate(name);
        await Assert.That(pattern.School).IsEqualTo(PatternGenerator.Generate("Ілля").School);
        await Assert.That(string.Concat(pattern.Schools.Select(s => pattern.Homelands[s.Key].Letter))).IsEqualTo("ІКЛО");
        var regional = PatternGenerator.Generate("Марія Коваленко");
        await Assert.That(regional.School).IsEqualTo(PatternGenerator.Generate("Марія").School);
        await Assert.That(regional.Homeland!.Oblast).IsEqualTo("UA-07");
        await Assert.That(regional.Homelands[regional.Schools[1].Key].Letter).IsEqualTo('К');
        var root = XElement.Parse(pattern.Svg);
        var ns = root.Name.Namespace;
        var row = root.Element(ns + "defs")!.Elements(ns + "g").Single(g => ((string?)g.Attribute("id"))!.EndsWith("name", StringComparison.Ordinal));
        var signs = row.Elements(ns + "use").ToArray();
        await Assert.That(signs.Length).IsEqualTo(13);
        await Assert.That(pattern.Drawing.LetterColumns).IsEqualTo(14);
        var instances = root.Elements(ns + "use").Where(e => (string?)e.Attribute("href") == "#" + row.Attribute("id")!.Value).ToArray();
        await Assert.That(instances.Length).IsEqualTo(2);
        await Assert.That(instances.Sum(e => (double)e.Attribute("y")!)).IsEqualTo(24d);
    }

    [Test]
    [Arguments("Тарас", 1)]
    [Arguments("Оксана", 2)]
    [Arguments("Ілля", 3)]
    [Arguments("Соломія", 4)]
    [Arguments("КС", 5)]
    public async Task EditorStartsWithTheSamePictureOnEveryShape(string name, int count)
    {
        foreach (var shape in Enum.GetValues<PatternShape>())
        {
            var original = PatternGenerator.Generate(name, new() { Shape = shape });
            foreach (var variation in new[] { 0, 1, 9999 })
            {
                var options = new PatternOptions { Shape = shape, Variation = variation };
                var picture = PatternGenerator.Generate(name, options);
                await Assert.That(picture.Schools.SequenceEqual(original.Schools)).IsTrue();
                if (variation == 0) await Assert.That(picture.Svg).IsEqualTo(original.Svg);
                var keys = picture.Schools.Select(s => s.Key).ToArray();
                await Assert.That(keys.Length).IsEqualTo(count);
                var editor = options with { Schools = keys, Scheme = PatternScheme.Letters };
                var opened = PatternGenerator.Generate(name, editor);
                await Assert.That(opened.Svg).IsEqualTo(picture.Svg);
                await Assert.That(picture.IsSeamless && picture.Accessibility.Passes).IsTrue();
                await Assert.That(opened.Homelands).IsEmpty();
                await Assert.That(picture.Explain().Contains("--variation ", StringComparison.Ordinal)).IsEqualTo(variation != 0);
                if (count < 3) continue;
                (keys[1], keys[2]) = (keys[2], keys[1]);
                var reordered = PatternGenerator.Generate(name, editor);
                await Assert.That(reordered.Motifs[1].School).IsEqualTo(picture.Motifs[2].School);
                await Assert.That(reordered.Svg).IsNotEqualTo(picture.Svg);
            }
        }
    }

    [Test]
    public async Task FiveSchoolsAndVariationWorkAcrossTheDesigner()
    {
        foreach (var count in new[] { 4, 5 })
        {
            foreach (var scheme in Enum.GetValues<PatternScheme>())
            {
                var options = new PatternOptions { Schools = Keys[..count], Shape = PatternShape.Cover, Scheme = scheme, Variety = 1 };
                var original = PatternGenerator.Generate("Богдан", options);
                var changed = false;
                foreach (var variation in new[] { 0, 1, 2, 9999 })
                {
                    var p = PatternGenerator.Generate("Богдан", options with { Variation = variation });
                    await Assert.That(p.Schools.SequenceEqual(original.Schools)).IsTrue();
                    await Assert.That(p.Motifs.Select(m => m.School).SequenceEqual(p.Schools)).IsTrue();
                    await Assert.That(p.IsSeamless && p.Accessibility.Passes).IsTrue();
                    await Assert.That(PatternGenerator.Generate("Богдан", p.Options).Svg).IsEqualTo(p.Svg);
                    if (scheme != PatternScheme.Letters) CompositionTests.CheckDrawing(p, copies: 2);
                    changed |= !p.Motifs.SequenceEqual(original.Motifs);
                }
                await Assert.That(changed).IsTrue().Because(scheme.ToString());
            }
            foreach (var mix in new[] { PatternMix.Blend, PatternMix.Free })
            {
                var options = new PatternOptions { Mix = mix, Styles = count };
                var original = PatternGenerator.Generate("Ruta", options);
                var changed = PatternGenerator.Generate("Ruta", options with { Variation = 1 });
                await Assert.That(original.Schools.Count).IsEqualTo(count);
                await Assert.That(original.Schools.SequenceEqual(changed.Schools)).IsTrue();
            }
        }
    }

    [Test]
    public async Task ACheckerboardUsesTheFourthCellWhenAFourthSchoolNeedsIt()
    {
        var settings = new PatternOptions
        {
            Scheme = PatternScheme.Repeat,
            Grid = 2,
            Variety = 4,
            Arrangement = PatternArrangement.Checkerboard,
        };
        foreach (var count in new[] { 1, 2, 3, 4 })
        {
            var p = PatternGenerator.Generate("Ruta", settings with { Schools = Keys[..count] });
            await Assert.That(p.Motifs.Count).IsEqualTo(Math.Max(count, 3));
            CompositionTests.CheckDrawing(p, copies: 2);
        }
        await Assert.That(() => PatternGenerator.Generate("Ruta", settings with { Schools = Keys })).Throws<ArgumentException>();
    }

    [Test]
    public async Task WhiteThreadAndMixedBandsStayLegible()
    {
        foreach (var style in Enum.GetValues<PatternStyle>())
        {
            foreach (var count in new[] { 3, 5 })
            {
                var options = new PatternOptions { Schools = Keys[..count], Style = style, Scheme = PatternScheme.Letters };
                var p = PatternGenerator.Generate("Богдан", options);
                await Assert.That(p.Accessibility.Passes).IsTrue();
                var palette = p.Drawing.Palettes.Single();
                var ground = new Swatch(palette.Colors[0]);
                foreach (var color in palette.Colors.Skip(1).Where(c => c != ground.Hex))
                    await Assert.That(new Swatch(color).MinimumContrast(ground)).IsGreaterThanOrEqualTo(3);
                var custom = PatternGenerator.Generate("Богдан", options with { Color = "#123456" });
                await Assert.That(custom.Schools.SequenceEqual(p.Schools)).IsTrue();
                await Assert.That(custom.Motifs.SequenceEqual(p.Motifs)).IsTrue();
                await Assert.That(custom.Accessibility.Passes).IsTrue();
            }
        }
    }

    [Test]
    public async Task CaptionsAndPictureBlocksUseTheActualSchoolsAndTheirEvidence()
    {
        var names = new[] { "Illia", "Bohdan", "Taras", "Solomiia", "KS", "123", "👩🏽‍💻", "A\n\nB", new string('x', 400) };
        foreach (var name in names)
        {
            var picture = PatternGenerator.Generate(name);
            foreach (var language in Enum.GetValues<PatternLanguage>())
            {
                var uk = language == PatternLanguage.Ukrainian;
                var text = picture.Explain(language);
                var block = text.Split("\n\n")[1];
                var summary = picture.Summary(language);
                await Assert.That(summary.Length).IsLessThanOrEqualTo(220);
                await Assert.That(summary).IsEqualTo(picture.Summary(language));
                await Assert.That(block).DoesNotContain("#").And.DoesNotContain("№").And.DoesNotContain("http");
                await Assert.That(block).DoesNotContain(uk ? "Сума" : "alphabet position");
                if (!uk) await Assert.That((block + summary).EnumerateRunes().Any(Pattern.IsCyrillicLetter)).IsFalse();
                foreach (var motif in picture.Motifs)
                {
                    await Assert.That(block).Contains(motif.School.Region.In(language));
                    if (motif.Motif.Name is { } label) await Assert.That(block).Contains(label.In(language));
                    foreach (var source in motif.School.Sources)
                        await Assert.That(text).Contains(source.OriginalString);
                }
            }
        }
        foreach (var language in Enum.GetValues<PatternLanguage>())
        {
            var five = Schools.All.OrderByDescending(s => s.Short.In(language).Length).Take(5).ToArray();
            var wide = PatternGenerator.Generate("Alexandra Kovalenko-Shevchenko", new()
            {
                Schools = five.Select(s => s.Key).ToArray(),
                Scheme = PatternScheme.Letters,
            });
            var caption = wide.Summary(language);
            await Assert.That(caption.Length).IsLessThanOrEqualTo(220);
            foreach (var school in five) await Assert.That(caption).Contains(school.Region.In(language));
        }

        var illia = PatternGenerator.Generate("Ілля");
        await Assert.That(illia.Explain()).Contains("1142 км").And.Contains("1915 року");
        await Assert.That(illia.Summary(PatternLanguage.Ukrainian)).Contains("ізянське лозоплетіння");
        await Assert.That(PatternGenerator.Generate("Anna").Explain()).Contains("4000 BCE");
    }
}
