using System.Text.Json.Nodes;

namespace ManagedCode.Vizerunok.Tests;

public sealed partial class ContributionTests : IDisposable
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
