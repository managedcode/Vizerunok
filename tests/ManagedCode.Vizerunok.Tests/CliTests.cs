using System.Globalization;
using System.IO.Pipelines;
using System.Text;
using System.Text.Json;

namespace ManagedCode.Vizerunok.Tests;

public sealed class CliTests : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("vizerunok-");

    private string Output => _directory.FullName;

    public void Dispose() => _directory.Delete(recursive: true);

    private static async Task<(int Code, string Output, string Error)> RunAsync(string[] args, string input = "")
    {
        using var stdin = new MemoryStream(Encoding.UTF8.GetBytes(input));
        using var stdout = new StringWriter(CultureInfo.InvariantCulture);
        using var stderr = new StringWriter(CultureInfo.InvariantCulture);
        var code = await Cli.Program.RunAsync(args, stdin, stdout, stderr);
        return (code, stdout.ToString(), stderr.ToString());
    }

    [Test]
    public async Task ConvertTracesSolidRunsAndPreservesTransparencyAndSize()
    {
        var source = Path.Combine(Output, "original.svg");
        var png = Path.Combine(Output, "pixels.png");
        var traced = Path.Combine(Output, "traced.svg");
        var copy = Path.Combine(Output, "copy.png");
        await File.WriteAllTextAsync(source, """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 3 2">
              <rect width="1" height="2" fill="#cc2233"/>
              <rect x="1" width="1" height="2" fill="#0000ff" fill-opacity="0.5"/>
            </svg>
            """);
        foreach (var command in new[]
        {
            new[] { "convert", source, png, "--width", "30" },
            new[] { "convert", png, traced },
            new[] { "convert", traced, copy },
        })
        {
            var result = await RunAsync(command);
            await Assert.That(result.Code).IsEqualTo(0).Because(result.Error);
        }
        var svg = await File.ReadAllTextAsync(traced);
        await Assert.That(svg).Contains("<path");
        await Assert.That(svg).DoesNotContain("base64");
        await Assert.That(svg).Contains("fill-opacity");
        using var bitmap = SkiaSharp.SKBitmap.Decode(copy);
        await Assert.That(bitmap.Width).IsEqualTo(30);
        await Assert.That(bitmap.Height).IsEqualTo(20);
        await Assert.That(bitmap.GetPixel(2, 2)).IsEqualTo(new SkiaSharp.SKColor(204, 34, 51));
        await Assert.That(bitmap.GetPixel(12, 2).Alpha).IsEqualTo((byte)128);
        await Assert.That(bitmap.GetPixel(22, 2).Alpha).IsEqualTo((byte)0);
        var original = await File.ReadAllBytesAsync(png);
        await Assert.That((await RunAsync(["convert", source, png])).Code).IsEqualTo(1);
        await Assert.That((await File.ReadAllBytesAsync(png)).SequenceEqual(original)).IsTrue();
    }

    [Test]
    public async Task ConvertPaintsTheGeneratedReferencesInsideACover()
    {
        var source = Path.Combine(Output, "cover.svg");
        var png = Path.Combine(Output, "cover.png");
        var pattern = PatternGenerator.Generate("Львів", new() { Shape = PatternShape.Cover });
        await File.WriteAllTextAsync(source, pattern.Svg);
        var result = await RunAsync(["convert", source, png, "--width", "256"]);
        await Assert.That(result.Code).IsEqualTo(0).Because(result.Error);
        using var bitmap = SkiaSharp.SKBitmap.Decode(png);
        await Assert.That(bitmap.Pixels.Distinct().Count()).IsGreaterThan(1);
        await Assert.That(bitmap.Pixels.All(pixel => pixel.Alpha == 255)).IsTrue();
    }

    [Test]
    public async Task ConvertRejectsInvalidInputsWithoutLeavingAnOutput()
    {
        var source = Path.Combine(Output, "bad.svg");
        var png = Path.Combine(Output, "bad.png");
        await File.WriteAllTextAsync(source, "<svg");
        await Assert.That((await RunAsync(["convert", source, png])).Code).IsEqualTo(1);
        await Assert.That(File.Exists(png)).IsFalse();
        await Assert.That((await RunAsync(["convert", source, source])).Code).IsEqualTo(2);
        await Assert.That((await RunAsync(["convert", source, png, "--width", "0"])).Code).IsEqualTo(2);
        await File.WriteAllTextAsync(png, "bad");
        await Assert.That((await RunAsync(["convert", png, source + ".svg"])).Code).IsEqualTo(1);
        await Assert.That(Directory.GetFiles(Output).Length).IsEqualTo(2);
    }

    [Test]
    public async Task ListedPalettesReplayThroughBatchAndThePrintedCommand()
    {
        const string color = "#512bd4";
        var listing = await RunAsync(["palettes", "--color", color, "--json"]);
        await Assert.That(listing.Code).IsEqualTo(0);
        using var rows = JsonDocument.Parse(listing.Output);
        var palettes = PaletteGenerator.Generate(color);
        await Assert.That(rows.RootElement.GetArrayLength()).IsEqualTo(palettes.Count);
        var text = await RunAsync(["palettes", "--color", color, "--language", "ukrainian"]);
        for (var i = 0; i < palettes.Count; i++)
        {
            var p = palettes[i];
            var row = rows.RootElement[i];
            var harmony = row.GetProperty("harmony").GetString();
            var ground = row.GetProperty("ground").GetString();
            await Assert.That(row.GetProperty("main").GetString()).IsEqualTo(p.Main);
            await Assert.That(row.GetProperty("adjusted").GetBoolean()).IsEqualTo(p.Adjusted);
            await Assert.That(text.Output).Contains(p.Describe(PatternLanguage.Ukrainian));
            var expected = PatternGenerator.Generate("Stryi", new()
            {
                Color = color,
                Harmony = p.Harmony,
                Ground = p.Ground,
                Shape = PatternShape.Cover,
            });
            var batch = await RunAsync(["batch", "-", "--json"], $$"""
                [{"name":"Stryi","shape":"cover","color":"{{color}}","harmony":"{{harmony}}","ground":"{{ground}}"}]
                """);
            await Assert.That(batch.Code).IsEqualTo(0);
            using var data = JsonDocument.Parse(batch.Output);
            await Assert.That(data.RootElement[0].GetProperty("svg").GetString()).IsEqualTo(expected.Svg);
            var story = expected.Explain();
            await Assert.That(story).Contains($"--harmony {harmony} --ground {ground}");
            var command = story.Split('\n').Single(line => line.StartsWith("vizerunok ", StringComparison.Ordinal));
            var args = command.Split(' ').Skip(2).Select(a => a.Trim('\''));
            var replay = await RunAsync(["generate", "--output", Output, .. args]);
            await Assert.That(replay.Code).IsEqualTo(0);
            await Assert.That(File.ReadAllText(Path.Combine(Output, "Stryi-cover.svg"))).IsEqualTo(expected.Svg);
            await Assert.That(File.ReadAllText(Path.Combine(Output, "Stryi-cover.txt"))).IsEqualTo(story);
        }
    }

    [Test]
    public async Task VariationAndFiveKeysRoundTripInTheCliAndJson()
    {
        const string Keys = "kosiv+volyn+rizba+kylym+hutsul";
        var command = await RunAsync(["generate", "Emma", "--school", Keys, "--scheme", "letters", "--variation", "9999", "--output", Output]);
        await Assert.That(command.Code).IsEqualTo(0);
        var expected = PatternGenerator.Generate("Emma", new() { Schools = Keys.Split('+'), Scheme = PatternScheme.Letters, Variation = 9999 });
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Emma.svg"))).IsEqualTo(expected.Svg);
        await Assert.That(expected.Explain()).Contains("Drawing variation 9999.").And.Contains("--variation 9999");
        var batch = await RunAsync(["batch", "-", "--json"], $$"""
            [{"name":"Emma","school":"{{Keys}}","scheme":"letters","variation":9999}]
            """);
        await Assert.That(batch.Code).IsEqualTo(0);
        using var data = JsonDocument.Parse(batch.Output);
        await Assert.That(data.RootElement[0].GetProperty("svg").GetString()).IsEqualTo(expected.Svg);
        await Assert.That(data.RootElement[0].GetProperty("variation").GetInt32()).IsEqualTo(9999);
    }

    [Test]
    public async Task NewThemeCommandsSelectTheSameColorsAsTheLibrary()
    {
        foreach (var theme in Enum.GetValues<PatternTheme>().Skip(8))
        {
            var expected = PatternGenerator.Generate("Стрий", new() { Theme = theme });
            var key = JsonNamingPolicy.KebabCaseLower.ConvertName(theme.ToString());
            await Assert.That(expected.Explain()).Contains($"--theme {key} ");
            var result = await RunAsync(["generate", "Стрий", "--theme", key, "--output", Output]);
            await Assert.That(result.Code).IsEqualTo(0);
            await Assert.That(File.ReadAllText(Path.Combine(Output, "Стрий.svg"))).IsEqualTo(expected.Svg);
        }
    }

    [Test]
    public async Task DesignerOptionsRoundTripBetweenBatchLibraryAndStoryCommand()
    {
        var help = await RunAsync(["--help"]);
        await Assert.That(help.Output).Contains("--arrangement brick");
        var result = await RunAsync(["batch", "-", "--json"], """
            [{"name":"Лада","schools":["vybiika","volyn"],"shape":"cover","scheme":"repeat","grid":6,"variety":3,"arrangement":"brick"}]
            """);
        await Assert.That(result.Code).IsEqualTo(0);
        using var data = JsonDocument.Parse(result.Output);
        var row = data.RootElement[0];
        await Assert.That(row.GetProperty("arrangement").GetString()).IsEqualTo("brick");
        await Assert.That(row.GetProperty("grid").GetInt32()).IsEqualTo(6);
        var pattern = PatternGenerator.Generate("Лада", new()
        {
            Schools = ["vybiika", "volyn"],
            Shape = PatternShape.Cover,
            Scheme = PatternScheme.Repeat,
            Grid = 6,
            Variety = 3,
            Arrangement = PatternArrangement.Brick,
        });
        await Assert.That(row.GetProperty("svg").GetString()).IsEqualTo(pattern.Svg);
        var command = pattern.Explain().Split('\n').Single(line => line.StartsWith("vizerunok ", StringComparison.Ordinal));
        await Assert.That(command).Contains("--scheme repeat --grid 6 --variety 3 --arrangement brick");
        var args = command.Split(' ').Skip(2).Select(a => a.Trim('\''));
        var replay = await RunAsync(["generate", "--output", Output, .. args]);
        await Assert.That(replay.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Лада-cover.svg"))).IsEqualTo(pattern.Svg);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Лада-cover.txt"))).IsEqualTo(pattern.Explain());
    }

    [Test]
    public async Task RepeatedSchoolOptionsAndPrintedMixCommandReproduceTheSameFiles()
    {
        var help = await RunAsync(["generate", "--help"]);
        await Assert.That(help.Output).Contains("a+b or repeat --school");
        var result = await RunAsync(["generate", "--school", "petrykivka", "--school", "volyn+rizba",
            "--style", "natural", "--shape", "cover", "--calm", "0.6", "--roundness", "0.35", "--figure", "round",
            "--color", "#9435cc", "--output", Output, "Лада"]);
        await Assert.That(result.Code).IsEqualTo(0);
        var path = Path.Combine(Output, "Лада-cover");
        var story = File.ReadAllText(path + ".txt");
        var svg = File.ReadAllText(path + ".svg");
        var command = story.Split('\n').Single(line => line.StartsWith("vizerunok ", StringComparison.Ordinal));
        await Assert.That(command).Contains("--school petrykivka+rizba+volyn");
        var args = command.Split(' ').Skip(1).Select(a => a.Trim('\'')).ToArray();
        var replay = await RunAsync(["generate", "--output", Output, .. args.Skip(1)]);
        await Assert.That(replay.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(path + ".svg")).IsEqualTo(svg);
        await Assert.That(File.ReadAllText(path + ".txt")).IsEqualTo(story);
    }

    [Test]
    public async Task BatchAcceptsBothMixFormsAndReturnsTheResolvedGroupSelection()
    {
        var result = await RunAsync(["batch", "-", "--json"], """
            [{"name":"Lada","school":"kosiv+volyn","shape":"card"},
             {"name":"Lada","group":"one","shape":"card"},
             {"name":"LADA","group":"one","schools":["kosiv","VOLYN"],"shape":"cover"}]
            """);
        await Assert.That(result.Code).IsEqualTo(0);
        using var data = JsonDocument.Parse(result.Output);
        var rows = data.RootElement;
        foreach (var row in rows.EnumerateArray())
        {
            await Assert.That(row.GetProperty("school").GetString()).IsEqualTo("kosiv");
            await Assert.That(row.GetProperty("schools").GetRawText()).IsEqualTo("""["kosiv","volyn"]""");
            await Assert.That(row.GetProperty("explanation").GetProperty("english").GetString()).Contains("--school kosiv+volyn");
        }
        await Assert.That(rows[0].GetProperty("svg").GetString()).IsEqualTo(rows[1].GetProperty("svg").GetString());
        var check = await RunAsync(["check", "--school", "kosiv+volyn", "--json"]);
        await Assert.That(check.Code).IsEqualTo(0);
        await Assert.That(check.Output).Contains("kosiv+volyn");
    }

    [Test]
    public async Task GenerateWritesEachPictureWithItsLocalizedStory()
    {
        var result = await RunAsync(["generate", "Олена", "ManagedCode.Core", "--output", Output, "--shape", "card",
            "--school", "krolevets", "--language", "ukrainian", "--theme", "managedcode", "--color", "#512bd4"]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(result.Error).IsEmpty();
        await Assert.That(_directory.GetFiles().Length).IsEqualTo(4);

        foreach (var name in new[] { "Олена", "ManagedCode.Core" })
        {
            var pattern = PatternGenerator.Generate(name, new PatternOptions
            {
                School = "krolevets",
                Shape = PatternShape.Card,
                Theme = PatternTheme.ManagedCode,
                Color = "#512bd4",
            });
            var stem = Path.Combine(Output, name + "-card");
            await Assert.That(File.ReadAllText(stem + ".svg")).IsEqualTo(pattern.Svg);
            await Assert.That(File.ReadAllText(stem + ".txt")).IsEqualTo(pattern.Explain(PatternLanguage.Ukrainian));
        }
    }

    [Test]
    [Arguments(null)]
    [Arguments("v1 & v2")]
    public async Task BadgePairsLabelStoryWithBadgeSvg(string? value)
    {
        var options = new PatternOptions { Theme = PatternTheme.Mono, Shape = PatternShape.Strip };
        string[] args = ["badge", "Release", "--theme", "mono", "--shape", "strip", "--output", Output];
        var result = await RunAsync(value is null ? args : [.. args, value]);
        await Assert.That(result.Code).IsEqualTo(0);

        var stem = Path.Combine(Output, "Release-strip");
        await Assert.That(File.ReadAllText(stem + ".svg")).IsEqualTo(PatternGenerator.GenerateBadge("Release", value, options));
        var story = File.ReadAllText(stem + ".txt");
        await Assert.That(story).Contains("signs of the name");
        await Assert.That(story).Contains("vizerunok badge --scheme letters --shape strip");
        await Assert.That(story).Contains(value is null ? "-- 'Release'\n" : "-- 'Release' 'v1 & v2'\n");
    }

    [Test]
    public async Task FileNamesAreSafeAndCollisionSuffixesAreStable()
    {
        string[] names = ["../../outside", "..", @"C:\folder\name", "CON", "nuL.txt", "aUX", "PRN", "COM1.doc",
            "lpt9", "Мрія_2.test", "МРІЯ_2.test", "a/b", "a:b", "a-b", "@бот", "𐐀", new string('я', 300)];
        string[] args = ["generate", .. names, "--output", Output];
        var result = await RunAsync(args);
        await Assert.That(result.Code).IsEqualTo(0);
        var stems = _directory.GetFiles("*.svg").Select(f => Path.GetFileNameWithoutExtension(f.Name)).ToArray();
        await Assert.That(stems.Distinct(StringComparer.OrdinalIgnoreCase).Count()).IsEqualTo(names.Length);
        await Assert.That(stems).Contains("Мрія_2.test");
        await Assert.That(stems).Contains("бот");
        await Assert.That(stems).Contains("𐐀");
        await Assert.That(stems.Any(s => s.StartsWith("a-b-", StringComparison.Ordinal) && s.Length == 14)).IsTrue();
        foreach (var stem in stems)
        {
            await Assert.That(stem).DoesNotStartWith(".");
            await Assert.That(stem.EnumerateRunes().All(r => Rune.IsLetterOrDigit(r) || r.Value is '.' or '-' or '_')).IsTrue();
            await Assert.That(stem.Split('.')[0].ToUpperInvariant() is "CON" or "NUL" or "AUX" or "PRN" or "COM1" or "LPT9").IsFalse();
            await Assert.That(File.Exists(Path.Combine(Output, stem + ".txt"))).IsTrue();
        }

        await Assert.That((await RunAsync(args)).Code).IsEqualTo(0);
        await Assert.That(_directory.GetFiles().Length).IsEqualTo(names.Length * 2);
    }

    [Test]
    [Arguments("generate")]
    [Arguments("badge")]
    public async Task StoryWriteFailureNeverLeavesAPicture(string command)
    {
        Directory.CreateDirectory(Path.Combine(Output, "blocked.txt"));
        var result = await RunAsync([command, "blocked", "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(1);
        await Assert.That(result.Error.Trim().ReplaceLineEndings()).DoesNotContain(Environment.NewLine);
        await Assert.That(_directory.GetFiles()).IsEmpty();
    }

    [Test]
    public async Task FailedPictureReplacementRestoresTheStory()
    {
        var text = Path.Combine(Output, "blocked.txt");
        File.WriteAllText(text, "original");
        Directory.CreateDirectory(Path.Combine(Output, "blocked.svg"));
        var result = await RunAsync(["batch", "-", "--output", Output], """[{"name":"blocked"}]""");
        await Assert.That(result.Code).IsEqualTo(1);
        await Assert.That(File.ReadAllText(text)).IsEqualTo("original");
        await Assert.That(_directory.GetFiles().Length).IsEqualTo(1);
    }

    [Test]
    public async Task BatchReadsFileAndKeepsCollidingPicturesPaired()
    {
        var input = Path.Combine(Output, "input.json");
        File.WriteAllText(input, """[{"name":"A","shape":"cover"},{"name":"a-cover"},{"name":"A","shape":"cover","theme":"mono"}]""");
        var result = await RunAsync(["batch", input, "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(result.Output).IsEmpty();
        await Assert.That(_directory.GetFiles("*.svg").Length).IsEqualTo(3);
        foreach (var file in _directory.GetFiles("*.svg"))
        {
            await Assert.That(File.Exists(Path.ChangeExtension(file.FullName, ".txt"))).IsTrue();
        }
    }

    [Test]
    public async Task GenerateSelectsLanguageForEachNameAndBadgeHonorsOverrides()
    {
        var result = await RunAsync(["generate", "Соломія", "Solomiia", "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        foreach (var name in new[] { "Соломія", "Solomiia" })
        {
            var text = File.ReadAllText(Path.Combine(Output, name + ".txt"));
            await Assert.That(text).IsEqualTo(PatternGenerator.Generate(name).Explain());
        }

        result = await RunAsync(["badge", "Соломія", "--language", "english", "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Соломія.txt"))).Contains("--language english");
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Соломія.svg"))).IsEqualTo(PatternGenerator.GenerateBadge("Соломія"));
    }

    [Test]
    public async Task BatchItemLanguageOverridesTheCommandAndMatchesTheSelectedJsonStory()
    {
        const string input = """
            [{"name":"Solomiia","language":"english","group":"a"},{"name":"Roman","group":"a"},{"name":"Олена","language":"english"}]
            """;
        string[] args = ["batch", "-", "--language", "ukrainian"];
        var files = await RunAsync([.. args, "--output", Output], input);
        var json = await RunAsync([.. args, "--json"], input);
        await Assert.That(files.Code).IsEqualTo(0);
        await Assert.That(json.Code).IsEqualTo(0);
        using var document = JsonDocument.Parse(json.Output);
        foreach (var row in document.RootElement.EnumerateArray())
        {
            var name = row.GetProperty("name").GetString()!;
            var language = name == "Roman" ? "ukrainian" : "english";
            await Assert.That(row.GetProperty("language").GetString()).IsEqualTo(language);
            var stories = row.GetProperty("explanation");
            await Assert.That(stories.GetProperty("english").GetString()).Contains("--language english");
            await Assert.That(stories.GetProperty("ukrainian").GetString()).Contains("--language ukrainian");
            await Assert.That(File.ReadAllText(Path.Combine(Output, name + ".txt"))).IsEqualTo(stories.GetProperty(language).GetString());
            await Assert.That(File.ReadAllText(Path.Combine(Output, name + ".svg"))).IsEqualTo(row.GetProperty("svg").GetString());
        }
    }

    [Test]
    public async Task SurpriseAndBatchShareTheGeneratorsChoices()
    {
        var result = await RunAsync(["surprise", "--mix", "blend", "--styles", "2", "--subject", "plants", "--invent", "false", "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        var name = result.Output.Trim();
        await Assert.That(name).StartsWith("№ ");
        var expected = PatternGenerator.Generate(name, new()
        {
            Shape = PatternShape.Cover,
            Mix = PatternMix.Blend,
            Styles = 2,
            Subject = PatternSubject.Plants,
            Invent = false,
        });
        await Assert.That(File.ReadAllText(_directory.GetFiles("*.svg").Single().FullName)).IsEqualTo(expected.Svg);
        var batch = await RunAsync(["batch", "-", "--json"], $$"""
            [{"name":"{{name}}","shape":"cover","mix":"blend","styles":2,"subject":"plants","invent":false}]
            """);
        await Assert.That(batch.Code).IsEqualTo(0);
        using var json = JsonDocument.Parse(batch.Output);
        await Assert.That(json.RootElement[0].GetProperty("svg").GetString()).IsEqualTo(expected.Svg);
        await Assert.That(json.RootElement[0].GetProperty("seamless").GetBoolean()).IsTrue();
    }

    [Test]
    public async Task JsonBatchPreservesIdsCyrillicAndStyles()
    {
        const string input = """
            [{"id":"ключ","name":"Київ","school":"petrykivka","cssClass":"logo","theme":"mono","color":"#512bd4","shape":"strip"},
             {"id":2,"name":"Alpha"},{"name":"Beta"}]
            """;
        var result = await RunAsync(["batch", "-", "--json"], input);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(result.Output).Contains("Київ");
        using var json = JsonDocument.Parse(result.Output);
        var item = json.RootElement[0];
        var expected = PatternGenerator.Generate("Київ", new PatternOptions
        {
            School = "petrykivka",
            CssClass = "logo",
            Theme = PatternTheme.Mono,
            Shape = PatternShape.Strip,
            Color = "#512bd4",
        });
        await Assert.That(item.GetProperty("id").GetString()).IsEqualTo("ключ");
        await Assert.That(item.GetProperty("name").GetString()).IsEqualTo("Київ");
        await Assert.That(item.GetProperty("language").GetString()).IsEqualTo("ukrainian");
        await Assert.That(json.RootElement[1].GetProperty("language").GetString()).IsEqualTo("english");
        await Assert.That(item.GetProperty("school").GetString()).IsEqualTo(expected.School.Key);
        await Assert.That(item.GetProperty("svg").GetString()).IsEqualTo(expected.Svg);
        await Assert.That(item.GetProperty("explanation").GetProperty("english").GetString()).IsEqualTo(expected.Explain(PatternLanguage.English));
        await Assert.That(item.GetProperty("explanation").GetProperty("ukrainian").GetString()).IsEqualTo(expected.Explain(PatternLanguage.Ukrainian));
        await Assert.That(item.GetProperty("accessibility").GetProperty("passes").GetBoolean()).IsEqualTo(expected.Accessibility.Passes);
        await Assert.That(json.RootElement[1].GetProperty("id").GetInt32()).IsEqualTo(2);
        await Assert.That(json.RootElement[2].GetProperty("id").ValueKind).IsEqualTo(JsonValueKind.Null);
    }

    [Test]
    public async Task InterleavedGroupsKeepIdsShapesAndExplicitSchools()
    {
        const string input = """
            [{"id":0,"name":"Лада","group":"one","shape":"card"},
             {"id":1,"name":"Лада","group":"two","school":"hutsul","figure":"square"},
             {"id":2,"name":"Лада","figure":"round"},
             {"id":3,"name":"Ірина","group":"one"},
             {"id":4,"name":"ЛАДА","group":"one","shape":"cover","school":"kosiv","figure":"round","roundness":0}]
            """;
        var result = await RunAsync(["batch", "-", "--json"], input);
        await Assert.That(result.Code).IsEqualTo(0);
        using var json = JsonDocument.Parse(result.Output);
        var rows = json.RootElement;
        await Assert.That(rows.EnumerateArray().Select(r => r.GetProperty("id").GetInt32()).SequenceEqual(Enumerable.Range(0, 5))).IsTrue();
        await Assert.That(rows[0].GetProperty("school").GetString()).IsEqualTo("kosiv");
        await Assert.That(rows[4].GetProperty("school").GetString()).IsEqualTo("kosiv");
        await Assert.That(rows[3].GetProperty("school").GetString()).IsNotEqualTo("kosiv");
        await Assert.That(rows[1].GetProperty("school").GetString()).IsEqualTo("hutsul");
        await Assert.That(rows[1].GetProperty("group").GetString()).IsEqualTo("two");
        await Assert.That(rows[2].GetProperty("group").ValueKind).IsEqualTo(JsonValueKind.Null);
        await Assert.That(rows[2].GetProperty("figure").GetString()).IsEqualTo("round");
        await Assert.That(rows[2].GetProperty("roundness").GetDouble()).IsEqualTo(1);
        await Assert.That(rows[4].GetProperty("roundness").GetDouble()).IsEqualTo(0);
        await Assert.That(rows[0].GetProperty("explanation").GetProperty("english").GetString()).Contains("for this group");
        await Assert.That(rows[2].GetProperty("svg").GetString()).IsEqualTo(PatternGenerator.Generate("Лада", new() { Figure = PatternFigure.Round }).Svg);

        result = await RunAsync(["batch", "-", "--output", Output], input);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Лада-card.svg"))).IsEqualTo(rows[0].GetProperty("svg").GetString());
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Лада-card.txt"))).Contains("для цієї групи");
    }

    [Test]
    [Arguments("round", PatternFigure.Round)]
    [Arguments("square", PatternFigure.Square)]
    [Arguments("triangular", PatternFigure.Triangular)]
    public async Task FigureWorksForGenerateAndBadge(string value, PatternFigure figure)
    {
        var options = new PatternOptions { Figure = figure };
        var result = await RunAsync(["generate", "Соломія", "--figure", value, "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Соломія.svg"))).IsEqualTo(PatternGenerator.Generate("Соломія", options).Svg);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Соломія.txt"))).Contains("--figure " + value);
        result = await RunAsync(["badge", "Release", "--figure", value, "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Release.svg"))).IsEqualTo(PatternGenerator.GenerateBadge("Release", options: options));
    }

    [Test]
    public async Task BatchProcessesTwoThousandItemsInOrder()
    {
        var input = "[" + string.Join(',', Enumerable.Range(0, 2000).Select(i => $$"""{"name":"item-{{i}}"}""")) + "]";
        // A whole batch can contain hundreds of megabytes of SVG. Drain the
        // actual JSON stream as the CLI writes it, with backpressure between rows.
        var pipe = new Pipe();
        using var stdin = new MemoryStream(Encoding.UTF8.GetBytes(input));
        using var errors = new StringWriter(CultureInfo.InvariantCulture);
        var produce = Task.Run(async () =>
        {
            await using var output = new StreamWriter(pipe.Writer.AsStream());
            return await Cli.Program.RunAsync(["batch", "-", "--json"], stdin, output, errors);
        });
        await using var stream = pipe.Reader.AsStream();
        var index = 0;
        await foreach (var row in JsonSerializer.DeserializeAsyncEnumerable<JsonElement>(stream))
        {
            await Assert.That(row.GetProperty("name").GetString()).IsEqualTo($"item-{index}");
            index++;
        }
        await Assert.That(await produce).IsEqualTo(0).Because(errors.ToString());
        await Assert.That(index).IsEqualTo(2000);
    }

    [Test]
    [Arguments("null")]
    [Arguments("{}")]
    [Arguments("42")]
    [Arguments("""{"name":false}""")]
    [Arguments("""{"name":"x","id":"\uD800"}""")]
    [Arguments("""{"name":"x","arrangement":"diagonal"}""")]
    [Arguments("""{"name":"x","grid":7}""")]
    [Arguments("""{"name":"x","shape":"disc"}""")]
    [Arguments("""{"name":"x","figure":"circle"}""")]
    [Arguments("""{"name":"x","group":123}""")]
    [Arguments("""{"name":"x","theme":"7"}""")]
    [Arguments("""{"name":"x","language":"both"}""")]
    [Arguments("""{"name":"x","language":"1"}""")]
    [Arguments("""{"name":"x","school":"kosiv+kosiv"}""")]
    [Arguments("""{"name":"x","school":"kosiv","schools":["volyn"]}""")]
    [Arguments("""{"name":"x","schools":[]}""")]
    [Arguments("""{"name":"x","schools":["kosiv",null]}""")]
    [Arguments("""{"name":"x","school":"missing"}""")]
    [Arguments("""{"name":"x","color":"invalid"}""")]
    [Arguments("""{"name":"x","harmony":"triadic"}""")]
    [Arguments("""{"name":"x","color":"#512bd4","ground":"primary"}""")]
    [Arguments("broken")]
    public async Task BadBatchItemReportsItsZeroBasedIndex(string item)
    {
        var result = await RunAsync(["batch", "-", "--json"], """[{"name":"first"},""" + item + "]");
        await Assert.That(result.Code).IsEqualTo(1);
        await Assert.That(result.Error).Contains("index 1");
        await Assert.That(result.Error.Trim()).DoesNotContain(Environment.NewLine);
        using var output = JsonDocument.Parse(result.Output);
        await Assert.That(output.RootElement.ValueKind).IsEqualTo(JsonValueKind.Array);
    }

    [Test]
    public async Task JsonErrorsAfterSeveralBuffersReportTheAbsoluteIndex()
    {
        var input = "[" + string.Concat(Enumerable.Repeat("""{"name":"test"},""", 2000)) + """{"name":2}]""";
        using var stdin = new MemoryStream(Encoding.UTF8.GetBytes(input));
        using var errors = new StringWriter(CultureInfo.InvariantCulture);
        var code = await Cli.Program.RunAsync(["batch", "-", "--json"], stdin, TextWriter.Null, errors);
        await Assert.That(code).IsEqualTo(1);
        await Assert.That(errors.ToString()).Contains("index 2000");
    }

    [Test]
    [Arguments("null")]
    [Arguments("{}")]
    [Arguments("")]
    public async Task BatchRequiresAnArray(string input)
    {
        var result = await RunAsync(["batch", "-", "--json"], input);
        await Assert.That(result.Code).IsEqualTo(1);
        await Assert.That(result.Error).Contains("array");
    }

    [Test]
    [Arguments("generate")]
    [Arguments("generate A --school kosiv+KOSIV")]
    [Arguments("generate A --school kosiv --school volyn+rizba+kylym+boiko+hutsul")]
    [Arguments("generate A --school kosiv+")]
    [Arguments("generate A --unknown")]
    [Arguments("generate A --scheme rows")]
    [Arguments("generate A --grid 5")]
    [Arguments("generate A --variety 0")]
    [Arguments("generate A --variation 10000")]
    [Arguments("generate A --variation -1")]
    [Arguments("generate A --grid 3 --arrangement brick")]
    [Arguments("generate A --shape circle")]
    [Arguments("badge A --color violet")]
    [Arguments("palettes")]
    [Arguments("palettes --color #123")]
    [Arguments("generate A --harmony analogous")]
    [Arguments("generate A --color #112233 --ground light")]
    [Arguments("generate A --color #112233 --harmony 1")]
    [Arguments("generate A --color #112233 --harmony triadic --ground sunset")]
    [Arguments("generate A --color #e80b26 --harmony triadic --ground primary")]
    [Arguments("schools --language other")]
    [Arguments("generate A --language both")]
    [Arguments("badge A --language both")]
    [Arguments("batch - --json --language both")]
    [Arguments("check --school missing")]
    [Arguments("batch -")]
    [Arguments("batch - --json --output out")]
    public async Task UsageErrorsAreOneLineOnStderr(string command)
    {
        var result = await RunAsync(command.Split(' '));
        await Assert.That(result.Code).IsEqualTo(2);
        await Assert.That(result.Output).IsEmpty();
        await Assert.That(result.Error.Trim()).IsNotEmpty();
        await Assert.That(result.Error.Trim()).DoesNotContain(Environment.NewLine);
    }

    [Test]
    public async Task DiagnosticKeepsTheWholeOptionOnOneLine()
    {
        var result = await RunAsync(["generate", "A", "--St. Test\nSchool", "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(2);
        await Assert.That(result.Error).Contains("St. Test School");
        await Assert.That(result.Error.Trim()).DoesNotContain(Environment.NewLine);
    }

    [Test]
    public async Task SchoolsListsTitlesAndPlacesInTheRequestedLanguage()
    {
        var result = await RunAsync(["schools", "--json", "--language", "ukrainian"]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(result.Output).Contains(Schools.All[0].Title.Ukrainian);
        using var json = JsonDocument.Parse(result.Output);
        await Assert.That(json.RootElement.GetArrayLength()).IsEqualTo(Schools.All.Count);
        foreach (var row in json.RootElement.EnumerateArray())
        {
            var school = Schools.Get(row.GetProperty("key").GetString()!);
            await Assert.That(row.GetProperty("title").GetString()).IsEqualTo(school.Title.Ukrainian);
            await Assert.That(row.GetProperty("place").GetString()).IsEqualTo(school.Place.Ukrainian);
            await Assert.That(row.GetProperty("group").GetString()).IsEqualTo(school.Group.ToString().ToLowerInvariant());
        }

        var table = await RunAsync(["schools"]);
        await Assert.That(table.Output).Contains("Historical patterns");
        await Assert.That(table.Output).Contains("Modern patterns");
        await Assert.That(table.Output).IsEqualTo((await RunAsync(["schools", "--language", "english"])).Output);
        foreach (var school in Schools.All)
        {
            await Assert.That(table.Output).Contains($"{school.Key}\t{school.Title.English}\t{school.Place.English}");
            await Assert.That(table.Output).DoesNotContain(school.Title.Ukrainian);
        }
    }

    [Test]
    public async Task SchoolsFilterUsesPatternGroupsOnly()
    {
        var modern = await RunAsync(["schools", "--group", "modern", "--json"]);
        await Assert.That(modern.Code).IsEqualTo(0);
        using var rows = JsonDocument.Parse(modern.Output);
        await Assert.That(rows.RootElement.GetArrayLength()).IsEqualTo(Schools.All.Count(s => s.Group == PatternGroup.Modern));
        var historical = await RunAsync(["schools", "--group", "historical", "--language", "ukrainian"]);
        await Assert.That(historical.Output).Contains("Історичні візерунки");
        await Assert.That(historical.Output).DoesNotContain("Сучасні візерунки");
        await Assert.That((await RunAsync(["schools", "--group", "documented"])).Code).IsEqualTo(2);
    }

    [Test]
    public async Task CheckIncludesEachVisionAndReportsFailureForIncompleteOrFailingPalettes()
    {
        var result = await RunAsync(["check", "--school", "petrykivka", "--json"]);
        using var json = JsonDocument.Parse(result.Output);
        await Assert.That(json.RootElement.GetArrayLength()).IsEqualTo(Enum.GetValues<PatternTheme>().Length);
        var passes = true;
        foreach (var row in json.RootElement.EnumerateArray())
        {
            await Assert.That(row.GetProperty("school").GetString()).IsEqualTo("petrykivka");
            var theme = Enum.Parse<PatternTheme>(row.GetProperty("theme").GetString()!, true);
            var options = new PatternOptions { School = "petrykivka", Theme = theme };
            string[] names = ["Олена", "Київ", "ManagedCode", "Vizerunok", "dotnet"];
            var reports = names.Select(n => PatternGenerator.Generate(n, options).Accessibility)
                .Concat(names.Select(n => PatternGenerator.Generate(n, options with
                {
                    Shape = PatternShape.Card,
                    Calm = 0.6,
                    Roundness = 1,
                }).Accessibility))
                .Concat(Enum.GetValues<PatternScheme>().Select((scheme, i) =>
                    PatternGenerator.Generate(names[i % names.Length], options with
                    {
                        Shape = PatternShape.Cover,
                        Scheme = scheme,
                        Grid = scheme switch { PatternScheme.Repeat => 8, PatternScheme.Axis => 2, _ => 3 },
                        Variety = 4,
                        Arrangement = scheme == PatternScheme.Repeat ? PatternArrangement.Brick : null,
                    }).Accessibility)).ToArray();
            var valid = reports.All(r => r.Passes);
            foreach (var vision in Enum.GetValues<ColorVision>())
            {
                var values = reports.SelectMany(r => r.Results).Where(r => r.Vision == vision).ToArray();
                var actual = row.GetProperty("contrast").GetProperty(vision.ToString());
                if (values.Length != reports.Length)
                {
                    valid = false;
                    await Assert.That(actual.ValueKind).IsEqualTo(JsonValueKind.Null);
                }
                else
                {
                    await Assert.That(actual.GetDouble()).IsEqualTo(values.Min(v => v.ShapeContrast));
                }
            }

            await Assert.That(row.GetProperty("passes").GetBoolean()).IsEqualTo(valid);
            passes &= valid;
        }

        await Assert.That(result.Code).IsEqualTo(passes ? 0 : 1);
        var table = await RunAsync(["check"]);
        foreach (var school in Schools.All)
        {
            await Assert.That(table.Output).Contains(school.Key);
        }
    }

    [Test]
    [Arguments("traditional", PatternTheme.Traditional)]
    [Arguments("managed-code", PatternTheme.ManagedCode)]
    [Arguments("managed-code-soft", PatternTheme.ManagedCodeSoft)]
    [Arguments("kupala-night", PatternTheme.KupalaNight)]
    [Arguments("steppe-and-sky", PatternTheme.SteppeAndSky)]
    [Arguments("poppies", PatternTheme.Poppies)]
    [Arguments("carpathian-forest", PatternTheme.CarpathianForest)]
    [Arguments("mono", PatternTheme.Mono)]
    public async Task DrawingOptionsMatchBetweenCliBatchAndLibrary(string theme, PatternTheme color)
    {
        var expected = PatternGenerator.Generate("Соломія", new PatternOptions
        {
            Style = PatternStyle.Natural,
            Theme = color,
            Roundness = 0.37,
            Calm = 0.61,
            Shape = PatternShape.Card,
        });
        var result = await RunAsync(["generate", "Соломія", "--shape", "card", "--style", "natural", "--roundness", "0.37",
            "--calm", "0.61", "--theme", theme, "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(0);
        await Assert.That(File.ReadAllText(Path.Combine(Output, "Соломія-card.svg"))).IsEqualTo(expected.Svg);

        var compact = theme.Replace("-", "", StringComparison.Ordinal);
        result = await RunAsync(["batch", "-", "--json"], $$"""
            [{"name":"Соломія","shape":"card","theme":"{{compact}}","style":"natural","roundness":0.37,"calm":0.61}]
            """);
        await Assert.That(result.Code).IsEqualTo(0);
        using var batch = JsonDocument.Parse(result.Output);
        await Assert.That(batch.RootElement[0].GetProperty("svg").GetString()).IsEqualTo(expected.Svg);
    }

    [Test]
    public async Task CheckMeasuresBothStyles()
    {
        var result = await RunAsync(["check", "--school", "hutsul", "--json"]);
        await Assert.That(result.Code).IsEqualTo(0);
        using var doc = JsonDocument.Parse(result.Output);
        foreach (var row in doc.RootElement.EnumerateArray())
        {
            var styles = row.GetProperty("styles");
            await Assert.That(styles.GetArrayLength()).IsEqualTo(2);
            await Assert.That(styles[0].GetProperty("style").GetString()).IsEqualTo("abstract");
            await Assert.That(styles[1].GetProperty("style").GetString()).IsEqualTo("natural");
            foreach (var value in styles[1].GetProperty("colorDifference").EnumerateObject())
            {
                await Assert.That(value.Value.GetDouble()).IsGreaterThanOrEqualTo(AccessibilityReport.MinimumColorDifference);
            }
        }
    }

    [Test]
    [Arguments("--style", "photo")]
    [Arguments("--figure", "oval")]
    [Arguments("--roundness", "NaN")]
    [Arguments("--calm", "2")]
    public async Task InvalidDrawingSettingsDoNotCreateFiles(string option, string value)
    {
        var result = await RunAsync(["generate", "Соломія", option, value, "--output", Output]);
        await Assert.That(result.Code).IsEqualTo(2);
        await Assert.That(_directory.GetFiles()).IsEmpty();
    }
}
