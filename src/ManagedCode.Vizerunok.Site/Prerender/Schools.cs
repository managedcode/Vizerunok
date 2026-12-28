using System.Text;
using System.Text.Json;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private string Oblast(School school) => Ukraine.At(language, school.Longitude, school.Latitude)?.Code ?? "";

    // Kyiv and Sevastopol are too small for a patch of their own: they belong to the one around them.
    private static string Surrounding(string code) => code switch { "UA-30" => "UA-32", "UA-40" => "UA-43", _ => code };

    /// <summary>
    /// Ukraine as a patchwork: every ornament is a piece of cloth in its oblast, and an oblast without
    /// a documented ornament stays plain canvas.
    /// </summary>
    private string Map(string home)
    {
        const int tile = 78;
        var oblasts = Ukraine.Oblasts(language);
        var groups = Historical.Where(s => Oblast(s.Data).Length > 0).GroupBy(s => Surrounding(Oblast(s.Data))).ToDictionary(g => g.Key, g => g.ToArray());
        var (defs, linen, patches, tags) = (new StringBuilder(), new StringBuilder(), new StringBuilder(), new StringBuilder());
        var cards = new Dictionary<string, object>(StringComparer.Ordinal);
        foreach (var oblast in oblasts.Where(o => Surrounding(o.Code) == o.Code))
        {
            tags.Append($"<text data-for=\"{oblast.Code}\" x=\"{oblast.X:0.#}\" y=\"{oblast.Y:0.#}\">{oblast.Short}</text>");
            // The outline around Kyiv already covers it. Sevastopol lies beside the outline of Crimea.
            var cities = oblast.Code == "UA-43" ? oblasts.First(o => o.Code == "UA-40").Detailed : "";
            if (!groups.TryGetValue(oblast.Code, out var own))
            {
                linen.Append($"<path data-oblast=\"{oblast.Code}\" data-name=\"{oblast.Full}\" tabindex=\"0\" role=\"button\" aria-label=\"{oblast.Full}\" d=\"{oblast.Detailed}{cities}\"/>");
                continue;
            }

            var places = own.Select(s => Ukraine.Project(s.Data.Longitude, s.Data.Latitude)).Select(p => new Ukraine.Point(p.X, p.Y)).ToArray();
            foreach (var (school, patch) in own.Zip(Ukraine.Share(oblast, places)))
            {
                var key = school.Key;
                var data = school.Data;
                var place = data.Place.In(language);
                defs.Append($"<pattern id=\"cloth-{key}\" patternUnits=\"userSpaceOnUse\" width=\"{tile}\" height=\"{tile}\" x=\"{patch.Centre.X - tile / 2:0.#}\" y=\"{patch.Centre.Y - tile / 2:0.#}\">" +
                    $"<image href=\"{home}schools/{key}.svg\" width=\"{tile + .4}\" height=\"{tile + .4}\"/></pattern>");
                patches.Append($"<a class=\"patch\" style=\"--i:{cards.Count}\" href=\"{home}schools/{key}/\" data-school=\"{key}\" aria-label=\"{H(data.Title.In(language))}\">" +
                    $"<path fill=\"url(#cloth-{key})\" d=\"{patch.Path}{cities}\"/></a>");
                cards.Add(key, new
                {
                    kind = T("Historical ornament", "Історичний орнамент"),
                    title = data.Title.In(language),
                    craft = data.Craft.In(language),
                    place,
                    oblast = oblast.Full,
                    what = data.Usage.In(language) is { Length: > 0 } usage ? usage : data.Description.In(language),
                    when = data.Evidence.Earliest?.Text.In(language),
                    tile = $"{home}schools/{key}.svg",
                });
            }
        }

        var buttons = new StringBuilder();
        var modern = Modern;
        var spots = Ukraine.Spread([.. modern.Select(m => Ukraine.Project(m.Data.Longitude, m.Data.Latitude)).Select(p => new Ukraine.Point(p.X, p.Y))],
            [.. oblasts.Where(o => Surrounding(o.Code) == o.Code).Select(o => (new Ukraine.Point(o.X, o.Y), o.Short.Length * 3.4))], 2 * Button + 8);
        foreach (var (school, spot) in modern.Zip(spots))
        {
            var data = school.Data;
            defs.Append($"<pattern id=\"cloth-{school.Key}\" patternUnits=\"userSpaceOnUse\" width=\"{2 * Button}\" height=\"{2 * Button}\" x=\"{spot.X - Button:0.#}\" y=\"{spot.Y - Button:0.#}\">" +
                $"<image href=\"{home}schools/{school.Key}.svg\" width=\"{2 * Button}\" height=\"{2 * Button}\"/></pattern>");
            buttons.Append($"<a class=\"button\" style=\"--i:{cards.Count}\" href=\"{home}schools/{school.Key}/\" data-school=\"{school.Key}\" aria-label=\"{H(data.Title.In(language))}\">" +
                $"<path fill=\"url(#cloth-{school.Key})\" d=\"M{spot.X - Button:0.#} {spot.Y:0.#}a{Button} {Button} 0 1 1 {2 * Button} 0a{Button} {Button} 0 1 1 {-2 * Button} 0Z\"/>" +
                $"<circle cx=\"{spot.X:0.#}\" cy=\"{spot.Y:0.#}\" r=\"{Button - 1}\"/></a>");
            cards.Add(school.Key, new
            {
                kind = T("Modern ornament", "Сучасний орнамент"),
                title = data.Title.In(language),
                craft = data.Craft.In(language),
                place = data.Place.In(language),
                oblast = data.Oblast.In(language),
                what = data.Description.In(language),
                author = $"{data.Evidence.Author!.In(language)}, {data.Evidence.Created}",
                tile = $"{home}schools/{school.Key}.svg",
            });
        }

        var words = new
        {
            what = T("What it is", "Що це"),
            where = T("Where from", "Звідки"),
            when = T("Since when", "Відколи"),
            author = T("Author and year", "Автор і рік"),
            open = T("Read the story", "Читати історію"),
            close = T("Close", "Закрити"),
            none = T("Still plain canvas", "Поки чиста канва"),
            why = T("We are looking for ornaments from here. A new one appears only when a museum object or a publication confirms it.",
                "Шукаємо орнаменти звідси. Новий з’явиться тут, щойно його підтвердить музейна річ або публікація."),
        };
        var shore = string.Concat(oblasts.Select(o => o.Detailed));
        return $"""
            <div id="map">
              <svg viewBox="112 84 1136 752" role="group" aria-label="{T("Map of Ukraine sewn from ornaments", "Мапа України, зшита з орнаментів")}">
                <defs>
                  <pattern id="canvas" patternUnits="userSpaceOnUse" width="7" height="7"><path d="M0 0H7V7H0Z" class="linen-ground"/><path d="M2 3.5H5M3.5 2V5" class="linen-thread"/></pattern>
                  {defs}
                </defs>
                <path class="shadow" d="{shore}"/>
                <path class="shore" d="{shore}"/>
                <g class="linen">{linen}</g>
                <g class="patches">{patches}</g>
                <path class="seam" d="{Ukraine.Seams}"/>
                <g class="buttons">{buttons}</g>
                <g class="lift" aria-hidden="true"></g>
                <g class="tags" aria-hidden="true">{tags}</g>
              </svg>
              <script id="map-data" type="application/json">{Json(new { words, cards })}</script>
            </div>
            """;
    }

    private string Hub() => $"""
        <section class="hero small">
          <h1>{HubTitle}</h1>
          <div class="hero-text"><p>{HubLead}</p>{Legend()}</div>
          {Map("../")}
        </section>
        {Atlas(true)}
        """;

    // The size of the sewn buttons that mark modern ornaments on the map.
    private const double Button = 21;

    private Tradition[] Historical => [.. schools.Where(s => !s.Modern)];
    private Tradition[] Modern => [.. schools.Where(s => s.Modern)];

    /// <summary>Two groups: patches with evidence from before 1950, and new work with its author and year.</summary>
    private string Atlas(bool hub)
    {
        var home = hub ? "../" : "";
        return $"""
            <section id="schools"><div class="wrap">
              <div class="group-top"><h2>{T("Historical", "Історичні")}</h2>
              <p>{T("People made them on shirts, towels, carpets, bowls and eggs, and there is evidence from before 1950. Each page names the museum or the book.",
                "Їх робили на сорочках, рушниках, килимах, мисках і писанках, і на це є докази до 1950 року. Музей або книжку вказано на сторінці кожного.")}</p></div>
              <div class="cards mosaic">{string.Concat(Historical.Select(s => Card(s, home)))}</div>
            </div></section>
            <section id="modern"><div class="wrap">
              <div class="group-top"><h2>{T("Modern", "Сучасні")}</h2>
              <p>{T("New drawings that grow from Ukrainian places, plants and painting schools. Each has an author, a year and a reason.",
                "Нові малюнки, що виросли з українських місць, рослин і шкіл розпису. Кожен має автора, рік і пояснення.")}</p></div>
              <div class="cards round">{string.Concat(Modern.Select(s => Card(s, home)))}</div>
              {(hub ? Authors() : "")}
            </div></section>
            """;
    }

    /// <summary>Artists whose work is protected: we name them and link to them, and draw nothing after them.</summary>
    private string Authors()
    {
        using var file = JsonDocument.Parse(File.ReadAllText("Prerender/authors.json"));
        string Text(JsonElement of, string field) => H(of.GetProperty(field)[language == PatternLanguage.English ? 0 : 1].GetString()!);
        var people = file.RootElement.EnumerateArray().Select(a => $"""
            <li><a href="{H(a.GetProperty("url").GetString()!)}">{Text(a, "name")} ↗</a><span>{Text(a, "place")}</span><p>{Text(a, "work")}</p></li>
            """);
        return $"""
            <div class="authors"><h3>{T("Authors worth knowing", "Автори, яких варто знати")}</h3>
            <p>{T("Their ornaments are protected by copyright, so we do not redraw them. Follow the links to see the works.",
                "Їхні орнаменти захищає авторське право, тож ми їх не перемальовуємо. Роботи дивися за посиланнями.")}</p>
            <ul>{string.Concat(people)}</ul></div>
            """;
    }

    private string Credit(Tradition school) => school.Modern
        ? $"{T("Modern ornament", "Сучасний орнамент")}. {school.Data.Evidence.Author!.In(language)}, {school.Data.Evidence.Created}"
        : T("Historical ornament", "Історичний орнамент");

    private string Card(Tradition school, string home) => $"""
        <a class="card" data-school="{school.Key}" data-land="{school.Land}" href="{home}schools/{school.Key}/">
          <span class="cloth"><img loading="lazy" src="{home}schools/{school.Key}.svg" alt="" width="180" height="180"></span>
          <strong>{H(school.Data.Title.In(language))}</strong>
          <span class="where">{H(school.Modern ? $"{school.Data.Evidence.Author!.In(language)}, {school.Data.Evidence.Created}. {school.Data.Oblast.In(language)}" : school.Data.Place.In(language))}</span>
        </a>
        """;

    private string Article(Tradition school)
    {
        var data = school.Data;
        var title = H(data.Title.In(language));
        var index = schools.IndexOf(school);
        var previous = schools[(index + schools.Count - 1) % schools.Count];
        var next = schools[(index + 1) % schools.Count];
        var folder = $"../../pictures/{school.Key}/";

        // One list of sources: the bibliography first, then the pages that only the site cites.
        var pages = data.Bibliography.Select(s => (s.Url, Title: string.Join(". ", new[] { s.Author, s.Title }.Where(t => !string.IsNullOrEmpty(t)).Distinct()) +
                (s.Year is { } year ? $", {year}" : ""), Kind: KindName(s.Kind), Note: s.Supports.In(language))).ToList();
        string Marks(IEnumerable<int> numbers) =>
            string.Concat(numbers.Where(n => n > 0).Distinct().Order().Select(n => $"<sup><a href=\"#ref-{n}\">{n}</a></sup>"));
        string Ids(IEnumerable<string> ids) => Marks(ids.Select(id => data.Bibliography.ToList().FindIndex(s => s.Id == id) + 1));
        string Cite(string field) => Ids(data.Citations.GetValueOrDefault(field, []));

        var history = data.History.Select(fact => $"""
            <li>{(fact.Year is { } year ? $"<b>{(year < 0 ? T($"{-year} BC", $"{-year} до н. е.") : year)}</b>" : "")}<p>{H(fact.Text.In(language))}{Ids(fact.Sources)}</p></li>
            """);
        var motifs = data.Motifs.Select((m, i) => $"""
            <li>
              <img loading="lazy" src="{folder}{i + 1}.svg" alt="" width="300" height="300">
              {(m.Name is { } name ? $"<h3>{H(name.In(language))}</h3>" : "")}<p>{H(m.Description.In(language))}</p>
              <a href="{H(m.Provenance.Url.AbsoluteUri)}">{H(Origin(m))} ↗</a>
            </li>
            """);
        var links = pages.Select((page, i) => $"""
            <li id="ref-{i + 1}"><a href="{H(page.Url.AbsoluteUri)}">{H(page.Title)} ↗</a><span>{H(page.Kind)}{(page.Note.Length > 0 ? $". {H(page.Note)}" : "")}</span></li>
            """);
        double Far(Tradition other) => Math.Pow((other.Data.Longitude - data.Longitude) * .66, 2) + Math.Pow(other.Data.Latitude - data.Latitude, 2);
        var neighbours = schools.Where(s => s != school && s.Modern == school.Modern).OrderBy(Far).Take(4);
        var since = data.Evidence.Earliest;
        return $"""
            <article>
              <section class="story-top{(school.Modern ? " new" : "")}">
                <div>
                  <p class="where"><b>{(school.Modern ? T("Modern ornament", "Сучасний орнамент") : T("Historical ornament", "Історичний орнамент"))}</b> {H(data.Craft.In(language))}, {H(data.Region.In(language))}</p>
                  <h1>{title}</h1>
                  <p class="lead">{H(data.Description.In(language))}{Cite("description")}</p>
                </div>
                <div class="big-cloth"><img src="{folder}cover.svg" alt="{title}" width="760" height="760"></div>
              </section>
              <section class="facts">
                <div><h2>{T("Where from", "Звідки")}</h2><p>{H(data.Place.In(language))}{Cite("place")}</p></div>
                <div><h2>{(school.Modern ? T("Where to use it", "Де застосувати") : T("What it adorned", "Що прикрашали"))}</h2><p>{H(data.Usage.In(language))}{Cite("usage")}</p></div>
                {(since is null ? "" : $"<div><h2>{T("Oldest evidence", "Найдавніший доказ")}</h2><p>{H(since.Text.In(language))}{Ids(since.Sources)}</p></div>")}
                {(data.Evidence.Author is not { } author ? "" : $"<div><h2>{T("Author and year", "Автор і рік")}</h2><p>{H(author.In(language))}, {data.Evidence.Created}{Cite("author")}</p></div>")}
                {(data.Evidence.Basis is not { } basis ? "" : $"<div><h2>{T("What it grew from", "З чого виріс")}</h2><p>{H(basis.In(language))}{Cite("basis")}</p></div>")}
              </section>
              <section class="story">
                <div>
                  <h2>{T("History", "Історія")}</h2>
                  <ol class="years{(data.History.All(fact => fact.Year is null) ? " plain" : "")}">{string.Concat(history)}</ol>
                </div>
                <div>
                  <h2>{T("How it is made", "Як це роблять")}</h2>
                  <p>{H(data.Technique.In(language))}{Cite("technique")}</p>
                  {(Oblast(data).Length > 0 ? $"<div class=\"locator\">{Ukraine.Locator(language, Oblast(data))}</div>" : "")}
                </div>
              </section>
              <section class="colours">
                <div class="swatches">{string.Concat(school.Palette.Distinct().Select(c => $"<i style=\"background:{c}\"></i>"))}</div>
                <div class="wrap"><h2>{(school.Modern ? T("Colours", "Барви") : T("Traditional colours", "Традиційні барви"))}</h2><p>{H(data.Colors.In(language))}{Cite("colors")}</p></div>
              </section>
              <section class="motifs wrap">
                <h2>{T("What is in the pattern", "Що у візерунку")}</h2>
                <ol>{string.Concat(motifs)}</ol>
              </section>
              <section class="try">
                <h2>{T("Make your own from this ornament", "Збери свій візерунок із цього орнаменту")}</h2>
                <a class="solid" href="../../#school={school.Key}">{T("Open the constructor", "Відкрити конструктор")} →</a>
              </section>
              <section class="proof wrap">
                <div><h2>{T("Sources", "Джерела")}</h2>
                <p>{(data.Evidence.Rights is { } rights ? H(rights.In(language)) : T("The sources describe the craft, its motifs and colours. The drawing is ours: we compose it from those motifs.",
                    "Джерела описують ремесло, його мотиви й барви. Малюнок наш: ми складаємо його з цих мотивів."))}</p>
                <p><a href="{folder}cover.svg" download>{T("Download the picture", "Завантажити малюнок")}</a> <a href="{folder}cover.txt" download>{T("Text about it", "Текст про нього")}</a></p></div>
                <ol class="sources">{string.Concat(links)}</ol>
              </section>
            </article>
            <section class="near-by wrap">
              <h2>{T("Look at these too", "Поглянь і на ці")}</h2>
              <div class="cards">{string.Concat(neighbours.Select(s => Card(s, "../../")))}</div>
            </section>
            <nav class="turn">
              <a rel="prev" href="../{previous.Key}/">← {H(previous.Data.Title.In(language))}</a>
              <a rel="next" href="../{next.Key}/">{H(next.Data.Title.In(language))} →</a>
            </nav>
            """;
    }

    /// <summary>The object behind a drawing, or an honest word that the drawing is ours.</summary>
    private string Origin(PatternMotif motif)
    {
        var from = motif.Provenance;
        var place = string.Join(", ", new[] { from.Museum ?? from.Publication, from.Inventory ?? from.Plate, from.Date?.In(language) }.Where(t => !string.IsNullOrEmpty(t)));
        return from.Kind switch
        {
            "transcription" => T("Copied from: ", "Перемальовано з: ") + place,
            "original" => T("Drawn for Vizerunok. What it shows", "Намальовано для Візерунка. Що тут зображено"),
            _ => T("Our drawing after a description", "Наш малюнок за описом") + (place.Length > 0 ? $": {place}" : ""),
        };
    }

    private string KindName(SourceKind kind) => kind switch
    {
        ManagedCode.Vizerunok.SourceKind.Museum => T("Museum", "Музей"),
        ManagedCode.Vizerunok.SourceKind.Book => T("Book", "Книжка"),
        ManagedCode.Vizerunok.SourceKind.Register => T("Heritage register", "Реєстр спадщини"),
        ManagedCode.Vizerunok.SourceKind.Encyclopedia => T("Encyclopedia", "Енциклопедія"),
        ManagedCode.Vizerunok.SourceKind.Wikipedia => T("Wikipedia", "Вікіпедія"),
        ManagedCode.Vizerunok.SourceKind.News => T("News", "Новини"),
        ManagedCode.Vizerunok.SourceKind.Website => T("Website", "Сайт"),
        _ => T("Article", "Стаття"),
    };
}
