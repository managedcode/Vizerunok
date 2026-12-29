using System.Collections.ObjectModel;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal sealed partial class PatternReader
{
    private readonly Dictionary<string, PatternSource> _sources = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyList<string>> _citations = new(StringComparer.Ordinal);
    private readonly SortedDictionary<int, (LocalizedText Name, LocalizedText Label)> _terms = [];

    private static Stream OpenPack() =>
        typeof(PatternReader).Assembly.GetManifestResourceStream("ManagedCode.Vizerunok.Patterns.bin")!;

    internal static ReadOnlyCollection<School> Embedded()
    {
        using var pack = OpenPack();
        using var reader = new BinaryReader(pack);
        pack.Position = reader.ReadInt32();
        using var compressed = new DeflateStream(pack, CompressionMode.Decompress);
        using var catalogue = JsonDocument.Parse(compressed);
        return catalogue.RootElement.EnumerateArray().Select(entry =>
        {
            var folder = entry.GetProperty("folder").GetString()!;
            var root = new Field(entry.GetProperty("pattern"), $"patterns/{folder}/pattern.json");
            var files = entry.GetProperty("motifs").EnumerateObject()
                .Select(m => new Field(m.Value, $"patterns/{folder}/motifs/{m.Name}.json"));
            return new PatternReader().Read(folder, root, files, entry.GetProperty("offset").GetInt32());
        }).OrderBy(s => s.Art.Order).ThenBy(s => s.Key, StringComparer.Ordinal).ToList().AsReadOnly();
    }

    // Keep the factory separate from Read so it captures only typed data, never the reader or JSON.
    private static Lazy<Motif[]> DeferredDrawings(string folder, int offset, MotifEntry[] entries) =>
        new(() => Drawings(folder, offset, entries));

    // Independent streams let different schools load in parallel without a shared seek position.
    private static Motif[] Drawings(string folder, int offset, MotifEntry[] entries)
    {
        using var pack = OpenPack();
        pack.Position = offset;
        using var compressed = new DeflateStream(pack, CompressionMode.Decompress);
        using var document = JsonDocument.Parse(compressed);
        return document.RootElement.EnumerateArray().Select((drawing, i) =>
        {
            var (info, label) = entries[i];
            var field = new Field(drawing, $"patterns/{folder}/motifs/{info.Id}.json");
            return GeometryReader.Read(field, info, label);
        }).ToArray();
    }

    internal static School Folder(string folder, bool validateConstruction = true)
    {
        var dir = new DirectoryInfo(folder);
        var path = Path.Combine(dir.FullName, "pattern.json");
        var motifs = Path.Combine(dir.FullName, "motifs");
        if (!File.Exists(path)) throw new InvalidDataException($"{path}: missing pattern.json");
        if (!Directory.Exists(motifs)) throw new InvalidDataException($"{motifs}: missing motifs directory");
        using var pattern = Parse(path);
        var school = new PatternReader().Read(dir.Name, new Field(pattern.RootElement, path), MotifFiles(motifs));
        if (validateConstruction) GeometryReader.ValidateConstruction(motifs, school.Art.Draw);
        return school;
    }

    private static IEnumerable<Field> MotifFiles(string directory)
    {
        foreach (var file in Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal))
        {
            using var document = Parse(file);
            yield return new Field(document.RootElement, file);
        }
    }

    private static JsonDocument Parse(string file)
    {
        try
        {
            using var stream = File.OpenRead(file);
            return JsonDocument.Parse(stream, new JsonDocumentOptions
            {
                AllowDuplicateProperties = false,
            });
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{file}, line {ex.LineNumber + 1}, byte {ex.BytePositionInLine + 1}: {ex.Message}", ex);
        }
    }

    private School Read(string folder, Field root, IEnumerable<Field> files, int? offset = null)
    {
        root.Only("$schema", "_comment", "key", "order", "title", "short", "label", "craft", "region", "oblast", "place",
            "lat", "lon", "description", "history", "technique", "usage", "colors", "pen", "palettes", "naturalPalettes",
            "managedPalettes", "layout", "schemes", "schemeSources", "terms", "acceptance", "sources");
        var key = root["key"].Key();
        if (key == "volyn-example" && folder != "_template") throw root["key"].Error("replace the template key");
        if (key != folder && folder != "_template") throw root["key"].Error($"must match folder '{folder}'");
        LocalizedText Fact(string name) => CitedText(root, name);

        var evidence = Evidence(root["acceptance"], root["sources"]);
        var history = root["history"].Items(1).Select(Dated).ToArray();
        LocalizedText Story() => new(string.Join(' ', history.Select(f => f.Text.English)), string.Join(' ', history.Select(f => f.Text.Ukrainian)));
        if (root.Optional("terms") is { } terms)
        {
            foreach (var term in terms.Items())
            {
                term.Only("term", "sources", "name", "description");
                Cite(term);
                AddTerm(term, term["name"].Bilingual(), term["description"].Bilingual());
            }
        }

        // A folder is always read in full, even for validation without rendering.
        var fromDisk = offset.HasValue ? null : new List<Motif>();
        var motifs = files.Select(file =>
        {
            var entry = ReadMotif(file, Path.GetFileNameWithoutExtension(file.Path), evidence);
            fromDisk?.Add(GeometryReader.Read(file, entry.Info, entry.Label));
            return entry;
        }).ToArray();
        var drawings = offset is { } position
            ? DeferredDrawings(folder, position, motifs)
            : new Lazy<Motif[]>(fromDisk!.ToArray());
        if (motifs.Length < 5) throw root.Error($"motifs/ needs at least 5 motifs, found {motifs.Length}");
        var schemes = root["schemes"].Items(1).Select(s => s.EnumValue<PatternScheme>()).ToArray();
        if (schemes.Distinct().Count() != schemes.Length) throw root["schemes"].Error("duplicate scheme");
        _citations.Add("schemes", Cite(root, "schemeSources"));
        var art = Alphabet(root, motifs, drawings);
        var oblast = Fact("oblast");
        return new School
        {
            Key = key,
            Title = Fact("title"),
            Short = ShortPhrase(root["short"]),
            Label = Fact("label"),
            Craft = Fact("craft"),
            Region = Fact("region"),
            Oblast = oblast,
            Oblasts = OblastCodes.From(oblast.Ukrainian),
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
    }

    private static LocalizedText ShortPhrase(Field field)
    {
        var phrase = field.Bilingual();
        Check(field["en"], phrase.English);
        Check(field["uk"], phrase.Ukrainian);
        if (phrase.English.EnumerateRunes().Any(Pattern.IsCyrillicLetter))
            throw field["en"].Error("use English, without Cyrillic");
        return phrase;

        static void Check(Field part, string text)
        {
            if (text.EnumerateRunes().Count() > 60) throw part.Error("use at most 60 characters");
            if (text.EndsWith('.')) throw part.Error("omit the final full stop");
            if (text.Trim() != text || text.AsSpan().ContainsAny('\r', '\n'))
                throw part.Error("use a single line without surrounding spaces");
        }
    }

    private void AddSource(Field source)
    {
        source.Only("id", "kind", "url", "author", "year", "title", "english", "supports");
        var id = source["id"].Key();
        var kind = source["kind"].EnumValue<SourceKind>();
        var url = source["url"].Link();
        var host = url.Host.TrimEnd('.');
        var wikipedia = host == "wikipedia.org" || host.EndsWith(".wikipedia.org", StringComparison.OrdinalIgnoreCase);
        if (wikipedia != (kind == SourceKind.Wikipedia)) throw source.Error("Wikipedia URL and source kind disagree");
        var title = source["title"].Text();
        var author = source["author"].IsNull ? null : source["author"].Text();
        var year = source["year"];
        Field? english = source.Has("english") ? source["english"] : null;
        if (english is { } name)
        {
            name.Only("title", "author");
            if (!name.Has("title") && !name.Has("author")) throw name.Error("supply a title or author");
        }

        var record = new PatternSource(id, title, author, year.IsNull ? null : year.Int(1, DateTime.UtcNow.Year), kind, url, source["supports"].Bilingual())
        {
            EnglishTitle = English("title", title),
            EnglishAuthor = English("author", author),
        };
        if (!_sources.TryAdd(id, record)) throw source.Error($"duplicate source id '{id}'");

        string? English(string key, string? published)
        {
            if (english is { } fields && fields.Has(key))
            {
                var text = fields[key].Text();
                if (text.EnumerateRunes().Any(Pattern.IsCyrillicLetter)) throw fields[key].Error("use English, without Cyrillic");
                if (!text.EnumerateRunes().Any(IsLatinLetter)) throw fields[key].Error("include at least one Latin letter");
                return text;
            }
            if (published?.EnumerateRunes().Any(Pattern.IsCyrillicLetter) == true)
                throw source.Error($"missing english.{key} for Cyrillic {key}");
            return null;
        }
    }

    private static bool IsLatinLetter(Rune rune) => Rune.IsLetter(rune) && rune.Value is
        >= 0x0041 and <= 0x007A or 0x00AA or 0x00BA or >= 0x00C0 and <= 0x02B8 or >= 0x02E0 and <= 0x02E4 or
        >= 0x1D00 and <= 0x1D25 or >= 0x1D2C and <= 0x1D5C or >= 0x1D62 and <= 0x1D65 or >= 0x1D6B and <= 0x1D77 or
        >= 0x1D79 and <= 0x1DBE or >= 0x1E00 and <= 0x1EFF or 0x2071 or 0x207F or >= 0x2090 and <= 0x209F or
        0x212A or 0x212B or 0x2132 or 0x214E or 0x2183 or 0x2184 or >= 0x2C60 and <= 0x2C7F or
        >= 0xA722 and <= 0xA787 or >= 0xA78B and <= 0xA7FF or >= 0xAB30 and <= 0xAB5A or >= 0xAB5C and <= 0xAB64 or
        >= 0xAB66 and <= 0xAB69 or 0xAB6C or 0xAB6D or >= 0xFB00 and <= 0xFB06 or >= 0xFF21 and <= 0xFF5A or
        >= 0x10780 and <= 0x107BF or >= 0x1DF00 and <= 0x1DFFF;

    private ReadOnlyCollection<string> Cite(Field f, string name = "sources")
    {
        var ids = f[name].Items(1).Select(node =>
        {
            var id = node.Key();
            return _sources.ContainsKey(id) ? id : throw node.Error($"unknown source '{id}'");
        }).ToArray();
        return Array.AsReadOnly(ids);
    }

    private LocalizedText CitedText(Field parent, string name)
    {
        var field = parent[name];
        _citations.Add(name, Cite(field));
        return field.Bilingual("sources");
    }

    private PatternFact Dated(Field field) => new(field.Bilingual("year", "sources"), field.Optional("year")?.Int(-30000, DateTime.UtcNow.Year), Cite(field));

    private PatternEvidence Evidence(Field f, Field sources)
    {
        var status = f["status"].Text();
        if (status is not ("documented" or "recorded" or "modern"))
            throw f["status"].Error("choose documented for use before 1950, recorded for later evidence or modern for a new design");
        foreach (var source in sources.Items(1)) AddSource(source);
        var minimum = status == "recorded" ? 1 : 2;
        if (_sources.Values.Where(s => s.Kind != SourceKind.Wikipedia).Select(s => s.Url).Distinct().Count() < minimum)
            throw sources.Error(minimum == 1 ? "supply at least one source besides Wikipedia"
                : "supply at least two distinct sources besides Wikipedia");

        var material = f["object"].Text();
        if (!PatternEvidence.ObjectNames.ContainsKey(material))
            throw f["object"].Error($"choose {string.Join(", ", PatternEvidence.ObjectNames.Keys)}");
        if (!f["repeatable"].Boolean()) throw f["repeatable"].Error("the ornament must be repeatable");
        if (status == "modern")
        {
            f.Only("status", "object", "repeatable", "author", "year", "basis", "rights");
            return new(status, material, null, null)
            {
                Author = CitedText(f, "author"),
                Created = f["year"].Int(1, DateTime.UtcNow.Year),
                Basis = CitedText(f, "basis"),
                Rights = f["rights"].Bilingual(),
            };
        }

        f.Only("status", "object", "repeatable", "singleAuthor", "recentInvention", "earliest", "revival", "continuesHistoricalObjects", "_comment");
        if (f["singleAuthor"].Boolean()) throw f["singleAuthor"].Error("a community tradition cannot be the work of a single artist");
        if (f["recentInvention"].Boolean()) throw f["recentInvention"].Error("recent inventions belong in the modern group");
        var earliest = Dated(f["earliest"]);
        if (earliest.Year is null or 0) throw f["earliest"]["year"].Error("give a non-zero year for the earliest evidence");
        if (status == "documented")
        {
            if (earliest.Year >= 1950) throw f["earliest"]["year"].Error("documented use must predate 1950, otherwise choose recorded");
            if (!earliest.Sources.Any(s => _sources[s].Kind is SourceKind.Museum or SourceKind.Article or SourceKind.Book))
                throw f["earliest"]["sources"].Error("cite a regional object, scholarly article or book documenting use before 1950");
        }
        else if (!earliest.Sources.Any(s => _sources[s].Kind != SourceKind.Wikipedia))
            throw f["earliest"]["sources"].Error("cite at least one account besides Wikipedia");
        if (f.Flag("revival") && !f["continuesHistoricalObjects"].Boolean())
            throw f["continuesHistoricalObjects"].Error("a revival must continue documented objects");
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

    private MotifEntry ReadMotif(Field f, string id, PatternEvidence evidence)
    {
        f.Only("$schema", "_comment", "term", "name", "unnamed", "description", "meaning", "figure", "subject", "sources",
            "provenance", "drawing", "versions", "variants", "choices", "cutout", "flatSmall");
        var refs = Cite(f);
        var source = f["provenance"];
        source.Only("kind", "url", "museum", "inventory", "publication", "plate", "date", "place");
        var kind = source["kind"].OneOf("interpretation", "transcription", "original");
        if (kind == "original" && evidence.Status != "modern")
            throw source["kind"].Error("original drawings require a modern pattern");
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
        var subject = Enum.Parse<PatternSubject>(f["subject"].OneOf("Geometric", "Plants", "Animals", "Things"));
        var label = name is null ? description : AddTerm(f, name, description);
        return new(new(id, name, description, meaning, figure, subject, provenance, refs), label);
    }
}
