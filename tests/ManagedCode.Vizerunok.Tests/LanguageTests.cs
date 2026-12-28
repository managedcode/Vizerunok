using System.Text.RegularExpressions;

namespace ManagedCode.Vizerunok.Tests;

public sealed partial class LanguageTests
{
    [Test]
    [Arguments("Леся", PatternLanguage.Ukrainian)]
    [Arguments("Project-ї", PatternLanguage.Ukrainian)]
    [Arguments("AԀ", PatternLanguage.Ukrainian)]
    [Arguments("A\U0001E030", PatternLanguage.Ukrainian)]
    [Arguments("A҂", PatternLanguage.English)]
    [Arguments("Lesia", PatternLanguage.English)]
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
    public async Task MotifsUseLocalNamesAndEnglishMeanings()
    {
        var pattern = PatternGenerator.Generate("Леся", new() { Shape = PatternShape.Cover });
        await Assert.That(pattern.Explain(PatternLanguage.English)).Contains("Volynska zvizda, the Volyn star");
        await Assert.That(pattern.Explain()).Contains("«Волинська звізда»");
        foreach (var school in Schools.All)
        {
            foreach (var motif in Schools.Motifs[school.Key].Concat(school.MotifNames))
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

    [GeneratedRegex(@"[\u0400-\u052f\u1c80-\u1c8f\ua640-\ua69f]")]
    private static partial Regex Cyrillic();

    [GeneratedRegex(@"^vizerunok generate .*$|^https?://\S+|#[0-9a-fA-F]{6}|\bOKLab\b|\bVizerunok \d+\.\d+\.\d+", RegexOptions.Multiline)]
    private static partial Regex Exceptions();

    [GeneratedRegex(@"[A-Za-z]|\d\.\d")]
    private static partial Regex ForeignText();
}
