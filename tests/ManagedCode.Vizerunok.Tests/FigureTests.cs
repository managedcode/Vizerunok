using System.Xml.Linq;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class FigureTests
{
    // One entry per drawing in catalogue order. A dash denotes an unclassified plant or bird.
    private static readonly Dictionary<string, string> Figures = new(StringComparer.Ordinal)
    {
        ["petrykivka"] = "RR-RR",
        ["krolevets"] = "---R-",
        ["kosiv"] = "R-R--",
        ["hutsul"] = "S-S--",
        ["trypillia"] = "RRRR-",
        ["podillia"] = "-S---",
        ["ornek"] = "-R--R",
        ["boiko"] = "S---S",
        ["yavoriv"] = "RR---",
        ["volyn"] = "R-RS-",
        ["borshchiv"] = "-S---",
        ["opishnia"] = "RRR-R",
        ["polissia"] = "SS--S",
        ["vytynanka"] = "--R--",
        ["chernihiv"] = "RS---",
        ["poltava"] = "-----",
        ["bubnivka"] = "R-R-R",
        ["kylym"] = "-----",
        ["lemko"] = "RRS--",
        ["horodok"] = "RRS--",
        ["lizhnyk"] = "SS-ST",
        ["ikanycha"] = "-T---",
        ["kryvulka"] = "STTRS",
        ["rizba"] = "RSSRT",
        ["mosiazh"] = "RRR-S",
        ["plakhta"] = "RSTSS",
        ["kots"] = "SSSSS",
        ["bereg"] = "SSSS-",
        ["vybiika"] = "RR-S-",
        ["askania"] = "-R---",
        ["azov-greek"] = "S---R",
        ["chersonesos"] = "R----",
        ["hirsivka"] = "S-SS-",
        ["holovanivsk"] = "-R--S",
        ["hutsul-pysanka"] = "RS-S-",
        ["kashtan"] = "--TSR",
        ["kozatska"] = "--SS-",
        ["kucha"] = "------",
        ["malynivka"] = "SS-S-",
        ["melitopol"] = "-R---",
        ["mykolaiv"] = "S-----",
        ["narodychi"] = "-SR-S",
        ["nova-kakhovka"] = "---TT",
        ["odesa-kylym"] = "-R----",
        ["pereiaslav"] = "-S----",
        ["pivoniia"] = "R-R-R",
        ["putyla"] = "-RSSSS",
        ["rudivka"] = "-----",
        ["samchykivka"] = "S----",
        ["smotrych"] = "R--TRR",
        ["soledar"] = "R--RR",
        ["subotiv"] = "-----",
        ["volnovakha"] = "S-S--",
        ["zastavna"] = "RSSS-R",
        ["zhubrovychi"] = "RS---",
        ["zolotonosha"] = "-RS-S",
    };

    [Test]
    public async Task CatalogueOrderMatchesTheFigureIndex() =>
        await Assert.That(Schools.All.Select(s => s.Key).Where(Figures.ContainsKey).SequenceEqual(Figures.Keys)).IsTrue();

    [Test]
    public async Task CompleteMotifsHaveMatchingNotesAndPassEveryTheme()
    {
        foreach (var school in Schools.All.Where(s => s.Art.Whole))
        {
            var key = school.Key;
            var count = school.Art.Draw.Length;
            await Assert.That(count).IsGreaterThanOrEqualTo(5);
            // A folder may also name motifs of the tradition that it does not draw.
            await Assert.That(school.Motifs.Select(m => m.Name).OfType<LocalizedText>().All(school.MotifNames.Contains)).IsTrue();
            await Assert.That(school.Sources.Distinct().Count()).IsGreaterThanOrEqualTo(school.Evidence.RecordedLater ? 1 : 2);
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
                            var expected = school.Art.Draw[index].Label;
                            await Assert.That(tile.Drawing.Notes.Single()).IsEqualTo(expected);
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
        var eligible = Schools.All.Where(s => Figures.TryGetValue(s.Key, out var codes)
            ? codes.Count(c => c == code) >= 2 : s.Motifs.Count(m => m.Figure == figure) >= 2).ToArray();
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
            var alphabet = Schools.Get(key).Art;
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
    public async Task CalmCardsShowThreeDifferentMotifsWhenAvailableWithoutQuarterCrops()
    {
        foreach (var school in Schools.All)
        {
            var key = school.Key;
            var alphabet = Schools.Get(key).Art;
            foreach (var name in new[] { "Ія", "Bo", "Лада", "Alexandra", "Максиміліан" })
            {
                var options = new PatternOptions { School = key, Shape = PatternShape.Card, Calm = 0.6, Roundness = 1 };
                var card = PatternGenerator.Generate(name, options);
                var drawn = ReadMotifs(card);
                await Assert.That(drawn.Distinct().Count()).IsEqualTo(Math.Min(3, alphabet.Calm.Length)).Because($"{key} card for {name}");
                await Assert.That(drawn.All(alphabet.Calm.Contains)).IsTrue();
                ReadMotifs(PatternGenerator.Generate(name, options with { Shape = PatternShape.Cover }));
            }
        }
    }

    // Match indexed motif paths independently of colour, border strokes and story labels.
    private static int[] ReadMotifs(Pattern pattern)
    {
        var key = pattern.School.Key;
        var alphabet = Schools.Get(key).Art;
        var options = pattern.Options;
        var root = XElement.Parse(pattern.Svg);
        var ns = root.Name.Namespace;
        static string Paths(XElement group) => string.Join('|', group.Elements().Attributes("d").Select(a => a.Value));
        var paths = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var i = 0; i < alphabet.Draw.Length; i++)
        {
            var calm = options.Grid == 4 ? Math.Max(0.55, options.Calm) : options.Calm;
            var body = Abstract.Tile(key, i, options.EffectiveRoundness, calm);
            if (key == "plakhta" && options.Scheme.HasValue)
            {
                var canvas = new Canvas(options.EffectiveRoundness);
                alphabet.Draw[i].Render(canvas, calm, false, alphabet.Pen, "even");
                body = canvas.Body();
            }
            paths.TryAdd(Paths(XElement.Parse($"<g>{body}</g>")), i);
        }
        foreach (var clip in root.Descendants(ns + "clipPath"))
            if (Paths(clip) != "M-12 -12h24v24h-24z") throw new InvalidOperationException($"Unexpected crop in {key}.");
        if (alphabet.Layout.Band == "chevrons" && options.Shape == PatternShape.Cover)
        {
            // The continuous chevrons are all triangular and have no separate stamps.
            if (root.Descendants(ns + "path").Count() < 3 || Figures[key].Any(c => c != 'T'))
                throw new InvalidOperationException("Missing Boiko zigzag bands.");
            return [pattern.Drawing.Design.Main];
        }
        return [.. root.Descendants(ns + "g").Where(g => g.Attribute("data-trim") is null).Select(g => paths[Paths(g)])];
    }

    [Test]
    [Arguments("rudivka")]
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
