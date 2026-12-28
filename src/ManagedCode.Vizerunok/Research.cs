namespace ManagedCode.Vizerunok;

/// <summary>Source type. A register entry alone does not establish historical use.</summary>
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
public sealed record PatternSource(string Id, string Title, string? Author, int? Year, SourceKind Kind, Uri Url, LocalizedText Supports);

/// <summary>One historical statement. Year is optional for undated accounts and ranges.</summary>
public sealed record PatternFact(LocalizedText Text, int? Year, IReadOnlyList<string> Sources);

/// <summary>Earliest evidence recorded here, with the original date precision in its text.
/// The year is the inclusive upper bound for a period. A negative year means BCE.</summary>
public sealed record PatternEvidence(string Status, string ObjectType, PatternFact? Earliest, LocalizedText? Reason);

/// <summary>How the drawing relates to a source. Transcriptions identify an object or a plate.</summary>
public sealed record MotifProvenance(string Kind, Uri Url, string? Museum, string? Inventory, string? Publication,
    string? Plate, LocalizedText? Date, LocalizedText? Place);

/// <summary>One drawing. The name is absent if the source supplies no local name.</summary>
public sealed record PatternMotif(string Id, LocalizedText? Name, LocalizedText Description, LocalizedText? Meaning,
    PatternFigure Figure, MotifProvenance Provenance, IReadOnlyList<string> Sources);
