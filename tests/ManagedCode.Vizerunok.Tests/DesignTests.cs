using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class DesignTests
{
    [Test]
    public async Task SchoolTilesFillFourEqualSides() =>
        await Assert.That(Schools.All.Count % 4).IsEqualTo(0);

    [Test]
    public async Task RendezvousIsUniformAndRemovalOnlyReroutesTheWinners()
    {
        var schools = Schools.All;
        const int ExpectedPerSchool = 500;
        var counts = schools.ToDictionary(s => s.Key, _ => 0, StringComparer.Ordinal);
        var remaining = schools.Skip(1).Reverse().ToArray();
        for (var i = 0; i < ExpectedPerSchool * schools.Count; i++)
        {
            var name = FormattableString.Invariant($"пакет-{i}");
            var winner = Schools.For(name);
            counts[winner.Key]++;
            if (winner != schools[0] && Schools.Choose(name, remaining) != winner)
                throw new InvalidOperationException($"Removing {schools[0].Key} moved {name} from {winner.Key}.");
        }
        foreach (var count in counts.Values)
        {
            await Assert.That(count).IsBetween(400, 600);
        }
    }

    [Test]
    [Arguments("  КИЇВ  ", "киі\u0308в")]
    [Arguments("Йосип", "и\u0306ОСИП")]
    [Arguments("Café", "CAFE\u0301")]
    [Arguments("Å", "A\u030a")]
    [Arguments("가", "\u1100\u1161")]
    [Arguments("Ṩ", "S\u0307\u0323")]
    public async Task CanonicalEquivalentsGiveOneKey(string left, string right)
    {
        await Assert.That(NameKey.Normalize(left)).IsEqualTo(NameKey.Normalize(right));
        foreach (var style in Enum.GetValues<PatternStyle>())
        {
            var options = new PatternOptions { Shape = PatternShape.Cover, Style = style };
            await Assert.That(PatternGenerator.Generate(left, options).Svg).IsEqualTo(PatternGenerator.Generate(right, options).Svg);
        }
    }

    [Test]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(-0.1)]
    [Arguments(1.01)]
    public async Task ControlsRejectValuesOutsideUnitInterval(double value)
    {
        await Assert.That(() => PatternGenerator.Generate("A", new() { Roundness = value })).Throws<ArgumentOutOfRangeException>();
        await Assert.That(() => PatternGenerator.Generate("A", new() { Calm = value })).Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task StyleColorAndSizeDoNotRedrawLots()
    {
        foreach (var calm in new[] { 0, 0.49, 0.5, 1 })
        {
            var standard = PatternGenerator.Generate("Мальва", new() { Calm = calm });
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                foreach (var shape in Enum.GetValues<PatternShape>())
                {
                    var p = PatternGenerator.Generate("Мальва", new()
                    {
                        Shape = shape,
                        Theme = PatternTheme.KupalaNight,
                        Roundness = 0.67,
                        Calm = calm,
                        Style = style,
                        Color = "#002244",
                    });
                    await Assert.That(p.School).IsEqualTo(standard.School);
                    await Assert.That(p.Drawing.Design).IsEqualTo(standard.Drawing.Design);
                }
            }
        }
        foreach (var s in Schools.All)
        {
            var plan = Design.Choose(s.Key, "сонце", true);
            await Assert.That(Motifs.Schools[s.Key].Calm.Contains(plan.Main)).IsTrue();
            await Assert.That(Motifs.Schools[s.Key].Calm.Contains(plan.Side)).IsTrue();
        }
    }

    private static readonly System.Buffers.SearchValues<char> Curves = System.Buffers.SearchValues.Create("AaCcQqSsTt");

    [Test]
    public async Task GeometricMotifsHaveStraightEdgesAtZeroAndContinuousRounding()
    {
        string[] schools = ["krolevets", "hutsul", "podillia", "volyn", "polissia", "boiko", "kylym", "chernihiv", "lizhnyk", "sorokoklyn"];
        foreach (var key in schools)
        {
            for (var i = 0; i < Motifs.Schools[key].Draw.Length; i++)
            {
                var sharp = XElement.Parse($"<g>{Abstract.Tile(key, i, 0, 0)}</g>");
                foreach (var path in sharp.Elements("path"))
                {
                    var d = path.Attribute("d")!.Value;
                    await Assert.That(d.AsSpan().IndexOfAny(Curves)).IsEqualTo(-1);
                }
                var middle = Abstract.Tile(key, i, 0.5, 0);
                await Assert.That(middle).Contains("Q");
                await Assert.That(Abstract.Tile(key, i, 0.51, 0)).IsNotEqualTo(middle);
            }
        }
    }

    [Test]
    public async Task LatticeCornersAreReflectionsAndCannotBeRotationOnly()
    {
        var sharpSchools = new HashSet<string>(StringComparer.Ordinal);
        var calmSchools = new HashSet<string>(StringComparer.Ordinal);
        foreach (var s in Schools.All)
        {
            foreach (var calm in new[] { 0, 0.6 })
            {
                for (var i = 0; i < 80; i++)
                {
                    var name = FormattableString.Invariant($"sample-{i}");
                    var plan = Design.Choose(s.Key, name, calm >= 0.5);
                    if (plan.Layout != 0 && !(plan.Layout == 4 && Motifs.Schools[s.Key].Woven)) continue;
                    var svg = PatternGenerator.Generate(name, new PatternOptions { School = s.Key, Shape = PatternShape.Cover, Calm = calm }).Svg;
                    var uses = XElement.Parse(svg).Elements().Where(e => e.Name.LocalName == "use").ToArray();
                    if (uses.Length != 9) continue;
                    // The four visible quarter crops come from the same drawing.
                    // Reflecting both right corners rules out a chiral four-arm join.
                    var corners = new[] { uses[0], uses[2], uses[6], uses[8] };
                    await Assert.That(corners.Select(x => x.Attribute("href")!.Value).Distinct().Count()).IsEqualTo(1);
                    var transforms = corners.Select(x => x.Attribute("transform")!.Value).ToArray();
                    await Assert.That(transforms.SequenceEqual(new[]
                    {
                        "translate(0 0) scale(1.5)", "translate(0 72) scale(1.5)",
                        "translate(72 0) scale(-1.5 1.5)", "translate(72 72) scale(-1.5 1.5)",
                    })).IsTrue();
                    (calm < 0.5 ? sharpSchools : calmSchools).Add(s.Key);
                    break;
                }
            }
        }
        await Assert.That(sharpSchools.SetEquals(Schools.All.Select(s => s.Key).Where(k => k != "vytynanka" && !Motifs.Schools[k].Whole))).IsTrue();
        // A calm lattice needs a safe corner and a second motif that can be split along the edges.
        await Assert.That(calmSchools.SetEquals(["hutsul", "trypillia", "podillia", "polissia",
            "chernihiv", "kylym", "lizhnyk", "horodok"])).IsTrue();
    }

    [Test]
    public async Task InlineIdsAreUniqueAndClipsStayLocal()
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var school in Schools.All)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                var svg = PatternGenerator.Generate("Світ", new() { Shape = PatternShape.Cover, School = school.Key, Style = style }).Svg;
                var root = XElement.Parse(svg);
                var local = root.Descendants().Attributes("id").Select(a => a.Value).ToArray();
                await Assert.That(local.All(ids.Add)).IsTrue();
                await Assert.That(root.Descendants(root.Name)).IsEmpty();
                foreach (var use in root.Descendants().Attributes("href"))
                {
                    await Assert.That(local.Contains(use.Value[1..], StringComparer.Ordinal)).IsTrue();
                }
                if (Motifs.Schools[school.Key].Woven)
                {
                    await Assert.That(svg).DoesNotContain("h12v12h-12z");
                }
            }
        }
    }

    [Test]
    public async Task BadgeSizesCyrillicAndKeepsBothTextsReadable()
    {
        static int Width(string text) => (int)XElement.Parse(PatternGenerator.GenerateBadge(text)).Attribute("width")!;
        await Assert.That(Width("ЩЩЩ")).IsGreaterThan(Width("ІІІ"));
        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            var root = XElement.Parse(PatternGenerator.GenerateBadge("Візерунок", "Київ", new() { Theme = theme }));
            var ns = root.Name.Namespace;
            await Assert.That(root.Attribute("role")?.Value).IsEqualTo("img");
            await Assert.That(root.Element(ns + "title")?.Value).IsEqualTo("Візерунок · Київ");
            var text = root.Descendants(ns + "text").ToArray();
            var grounds = new[] { root.Element(ns + "rect")!, root.Element(ns + "path")! };
            for (var i = 0; i < grounds.Length; i++)
            {
                var ink = new Swatch(text[i].Attribute("fill")!.Value);
                var ground = new Swatch(grounds[i].Attribute("fill")!.Value);
                await Assert.That(ink.Views[0].Contrast(ground.Views[0])).IsGreaterThanOrEqualTo(4.5);
            }
        }
    }

    [Test]
    public async Task BrandGridAndNeutralExtremesStayReadable()
    {
        string[] colors = ["#ffffff", "#000000", "#777777", "#808080", "#ff0000", "#ff8000", "#ffff00", "#80ff00",
            "#00ff00", "#00ff80", "#00ffff", "#0080ff", "#0000ff", "#8000ff", "#ff00ff", "#ff0080"];
        foreach (var hex in colors)
        {
            foreach (var school in Schools.All)
            {
                foreach (var style in Enum.GetValues<PatternStyle>())
                {
                    var p = PatternGenerator.Generate("Мавка", new() { Color = hex, School = school.Key, Shape = PatternShape.Card, Style = style });
                    await Assert.That(p.Accessibility.Passes).IsTrue().Because($"{school.Key}, {style}, {hex}");
                    await Assert.That(p.Accessibility.Results.Count).IsEqualTo(5);
                }
            }
        }
    }

    [Test]
    public async Task ReportUsesVisibleContactsOnlyAndMeasuresActualBlackAndWhite()
    {
        var mask = Contacts.Measure("""
            <path fill="@1" d="M-9 -9h18v18h-18z"/><path fill="@2" d="M-4 -4h8v8h-8z"/><path fill="@3" d="M-5 -5h10v10h-10z"/>
            """);
        await Assert.That(mask.Pairs).IsEqualTo(Contacts.Bit(0, 1) | Contacts.Bit(1, 3));
        await Assert.That(mask.Area[2]).IsEqualTo(0);
        var mono = PatternGenerator.Generate("A", new() { School = "krolevets", Theme = PatternTheme.Mono });
        await Assert.That(mono.Accessibility.Results[0].ShapeContrast).IsEqualTo(21);
        await Assert.That(mono.Accessibility.Results[0].ColorDifference).IsGreaterThan(0.999);
        await Assert.That(mono.Drawing.Palettes.SelectMany(p => p.Colors).All(c => c is "#000000" or "#ffffff")).IsTrue();
    }
}
