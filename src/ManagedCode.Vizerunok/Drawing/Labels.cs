namespace ManagedCode.Vizerunok.Drawing;

internal static class Labels
{
    internal static void Abstract(List<LocalizedText> notes, School school, int index) =>
        Add(notes, school.Art.Draw[index].Label);

    internal static LocalizedText Credit(School school, List<LocalizedText> notes)
    {
        // Keep the pen's descriptions of geometry, but use just the documented
        // names in place of full paragraphs about each traditional motif.
        var details = notes.Select(note =>
        {
            var index = Array.IndexOf(school.Art.Notes, note);
            if (index < 0) return note;
            var name = school.MotifNames[index];
            return new LocalizedText(name.English, $"«{name.Ukrainian}»");
        }).Distinct().ToArray();
        string Describe(PatternLanguage language)
        {
            var texts = details.Select(d => d.In(language)).ToArray();
            var names = string.Join(", ", texts.Where(t => !t.EndsWith('.')));
            var sentences = string.Join(' ', texts.Where(t => t.EndsWith('.')));
            return names.Length == 0 ? sentences : sentences.Length == 0 ? names + "." : names + ". " + sentences;
        }
        return new($"{school.Title.English} — {Describe(PatternLanguage.English)}",
            $"{school.Title.Ukrainian} — {Describe(PatternLanguage.Ukrainian)}");
    }

    private static void Add(List<LocalizedText> notes, LocalizedText text)
    {
        if (!notes.Contains(text)) notes.Add(text);
    }
}
