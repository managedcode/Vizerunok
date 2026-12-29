using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class MixTests
{
    [Test]
    public async Task SingleKeysPreserveTheOriginalPictureAndStory()
    {
        foreach (var school in Schools.All)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                var options = new PatternOptions { Shape = PatternShape.Cover, Style = style };
                var single = PatternGenerator.Generate("Лада", options with { School = school.Key });
                var list = PatternGenerator.Generate("Лада", options with { Schools = [school.Key] });
                var both = PatternGenerator.Generate("Лада", options with { School = school.Key.ToUpperInvariant(), Schools = [school.Key] });
                await Assert.That(single.Schools.Single()).IsEqualTo(school);
                await Assert.That(list.Svg).IsEqualTo(single.Svg);
                await Assert.That(both.Svg).IsEqualTo(single.Svg);
                await Assert.That(list.Explain()).IsEqualTo(single.Explain());
            }
        }
        var automatic = PatternGenerator.Generate("Лада");
        await Assert.That(automatic.Schools[0]).IsEqualTo(automatic.School);
    }

    [Test]
    [Arguments(null)]
    [Arguments(PatternMix.One)]
    [Arguments(PatternMix.Blend)]
    public async Task OneNameKeepsOneOrnamentInEveryFormat(PatternMix? mix)
    {
        foreach (var name in new[] { "Всеволод", "Оксана", "КС", "Оксана Петренко", "Lada" })
        {
            var formats = new[] { PatternShape.Cover, PatternShape.Tile, PatternShape.Card, PatternShape.Strip }
                .Select(shape => PatternGenerator.Generate(name, mix is { } value ? new() { Mix = value, Shape = shape } : new() { Shape = shape }))
                .ToArray();
            await Assert.That(formats.Select(p => string.Join('+', p.Schools.Select(s => s.Key))).Distinct().Count()).IsEqualTo(1);
            await Assert.That(formats[1].Motifs).IsEquivalentTo(formats[0].Motifs);
            await Assert.That(formats[1].Options.Scheme).IsEqualTo(formats[0].Options.Scheme);
            await Assert.That(formats[3].Motifs).IsEquivalentTo(formats[2].Motifs);
        }
    }

    [Test]
    [Arguments("", null, "one to five")]
    [Arguments("volyn+absent", null, "absent")]
    [Arguments("volyn+kosiv+KOSIV", null, "Repeated school")]
    [Arguments("kosiv+volyn+polissia+hutsul+boiko+petrykivka", null, "one to five")]
    [Arguments("kosiv", "volyn", "disagree")]
    [Arguments("kosiv+volyn", "kosiv", "disagree")]
    public async Task RejectInvalidSelections(string keys, string? school, string message)
    {
        var options = new PatternOptions { Schools = keys.Length == 0 ? [] : keys.Split('+'), School = school };
        await Assert.That(() => PatternGenerator.Generate("Lada", options)).Throws<ArgumentException>().WithMessageContaining(message);
    }

    [Test]
    public async Task GroupPinsTheEntireMixAndSnapshotsTheKeys()
    {
        string[] keys = ["KOSIV", "volyn", "petrykivka"];
        var options = new PatternOptions { Schools = keys };
        var alternate = options with { Schools = ["kosiv", "petrykivka", "volyn"] };
        var group = PatternGenerator.GenerateGroup([
            (" Лада ", new() { Shape = PatternShape.Card }),
            ("Рута", null),
            ("ЛАДА", options),
            ("Лада", alternate),
        ]);
        keys[1] = "hutsul";
        var results = group.ToArray();
        await Assert.That(results[0].Svg).IsEqualTo(PatternGenerator.Generate("Лада", alternate with { Shape = PatternShape.Card }).Svg);
        await Assert.That(results[1].School.Key).IsNotEqualTo("kosiv");
        await Assert.That(results[2].Options.Schools!.SequenceEqual(alternate.Schools!)).IsTrue();
        await Assert.That(results[2].Svg).IsEqualTo(results[3].Svg);
        await Assert.That(results[0].Explain()).Contains("--school kosiv+petrykivka+volyn");
        await Assert.That(() => PatternGenerator.GenerateGroup([("X", options), ("x", alternate)])).Throws<ArgumentException>();
    }

    [Test]
    public async Task PartnerOrderDoesNotChangeTheDesignOrInlineIds()
    {
        var settings = new PatternOptions { Schools = ["kryvulka", "malynivka", "rizba"], CssClass = "A&B" };
        foreach (var style in Enum.GetValues<PatternStyle>())
        {
            foreach (var shape in Enum.GetValues<PatternShape>())
            {
                var options = settings with { Shape = shape, Style = style };
                var first = PatternGenerator.Generate("Ruta", options);
                var other = PatternGenerator.Generate("Ruta", options with { Schools = ["Kryvulka", "RIZBA", "malynivka"] });
                var swapped = PatternGenerator.Generate("Ruta", options with { Schools = ["malynivka", "kryvulka", "rizba"] });
                var pair = PatternGenerator.Generate("Ruta", options with { Schools = ["kryvulka", "rizba"] });
                await Assert.That(first.Svg).IsEqualTo(other.Svg);
                await Assert.That(first.Explain()).IsEqualTo(other.Explain());
                await Assert.That(first.School).IsEqualTo(first.Schools[0]);
                await Assert.That(first.School.Key).IsEqualTo("kryvulka");
                await Assert.That(first.Motifs[0]).IsEqualTo(pair.Motifs[0]);
                await Assert.That(first.Drawing.Palettes.Single().Original).IsEqualTo(pair.Drawing.Palettes.Single().Original);
                await Assert.That(first.Svg).IsNotEqualTo(swapped.Svg);
                await Assert.That(Ids(first).Intersect(Ids(pair)).Any()).IsFalse();
            }
        }

        static IEnumerable<string> Ids(Pattern pattern) => XElement.Parse(pattern.Svg).Descendants().Attributes("id").Select(a => a.Value);
    }

    [Test]
    public async Task EverySchoolContributesItsOwnMotifInRoleOrder()
    {
        string[] keys = ["kryvulka", "kosiv", "krolevets"];
        foreach (var style in Enum.GetValues<PatternStyle>())
        {
            foreach (var shape in Enum.GetValues<PatternShape>())
            {
                foreach (var calm in new[] { 0, 1 })
                {
                    var options = new PatternOptions { Schools = keys, Style = style, Shape = shape, Figure = PatternFigure.Square, Calm = calm, Roundness = 0.3 };
                    var mixed = PatternGenerator.Generate("Лада", options);
                    await Assert.That(mixed.Motifs.Take(3).Select(m => m.School.Key).SequenceEqual(keys)).IsTrue();
                    if (shape == PatternShape.Tile)
                    {
                        foreach (var motif in mixed.Motifs.Take(3))
                        {
                            var single = PatternGenerator.Generate("Лада", options with { School = motif.School.Key, Schools = null });
                            await Assert.That(motif).IsEqualTo(single.Motifs.Single());
                        }
                    }
                    else CompositionTests.CheckDrawing(mixed);
                }
            }
        }
    }

    [Test]
    public async Task AllOrderedPairsAndFixedTriplesPassTheContactAndContrastChecks()
    {
        var keys = Schools.All.Select(s => s.Key).ToArray();
        var count = 0;
        for (var i = 0; i < keys.Length; i++)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                foreach (var shape in Enum.GetValues<PatternShape>())
                {
                    var options = new PatternOptions { Shape = shape, Style = style };
                    foreach (var partner in keys.Where(k => k != keys[i]))
                    {
                        Check(options with { Schools = [keys[i], partner] });
                        count++;
                    }
                    var triple = options with { Schools = [keys[i], keys[(i + 7) % keys.Length], keys[(i + 17) % keys.Length]] };
                    Check(triple);
                    foreach (var theme in Enum.GetValues<PatternTheme>())
                    {
                        Check(triple with
                        {
                            Theme = theme,
                            Figure = (PatternFigure)((i + (int)theme) % 4),
                            Calm = i % 2 == 0 ? 0.6 : 0,
                            Roundness = 0.35,
                        });
                    }
                    Check(triple with { Color = "#512bd4", Calm = 1 });
                }
            }
        }
        await Assert.That(count).IsEqualTo(keys.Length * (keys.Length - 1) * 8);

        static void Check(PatternOptions options)
        {
            var pattern = PatternGenerator.Generate("123", options);
            if (pattern.Drawing.Palettes.Length != 1 || pattern.Accessibility.Results.Count != 5 ||
                pattern.Accessibility.Results.Any(r => !r.Passes || r.ShapeContrast < AccessibilityReport.MinimumShapeContrast ||
                    r.ColorDifference < AccessibilityReport.MinimumColorDifference))
                throw new InvalidOperationException($"Colour check failed for {string.Join('+', options.Schools!)} {options}.");
        }
    }

    [Test]
    public async Task SeamsIncludeInkAtTheVeryEdgeOfAnOtherwiseSolidCell()
    {
        const string Full = """<path fill="@2" d="M-12 -12h24v24h-24z"/>""";
        var contacts = Contacts.Measure(Full);
        await Assert.That(contacts.Pairs).IsEqualTo(0);
        await Assert.That(contacts.EdgePairs).IsEqualTo(Contacts.Bit(0, 2));
        var scene = new Scene("kosiv", "ruta", new() { Schools = ["kosiv", "hutsul"] });
        scene.Add(Full, 0, 12, 12, 0.96);
        var report = scene.Finish(new("", "")).Report;
        await Assert.That(report.Passes).IsTrue();
    }
}
