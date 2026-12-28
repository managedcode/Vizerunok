using System.Xml.Linq;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class FigureTests
{
    // One entry per drawing in catalogue order. A dash denotes an unclassified plant or bird.
    private static readonly Dictionary<string, string> Figures = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = "RR-R",
        ["krolevets"] = "--ST",
        ["kosiv"] = "R-R",
        ["hutsul"] = "SST",
        ["samchykivka"] = "R--",
        ["trypillia"] = "RRRR",
        ["podillia"] = "STT",
        ["ornek"] = "-R-",
        ["boiko"] = "TTTT",
        ["yavoriv"] = "RR-",
        ["volyn"] = "TTST",
        ["sorokoklyn"] = "TTTT",
        ["borshchiv"] = "RRS",
        ["opishnia"] = "RRRR",
        ["polissia"] = "SSSS",
        ["vytynanka"] = "--R",
        ["chernihiv"] = "STT",
        ["ruzha"] = "TTR",
        ["poltava"] = "--T",
        ["bubnivka"] = "R-R",
        ["kylym"] = "SSS",
        ["lemko"] = "RRR",
        ["horodok"] = "RRRT",
        ["lizhnyk"] = "SSST",
        ["tavriia"] = "STRT-S",
        ["ikanycha"] = "RRSTTS",
        ["kryvulka"] = "RSTTRS",
        ["rizba"] = "TRRSST",
        ["mosiazh"] = "TRRSST",
        ["plakhta"] = "RSTSTR",
        ["kots"] = "RSTRTS",
        ["panianky"] = "RTT-R-",
        ["bereg"] = "TRSSTR",
        ["gagauz"] = "T-RSRS",
        ["vybiika"] = "RRSS-R",
        ["kobolchyn"] = "RSTRST",
    };

    [Test]
    public async Task CatalogueOrderMatchesTheFigureIndex() =>
        await Assert.That(Schools.All.Select(s => s.Key).SequenceEqual(Figures.Keys)).IsTrue();

    [Test]
    public async Task CompleteMotifsHaveMatchingNotesAndPassEveryTheme()
    {
        foreach (var school in Schools.All.Where(s => Motifs.Schools[s.Key].Whole))
        {
            var key = school.Key;
            var count = Motifs.Schools[key].Draw.Length;
            await Assert.That(count).IsGreaterThanOrEqualTo(5);
            await Assert.That(school.MotifNames.Count).IsEqualTo(count);
            await Assert.That(school.Sources.Distinct().Count()).IsGreaterThanOrEqualTo(2);
            foreach (var calm in new[] { 0, 1 })
            {
                var samples = Enumerable.Range(0, 160).Select(i => FormattableString.Invariant($"sample-{i}"))
                    .DistinctBy(n => Design.Choose(key, n, calm == 1).Main).ToArray();
                await Assert.That(samples.Length).IsEqualTo(count);
                foreach (var name in samples)
                {
                    foreach (var style in Enum.GetValues<PatternStyle>())
                    {
                        foreach (var theme in Enum.GetValues<PatternTheme>())
                        {
                            var tile = PatternGenerator.Generate(name, new()
                            {
                                School = key,
                                Style = style,
                                Theme = theme,
                                Calm = calm,
                                Roundness = calm,
                            });
                            var index = tile.Drawing.Design.Main;
                            await Assert.That(tile.Drawing.Notes.Single()).IsEqualTo(Schools.Motifs[key][index]);
                            await Assert.That(tile.Accessibility.Passes).IsTrue().Because($"{key}, {index}, {style}, {theme}, {calm}");
                        }
                    }
                }
            }
        }
    }

    [Test]
    [Arguments(PatternFigure.Round, 'R', 1)]
    [Arguments(PatternFigure.Square, 'S', 0)]
    [Arguments(PatternFigure.Triangular, 'T', 0)]
    public async Task FiguresRestrictSchoolsAndEveryDrawnMotif(PatternFigure figure, char code, double rounding)
    {
        var eligible = Schools.All.Where(s => Figures[s.Key].Count(c => c == code) >= 2).ToArray();
        for (var i = 0; i < 80; i++)
        {
            var name = FormattableString.Invariant($"name-{i}");
            var options = new PatternOptions { Figure = figure, Calm = i % 2, Shape = PatternShape.Card };
            var pattern = PatternGenerator.Generate(name, options);
            await Assert.That(pattern.School).IsEqualTo(Schools.Choose(name, eligible));
            await Assert.That(pattern.Options.Roundness).IsEqualTo(rounding);
            await Assert.That(pattern.Svg).IsEqualTo(PatternGenerator.Generate(name, options with { Roundness = rounding }).Svg);
            var natural = PatternGenerator.Generate(name, options with { Style = PatternStyle.Natural });
            await Assert.That(natural.School).IsEqualTo(pattern.School);
            await Assert.That(natural.Drawing.Design.Main).IsEqualTo(pattern.Drawing.Design.Main);
        }

        foreach (var (key, codes) in Figures)
        {
            var alphabet = Motifs.Schools[key];
            await Assert.That(alphabet.Count(figure)).IsEqualTo(codes.Count(c => c == code));
            foreach (var calm in new[] { 0, 0.6 })
            {
                var options = new PatternOptions { School = key, Figure = figure, Calm = calm, Roundness = 0.3 };
                if (!codes.Contains(code))
                {
                    var card = options with { Shape = PatternShape.Card };
                    var fallback = PatternGenerator.Generate("Лада", card);
                    await Assert.That(fallback.Svg).IsEqualTo(PatternGenerator.Generate("Лада", card with { Figure = PatternFigure.Any }).Svg);
                    await Assert.That(fallback.Explain(PatternLanguage.English)).Contains("This school has none");
                    await Assert.That(fallback.Explain()).Contains("У цієї школи таких немає");
                    continue;
                }

                foreach (var shape in Enum.GetValues<PatternShape>())
                {
                    var pattern = PatternGenerator.Generate("Лада", options with { Shape = shape });
                    var drawn = ReadMotifs(pattern);
                    await Assert.That(drawn.Length).IsGreaterThan(0);
                    await Assert.That(drawn.All(m => codes[m] == code)).IsTrue().Because($"{key}, {figure}, {shape}");
                }
                var centre = PatternGenerator.Generate("Лада", options with { Style = PatternStyle.Natural });
                await Assert.That(codes[centre.Drawing.Design.Main]).IsEqualTo(code);
            }
        }
    }

    [Test]
    public async Task AnyMatchesTheUnspecifiedFigureAndAnExplicitRoundnessWins()
    {
        foreach (var school in Schools.All)
        {
            foreach (var calm in new[] { 0, 0.49, 0.5, 1 })
            {
                var options = new PatternOptions { School = school.Key, Shape = PatternShape.Cover, Calm = calm };
                var standard = PatternGenerator.Generate("Мальва", options);
                var any = PatternGenerator.Generate("Мальва", options with { Figure = PatternFigure.Any, Roundness = 0 });
                await Assert.That(any.Svg).IsEqualTo(standard.Svg);
                await Assert.That(any.Explain()).IsEqualTo(standard.Explain());
            }
        }
        var round = PatternGenerator.Generate("Рута", new() { Figure = PatternFigure.Round, Roundness = 0 });
        await Assert.That(round.Options.Roundness).IsEqualTo(0);
        await Assert.That(() => PatternGenerator.Generate("name", new() { Figure = (PatternFigure)42 })).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task CalmCardsShowThreeDifferentMotifsWhenAvailableAndOnlySafeQuarters()
    {
        foreach (var school in Schools.All)
        {
            var key = school.Key;
            var alphabet = Motifs.Schools[key];
            var layouts = new HashSet<int>();
            for (var i = 0; i < 100 && layouts.Count < 5; i++)
            {
                var name = FormattableString.Invariant($"layout-{i}");
                var plan = Design.Choose(key, name, true);
                if (!layouts.Add(plan.Layout)) continue;
                var options = new PatternOptions { School = key, Shape = PatternShape.Card, Calm = 0.6, Roundness = 1 };
                var card = PatternGenerator.Generate(name, options);
                var drawn = ReadMotifs(card);
                await Assert.That(drawn.Distinct().Count()).IsEqualTo(Math.Min(3, alphabet.Calm.Length)).Because($"{key} layout {plan.Layout}");
                await Assert.That(drawn.All(alphabet.Calm.Contains)).IsTrue();
                ReadMotifs(PatternGenerator.Generate(name, options with { Shape = PatternShape.Cover }));
            }
            await Assert.That(layouts.Count).IsEqualTo(5);
        }
    }

    // Match actual SVG paths, including random patchwork tiles, independently of colour and story labels.
    private static int[] ReadMotifs(Pattern pattern)
    {
        var key = pattern.School.Key;
        var alphabet = Motifs.Schools[key];
        var options = pattern.Options;
        var root = XElement.Parse(pattern.Svg);
        var ns = root.Name.Namespace;
        static string Paths(XElement group) => string.Join('|', group.Elements().Attributes("d").Select(a => a.Value));
        var paths = Enumerable.Range(0, alphabet.Draw.Length).ToDictionary(i =>
            Paths(XElement.Parse($"<g>{Abstract.Tile(key, i, options.EffectiveRoundness, options.Calm)}</g>")), StringComparer.Ordinal);
        var groups = root.Descendants(ns + "g").ToDictionary(g => "#" + g.Attribute("id")?.Value, g => paths[Paths(g)], StringComparer.Ordinal);
        var quarters = root.Descendants(ns + "clipPath").Where(c => Paths(c).EndsWith("h12v12h-12z", StringComparison.Ordinal))
            .Select(c => $"url(#{c.Attribute("id")!.Value})").ToHashSet(StringComparer.Ordinal);
        foreach (var use in root.Elements(ns + "use"))
        {
            var index = groups[use.Attribute("href")!.Value];
            if (quarters.Contains(use.Attribute("clip-path")?.Value ?? "") && !alphabet.Quarter.Contains(index))
                throw new InvalidOperationException($"Unexpected quarter of {key} motif {index}.");
        }
        return [.. groups.Values];
    }

    [Test]
    [Arguments("sorokoklyn")]
    [Arguments("polissia")]
    [Arguments("lizhnyk")]
    [Arguments("opishnia")]
    public async Task NewMotifsPassEveryThemeAndVision(string school)
    {
        var name = Enumerable.Range(0, 128).Select(i => FormattableString.Invariant($"test-{i}"))
            .First(n => Design.Choose(school, n, true).Main == 3);
        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            foreach (var roundness in new[] { 0, 0.5, 1 })
            {
                var options = new PatternOptions { School = school, Theme = theme, Calm = 0.6, Roundness = roundness };
                var tile = PatternGenerator.Generate(name, options);
                await Assert.That(tile.Drawing.Design.Main).IsEqualTo(3);
                await Assert.That(tile.Drawing.Notes.Count).IsGreaterThan(0);
                await Assert.That(tile.Accessibility.Results.Count).IsEqualTo(5);
                foreach (var view in tile.Accessibility.Results)
                {
                    await Assert.That(view.Passes).IsTrue().Because($"{school}, {theme}, {view.Vision}");
                    await Assert.That(view.ShapeContrast).IsGreaterThanOrEqualTo(AccessibilityReport.MinimumShapeContrast);
                    await Assert.That(view.ColorDifference).IsGreaterThanOrEqualTo(AccessibilityReport.MinimumColorDifference);
                }
            }
        }
    }
}
