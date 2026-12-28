namespace ManagedCode.Vizerunok.Tests;

public sealed class PatternPackTests
{
    [Test]
    public async Task SelectionUsesOnlyTheIndexAndConcurrentDrawsShareOneSetOfPictures()
    {
        // Use a fresh catalogue because the rest of the suite draws from Schools.All in parallel.
        var catalogue = PatternReader.Embedded();
        const string Name = "Olena";
        var normalized = NameKey.Normalize(Name);
        var candidates = Schools.Candidates(catalogue, PatternFigure.Round);
        var chosen = Schools.Choose(normalized, candidates);
        var options = new PatternOptions { School = chosen.Key, Figure = PatternFigure.Round };
        await Assert.That(catalogue.Any(s => s.Art.Drawings.IsValueCreated)).IsFalse();

        var results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() =>
        {
            var picture = PatternGenerator.Draw(Name, normalized, [chosen], options, grouped: false);
            return (picture.Svg, chosen.Art.Draw);
        })));

        foreach (var result in results)
        {
            await Assert.That(result.Svg).IsEqualTo(results[0].Svg);
            await Assert.That(result.Draw).IsSameReferenceAs(results[0].Draw);
        }
        await Assert.That(catalogue.Single(s => s.Art.Drawings.IsValueCreated)).IsSameReferenceAs(chosen);
    }

    [Test]
    public async Task PackedDrawingsAndStoriesMatchTheSourceFolders()
    {
        const string Name = "Львів";
        var normalized = NameKey.Normalize(Name);
        var root = Path.GetFullPath("../../../../../src/ManagedCode.Vizerunok/patterns", AppContext.BaseDirectory);
        foreach (var school in Schools.All)
        {
            var folder = PatternReader.Folder(Path.Combine(root, school.Key), validateConstruction: false);
            var options = new PatternOptions { School = school.Key, Style = PatternStyle.Natural, Shape = PatternShape.Cover };
            var expected = PatternGenerator.Draw(Name, normalized, [folder], options, grouped: false);
            var actual = PatternGenerator.Generate(Name, options);
            await Assert.That(actual.Svg).IsEqualTo(expected.Svg).Because(school.Key);
            foreach (var language in Enum.GetValues<PatternLanguage>())
                await Assert.That(actual.Explain(language)).IsEqualTo(expected.Explain(language)).Because(school.Key);
        }
    }
}
