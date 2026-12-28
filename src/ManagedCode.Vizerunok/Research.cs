namespace ManagedCode.Vizerunok;

/// <summary>Source type. A register entry alone does not establish use before 1950.</summary>
public enum SourceKind
{
    /// <summary>Museum catalogue or collection record.</summary>
    Museum,
    /// <summary>Research paper or dissertation.</summary>
    Article,
    /// <summary>Illustrated album or monograph.</summary>
    Book,
    /// <summary>Heritage listing.</summary>
    Register,
    /// <summary>Reference work.</summary>
    Encyclopedia,
    /// <summary>Wikipedia article.</summary>
    Wikipedia,
    /// <summary>Reporting or interview.</summary>
    News,
    /// <summary>Other supporting material.</summary>
    Website,
}

/// <summary>Publication details as given by the source. Unknown bylines and years are null.</summary>
public sealed record PatternSource(string Id, string Title, string? Author, int? Year, SourceKind Kind, Uri Url, LocalizedText Supports)
{
    /// <summary>English title, when supplied.</summary>
    public string? EnglishTitle { get; init; }

    /// <summary>Author's name in English, when supplied.</summary>
    public string? EnglishAuthor { get; init; }

    /// <summary>Returns the English title when requested and available, otherwise the published title.</summary>
    public string TitleIn(PatternLanguage language) => language == PatternLanguage.English ? EnglishTitle ?? Title : Title;

    /// <summary>Returns the English byline when requested and available, otherwise the published byline.</summary>
    public string? AuthorIn(PatternLanguage language) => language == PatternLanguage.English ? EnglishAuthor ?? Author : Author;
}

/// <summary>One historical statement. Year is optional for undated accounts and ranges.</summary>
public sealed record PatternFact(LocalizedText Text, int? Year, IReadOnlyList<string> Sources);

/// <summary>How a pattern entered the catalogue.</summary>
public enum PatternGroup
{
    /// <summary>A community tradition, including those known from later accounts.</summary>
    Historical,
    /// <summary>A new or modernised design credited to its author.</summary>
    Modern,
}

/// <summary>Evidence for a historical tradition or a credited modern design.</summary>
/// <param name="Status">The folder status, <c>documented</c>, <c>recorded</c> or <c>modern</c>.</param>
/// <param name="ObjectType">The key of the object that carries the ornament, such as <c>shirts</c>.</param>
/// <param name="Earliest">Historical evidence, or null for modern designs. The year bounds a period inclusively. Negative years mean BCE.</param>
/// <param name="Reason">Optional review note.</param>
public sealed record PatternEvidence(string Status, string ObjectType, PatternFact? Earliest, LocalizedText? Reason)
{
    /// <summary>True when the tradition is known from later evidence or a later account of earlier use.</summary>
    public bool RecordedLater => Status == "recorded";

    /// <summary>What the ornament decorates, in English and Ukrainian.</summary>
    public LocalizedText ObjectName => ObjectNames[ObjectType];

    internal static IReadOnlyDictionary<string, LocalizedText> ObjectNames { get; } = new Dictionary<string, LocalizedText>(StringComparer.Ordinal)
    {
        ["shirts"] = new("shirts", "сорочки"),
        ["rushnyky"] = new("ceremonial towels", "рушники"),
        ["carpets"] = new("carpets", "килими"),
        ["runners"] = new("runners", "доріжки"),
        ["kerchiefs"] = new("kerchiefs", "хустки"),
        ["belts"] = new("belts", "пояси"),
        ["cloth"] = new("cloth", "тканина"),
        ["blankets"] = new("blankets", "ковдри"),
        ["collars"] = new("collars", "коміри"),
        ["pottery"] = new("pottery", "кераміка"),
        ["wood"] = new("wooden objects", "дерев’яні вироби"),
        ["metal"] = new("metal objects", "металеві вироби"),
        ["eggs"] = new("eggs", "яйця"),
        ["walls"] = new("walls", "стіни"),
        ["stoves"] = new("stoves", "печі"),
        ["paper"] = new("paper", "папір"),
        ["facades"] = new("facades", "фасади"),
        ["gingerbread"] = new("gingerbread", "пряники"),
    }.AsReadOnly();

    /// <summary>Creator of the modern design. See <see cref="School.Citations"/> under <c>author</c>.</summary>
    public LocalizedText? Author { get; init; }

    /// <summary>Year the modern design was created.</summary>
    public int? Created { get; init; }

    /// <summary>Inspiration for the modern design. See <see cref="School.Citations"/> under <c>basis</c>.</summary>
    public LocalizedText? Basis { get; init; }

    /// <summary>Why the modern drawing may be published.</summary>
    public LocalizedText? Rights { get; init; }
}

/// <summary>How the drawing relates to a source. Transcriptions identify an object or plate.
/// For an original modern drawing the URL documents its subject.</summary>
public sealed record MotifProvenance(string Kind, Uri Url, string? Museum, string? Inventory, string? Publication,
    string? Plate, LocalizedText? Date, LocalizedText? Place);

/// <summary>What a motif depicts, independent of its shape.</summary>
public enum MotifSubject
{
    /// <summary>Geometric forms.</summary>
    Geometric,
    /// <summary>Plants and their parts.</summary>
    Plants,
    /// <summary>Animals, including birds.</summary>
    Animals,
    /// <summary>Objects.</summary>
    Things,
}

/// <summary>One drawing. The name is absent if the source supplies no local name.</summary>
public sealed record PatternMotif(string Id, LocalizedText? Name, LocalizedText Description, LocalizedText? Meaning,
    PatternFigure Figure, MotifProvenance Provenance, IReadOnlyList<string> Sources)
{
    /// <summary>What the drawing depicts, or null when the motif file omits the subject.</summary>
    public MotifSubject? Subject { get; init; }
}
