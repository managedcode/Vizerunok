using System.Collections.ObjectModel;
using System.Text.Json;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal sealed partial class PatternReader
{
    private readonly Dictionary<string, PatternSource> _sources = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyList<string>> _citations = new(StringComparer.Ordinal);
    private readonly SortedDictionary<int, (LocalizedText Name, LocalizedText Label)> _terms = [];

    internal static ReadOnlyCollection<School> Embedded()
    {
        var assembly = typeof(PatternReader).Assembly;
        var files = assembly.GetManifestResourceNames().ToDictionary(n => n.Replace('\\', '/'), StringComparer.Ordinal);
        var schools = files.Keys.Where(n => n.StartsWith("patterns/", StringComparison.Ordinal))
            .GroupBy(n => n.Split('/')[1], StringComparer.Ordinal)
            .Select(g => new PatternReader().Read(g.Key, g, file => assembly.GetManifestResourceStream(files[file])!))
            .OrderBy(s => s.Art.Order).ThenBy(s => s.Key, StringComparer.Ordinal).ToList();
        return schools.AsReadOnly();
    }

    internal static School Folder(string folder)
    {
        var dir = new DirectoryInfo(folder);
        var path = Path.Combine(dir.FullName, "pattern.json");
        var motifs = Path.Combine(dir.FullName, "motifs");
        if (!File.Exists(path)) throw new InvalidDataException($"{path}: missing pattern.json");
        if (!Directory.Exists(motifs)) throw new InvalidDataException($"{motifs}: missing motifs directory");
        return new PatternReader().Read(dir.Name, Directory.EnumerateFiles(motifs, "*.json").Prepend(path), File.OpenRead);
    }

    private static T Parse<T>(string file, Func<string, Stream> open, Func<Field, T> read)
    {
        try
        {
            using var stream = open(file);
            using var doc = JsonDocument.Parse(stream, new JsonDocumentOptions
            {
                AllowDuplicateProperties = false,
            });
            return read(new Field(doc.RootElement, file));
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{file}, line {ex.LineNumber + 1}, byte {ex.BytePositionInLine + 1}: {ex.Message}", ex);
        }
    }

    private School Read(string folder, IEnumerable<string> files, Func<string, Stream> open)
    {
        var names = files.ToArray();
        var pattern = names.SingleOrDefault(f => Path.GetFileName(f) == "pattern.json" && Path.GetFileName(Path.GetDirectoryName(f)) == folder)
            ?? throw new InvalidDataException($"{folder}/pattern.json: missing pattern.json");
        return Parse(pattern, open, root =>
        {
            var key = root["key"].Key();
            if (key == "volyn-example" && folder != "_template") throw root["key"].Error("replace the template key");
            if (key != folder && folder != "_template") throw root["key"].Error($"must match folder '{folder}'");
            foreach (var source in root["sources"].Items(2))
            {
                var id = source["id"].Key();
                var kind = source["kind"].EnumValue<SourceKind>();
                var url = source["url"].Link();
                var wikipedia = url.Host.EndsWith(".wikipedia.org", StringComparison.OrdinalIgnoreCase);
                if (wikipedia != (kind == SourceKind.Wikipedia)) throw source.Error("Wikipedia URL and source kind disagree");
                var author = source["author"];
                var year = source["year"];
                var record = new PatternSource(id, source["title"].Text(), author.IsNull ? null : author.Text(),
                    year.IsNull ? null : year.Int(1, DateTime.UtcNow.Year), kind, url, source["supports"].Bilingual());
                if (!_sources.TryAdd(id, record)) throw source.Error($"duplicate source id '{id}'");
            }
            if (_sources.Values.Where(s => s.Kind != SourceKind.Wikipedia).Select(s => s.Url).Distinct().Count() < 2)
                throw root["sources"].Error("supply at least two distinct sources besides Wikipedia");
            LocalizedText Fact(string name)
            {
                var field = root[name];
                _citations.Add(name, Cite(field));
                return field.Bilingual();
            }

            var evidence = Evidence(root["acceptance"]);
            var history = root["history"].Items(1).Select(Dated).ToArray();
            LocalizedText Story() => new(string.Join(' ', history.Select(f => f.Text.English)), string.Join(' ', history.Select(f => f.Text.Ukrainian)));
            if (root.Optional("terms") is { } terms)
            {
                foreach (var term in terms.Items())
                {
                    Cite(term);
                    AddTerm(term, term["name"].Bilingual(), term["description"].Bilingual());
                }
            }

            var motifs = names.Where(n => n != pattern).Order(StringComparer.Ordinal)
                .Select(file => Parse(file, open, node => ReadMotif(node, Path.GetFileNameWithoutExtension(file)))).ToArray();
            if (motifs.Length < 5) throw root.Error($"motifs/ needs at least 5 motifs, found {motifs.Length}");
            var schemes = root["schemes"].Items(1).Select(s => s.EnumValue<PatternScheme>()).ToArray();
            if (schemes.Distinct().Count() != schemes.Length) throw root["schemes"].Error("duplicate scheme");
            _citations.Add("schemes", Cite(root, "schemeSources"));
            var art = Alphabet(root, motifs);
            return new School
            {
                Key = key,
                Title = Fact("title"),
                Label = Fact("label"),
                Craft = Fact("craft"),
                Region = Fact("region"),
                Oblast = Fact("oblast"),
                Place = Fact("place"),
                Latitude = root["lat"].Number(-90, 90),
                Longitude = root["lon"].Number(-180, 180),
                Description = Fact("description"),
                Technique = Fact("technique"),
                Usage = Fact("usage"),
                Colors = Fact("colors"),
                Pen = art.Pen,
                Story = Story(),
                History = Array.AsReadOnly(history),
                Evidence = evidence,
                Citations = _citations.AsReadOnly(),
                Schemes = Array.AsReadOnly(schemes),
                Art = art,
                Motifs = Array.AsReadOnly(Array.ConvertAll(motifs, m => m.Info)),
                MotifNames = Array.AsReadOnly(_terms.Values.Select(t => t.Name).ToArray()),
                Bibliography = Array.AsReadOnly(_sources.Values.ToArray()),
                Sources = Array.AsReadOnly(_sources.Values.Select(s => s.Url).ToArray()),
            };
        });
    }

    private ReadOnlyCollection<string> Cite(Field f, string name = "sources")
    {
        var ids = f[name].Items(1).Select(node =>
        {
            var id = node.Key();
            return _sources.ContainsKey(id) ? id : throw node.Error($"unknown source '{id}'");
        }).ToArray();
        return Array.AsReadOnly(ids);
    }

    private PatternFact Dated(Field field) => new(field.Bilingual(), field.Optional("year")?.Int(-10000, DateTime.UtcNow.Year), Cite(field));

    private PatternEvidence Evidence(Field f)
    {
        var status = f["status"].Text();
        if (status != "documented") throw f.Error("requires documented regional evidence before 1950");
        var material = f["object"].OneOf("shirts", "rushnyky", "carpets", "runners", "kerchiefs", "belts", "cloth", "blankets",
            "collars", "pottery", "wood", "metal", "eggs", "walls", "stoves", "paper");
        if (!f["repeatable"].Boolean() || f["singleAuthor"].Boolean() || f["recentInvention"].Boolean())
            throw f.Error("requires repeatable ornament from a community tradition, excluding single artists and recent inventions");
        var earliest = Dated(f["earliest"]);
        if (earliest.Year is null or 0 or >= 1950 || !earliest.Sources.Any(s =>
            _sources[s].Kind is SourceKind.Museum or SourceKind.Article or SourceKind.Book))
            throw f["earliest"].Error("cite a regional object, scholarly article or book documenting use before 1950");
        if (f.Flag("revival") && !f["continuesHistoricalObjects"].Boolean())
            throw f.Error("a revival must continue documented objects");
        return new(status, material, earliest, null);
    }

    private LocalizedText AddTerm(Field file, LocalizedText name, LocalizedText description)
    {
        var label = new LocalizedText($"{name.English}. {description.English}", $"«{name.Ukrainian}». {description.Ukrainian}");
        var order = file.Optional("term")?.Int(0, 9999) ?? 10000 + _terms.Count;
        if (!_terms.TryAdd(order, (name, label)) && _terms[order] != (name, label))
            throw file.Error($"conflicting names or descriptions for term {order}");
        return label;
    }

    private Motif ReadMotif(Field f, string id)
    {
        var refs = Cite(f);
        var source = f["provenance"];
        var kind = source["kind"].OneOf("interpretation", "transcription");
        var link = source["url"].Link();
        if (!refs.Any(r => _sources[r].Url.AbsoluteUri == link.AbsoluteUri)) throw source["url"].Error("cite this URL in the motif's source IDs");
        var provenance = new MotifProvenance(kind, link, source.Optional("museum")?.Text(), source.Optional("inventory")?.Text(),
            source.Optional("publication")?.Text(), source.Optional("plate")?.Text(), source.Optional("date")?.Bilingual(), source.Optional("place")?.Bilingual());
        if (kind == "transcription" && (provenance.Date is null || provenance.Place is null ||
            ((provenance.Museum is null || provenance.Inventory is null) && (provenance.Publication is null || provenance.Plate is null))))
            throw source.Error("transcription needs date, place and museum + inventory or publication + plate");
        var unnamed = f.Flag("unnamed");
        if (unnamed == f.Has("name")) throw f.Error("give the local name or set unnamed to true");
        var name = unnamed ? null : f["name"].Bilingual();
        var description = f["description"].Bilingual();
        var meaning = f.Optional("meaning")?.Bilingual();
        var figure = f["figure"].EnumValue<PatternFigure>();
        var label = name is null ? description : AddTerm(f, name, description);
        return GeometryReader.Read(f, new(id, name, description, meaning, figure, provenance, refs), label);
    }
}
