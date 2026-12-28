using System.Text.RegularExpressions;

namespace ManagedCode.Vizerunok.Tests;

public sealed partial class LanguageTests
{
    [Test]
    [Arguments("Соломія", PatternLanguage.Ukrainian)]
    [Arguments("Project-ї", PatternLanguage.Ukrainian)]
    [Arguments("AԀ", PatternLanguage.Ukrainian)]
    [Arguments("A\U0001E030", PatternLanguage.Ukrainian)]
    [Arguments("A҂", PatternLanguage.English)]
    [Arguments("Solomiia", PatternLanguage.English)]
    [Arguments("Αθήνα", PatternLanguage.English)]
    [Arguments("東京", PatternLanguage.English)]
    public async Task OnlyACyrillicLetterSelectsUkrainian(string name, PatternLanguage expected)
    {
        var pattern = PatternGenerator.Generate(name);
        await Assert.That(pattern.Explain()).IsEqualTo(pattern.Explain(expected));
        await Assert.That(pattern.Explain(PatternLanguage.English)).Contains($"“{name}”");
        await Assert.That(pattern.Explain(PatternLanguage.Ukrainian)).Contains($"«{name}»");
    }

    [Test]
    public async Task EnglishSourcesUseLatinNamesAndUkrainianKeepsTheOriginals()
    {
        foreach (var source in Schools.All.SelectMany(s => s.Bibliography))
        {
            var title = source.TitleIn(PatternLanguage.English);
            var author = source.AuthorIn(PatternLanguage.English);
            await Assert.That(Cyrillic().IsMatch(title)).IsFalse().Because(title);
            if (author is not null) await Assert.That(Cyrillic().IsMatch(author)).IsFalse().Because(author);
            await Assert.That(source.TitleIn(PatternLanguage.Ukrainian)).IsEqualTo(source.Title);
            await Assert.That(source.AuthorIn(PatternLanguage.Ukrainian)).IsEqualTo(source.Author);
        }
    }

    [Test]
    public async Task MotifsUseLocalNamesAndEnglishMeanings()
    {
        var pattern = PatternGenerator.Generate("Соломія", new() { School = "volyn", Shape = PatternShape.Cover });
        await Assert.That(pattern.Explain(PatternLanguage.English)).Contains("Volynska zvizda (Volyn star)");
        await Assert.That(pattern.Explain()).Contains("«Волинська звізда»");
        foreach (var school in Schools.All)
        {
            foreach (var motif in school.Art.Notes.Concat(school.MotifNames))
            {
                await Assert.That(Cyrillic().IsMatch(motif.English)).IsFalse().Because(motif.English);
                await Assert.That(ForeignText().IsMatch(motif.Ukrainian)).IsFalse().Because(motif.Ukrainian);
            }
        }
    }

    public static IEnumerable<string> Keys() => Schools.All.Select(s => s.Key);

    [Test]
    [MethodDataSource(nameof(Keys))]
    public async Task EveryStoryUsesOneLanguage(string key)
    {
        var cases = from settings in EngineContractTests.Cases()
                    where settings.School == key
                    from figure in Enum.GetValues<PatternFigure>()
                    select settings with { Figure = figure, Roundness = 0.35, Calm = 0.6 };
        foreach (var options in cases)
        {
            // A neutral name means even a single foreign letter in the prose is a failure.
            var pattern = PatternGenerator.Generate("123", options);
            var english = pattern.Explain(PatternLanguage.English);
            var ukrainian = pattern.Explain(PatternLanguage.Ukrainian);
            await Assert.That(Cyrillic().IsMatch(english)).IsFalse().Because($"{options}\n{english}");
            await Assert.That(english).Contains("roundness 0.35 and calm 0.6");
            await Assert.That(english).Contains("--language english -- '123'");
            await Assert.That(ukrainian).Contains("Округлість — 0,35, спокій — 0,6");
            await Assert.That(ukrainian).Contains("--roundness 0.35 --calm 0.6");
            await Assert.That(ukrainian).Contains("--language ukrainian -- '123'");
            var prose = Exceptions().Replace(ukrainian, "");
            await Assert.That(ForeignText().IsMatch(prose)).IsFalse().Because($"{options}\n{prose}");
        }
    }

    [Test]
    public async Task MixStoriesCreditEverySchoolAndCiteEverySourceInBothLanguages()
    {
        var schools = Schools.All;
        for (var i = 0; i < schools.Count; i++)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                foreach (var figure in Enum.GetValues<PatternFigure>())
                {
                    var pattern = PatternGenerator.Generate("123", new()
                    {
                        Schools = [schools[i].Key, schools[(i + 1) % schools.Count].Key, schools[(i + 11) % schools.Count].Key],
                        Shape = PatternShape.Cover,
                        Figure = figure,
                        Style = style,
                        Roundness = 0.35,
                        Calm = 0.6,
                    });
                    var en = pattern.Explain(PatternLanguage.English);
                    var uk = pattern.Explain(PatternLanguage.Ukrainian);
                    await Assert.That(en).Contains("You asked for a mix");
                    await Assert.That(uk).Contains("Провідна школа");
                    await Assert.That(Cyrillic().IsMatch(en)).IsFalse().Because(en);
                    await Assert.That(ForeignText().IsMatch(Exceptions().Replace(uk, ""))).IsFalse().Because(uk);
                    foreach (var school in pattern.Schools)
                    {
                        await Assert.That(en).Contains($"\n{school.Title.English} — ");
                        await Assert.That(uk).Contains($"\n{school.Title.Ukrainian} — ");
                        await Assert.That(en).DoesNotContain($"\n{school.Title.English} — .");
                        foreach (var source in school.Sources)
                        {
                            await Assert.That(en).Contains(source.OriginalString);
                            await Assert.That(uk).Contains(source.OriginalString);
                        }
                    }
                }
            }
        }
    }

    [GeneratedRegex(@"[\u0400-\u052f\u1c80-\u1c8f\ua640-\ua69f]")]
    private static partial Regex Cyrillic();

    [GeneratedRegex(@"^vizerunok generate .*$|^https?://\S+|#[0-9a-fA-F]{6}|\bOKLab\b|\bVizerunok \d+\.\d+\.\d+", RegexOptions.Multiline)]
    private static partial Regex Exceptions();

    [GeneratedRegex(@"[A-Za-z]|\d\.\d")]
    private static partial Regex ForeignText();
}
