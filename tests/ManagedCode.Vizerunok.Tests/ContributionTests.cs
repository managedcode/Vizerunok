using System.Globalization;
using System.Text.Json.Nodes;

namespace ManagedCode.Vizerunok.Tests;

public sealed class ContributionTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("vizerunok-folder-");

    private static string Catalogue() =>
        Path.GetFullPath("../../../../../src/ManagedCode.Vizerunok/patterns", AppContext.BaseDirectory);

    private string Example(bool modern = false)
    {
        var path = _temp.CreateSubdirectory(modern ? "test-modern" : "test-pattern").FullName;
        var template = modern ? Path.Combine(AppContext.BaseDirectory, "Fixtures", "test-modern") : Path.Combine(Catalogue(), "_template");
        var dir = Directory.CreateDirectory(Path.Combine(path, "motifs"));
        foreach (var motif in Directory.GetFiles(Path.Combine(template, "motifs")))
            File.Copy(motif, Path.Combine(dir.FullName, Path.GetFileName(motif)));
        File.WriteAllText(Path.Combine(path, "pattern.json"), File.ReadAllText(Path.Combine(template, "pattern.json"))
            .Replace("volyn-example", "test-pattern", StringComparison.Ordinal));
        return path;
    }

    private static void Edit(string file, Action<JsonNode> edit)
    {
        var node = JsonNode.Parse(File.ReadAllText(file))!;
        edit(node);
        File.WriteAllText(file, node.ToJsonString());
    }

    private static void EditField(string folder, string field, string? value) =>
        Edit(Path.Combine(folder, "pattern.json"), root =>
        {
            var keys = field.Split('.');
            var parent = keys[..^1].Aggregate(root, (node, key) => node[key]!);
            if (value is null) parent.AsObject().Remove(keys[^1]);
            else parent[keys[^1]] = JsonNode.Parse(value);
        });

    private string RecordedExample(int year = 2018)
    {
        var folder = Example();
        Edit(Path.Combine(folder, "pattern.json"), root =>
        {
            root["acceptance"]!["status"] = "recorded";
            root["acceptance"]!["earliest"]!["year"] = year;
            root["sources"] = new JsonArray(root["sources"]![0]!.DeepClone());
            root["sources"]![0]!["kind"] = "News";
            foreach (var field in new[] { "place", "technique", "colors" })
                root[field]!["sources"] = new JsonArray("s1");
        });
        return folder;
    }

    private static async Task<(int Exit, string Error)> RunAsync(string command, string path)
    {
        using var errors = new StringWriter(CultureInfo.InvariantCulture);
        var code = await Cli.Program.RunAsync([command, path], Stream.Null, TextWriter.Null, errors);
        return (code, errors.ToString());
    }

    [Test]
    public async Task EveryFolderIsEmbeddedWithFootnotesAndProvenance()
    {
        var keys = Directory.GetDirectories(Catalogue()).Select(p => Path.GetFileName(p))
            .Where(k => k != "_template").Order(StringComparer.Ordinal);
        await Assert.That(Schools.All.Select(s => s.Key).Order(StringComparer.Ordinal).SequenceEqual(keys)).IsTrue();
        foreach (var school in Schools.All)
        {
            var ids = school.Bibliography.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
            await Assert.That(school.History.All(f => f.Sources.Count > 0 && f.Sources.All(ids.Contains))).IsTrue();
            await Assert.That(school.Motifs.All(m => m.Sources.Count > 0 && m.Sources.All(ids.Contains))).IsTrue();
            await Assert.That(school.Citations["usage"].All(ids.Contains)).IsTrue();
            if (school.Group == PatternGroup.Historical)
            {
                await Assert.That(school.Evidence.Status is "documented" or "recorded").IsTrue();
                var latest = school.Evidence.RecordedLater ? DateTime.UtcNow.Year : 1949;
                await Assert.That(school.Evidence.Earliest?.Year is int year && year != 0 && year <= latest).IsTrue();
                await Assert.That(school.Evidence is { Author: null, Created: null, Basis: null, Rights: null }).IsTrue();
            }
            else
            {
                await Assert.That(school.Evidence is { Status: "modern", Earliest: null, Author: not null, Created: not null, Basis: not null, Rights: not null }).IsTrue();
            }
            await Assert.That(school.Motifs.Count).IsGreaterThanOrEqualTo(5);
            await Assert.That(school.Bibliography.Where(s => s.Kind != SourceKind.Wikipedia)
                .Select(s => s.Url).Distinct().Count()).IsGreaterThanOrEqualTo(school.Evidence.RecordedLater ? 1 : 2);
        }
        await Assert.That(Schools.Get("volyn").Wikipedia!.Host).IsEqualTo("uk.wikipedia.org");
    }

    [Test]
    [Arguments("""{"author":"Natalia Bendiuk"}""", "missing english.title")]
    [Arguments("""{"title":"Flower symbolism"}""", "missing english.author")]
    [Arguments("""{"title":"Flower symbolism on Волинь"}""", "english.title: use English, without Cyrillic")]
    [Arguments("""{"title":"Flower symbolism","author":"123"}""", "english.author: include at least one Latin letter")]
    [Arguments("""{"extra":"Unknown"}""", "english.extra: unknown field")]
    [Arguments("{}", "english: supply a title or author")]
    public async Task InvalidEnglishSourceNamesIdentifyTheField(string english, string expected)
    {
        var folder = Example();
        Edit(Path.Combine(folder, "pattern.json"), root => root["sources"]![0]!["english"] = JsonNode.Parse(english));
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains("sources[0]");
        await Assert.That(result.Error).Contains(expected);
    }

    [Test]
    [Arguments(null, "missing short")]
    [Arguments("""{"en":"flowers"}""", "missing uk")]
    [Arguments("""{"uk":"квіти"}""", "missing en")]
    [Arguments("""{"uk":"квіти","en":"  "}""", "non-empty")]
    [Arguments("""{"uk":"квіти.","en":"flowers"}""", "final full stop")]
    [Arguments("""{"uk":"квіти","en":"flowers."}""", "final full stop")]
    [Arguments("""{"uk":"квіти X","en":"flowers"}""", "without foreign letters")]
    [Arguments("""{"uk":"квіти","en":"flowers Ж"}""", "without Cyrillic")]
    [Arguments("""{"uk":"квіти","en":"a123456789a123456789a123456789a123456789a123456789a123456789x"}""", "at most 60")]
    public async Task ShortPhrasesRequireBothLanguages(string? phrase, string error)
    {
        var folder = Example();
        EditField(folder, "short", phrase);
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains(error);
    }

    [Test]
    public async Task PolissiaUsesSolidRedOnWhiteWithDarkAndBlueDetails()
    {
        foreach (var paint in Schools.Get("polissia").Art.Palettes)
        {
            await Assert.That(paint.Ground).IsEqualTo("#ffffff");
            await Assert.That(paint.Main).IsEqualTo("#b21026");
            await Assert.That(paint.Accent).IsEqualTo("#7f93c9");
            await Assert.That(paint.Second is "#171512" or "#143666").IsTrue();
            await Assert.That(paint.Line).IsEqualTo(paint.Second);
        }
    }

    [Test]
    [Arguments("stitch", "palettes")]
    [Arguments("weave", "naturalPalettes")]
    [Arguments("bead", "managedPalettes")]
    public async Task CountedPalettesRejectPaleBlendsBetweenRedAndWhite(string pen, string set)
    {
        var folder = Example();
        Edit(Path.Combine(folder, "pattern.json"), node =>
        {
            node["pen"] = pen;
            var palette = node["palettes"]!.DeepClone();
            palette[0]!["second"] = "#ffb3c0";
            node[set] = palette;
        });
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsNotEqualTo(0);
        await Assert.That(result.Error).Contains("pale tint");
    }

    [Test]
    public async Task NewFolderWorksBeforeRebuildAndUsesTheEditedGeometry()
    {
        var folder = Example();
        await Assert.That((await RunAsync("validate", folder)).Exit).IsEqualTo(0);
        await Assert.That((await RunAsync("preview", folder)).Exit).IsEqualTo(0);
        var paths = new[] { "tile", "band", "repeat" }.Select(s => Path.Combine(folder, "preview", s)).ToArray();
        foreach (var path in paths)
        {
            await Assert.That(File.ReadAllText(path + ".txt")).Contains("--school test-pattern");
            await Assert.That(File.ReadAllText(path + ".en.txt")).Contains("Volyn embroidery");
        }
        var svg = paths[0] + ".svg";
        var first = File.ReadAllText(svg);
        foreach (var path in Directory.GetFiles(Path.Combine(folder, "motifs")))
            Edit(path, m => m["drawing"] = JsonNode.Parse("""{"grid":["010","121","010"]}"""));
        await Assert.That((await RunAsync("preview", folder)).Exit).IsEqualTo(0);
        await Assert.That(File.ReadAllText(svg)).IsNotEqualTo(first);
        Edit(Path.Combine(folder, "pattern.json"), p => p["pen"] = "bead");
        await Assert.That((await RunAsync("preview", folder)).Exit).IsEqualTo(0);
        await Assert.That(File.ReadAllText(svg)).Contains("a3.68");
        await Assert.That(Schools.All.Any(s => s.Key == "test-pattern")).IsFalse();
    }

    [Test]
    [Arguments("documented")]
    [Arguments("recorded")]
    public async Task ATranscriptionNeedsOnlyADataEdit(string status)
    {
        var path = status == "recorded" ? RecordedExample() : Example();
        Edit(Path.Combine(path, "motifs", "01.json"), m =>
        {
            var source = m["provenance"]!;
            source["kind"] = "transcription";
            source["publication"] = "Test catalogue";
            source["plate"] = "2";
            source["place"] = JsonNode.Parse("""{"uk":"Волинь","en":"Volyn"}""");
            source["date"] = JsonNode.Parse("""{"uk":"Кінець дев’ятнадцятого століття","en":"Late nineteenth century"}""");
        });
        var motif = PatternReader.Folder(path).Motifs[0];
        await Assert.That(motif.Provenance.Plate).IsEqualTo("2");
        await Assert.That((await RunAsync("validate", path)).Exit).IsEqualTo(0);
    }

    [Test]
    [Arguments("sources", "sources")]
    [Arguments("single", "sources")]
    [Arguments("region", "region")]
    [Arguments("translation", "uk")]
    [Arguments("mixed", "en")]
    [Arguments("author", "community")]
    [Arguments("credit", "acceptance.author: unknown field")]
    [Arguments("scene", "repeatable")]
    [Arguments("recent", "inventions")]
    [Arguments("late", "1950")]
    [Arguments("review", "1950")]
    [Arguments("register", "earliest")]
    [Arguments("fact", "history")]
    [Arguments("missing", "5 motifs")]
    [Arguments("schemes", "schemeSources")]
    [Arguments("revival", "revival")]
    [Arguments("object", "object")]
    [Arguments("mismatch", "URL")]
    [Arguments("palette", "ground")]
    [Arguments("provenance", "provenance")]
    [Arguments("extra", "unknown field")]
    [Arguments("transcription", "inventory")]
    [Arguments("motif", "unknown source")]
    [Arguments("subject", "subject")]
    [Arguments("any", "subject")]
    [Arguments("grid", "cell")]
    [Arguments("vector", "shape")]
    public async Task BadContributionsFailWithLocation(string problem, string expected)
    {
        var folder = Example();
        var pattern = Path.Combine(folder, "pattern.json");
        var motif = Path.Combine(folder, "motifs", "01.json");
        var file = problem is "mismatch" or "provenance" or "extra" or "transcription" or "motif" or "grid" or "vector" or "subject" or "any" ? motif : pattern;
        if (problem == "missing") File.Delete(motif);
        else Edit(file, node =>
        {
            switch (problem)
            {
                case "subject": node.AsObject().Remove("subject"); break;
                case "any": node["subject"] = "Any"; break;
                case "sources": node["sources"] = new JsonArray(); break;
                case "single":
                    node["sources"]!.AsArray().RemoveAt(3);
                    node["sources"]!.AsArray().RemoveAt(1);
                    break;
                case "region": node.AsObject().Remove("region"); break;
                case "translation": node["usage"]!.AsObject().Remove("uk"); break;
                case "mixed": node["title"]!["en"] = "Some вишивка"; break;
                case "author": node["acceptance"]!["singleAuthor"] = true; break;
                case "credit": node["acceptance"]!["author"] = "artist"; break;
                case "scene": node["acceptance"]!["repeatable"] = false; break;
                case "recent": node["acceptance"]!["recentInvention"] = true; break;
                case "late": node["acceptance"]!["earliest"]!["year"] = 1950; break;
                case "review": node["acceptance"]!["status"] = "review"; break;
                case "register": node["sources"]![0]!["kind"] = "Register"; break;
                case "fact": node["history"]![0]!["sources"] = new JsonArray(); break;
                case "schemes": node["schemeSources"] = new JsonArray(); break;
                case "object": node["acceptance"]!["object"] = "portrait"; break;
                case "revival":
                    node["acceptance"]!["revival"] = true;
                    node["acceptance"]!["continuesHistoricalObjects"] = false;
                    break;
                case "mismatch": node["provenance"]!["url"] = node["provenance"]!["url"]!.GetValue<string>() + "#page=99"; break;
                case "palette": node["palettes"]![0]!["main"] = "#ffffff"; break;
                case "provenance": node.AsObject().Remove("provenance"); break;
                case "extra": node["provenance"]!["extra"] = true; break;
                case "transcription": node["provenance"]!["kind"] = "transcription"; break;
                case "motif": node["sources"]![0] = "unknown"; break;
                case "grid": node["drawing"]!["grid"]![0] = "000090000"; break;
                case "vector": node["drawing"] = JsonNode.Parse("""{"parts":[{"shape":"unknown","role":1,"args":[]}]}"""); break;
            }
        });
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains(Path.GetFileName(file));
        await Assert.That(result.Error).Contains(expected);
    }

    [Test]
    public async Task ModernDesignCarriesItsCreditIntoBothStoriesAndMixes()
    {
        var path = Example(modern: true);
        var school = PatternReader.Folder(path);
        await Assert.That(school.Group).IsEqualTo(PatternGroup.Modern);
        await Assert.That(school.Evidence.Earliest).IsNull();
        await Assert.That(school.Evidence.Author!.English).IsEqualTo("Test Studio");
        await Assert.That(school.Evidence.Created).IsEqualTo(2023);
        await Assert.That(school.Evidence.Basis!.Ukrainian).IsEqualTo("Вишневий цвіт.");
        await Assert.That(school.Evidence.Rights!.English).Contains("permits publication");
        await Assert.That(school.Citations["author"].Single()).IsEqualTo("design");
        await Assert.That(school.Citations["basis"].Single()).IsEqualTo("plant");
        await Assert.That(school.Motifs.All(m => m.Provenance.Kind == "original")).IsTrue();
        await Assert.That((await RunAsync("validate", path)).Exit).IsEqualTo(0);
        await Assert.That((await RunAsync("preview", path)).Exit).IsEqualTo(0);
        var preview = Path.Combine(path, "preview", "tile");
        var english = File.ReadAllText(preview + ".en.txt");
        var ukrainian = File.ReadAllText(preview + ".txt");
        await Assert.That(english).Contains("Modern pattern · Test courtyard");
        await Assert.That(english).Contains("Test Studio in 2023");
        await Assert.That(english).Contains("Cherry blossom");
        await Assert.That(english).Contains("--school test-modern");
        await Assert.That(english).DoesNotContain("interpretation of the tradition");
        await Assert.That(ukrainian).Contains("Сучасний візерунок · Пробне подвір’я");
        await Assert.That(ukrainian).Contains("Пробна майстерня, 2023");
        await Assert.That(ukrainian).Contains("Вишневий цвіт");
        await Assert.That(ukrainian).DoesNotContain("інтерпретація традиції");

        var historical = PatternReader.Folder(Example());
        var mix = PatternGenerator.Draw("Lada", "lada", [historical, school],
            new() { Schools = [historical.Key, school.Key], Shape = PatternShape.Cover }, grouped: false);
        var story = mix.Explain();
        await Assert.That(story).Contains("Historical pattern");
        await Assert.That(story).Contains("Test Studio in 2023");
        await Assert.That(story).Contains("Cherry blossom");
        await Assert.That(story).Contains("https://example.org/cherry");
        await Assert.That(mix.Explain(PatternLanguage.Ukrainian)).Contains("Історичний візерунок");
        await Assert.That(mix.Explain(PatternLanguage.Ukrainian)).Contains("Пробна майстерня");
    }

    [Test]
    public async Task AddingAModernSchoolDoesNotChangeNameOrFigureSelection()
    {
        var modern = PatternReader.Folder(Example(modern: true));
        var school = PatternReader.Folder(Example());
        School[] historical = [school, school with { Key = "another-school" }];
        School[] expanded = [modern, .. historical];
        foreach (var figure in Enum.GetValues<PatternFigure>())
        {
            var before = Schools.Candidates(historical, figure);
            await Assert.That(Schools.Candidates(expanded, figure).SequenceEqual(before)).IsTrue();
        }
        foreach (var name in new[] { "lada", "київ", "garden", "test", "example", "ruta" })
        {
            await Assert.That(Schools.Choose(name, expanded)).IsEqualTo(Schools.Choose(name, historical));
        }
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        Cli.Reports.ListSchools(output, expanded, PatternLanguage.English, json: true, PatternGroup.Modern);
        var row = JsonNode.Parse(output.ToString())!.AsArray().Single()!;
        await Assert.That(row["group"]!.GetValue<string>()).IsEqualTo("modern");
        await Assert.That(row["key"]!.GetValue<string>()).IsEqualTo(modern.Key);
    }

    [Test]
    [Arguments("acceptance.author", null)]
    [Arguments("acceptance.author.en", "\"  \"")]
    [Arguments("acceptance.author.sources", "[]")]
    [Arguments("acceptance.author.year", "2020")]
    [Arguments("acceptance.year", null)]
    [Arguments("acceptance.year", "2022.5")]
    [Arguments("acceptance.year", "0")]
    [Arguments("acceptance.year", "9999")]
    [Arguments("acceptance.basis", null)]
    [Arguments("acceptance.basis.uk", null)]
    [Arguments("acceptance.basis.sources", """["unknown"]""")]
    [Arguments("acceptance.rights", null)]
    [Arguments("acceptance.rights.uk", "\" \"")]
    [Arguments("acceptance.rights.sources", """["design"]""")]
    [Arguments("acceptance.earliest", "{}")]
    [Arguments("acceptance.singleAuthor", "false")]
    [Arguments("acceptance._comment", "null")]
    [Arguments("acceptance.repeatable", "false")]
    [Arguments("acceptance.object", "\"unknown\"")]
    [Arguments("acceptance.other", "true")]
    [Arguments("other", "true")]
    [Arguments("place", null)]
    public async Task ModernFileRequiresExactlyTheCreditedFields(string field, string? value)
    {
        var folder = Example(modern: true);
        EditField(folder, field, value);
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains("pattern.json");
        await Assert.That(result.Error).Contains(field.Split('.')[^1]);
    }

    [Test]
    public async Task ModernRequiresTwoNonWikipediaPagesAndAnExactOriginalSource()
    {
        var folder = Example(modern: true);
        Edit(Path.Combine(folder, "motifs", "01.json"), motif => motif["provenance"]!["url"] = "https://example.org/other");
        await Assert.That((await RunAsync("validate", folder)).Error).Contains("cite this URL");
        Edit(Path.Combine(folder, "pattern.json"), root =>
        {
            var source = root["sources"]![0]!;
            source["kind"] = "Wikipedia";
            source["url"] = "https://en.wikipedia.org/wiki/Garden";
        });
        await Assert.That((await RunAsync("validate", folder)).Error).Contains("besides Wikipedia");
    }

    [Test]
    [Arguments("documented")]
    [Arguments("recorded")]
    public async Task HistoricalEntriesCannotUseOriginalDrawings(string status)
    {
        var path = status == "recorded" ? RecordedExample() : Example();
        Edit(Path.Combine(path, "motifs", "01.json"), motif => motif["provenance"]!["kind"] = "original");
        var result = await RunAsync("validate", path);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains("01.json.provenance.kind");
        await Assert.That(result.Error).Contains("original");
    }

    [Test]
    public async Task OneLaterAccountEntersHistoricalSelectionListsAndStories()
    {
        var path = RecordedExample();
        var result = await RunAsync("validate", path);
        await Assert.That(result.Exit).IsEqualTo(0).Because(result.Error);
        var school = PatternReader.Folder(path);
        await Assert.That(school.Bibliography.Single().Kind).IsEqualTo(SourceKind.News);
        await Assert.That(school.Evidence.RecordedLater).IsTrue();
        await Assert.That(school.Evidence.Earliest!.Year).IsEqualTo(2018);
        await Assert.That(school.Group).IsEqualTo(PatternGroup.Historical);
        var modern = PatternReader.Folder(Example(modern: true));
        School[] entries = [modern, school];
        await Assert.That(Schools.Choose("lada", entries)).IsEqualTo(school);
        await Assert.That(Schools.Candidates(entries, PatternFigure.Any).Single()).IsEqualTo(school);
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        Cli.Reports.ListSchools(output, entries, PatternLanguage.English, json: true, PatternGroup.Historical);
        var row = JsonNode.Parse(output.ToString())!.AsArray().Single()!;
        await Assert.That(row["key"]!.GetValue<string>()).IsEqualTo(school.Key);
        await Assert.That(row["group"]!.GetValue<string>()).IsEqualTo("historical");

        var mix = PatternGenerator.Draw("Lada", "lada", entries,
            new() { Schools = [modern.Key, school.Key], Shape = PatternShape.Cover }, grouped: false);
        var english = mix.Explain(PatternLanguage.English);
        var ukrainian = mix.Explain(PatternLanguage.Ukrainian);
        await Assert.That(english).Contains("written down in 2018");
        await Assert.That(english).DoesNotContain("before 1950");
        await Assert.That(ukrainian).Contains("записано 2018 року");
        await Assert.That(ukrainian).DoesNotContain("до 1950");
    }

    [Test]
    [Arguments(1900)]
    [Arguments(1950)]
    [Arguments(null)]
    public async Task RecordedStatusAllowsEarlierAccountsAndTheCurrentYear(int? year)
    {
        var date = year ?? DateTime.UtcNow.Year;
        var school = PatternReader.Folder(RecordedExample(date));
        await Assert.That(school.Evidence.RecordedLater).IsTrue();
        await Assert.That(school.Evidence.Earliest!.Year).IsEqualTo(date);
    }

    [Test]
    [Arguments("acceptance.earliest", null)]
    [Arguments("acceptance.earliest.year", null)]
    [Arguments("acceptance.earliest.year", "null")]
    [Arguments("acceptance.earliest.year", "0")]
    [Arguments("acceptance.earliest.year", "9999")]
    [Arguments("acceptance.earliest.sources", "[]")]
    [Arguments("acceptance.repeatable", "false")]
    [Arguments("acceptance.singleAuthor", "true")]
    [Arguments("acceptance.recentInvention", "true")]
    [Arguments("acceptance.author", "{}")]
    [Arguments("acceptance.object", "\"portrait\"")]
    [Arguments("sources", "[]")]
    public async Task InvalidRecordedEntriesIdentifyFileAndField(string field, string? value)
    {
        var folder = RecordedExample();
        EditField(folder, field, value);
        var result = await RunAsync("validate", folder);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains("pattern.json");
        await Assert.That(result.Error).Contains(field.Split('.')[^1]);
    }

    [Test]
    [Arguments("wikipedia", "pattern.json.sources")]
    [Arguments("link", "pattern.json.sources[0].url")]
    [Arguments("citation", "pattern.json.acceptance.earliest.sources")]
    public async Task ARecordedAccountNeedsACitedNonWikipediaLink(string issue, string location)
    {
        var path = issue == "citation" ? Example() : RecordedExample();
        Edit(Path.Combine(path, "pattern.json"), root =>
        {
            if (issue == "citation")
            {
                root["acceptance"]!["status"] = "recorded";
                root["acceptance"]!["earliest"]!["sources"] = new JsonArray("s3");
            }
            else if (issue == "wikipedia")
            {
                root["sources"]![0]!["kind"] = "Wikipedia";
                root["sources"]![0]!["url"] = "https://uk.wikipedia.org/wiki/Volyn";
            }
            else root["sources"]![0]!["url"] = "relative.pdf";
        });
        var result = await RunAsync("validate", path);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains(location);
    }

    [Test]
    [Arguments("documented", "gingerbread", "пряники")]
    [Arguments("recorded", "gingerbread", "пряники")]
    [Arguments("modern", "gingerbread", "пряники")]
    [Arguments("documented", "facades", "фасади")]
    [Arguments("recorded", "facades", "фасади")]
    [Arguments("modern", "facades", "фасади")]
    public async Task EveryStatusSharesTheSameObjectNames(string status, string key, string ukrainian)
    {
        var path = status == "recorded" ? RecordedExample() : Example(modern: status == "modern");
        Edit(Path.Combine(path, "pattern.json"), root => root["acceptance"]!["object"] = key);
        var evidence = PatternReader.Folder(path).Evidence;
        await Assert.That(evidence.ObjectType).IsEqualTo(key);
        await Assert.That(evidence.ObjectName.English).IsEqualTo(key);
        await Assert.That(evidence.ObjectName.Ukrainian).IsEqualTo(ukrainian);
        await Assert.That(evidence.RecordedLater).IsEqualTo(status == "recorded");
    }

    [Test]
    [Arguments("Geometric", PatternSubject.Geometric)]
    [Arguments("Plants", PatternSubject.Plants)]
    [Arguments("Animals", PatternSubject.Animals)]
    [Arguments("Things", PatternSubject.Things)]
    public async Task ASubjectIsIndependentOfFigure(string subject, PatternSubject expected)
    {
        var path = Example();
        Edit(Path.Combine(path, "motifs", "01.json"), motif => motif["subject"] = subject);
        var motifs = PatternReader.Folder(path).Motifs;
        await Assert.That(motifs[0].Figure).IsEqualTo(PatternFigure.Triangular);
        await Assert.That(motifs[0].Subject).IsEqualTo(expected);
    }

    [Test]
    [Arguments("\"Birds\"")]
    [Arguments("\"plants\"")]
    [Arguments("\"Plants, Animals\"")]
    [Arguments("1")]
    [Arguments("null")]
    public async Task InvalidSubjectsIdentifyTheMotifAndField(string value)
    {
        var path = Example();
        Edit(Path.Combine(path, "motifs", "01.json"), motif => motif["subject"] = JsonNode.Parse(value));
        var result = await RunAsync("validate", path);
        await Assert.That(result.Exit).IsEqualTo(1);
        await Assert.That(result.Error).Contains("01.json.subject");
    }

    [Test]
    [Arguments(48, 48, 48, 16, true)]
    [Arguments(49, 3, 3, 3, false)]
    [Arguments(48, 48, 48, 17, false)]
    public async Task PolygonLimitsCoverAllVersionsAndVariants(int first, int second, int third, int last, bool valid)
    {
        var path = Example(modern: true);
        static JsonObject Polygon(int count)
        {
            var args = new JsonArray();
            for (var i = 0; i < count; i++)
            {
                var angle = 2 * Math.PI * i / count;
                args.Add(8 * Math.Cos(angle));
                args.Add(8 * Math.Sin(angle));
            }
            return new JsonObject { ["shape"] = "polygon", ["role"] = 1, ["args"] = args };
        }
        Edit(Path.Combine(path, "motifs", "01.json"), motif =>
        {
            motif["drawing"] = new JsonObject { ["parts"] = new JsonArray(Polygon(first), Polygon(second)) };
            motif["versions"] = new JsonObject { ["small"] = new JsonObject { ["parts"] = new JsonArray(Polygon(third)) } };
            motif["variants"] = new JsonArray(new JsonObject { ["parts"] = new JsonArray(Polygon(last)), ["notes"] = new JsonArray() });
            motif["choices"] = JsonNode.Parse("""{"Side":0,"Any":0}""");
        });
        var result = await RunAsync("validate", path);
        await Assert.That(result.Exit).IsEqualTo(valid ? 0 : 1).Because(result.Error);
        if (!valid)
        {
            await Assert.That(result.Error).Contains("01.json");
            await Assert.That(result.Error).Contains("construct the motif instead of tracing a photograph");
        }
    }

    [Test]
    [Arguments("grid", "10111/10100/11111/00101/11101", true)]
    [Arguments("blocks", "11101/00101/11111/10100/10111", true)]
    [Arguments("weave", "20222/20200/22222/00202/22202", true)]
    [Arguments("grid", "1100111111/1100111111/1100110000/1100110000/1111111111/1111111111/0000110011/0000110011/1111110011/1111110011", true)]
    [Arguments("grid", "12111/12122/11111/22121/11121", true)]
    [Arguments("grid", "0010000/0100010/0010101/0001000/1010100/0100010/0000100", true)]
    [Arguments("grid", "00100/00100/11111/00100/00100", false)]
    [Arguments("grid", "10001/01010/00100/01010/10001", false)]
    [Arguments("grid", "10111/10100/11111/00101/01101", false)]
    [Arguments("grid", "0001000/0001100/0101000/1111111/0001010/0011000/0001000", false)]
    public async Task OnlyChiralQuarterTurnsWithHookedArmsAreRejected(string shape, string rows, bool hooked)
    {
        var path = Example(modern: true);
        Edit(Path.Combine(path, "motifs", "01.json"), motif =>
        {
            var grid = new JsonArray();
            foreach (var row in rows.Split('/')) grid.Add(row);
            motif["drawing"] = shape == "grid" ? new JsonObject { ["grid"] = grid }
                : new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["shape"] = shape, ["rows"] = grid }) };
        });
        if (hooked)
            await Assert.That(() => PatternReader.Folder(path)).Throws<InvalidDataException>().WithMessageContaining("swastika");
        else
            await Assert.That(PatternReader.Folder(path).Motifs.Count).IsEqualTo(5);
    }

    public void Dispose() => _temp.Delete(recursive: true);
}
