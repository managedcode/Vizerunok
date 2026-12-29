namespace ManagedCode.Vizerunok;

/// <summary>One sign in a name, in reading order.</summary>
/// <param name="Typed">Original spelling, including accents. Empty for signs derived from a hash.</param>
/// <param name="Letter">Ukrainian letter of the sign, or null for a separator.</param>
/// <param name="Number">One-based alphabet position, digit plus one, or zero for a separator.</param>
/// <param name="IsVowel">Whether this is a vowel, excluding digits.</param>
/// <param name="IsDigit">Whether the sign stands for a decimal digit.</param>
/// <param name="Sign">Nine rows of nine cells, left to right, joined without breaks. 0 is cloth, 1 ink, 2 contrasting detail.</param>
/// <param name="NameIndex">Zero for the first name and one for the second.</param>
public sealed record PatternLetter(string Typed, char? Letter, int Number, bool IsVowel, bool IsDigit, string Sign, int NameIndex);

/// <summary>Why a name selected a historical ornament. Both region and letter are null for a catalogue fallback.</summary>
/// <param name="Oblast">ISO 3166-2:UA code of the first matching region, if any.</param>
/// <param name="Letter">Letter matching a word of at least three letters in the Ukrainian title. Null for a regional match or the entire catalogue.</param>
/// <param name="Candidates">Number of eligible historical schools in ordinal key order.</param>
/// <param name="Why">Sourced regional association in both languages, if any.</param>
/// <param name="Source">Original publication for the association, if any.</param>
/// <param name="Title">Title of the publication, if any.</param>
public sealed record PatternHomeland(string? Oblast, char? Letter, int Candidates,
    LocalizedText? Why = null, Uri? Source = null, LocalizedText? Title = null);
