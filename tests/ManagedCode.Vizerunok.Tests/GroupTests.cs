namespace ManagedCode.Vizerunok.Tests;

public sealed class GroupTests
{
    private static Pattern[] Group(IEnumerable<string> names) =>
        PatternGenerator.GenerateGroup(names.Select(name => (name, (PatternOptions?)null))).ToArray();

    [Test]
    public async Task SmallGroupsDrawTheHighestLotsIndependentlyOfOrder()
    {
        var count = Schools.All.Count(s => s.Group == PatternGroup.Historical);
        var names = Enumerable.Range(0, count).Select(i => FormattableString.Invariant($"n{i}")).ToArray();
        var patterns = Group(names);
        await Assert.That(patterns.Select(p => p.Name).SequenceEqual(names)).IsTrue();
        await Assert.That(patterns.Select(p => p.School).Distinct().Count()).IsEqualTo(count);
        await Assert.That(patterns.All(p => p.School.Group == PatternGroup.Historical)).IsTrue();
        await Assert.That(Group(names.Reverse()).Reverse().Select(p => p.School).SequenceEqual(patterns.Select(p => p.School))).IsTrue();

        var sample = Group(["Лада", "Ірина", "Мрія", "Дніпро", "Львів"]);
        await Assert.That(sample.Select(p => p.School.Key).SequenceEqual(["borshchiv", "lemko", "rizba", "malynivka", "poltava"])).IsTrue();
        await Assert.That(sample[0].Explain(PatternLanguage.English)).Contains("for this group");
        await Assert.That(sample[0].Explain()).Contains("для цієї групи");
        await Assert.That(sample[0].Explain()).Contains("--school borshchiv");
        await Assert.That(PatternGenerator.Generate("Лада").Explain()).DoesNotContain("для цієї групи");
    }

    [Test]
    public async Task LongGroupsAvoidTwelvePreviousNamesAndKeepTheFirstAppearance()
    {
        var names = Enumerable.Range(0, 200).Select(i => FormattableString.Invariant($"n{i}")).ToArray();
        var patterns = Group(names);
        var withDuplicates = Group([.. names.Take(18), " N0 ", "N1", .. names.Skip(18)]);
        await Assert.That(withDuplicates[18].School).IsEqualTo(patterns[0].School);
        await Assert.That(withDuplicates[19].School).IsEqualTo(patterns[1].School);
        for (var i = 0; i < patterns.Length; i++)
        {
            await Assert.That(withDuplicates[i < 18 ? i : i + 2].Svg).IsEqualTo(patterns[i].Svg);
            var previous = patterns.Take(i).TakeLast(12).Select(p => p.School);
            await Assert.That(previous.Contains(patterns[i].School)).IsFalse();
        }
        await Assert.That(patterns[0].School.Key).IsEqualTo("vybiika");
        await Assert.That(patterns[Schools.Matching(PatternFigure.Any).Count].School.Key).IsEqualTo("podillia");
    }

    [Test]
    public async Task AHandPickedSchoolReservesEveryShapeOfThatName()
    {
        var group = PatternGenerator.GenerateGroup([
            ("Київ", new() { Shape = PatternShape.Card }),
            ("Лада", null),
            ("Ірина", new() { Figure = PatternFigure.Square }),
            ("КИІ\u0308В", new() { Shape = PatternShape.Cover, School = "borshchiv" }),
        ]).ToArray();
        await Assert.That(group[0].School.Key).IsEqualTo("borshchiv");
        await Assert.That(group[3].School).IsEqualTo(group[0].School);
        await Assert.That(group[1].School.Key).IsNotEqualTo("borshchiv");
        await Assert.That(Schools.Matching(PatternFigure.Square).Contains(group[2].School)).IsTrue();
        await Assert.That(group[0].Svg).IsEqualTo(PatternGenerator.Generate("Київ", new() { School = "borshchiv", Shape = PatternShape.Card }).Svg);
    }
}
