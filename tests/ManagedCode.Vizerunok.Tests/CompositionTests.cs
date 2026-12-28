using System.Globalization;
using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;

namespace ManagedCode.Vizerunok.Tests;

public sealed class CompositionTests
{
    private static readonly int[] Grids = [1, 2, 3, 4, 6, 8];

    [Test]
    public async Task DefaultCoversUseSchoolSchemesOneGroundAndOnlyWholeMotifs()
    {
        foreach (var school in Schools.All)
        {
            foreach (var name in new[] { "Ія", "Максиміліан", "Bo", "Alexandra" })
            {
                foreach (var style in Enum.GetValues<PatternStyle>())
                {
                    var options = new PatternOptions { School = school.Key, Shape = PatternShape.Cover, Style = style };
                    var pattern = PatternGenerator.Generate(name, options);
                    await Assert.That(school.Schemes.Contains(pattern.Options.Scheme!.Value)).IsTrue();
                    await Assert.That(pattern.Drawing.Palettes.Length).IsEqualTo(1);
                    await Assert.That(pattern.Svg).IsEqualTo(PatternGenerator.Generate(name, pattern.Options).Svg);
                    var root = XElement.Parse(pattern.Svg);
                    var ns = root.Name.Namespace;
                    await Assert.That(root.Elements(ns + "path").Count()).IsEqualTo(1);
                    await Assert.That(root.Descendants(ns + "clipPath").Elements(ns + "path")
                        .All(p => p.Attribute("d")!.Value == "M-12 -12h24v24h-24z")).IsTrue();
                    await Assert.That(pattern.Explain()).Contains("--scheme " + pattern.Options.Scheme.ToString()!.ToLowerInvariant());
                }
            }
        }
        await Assert.That(PatternGenerator.Generate("Лада").Options.Scheme).IsNull();
    }

    [Test]
    public async Task RepeatHasTheRequestedNumberOfMotifsAndCells()
    {
        foreach (var arrangement in Enum.GetValues<PatternArrangement>())
        {
            for (var variety = 1; variety <= 4; variety++)
            {
                var options = new PatternOptions { School = "petrykivka", Grid = 4, Variety = variety, Arrangement = arrangement };
                var root = XElement.Parse(PatternGenerator.Generate("Ruta", options).Svg);
                var ns = root.Name.Namespace;
                await Assert.That(root.Descendants(ns + "g").Count()).IsEqualTo(variety);
                await Assert.That(root.Elements(ns + "use").Count()).IsEqualTo(arrangement == PatternArrangement.Brick ? 18 : 16);
            }
        }
    }

    [Test]
    public async Task MixedSchemesKeepTheLeadAndUseAllThreePens()
    {
        var mix = new PatternOptions { Schools = ["petrykivka", "volyn", "kosiv"], Shape = PatternShape.Cover };
        var lead = PatternGenerator.Generate("Лада", new() { School = "petrykivka", Shape = PatternShape.Cover });
        await Assert.That(PatternGenerator.Generate("Лада", mix).Options.Scheme).IsEqualTo(lead.Options.Scheme);
        foreach (var scheme in Enum.GetValues<PatternScheme>())
        {
            foreach (var grid in Grids)
            {
                if (scheme == PatternScheme.Repeat && grid == 1) continue;
                var options = mix with { Scheme = scheme, Grid = grid, Variety = 3, Color = "#126a92" };
                var pattern = PatternGenerator.Generate("Лада", options);
                var swapped = PatternGenerator.Generate("Лада", options with { Schools = ["petrykivka", "kosiv", "volyn"] });
                await Assert.That(swapped.Svg).IsEqualTo(pattern.Svg);
                await Assert.That(pattern.Accessibility.Passes).IsTrue();
                var root = XElement.Parse(pattern.Svg);
                var stamps = root.Descendants(root.Name.Namespace + "g").Where(g => g.Attribute("data-trim") is null);
                await Assert.That(stamps.Count()).IsEqualTo(3).Because($"{scheme} at grid {grid}");
                foreach (var credit in pattern.Drawing.Notes)
                {
                    await Assert.That(credit.English.EndsWith(" — ", StringComparison.Ordinal)).IsFalse();
                    await Assert.That(credit.Ukrainian.EndsWith(" — ", StringComparison.Ordinal)).IsFalse();
                }
            }
        }
    }

    [Test]
    public async Task RejectsIncompatibleStructures()
    {
        PatternOptions[] invalid =
        [
            new() { Grid = 5 }, new() { Grid = 0 }, new() { Variety = 0 }, new() { Variety = 5 },
            new() { Scheme = (PatternScheme)22 }, new() { Arrangement = (PatternArrangement)12 },
            new() { Grid = 1, Arrangement = PatternArrangement.Brick },
            new() { Grid = 3, Arrangement = PatternArrangement.Checkerboard },
            new() { Scheme = PatternScheme.Axis, Arrangement = PatternArrangement.Straight },
            new() { Shape = PatternShape.Card, Scheme = PatternScheme.Radial },
            new() { Shape = PatternShape.Strip, Scheme = PatternScheme.Medallion },
            new() { Schools = ["volyn", "kots"], Grid = 1 },
            new() { Schools = ["volyn", "kots", "kosiv"], Variety = 2 },
        ];
        foreach (var options in invalid)
            await Assert.That(() => PatternGenerator.Generate("Київ", options)).Throws<ArgumentException>();
    }

    [Test]
    public async Task TwoByTwoTilingJoinsWholeCellsAndReunitesTheSameBrickHalves()
    {
        foreach (var grid in Grids)
        {
            foreach (var arrangement in Enum.GetValues<PatternArrangement>())
            {
                if (grid % 2 != 0 && arrangement != PatternArrangement.Straight) continue;
                foreach (var shape in Enum.GetValues<PatternShape>())
                {
                    var options = new PatternOptions { School = "krolevets", Grid = grid, Arrangement = arrangement, Shape = shape };
                    var root = XElement.Parse(PatternGenerator.Generate("Ruta", options).Svg);
                    var dimensions = root.Attribute("viewBox")!.Value.Split(' ');
                    var width = int.Parse(dimensions[2], CultureInfo.InvariantCulture);
                    var height = int.Parse(dimensions[3], CultureInfo.InvariantCulture);
                    var step = height / (double)grid;
                    var field = new Dictionary<(double X, double Y), (string Body, string Transform)>();
                    var uses = root.Elements(root.Name.Namespace + "use").ToArray();
                    for (var x = 0; x <= width; x += width)
                    {
                        for (var y = 0; y <= height; y += height)
                        {
                            foreach (var use in uses)
                            {
                                var transform = use.Attribute("transform")!.Value.Split(')', 2);
                                var position = transform[0]["translate(".Length..].Split(' ');
                                var cell = (x + double.Parse(position[0], CultureInfo.InvariantCulture),
                                    y + double.Parse(position[1], CultureInfo.InvariantCulture));
                                var stamp = (use.Attribute("href")!.Value, transform[1]);
                                if (!field.TryAdd(cell, stamp)) await Assert.That(stamp).IsEqualTo(field[cell]);
                            }
                        }
                    }

                    // Test the entire supercell against a fresh infinite lattice,
                    // including the joins at width and height. Count the left edge only.
                    var expected = new HashSet<(double, double)>();
                    for (var j = 0; j < grid * 2; j++)
                    {
                        var offset = arrangement == PatternArrangement.Brick && j % 2 == 1 ? 0 : 0.5;
                        for (var i = 0; i < width * 2 / step; i++) expected.Add(((i + offset) * step, (j + 0.5) * step));
                    }
                    await Assert.That(expected.SetEquals(field.Keys.Where(point => point.X < 2 * width))).IsTrue();
                    if (arrangement == PatternArrangement.Brick)
                        await Assert.That(4 * uses.Length - field.Count).IsEqualTo(grid);
                }
            }
        }
    }

    [Test]
    [Arguments(PatternStyle.Abstract, 0)]
    [Arguments(PatternStyle.Natural, 0)]
    [Arguments(PatternStyle.Abstract, 1)]
    [Arguments(PatternStyle.Natural, 1)]
    public async Task TwoByTwoBandsHaveMatchingInkAtBothJoins(PatternStyle style, double roundness)
    {
        const int N = Contacts.Mask.N;
        foreach (var key in new[] { "boiko", "malynivka", "kryvulka", "volyn" })
        {
            foreach (var grid in Grids)
            {
                var pattern = PatternGenerator.Generate("Лада", new()
                {
                    School = key,
                    Shape = PatternShape.Cover,
                    Scheme = PatternScheme.Bands,
                    Style = style,
                    Roundness = roundness,
                    Grid = grid,
                });
                var root = XElement.Parse(pattern.Svg);
                var ns = root.Name.Namespace;
                var trim = root.Descendants(ns + "g").Single(g => g.Attribute("data-trim") is not null);
                var inks = pattern.Drawing.Palettes.Single().Colors;
                var stamp = pattern.Svg.Split($"id=\"{trim.Attribute("id")!.Value}\">", StringSplitOptions.None)[1];
                var body = stamp[..stamp.IndexOf("</g>", StringComparison.Ordinal)];
                for (var i = 0; i < inks.Length; i++)
                    body = body.Replace(inks[i], "@" + (char)('0' + i), StringComparison.Ordinal);

                // Only the rails, waves or chevrons may reach a join.
                foreach (var use in root.Elements(ns + "use").Where(u => u.Attribute("href")!.Value != "#" + trim.Attribute("id")!.Value))
                {
                    var transform = use.Attribute("transform")!.Value;
                    var xy = transform["translate(".Length..].Split(')', 2);
                    var scale = xy[1].Length == 0 ? 1 : Math.Abs(double.Parse(xy[1].Split('(')[1].Split(' ', ')')[0], CultureInfo.InvariantCulture));
                    foreach (var n in xy[0].Split(' '))
                    {
                        var center = double.Parse(n, CultureInfo.InvariantCulture);
                        await Assert.That(Math.Min(center, 72 - center)).IsGreaterThan(12 * scale);
                    }
                }
                var mask = Contacts.Rasterize(body);
                for (var i = 0; i < N * 2; i++)
                {
                    if (mask[N - 1, i % N] != mask[0, i % N] || mask[i % N, N - 1] != mask[i % N, 0])
                        throw new InvalidOperationException($"Broken band at pixel {i} for {key} grid {grid}.");
                }
            }
        }
    }

    [Test]
    public async Task AllSchoolsAndThemesPassAcrossTheDesignerRange()
    {
        var count = 0;
        foreach (var school in Schools.All)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                foreach (var scheme in Enum.GetValues<PatternScheme>())
                {
                    foreach (var theme in Enum.GetValues<PatternTheme>())
                    {
                        var grid = Grids[(count + (int)scheme) % Grids.Length];
                        var options = new PatternOptions
                        {
                            School = school.Key,
                            Shape = PatternShape.Cover,
                            Style = style,
                            Theme = theme,
                            Scheme = scheme,
                            Grid = grid,
                            Variety = count % 4 + 1,
                            Figure = (PatternFigure)(count / 4 % 4),
                            Arrangement = scheme == PatternScheme.Repeat && grid % 2 == 0 ? (PatternArrangement)(count % 4) : null,
                            Calm = count % 3 / 2d,
                            Roundness = count % 2,
                        };
                        var pattern = PatternGenerator.Generate("Олена", options);
                        if (!pattern.Accessibility.Passes || pattern.Accessibility.Results.Count != 5)
                            throw new InvalidOperationException($"Failed five-view colour check for {options}");
                        if (grid >= 6)
                            await Assert.That(pattern.Drawing.Palettes.Single().Colors.Distinct().Count()).IsLessThanOrEqualTo(3);
                        count++;
                    }
                }
            }
        }
        await Assert.That(count).IsEqualTo(Schools.All.Count * 2 * 5 * Enum.GetValues<PatternTheme>().Length);
    }
}
