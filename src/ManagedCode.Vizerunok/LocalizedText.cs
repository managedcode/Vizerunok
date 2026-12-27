namespace ManagedCode.Vizerunok;

/// <summary>The same text in English and Ukrainian.</summary>
public sealed record LocalizedText(string English, string Ukrainian)
{
    /// <summary>Returns the text in one language.</summary>
    public string In(PatternLanguage language) => language == PatternLanguage.Ukrainian ? Ukrainian : English;

    /// <inheritdoc />
    public override string ToString() => English;
}

/// <summary>The language of an explanation.</summary>
public enum PatternLanguage
{
    /// <summary>English first, then Ukrainian.</summary>
    Both,

    /// <summary>English only.</summary>
    English,

    /// <summary>Ukrainian only.</summary>
    Ukrainian,
}
