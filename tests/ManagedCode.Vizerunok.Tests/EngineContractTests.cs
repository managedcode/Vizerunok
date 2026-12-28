using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ManagedCode.Vizerunok.Tests;

public sealed partial class EngineContractTests
{
    private const string Name = "Ірина";

    public static IEnumerable<PatternOptions> Cases() =>
        from school in Schools.All
        from shape in Enum.GetValues<PatternShape>()
        from theme in Enum.GetValues<PatternTheme>()
        from style in Enum.GetValues<PatternStyle>()
        select new PatternOptions
        {
            School = school.Key,
            Shape = shape,
            Theme = theme,
            Style = style,
            Roundness = style == PatternStyle.Natural ? 0.5 : 0,
            Calm = style == PatternStyle.Natural ? 0.6 : 0,
        };

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task SameInputIsStableAndIgnoresCaseAndOuterSpaces(PatternOptions options)
    {
        var original = PatternGenerator.Generate(Name, options);
        var repeat = PatternGenerator.Generate(Name, options);
        await Assert.That(original.School.Key).IsEqualTo(options.School);
        await Assert.That(repeat.Svg).IsEqualTo(original.Svg);
        await Assert.That(repeat.Explain()).IsEqualTo(original.Explain());
        await Assert.That(repeat.Accessibility.Results.SequenceEqual(original.Accessibility.Results)).IsTrue();
        await Assert.That(PatternGenerator.Generate("  іРиНа  ", options).Svg).IsEqualTo(original.Svg);
    }

    [Test]
    public async Task AutomaticSchoolSelectionAlsoIgnoresCaseAndOuterSpaces()
    {
        var original = PatternGenerator.Generate(Name);
        var variant = PatternGenerator.Generate("  іРиНа  ");
        await Assert.That(variant.School.Key).IsEqualTo(original.School.Key);
        await Assert.That(variant.Svg).IsEqualTo(original.Svg);
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task SvgIsSelfContainedAndHasTheRequestedViewBox(PatternOptions options)
    {
        var root = await ReadSafeSvgAsync(PatternGenerator.Generate(Name, options).Svg);
        var expected = options.Shape switch
        {
            PatternShape.Tile => "0 0 24 24",
            PatternShape.Card => "0 0 72 24",
            PatternShape.Cover => "0 0 72 72",
            PatternShape.Strip => "0 0 432 24",
            _ => throw new ArgumentOutOfRangeException(nameof(options)),
        };
        await Assert.That((string?)root.Attribute("viewBox")).IsEqualTo(expected);
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task BadgeEscapesLabelAndValue(PatternOptions options)
    {
        const string label = """A & <script>bad()</script> "B"!""";
        const string value = """<image href='https://example.org/'/> & "C"!""";
        var root = await ReadSafeSvgAsync(PatternGenerator.GenerateBadge(label, value, options));
        await Assert.That(root.Value).Contains(label);
        await Assert.That(root.Value).Contains(value);
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task PalettePassesForEveryVision(PatternOptions options)
    {
        var report = PatternGenerator.Generate(Name, options).Accessibility;
        await Assert.That(report.Passes).IsTrue();
        await Assert.That(report.Results.Count).IsEqualTo(Enum.GetValues<ColorVision>().Length);
        foreach (var vision in Enum.GetValues<ColorVision>())
        {
            var result = report.Results.Single(r => r.Vision == vision);
            await Assert.That(result.Passes).IsTrue();
            await Assert.That(result.ShapeContrast).IsGreaterThanOrEqualTo(AccessibilityReport.MinimumShapeContrast);
            await Assert.That(result.ColorDifference).IsGreaterThanOrEqualTo(AccessibilityReport.MinimumColorDifference);
        }
    }

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task EnglishStoryCitesTheSchool(PatternOptions options) =>
        await CheckStoryAsync(PatternGenerator.Generate(Name, options), PatternLanguage.English);

    [Test]
    [MethodDataSource(nameof(Cases))]
    public async Task UkrainianStoryCitesTheSchool(PatternOptions options) =>
        await CheckStoryAsync(PatternGenerator.Generate(Name, options), PatternLanguage.Ukrainian);

    private static async Task CheckStoryAsync(Pattern pattern, PatternLanguage language)
    {
        var story = pattern.Explain(language);
        await Assert.That(story.Trim()).IsNotEmpty();
        await Assert.That(story).Contains(Name);
        await Assert.That(story).Contains(pattern.School.Title.In(language));
        await Assert.That(pattern.School.Sources.Any(source =>
            source.IsAbsoluteUri && source.Scheme is "http" or "https" &&
            (story.Contains(source.OriginalString, StringComparison.Ordinal) ||
             story.Contains(source.AbsoluteUri, StringComparison.Ordinal)))).IsTrue();
    }

    private static async Task<XElement> ReadSafeSvgAsync(string svg)
    {
        await Assert.That(svg).DoesNotContain("NaN");
        await Assert.That(svg).DoesNotContain("Infinity");
        using var text = new StringReader(svg);
        using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var document = XDocument.Load(reader);
        var root = document.Root!;
        await Assert.That(root.Name).IsEqualTo(XName.Get("svg", "http://www.w3.org/2000/svg"));
        await Assert.That(document.DescendantNodes().OfType<XProcessingInstruction>()).IsEmpty();
        foreach (var element in root.DescendantsAndSelf())
        {
            await Assert.That(element.Name.LocalName.ToLowerInvariant()).IsNotEqualTo("script");
            if (element.Name.LocalName == "style")
            {
                await Assert.That(ExternalCss().IsMatch(element.Value)).IsFalse();
            }

            foreach (var attribute in element.Attributes())
            {
                var key = attribute.Name.LocalName.ToLowerInvariant();
                await Assert.That(key).DoesNotStartWith("on");
                if (key is "href" or "src" or "base")
                {
                    await Assert.That(attribute.Value).StartsWith("#");
                }

                await Assert.That(ExternalCss().IsMatch(attribute.Value)).IsFalse();
            }
        }

        return root;
    }

    [GeneratedRegex("""@import|url\s*\(\s*["']?[^#\s"']""", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ExternalCss();
}
