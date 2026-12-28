using System.Globalization;
using System.Text.Json.Nodes;

namespace ManagedCode.Vizerunok.Tests;

public sealed class ContributionTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("vizerunok-folder-");

    private static string Catalogue() =>
        Path.GetFullPath("../../../../../src/ManagedCode.Vizerunok/patterns", AppContext.BaseDirectory);

    private string Example()
    {
        var path = _temp.CreateSubdirectory("test-pattern").FullName;
        var template = Path.Combine(Catalogue(), "_template");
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
            await Assert.That(school.Evidence.Status).IsEqualTo("documented");
            await Assert.That(school.Evidence.Earliest is { Year: < 1950 }).IsTrue();
            await Assert.That(school.Motifs.Count).IsGreaterThanOrEqualTo(5);
            await Assert.That(school.Bibliography.Where(s => s.Kind != SourceKind.Wikipedia)
                .Select(s => s.Url).Distinct().Count()).IsGreaterThanOrEqualTo(2);
        }
        await Assert.That(Schools.Get("volyn").Wikipedia!.Host).IsEqualTo("uk.wikipedia.org");
    }

    [Test]
    public async Task PolissiaUsesSolidRedOnWhiteWithDarkDetails()
    {
        foreach (var paint in Schools.Get("polissia").Art.Palettes)
        {
            await Assert.That(paint.Ground).IsEqualTo("#ffffff");
            await Assert.That(paint.Main).IsEqualTo("#b21026");
            await Assert.That(paint.Accent).IsEqualTo(paint.Main);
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
    public async Task ATranscriptionNeedsOnlyADataEdit()
    {
        var path = Example();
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
    [Arguments("transcription", "inventory")]
    [Arguments("motif", "unknown source")]
    [Arguments("grid", "cell")]
    [Arguments("vector", "shape")]
    public async Task BadContributionsFailWithLocation(string problem, string expected)
    {
        var folder = Example();
        var pattern = Path.Combine(folder, "pattern.json");
        var motif = Path.Combine(folder, "motifs", "01.json");
        var file = problem is "mismatch" or "provenance" or "transcription" or "motif" or "grid" or "vector" ? motif : pattern;
        if (problem == "missing") File.Delete(motif);
        else Edit(file, node =>
        {
            switch (problem)
            {
                case "sources": node["sources"] = new JsonArray(); break;
                case "single":
                    node["sources"]!.AsArray().RemoveAt(3);
                    node["sources"]!.AsArray().RemoveAt(1);
                    break;
                case "region": node.AsObject().Remove("region"); break;
                case "translation": node["usage"]!.AsObject().Remove("uk"); break;
                case "mixed": node["title"]!["en"] = "Some вишивка"; break;
                case "author": node["acceptance"]!["singleAuthor"] = true; break;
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

    public void Dispose() => _temp.Delete(recursive: true);
}
