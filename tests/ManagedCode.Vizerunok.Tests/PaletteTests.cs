using System.Security.Cryptography;
using System.Text;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class PaletteTests
{
    [Test]
    public async Task OriginalThemesAndBrandColorsMatchVersion090()
    {
        // New folders must not change this value. Keep it independent of layout and SVG IDs.
        string[] schools = ["petrykivka", "poltava", "hutsul", "volyn", "opishnia", "lemko"];
        await Assert.That(PaletteHash(schools)).IsEqualTo("97134bff8b55d8c7f3f36f8bb06b989da9d6879b665715856c7a4f69a2dc5e32");
        await Assert.That(PaletteHash(FigureTests.OriginalKeys)).IsEqualTo("8e4c0de0dc368880467e7b7f18a8b0ce318230cd1f5fcb6dee1ea35245fc8ec6");
    }

    private static string PaletteHash(IEnumerable<string> schools)
    {
        var colors = new StringBuilder();
        foreach (var theme in Enum.GetValues<PatternTheme>().Take(8))
            foreach (var school in schools)
                foreach (var style in Enum.GetValues<PatternStyle>())
                    foreach (var paint in Palettes.For(school, new() { Theme = theme, Style = style }))
                        colors.AppendJoin("", paint.Colors);
        for (var i = 0; i < 2000; i++)
            foreach (var paint in Palettes.For("kosiv", new() { Color = $"#{(i * 7919 + 195855):x6}" }))
                colors.AppendJoin("", paint.Colors);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(colors.ToString())));
    }

    [Test]
    public async Task NewThemesKeepTheirSwatchesAndTellTheirOwnStories()
    {
        // EngineContractTests.Cases covers all schools, themes, styles and shapes.
        await Assert.That(Enum.GetValues<PatternTheme>().Length).IsEqualTo(24);
        await Assert.That(NamedPalette.All.Count).IsEqualTo(16);
        foreach (var (theme, palette) in NamedPalette.All)
        {
            CheckSwatches(palette.Paint.Colors);
            var pattern = PatternGenerator.Generate("Stryi", new() { Theme = theme, Shape = PatternShape.Cover });
            foreach (var language in Enum.GetValues<PatternLanguage>())
            {
                var text = pattern.Explain(language);
                await Assert.That(text).Contains(palette.Name.In(language));
                await Assert.That(text).Contains(palette.Story.In(language));
            }
        }
    }

    [Test]
    public async Task GeneratedSetsAreStableAndSafeBeforeDrawing()
    {
        var random = new Random(7479);
        string[] edges = ["#000000", "#ffffff", "#808080", "#ffff00", "#0000ff", "#ff0000", "#00ff00",
            "#cc071d", "#d30f76", "#df153b", "#c62f4d", "#d4264c", "#e80b26"];
        var colors = edges.Concat(Enumerable.Range(0, 384).Select(_ => $"#{random.Next(0x1000000):x6}")).ToArray();
        var sets = colors.Select(PaletteGenerator.Generate).ToArray();
        for (var i = 0; i < colors.Length; i++)
        {
            var set = sets[i];
            // Recompute after passing the cache capacity. Letter case must not matter.
            await Assert.That(set.SequenceEqual(PaletteGenerator.Generate(colors[i].ToUpperInvariant()))).IsTrue();
            await Assert.That(set.Select(p => (p.Harmony, p.Ground)).Distinct().Count()).IsEqualTo(set.Count);
            foreach (var ground in new[] { PaletteGround.Light, PaletteGround.Dark })
                await Assert.That(set.Count(p => p.Ground == ground)).IsEqualTo(6);
            foreach (var p in set)
            {
                CheckSwatches([p.Background, p.Main, p.Second, p.Accent, p.Outline]);
                if (p.Ground == PaletteGround.Primary)
                    await Assert.That(p.Background).IsEqualTo(colors[i]);
                else if (p.Adjusted)
                {
                    var requested = new Swatch(colors[i]);
                    await Assert.That(requested.MinimumContrast(new(p.Background))).IsLessThan(AccessibilityReport.MinimumShapeContrast);
                    foreach (var language in Enum.GetValues<PatternLanguage>())
                    {
                        await Assert.That(p.Describe(language)).Contains(colors[i]);
                        await Assert.That(p.Describe(language)).Contains(p.Main);
                    }
                }
                else await Assert.That(p.Main).IsEqualTo(colors[i]);
            }
        }
    }

    private static void CheckSwatches(string[] colors)
    {
        var swatches = colors.Select(hex => new Swatch(hex)).ToArray();
        for (var view = 0; view < 5; view++)
        {
            for (var i = 1; i < swatches.Length; i++)
            {
                var ink = swatches[i].Views[view];
                if (i is 1 or 4 && ink.Contrast(swatches[0].Views[view]) < AccessibilityReport.MinimumShapeContrast)
                    throw new InvalidOperationException($"Low silhouette contrast in {(ColorVision)view} for {colors[0]} and {colors[i]}.");
                for (var j = 0; j < i; j++)
                    if (ink.Lab.Distance(swatches[j].Views[view].Lab) < AccessibilityReport.MinimumColorDifference)
                        throw new InvalidOperationException($"Close pair in {(ColorVision)view} for {colors[i]} and {colors[j]}.");
            }
        }
    }

    [Test]
    [Arguments("#195bbb")]
    [Arguments("#512bd4")]
    [Arguments("#ffdc16")]
    public async Task EverySchoolDrawsTheListedColorsInBothStyles(string color)
    {
        var palettes = PaletteGenerator.Generate(color);
        await Assert.That(palettes.Count).IsEqualTo(18);
        foreach (var school in Schools.All)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                foreach (var palette in palettes)
                {
                    var options = new PatternOptions
                    {
                        Color = color,
                        Harmony = palette.Harmony,
                        Ground = palette.Ground,
                        School = school.Key,
                        Style = style,
                        Shape = PatternShape.Cover,
                    };
                    var pattern = PatternGenerator.Generate("Stryi", options);
                    await Assert.That(pattern.Accessibility.Passes).IsTrue().Because(options.ToString());
                    foreach (var paint in pattern.Drawing.Palettes)
                        await Assert.That(paint.Colors.SequenceEqual(paint.Original.Colors)).IsTrue().Because(options.ToString());
                }
            }
        }
    }

    [Test]
    public async Task HarmonyAnglesSurviveGamutMappingAndRounding()
    {
        static double Hue(string hex)
        {
            var lab = new Swatch(hex).Views[0].Lab;
            return Math.Atan2(lab.B, lab.A) * 180 / Math.PI;
        }

        foreach (var p in PaletteGenerator.Generate("#195bbb"))
        {
            if (p.Harmony == PaletteHarmony.WithNeutrals)
            {
                foreach (var color in new[] { p.Second, p.Accent })
                {
                    var lab = new Swatch(color).Views[0].Lab;
                    await Assert.That(Math.Sqrt(lab.A * lab.A + lab.B * lab.B)).IsLessThan(0.02);
                }
                continue;
            }

            var (second, accent) = p.Harmony switch
            {
                PaletteHarmony.Monochrome => (0, 0),
                PaletteHarmony.Analogous => (-30, 30),
                PaletteHarmony.Complementary => (180, 0),
                PaletteHarmony.SplitComplementary => (150, -150),
                PaletteHarmony.Triadic => (120, -120),
                _ => throw new InvalidOperationException(),
            };
            var hue = Hue(p.Primary);
            await Assert.That(Math.Abs(Math.IEEERemainder(Hue(p.Second) - hue - second, 360))).IsLessThan(2);
            await Assert.That(Math.Abs(Math.IEEERemainder(Hue(p.Accent) - hue - accent, 360))).IsLessThan(2);
        }
    }

    [Test]
    public async Task GamutAdjustmentIsExplainedInBothLanguages()
    {
        var options = new PatternOptions { Color = "#ffdc16", Harmony = PaletteHarmony.Analogous };
        var pattern = PatternGenerator.Generate("Stryi", options);
        await Assert.That(pattern.Explain()).Contains("Lightness and chroma");
        await Assert.That(pattern.Explain(PatternLanguage.Ukrainian)).Contains("світлоту й насиченість");
        var explicitLight = PatternGenerator.Generate("Stryi", options with { Ground = PaletteGround.Light });
        await Assert.That(pattern.Svg).IsEqualTo(explicitLight.Svg);
        await Assert.That(pattern.Explain()).IsEqualTo(explicitLight.Explain());
    }

    [Test]
    public async Task LightnessStopsAtTheFirstPassingStepWithoutChangingBlueHue()
    {
        var color = new Swatch("#512bd4");
        var lab = color.Views[0].Lab;
        var palette = PaletteGenerator.Generate(color.Hex).First(p => p.Ground == PaletteGround.Dark);
        var paper = new Swatch(palette.Background);
        var first = Enumerable.Range(1, 500).Select(step => new Swatch(lab.At(lab.L + step / 1000d)))
            .First(c => c.MinimumContrast(paper) >= AccessibilityReport.MinimumShapeContrast);
        await Assert.That(palette.Main).IsEqualTo(first.Hex);
        var ink = first.Views[0].Lab;
        await Assert.That(Math.Abs(Math.Atan2(ink.B, ink.A) - Math.Atan2(lab.B, lab.A))).IsLessThan(0.01);
    }
}
