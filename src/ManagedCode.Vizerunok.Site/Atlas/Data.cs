using ManagedCode.Vizerunok;

namespace Atlas;

internal sealed partial class Edition
{
    private const string Library = "https://www.nuget.org/packages/ManagedCode.Vizerunok";
    private const string Tool = "https://www.nuget.org/packages/Vizerunok";

    // The size of the sewn buttons that mark modern ornaments on the map.
    private const double Button = 21;

    internal const string Icon = """
        <svg viewBox="-12 -12 24 24" xmlns="http://www.w3.org/2000/svg" fill="#e3001f"><path d="M0 0V4.3L-4.3 10.2V4.3ZM0 0V-4.3L-4.3-10.2V-4.3ZM0 0V4.3L4.3 10.2V4.3ZM0 0V-4.3L4.3-10.2V-4.3ZM0 0L-4.3 4.3H-10.2L-4.3 0ZM0 0L-4.3-4.3H-10.2L-4.3 0ZM0 0L4.3 4.3H10.2L4.3 0ZM0 0L4.3-4.3H10.2L4.3 0Z"/><path fill="white" d="M0-1.9L1.9 0L0 1.9L-1.9 0Z"/></svg>
        """;

    private string Brand => T("Vizerunok", "Візерунок");
    private string[] HomeLines => language == PatternLanguage.English ? ["Ornaments", "of Ukraine"] : ["Орнаменти", "України"];
    private string[] HubLines => language == PatternLanguage.English ? ["Ornaments", "by region"] : ["Орнаменти", "за регіонами"];
    private string HubTitle => string.Join(' ', HubLines);
    private string Count => $"{schools.Count} {Plural(schools.Count, "ornaments", "орнамент", "орнаменти", "орнаментів")}";

    private Tradition[] Historical => [.. schools.Where(s => !s.Modern)];
    private Tradition[] Modern => [.. schools.Where(s => s.Modern)];

    private string Plural(int n, string english, string one, string few, string many) => T(english, (n % 100, n % 10) switch
    {
        ( >= 11 and <= 14, _) => many,
        (_, 1) => one,
        (_, >= 2 and <= 4) => few,
        _ => many,
    });

    private string Oblast(School school) => Ukraine.At(language, school.Longitude, school.Latitude)?.Code ?? "";

    // Kyiv and Sevastopol are too small for a patch of their own: they belong to the one around them.
    private static string Surrounding(string code) => code switch { "UA-30" => "UA-32", "UA-40" => "UA-43", _ => code };

    /// <summary>The music of a pattern follows the land that the pattern comes from.</summary>
    private string Land(School school) => Surrounding(Oblast(school)) switch
    {
        "UA-26" or "UA-21" or "UA-77" => "carpathians",
        "UA-07" or "UA-56" or "UA-18" or "UA-74" or "UA-59" => "north",
        "UA-05" or "UA-61" or "UA-68" or "UA-46" => "podillia",
        "UA-43" => "crimea",
        "UA-65" or "UA-23" or "UA-14" or "UA-09" or "UA-48" or "UA-51" => "steppe",
        "" => "carpathians",
        _ => "dnipro",
    };

    /// <summary>Everything the pages say in this language. Astro only lays it out.</summary>
    private void WriteData()
    {
        var social = new[] { "", "schools/", "kinds/", "create/", "about/", "sources/", "terms/" }.ToDictionary(path => path, path => Preview(path, null));
        Directory.CreateDirectory(data);
        File.WriteAllText(Path.Combine(data, Lang + ".json"), Json(new
        {
            lang = Lang,
            names,
            samples = wearers,
            palettes = palettes.Select(p => new { key = p.Key, name = PatternThemes.Name(Enum.Parse<PatternTheme>(p.Key, true)).In(language), inks = p.Value }),
            social,
            map = Map(),
            schools = schools.Select(Details),
        }));
    }

    private object Details(Tradition school)
    {
        var from = school.Data;
        var sources = from.Bibliography;
        int[] Refs(IEnumerable<string> ids) => [.. ids.Select(id => sources.ToList().FindIndex(s => s.Id == id) + 1).Where(n => n > 0).Distinct().Order()];
        object Field(LocalizedText text, string name) => new { text = text.In(language), refs = Refs(from.Citations.GetValueOrDefault(name, [])) };
        return new
        {
            key = school.Key,
            modern = school.Modern,
            land = school.Land,
            thing = school.Thing,
            recorded = from.Evidence.RecordedLater,
            palette = school.Palette,
            title = from.Title.In(language),
            label = school.Label,
            craft = from.Craft.In(language),
            region = from.Region.In(language),
            oblast = from.Oblast.In(language),
            code = Oblast(from),
            at = new[] { from.Longitude, from.Latitude },
            summary = Summary(school, two: true),
            motifNames = Motifs(school),
            social = Preview($"schools/{school.Key}/", school),
            place = Field(from.Place, "place"),
            description = Field(from.Description, "description"),
            usage = Field(from.Usage, "usage"),
            technique = Field(from.Technique, "technique"),
            colors = Field(from.Colors, "colors"),
            schemes = from.Schemes.Select(s => s.ToString().ToLowerInvariant()),
            earliest = from.Evidence.Earliest is { } earliest ? new { text = earliest.Text.In(language), year = earliest.Year, refs = Refs(earliest.Sources) } : null,
            reason = from.Evidence.Reason?.In(language),
            author = from.Evidence.Author is { } author ? Field(author, "author") : null,
            created = from.Evidence.Created,
            basis = from.Evidence.Basis is { } basis ? Field(basis, "basis") : null,
            rights = from.Evidence.Rights?.In(language),
            history = from.History.Select(fact => new { text = fact.Text.In(language), year = fact.Year, refs = Refs(fact.Sources) }),
            motifs = from.Motifs.Select(m => new
            {
                name = m.Name?.In(language),
                description = m.Description.In(language),
                meaning = m.Meaning?.In(language),
                kind = m.Provenance.Kind,
                origin = string.Join(", ", new[] { m.Provenance.Museum ?? m.Provenance.Publication, m.Provenance.Inventory ?? m.Provenance.Plate }.Where(t => !string.IsNullOrEmpty(t))),
                place = m.Provenance.Place?.In(language),
                date = m.Provenance.Date?.In(language),
                url = m.Provenance.Url.AbsoluteUri,
                refs = Refs(m.Sources),
            }),
            sources = sources.Select(s => new { title = s.TitleIn(language), author = s.AuthorIn(language), year = s.Year, kind = s.Kind.ToString(), url = s.Url.AbsoluteUri, supports = s.Supports.In(language) }),
        };
    }

    /// <summary>
    /// Ukraine as a patchwork: every historical ornament is a piece of cloth in its oblast, every modern one
    /// a sewn button, and an oblast without an ornament stays plain canvas.
    /// </summary>
    private object Map()
    {
        var oblasts = Ukraine.Oblasts(language);
        var whole = oblasts.Where(o => Surrounding(o.Code) == o.Code).ToArray();
        // Small pieces are hard to hit: an oblast shows five at most, different things first. The card on the map lists the rest.
        var groups = Historical.Where(s => Oblast(s.Data).Length > 0).GroupBy(s => Surrounding(Oblast(s.Data)))
            .SelectMany(g => g.GroupBy(s => s.Thing).SelectMany(things => things.Select((s, i) => (s, i))).OrderBy(p => p.i).Take(5).Select(p => (g.Key, p.s)))
            .ToLookup(p => p.Key, p => p.s);
        // The outline around Kyiv already covers it. Sevastopol lies beside the outline of Crimea.
        string Cities(string code) => code == "UA-43" ? oblasts.First(o => o.Code == "UA-40").Detailed : "";
        var spots = Ukraine.Spread([.. Modern.Select(m => Place(m.Data))], [.. whole.Select(o => (new Ukraine.Point(o.X, o.Y), o.Short.Length * 3.4))], 2 * Button + 8);
        return new
        {
            shore = string.Concat(oblasts.Select(o => o.Detailed)),
            seams = Ukraine.Seams,
            tags = whole.Select(o => new { code = o.Code, name = o.Short, x = Math.Round(o.X, 1), y = Math.Round(o.Y, 1) }),
            canvas = whole.Where(o => !groups.Contains(o.Code)).Select(o => new { code = o.Code, name = o.Full, path = o.Detailed + Cities(o.Code) }),
            patches = whole.SelectMany(o => groups[o.Code].Zip(Ukraine.Share(o, [.. groups[o.Code].Select(s => Place(s.Data))]), (s, patch) => new
            {
                key = s.Key,
                code = o.Code,
                path = patch.Path + Cities(o.Code),
                x = Math.Round(patch.Centre.X, 1),
                y = Math.Round(patch.Centre.Y, 1),
            })),
            buttons = Modern.Zip(spots, (s, spot) => new { key = s.Key, code = Surrounding(Oblast(s.Data)), x = Math.Round(spot.X, 1), y = Math.Round(spot.Y, 1) }),
            small = oblasts.ToDictionary(o => o.Code, o => o.Small),
            full = oblasts.ToDictionary(o => o.Code, o => o.Full),
        };
    }

    private static Ukraine.Point Place(School school)
    {
        var (x, y) = Ukraine.Project(school.Longitude, school.Latitude);
        return new(x, y);
    }

    private string Credit(Tradition school) => school.Modern
        ? $"{T("Modern ornament", "Сучасний орнамент")}. {school.Data.Evidence.Author!.In(language)}, {school.Data.Evidence.Created}"
        : T("Historical ornament", "Історичний орнамент");
}
