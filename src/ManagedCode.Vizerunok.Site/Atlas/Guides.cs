namespace Atlas;

internal sealed partial class Edition
{
    private void WriteGuides()
    {
        var generator = T("Generator", "Генератор");
        var sources = T("Sources and interpretation", "Джерела й інтерпретація");
        var interpretation = T("Historical ornaments have evidence from before 1950. Modern ornaments are new drawings with an author and a year. Each generated composition is a modern interpretation.",
            "Історичні орнаменти мають докази до 1950 року. Сучасні орнаменти є новими малюнками з автором і роком. Кожна згенерована композиція є сучасною інтерпретацією.");
        var index = schools.Select(s => $"- [{s.Data.Title.In(language)}]({BaseUrl}schools/{s.Key}/) — {Summary(s)}");
        var example = $"{BaseUrl}create/#name={Uri.EscapeDataString(names[0])}&shape=cover&style=abstract&figure=any&roundness=0&calm=0&theme=traditional";
        Write("llms.txt", $"""
            # {Brand}

            > {T("A Ukrainian pattern generator, ready seamless patterns and an atlas of ornaments with sources. Make a pattern from a name and save the SVG with its story.", "Генератор українських візерунків, готові безшовні патерни й атлас орнаментів із джерелами. Створи візерунок з імені й збережи SVG разом з його історією.")}

            ## {generator}

            - [{generator}]({BaseUrl}create/)
            - [{T("Shared link", "Спільне посилання")}]({example})
            - {T("Use URL-encoded values after #. Only the browser reads the name. Without a name, school selects the school’s own example.", "Значення після # кодуй для URL. Ім’я читає лише браузер. Без імені school показує приклад школи.")}
            - name ({T("text", "текст")}), school ({T("up to three keys", "до трьох ключів")}, boiko%2Bvolyn%2Bkosiv), shape (tile, cover, card, strip, badge), style (abstract, natural), figure (any, round, square, triangular), roundness (0–1), calm (0–1), theme ({string.Join(", ", palettes.Keys)}), color (%23RRGGBB), harmony (monochrome, analogous, complementary, split-complementary, triadic, with-neutrals), ground (light, dark, primary), scheme (repeat, bands, medallion, radial, axis), grid (1, 2, 3, 4, 6, 8), variety (1–4), arrangement (straight, checkerboard, brick, mirror).

            ## {HubTitle}

            - [{T("Map", "Мапа")}]({BaseUrl})
            - [{T("All ornaments by region", "Усі орнаменти за регіонами")}]({BaseUrl}schools/)
            - [{T("All ornaments by kind", "Усі орнаменти за речами")}]({BaseUrl}kinds/)
            - [{T("Ready seamless patterns, SVG", "Готові безшовні патерни, SVG")}]({BaseUrl}patterns/) — {T("one tile per ornament", "плитка до кожного орнаменту")}: {BaseUrl}patterns/{schools[0].Key}.svg
            - [{T("All school facts", "Повні відомості про школи")}]({BaseUrl}llms-full.txt)
            {string.Join('\n', index)}

            ## {T("NuGet library", "Бібліотека NuGet")}

            - [ManagedCode.Vizerunok]({Library}) — `PatternGenerator.Generate(name, options)`, `pattern.Svg`, `pattern.Explain(PatternLanguage.{language})`.

            ## {T("Command line", "Командний рядок")}

            - [Vizerunok]({Tool}) — `dotnet tool install --global Vizerunok`
            - `vizerunok generate --shape cover --figure any --language {language.ToString().ToLowerInvariant()} -- '{names[0]}'`

            ## WebMCP

            - [{T("Browser tools", "Інструменти браузера")}]({BaseUrl}create/) — `list_schools`, `generate_pattern` (SVG, TXT), `explain_pattern` (TXT).
            - {T("Pass name and optional shared link settings to the last two tools. Use #RRGGBB for color.", "Останні два інструменти приймають name і необов’язкові налаштування посилання. Для color вкажи #RRGGBB.")}

            ## {sources}

            - [{sources}]({BaseUrl}about/) — {interpretation}
            - [{T("All sources", "Усі джерела")}]({BaseUrl}sources/)
            - [{T("Terms of use", "Умови користування")}]({BaseUrl}terms/)
            """);
        var facts = schools.Select(s => $"""
            ## {s.Data.Title.In(language)} ({s.Key})

            {Credit(s)}
            {s.Data.Place.In(language)} ({s.Data.Latitude}, {s.Data.Longitude})
            {s.Data.Story.In(language)}
            {s.Data.Technique.In(language)}
            {s.Data.Colors.In(language)}

            {T("Motifs", "Мотиви")}
            {string.Join('\n', s.Data.Motifs.Select(m => $"- {(m.Name is { } name ? $"{name.In(language)} — " : "")}{m.Description.In(language)}"))}

            {T("Sources", "Джерела")}
            {string.Join('\n', s.Data.Bibliography.Select(b => $"- {b.TitleIn(language)} — {b.Url.AbsoluteUri}"))}
            """);
        Write("llms-full.txt", $"# {HubTitle}\n\n{interpretation}\n\n{string.Join("\n\n", facts)}\n");
    }
}
