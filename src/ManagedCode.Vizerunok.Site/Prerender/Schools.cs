using System.Text;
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
        var groups = schools.Where(s => s.Located).GroupBy(s => Surrounding(Oblast(s.Data))).ToDictionary(g => g.Key, g => g.ToArray());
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
                    number = schools.IndexOf(school) + 1,
                    title = data.Title.In(language),
                    craft = data.Craft.In(language),
                    place,
                    oblast = oblast.Full,
                    what = data.Usage.In(language) is { Length: > 0 } usage ? usage : data.Description.In(language),
                    old = data.Evidence.Earliest?.Text.In(language),
                    tile = $"{home}schools/{key}.svg",
                });
            }
        }

        var words = new
        {
            what = T("What it is", "Що це"),
            where = T("Where from", "Звідки"),
            old = T("Since when", "Відколи"),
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
          <div class="hero-text"><p>{HubLead}</p></div>
          {Map("../")}
        </section>
        {Atlas(true)}
        """;

    private string Atlas(bool hub)
    {
        var home = hub ? "../" : "";
        var heading = hub ? "" : $"<h2>{T("All ornaments", "Усі орнаменти")}</h2>";
        return $"""
            <section id="schools"><div class="wrap">
              {heading}
              <div class="cards mosaic">{string.Concat(schools.Select(s => Card(s, home)))}</div>
            </div></section>
            """;
    }

    private string Card(Tradition school, string home) => $"""
        <a class="card" data-school="{school.Key}" data-land="{school.Land}" href="{home}schools/{school.Key}/">
          <span class="cloth"><img loading="lazy" src="{home}schools/{school.Key}.svg" alt="" width="180" height="180"></span>
          <strong>{H(school.Data.Title.In(language))}</strong>
          <span class="where">{H(school.Data.Place.In(language))}</span>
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
        foreach (var uri in school.Sources.Where(uri => pages.TrueForAll(p => p.Url != uri)))
            pages.Add((uri, SourceName(uri), PageKind(uri), ""));
        string Marks(IEnumerable<int> numbers) =>
            string.Concat(numbers.Where(n => n > 0).Distinct().Order().Select(n => $"<sup><a href=\"#ref-{n}\">{n}</a></sup>"));
        string Ids(IEnumerable<string> ids) => Marks(ids.Select(id => data.Bibliography.ToList().FindIndex(s => s.Id == id) + 1));
        string Cite(string field) => Ids(data.Citations.GetValueOrDefault(field, []));
        string Pages(int[] references) => Marks(references.Select(n => pages.FindIndex(p => p.Url == school.Sources[n - 1]) + 1));

        var history = data.History.Select(fact => $"""
            <li>{(fact.Year is { } year ? $"<b>{(year < 0 ? T($"{-year} BC", $"{-year} до н. е.") : year)}</b>" : "")}<p>{H(fact.Text.In(language))}{Ids(fact.Sources)}</p></li>
            """);
        // A sketch helps only when every motif on the page has one of its own.
        var sketches = school.Motifs.Select(m => Sketch.Draw(m.Symbol)).ToArray();
        var drawn = sketches.Distinct(StringComparer.Ordinal).Count() == sketches.Length;
        var motifs = school.Motifs.Select((m, i) => $"""
            <div class="motif">
              {(drawn ? sketches[i] : "")}
              <h3>{H(m.Name)}</h3><p>{H(m.Description)}{Pages(m.References)}</p>
            </div>
            """);
        var objects = data.Motifs.Where(m => m.Provenance.Museum is not null).DistinctBy(m => m.Provenance.Url).Select(m => $"""
            <li><a href="{H(m.Provenance.Url.AbsoluteUri)}">{H(string.Join(", ", new[] { m.Provenance.Museum, m.Provenance.Inventory, m.Provenance.Date?.In(language) }.Where(t => !string.IsNullOrEmpty(t))))} ↗</a></li>
            """).ToArray();
        var links = pages.Select((page, i) => $"""
            <li id="ref-{i + 1}"><a href="{H(page.Url.AbsoluteUri)}">{H(page.Title)} ↗</a><span>{H(page.Kind)}{(page.Note.Length > 0 ? $". {H(page.Note)}" : "")}</span></li>
            """);
        var neighbours = schools.Where(s => s != school && s.Region == school.Region)
            .Concat(schools.Where(s => s != school && s.Craft == school.Craft))
            .Concat(Enumerable.Range(1, 4).Select(i => schools[(index + i) % schools.Count])).Distinct().Take(4);
        var since = data.Evidence.Earliest;
        return $"""
            <article>
              <section class="story-top">
                <div>
                  <p class="where">{H(school.Craft)}, {H(school.Region)}</p>
                  <h1>{title}</h1>
                  <p class="lead">{H(data.Description.In(language))}{Cite("description")}</p>
                </div>
                <div class="big-cloth"><img src="{folder}cover.svg" alt="{title}" width="760" height="760"></div>
              </section>
              <section class="facts">
                <div><h2>{T("Where from", "Звідки")}</h2><p>{H(data.Place.In(language))}{Cite("place")}</p></div>
                <div><h2>{T("What it adorned", "Що прикрашали")}</h2><p>{H(data.Usage.In(language))}{Cite("usage")}</p></div>
                {(since is null ? "" : $"<div><h2>{T("Oldest evidence", "Найдавніший доказ")}</h2><p>{H(since.Text.In(language))}{Ids(since.Sources)}</p></div>")}
              </section>
              <section class="story">
                <div>
                  <h2>{T("History", "Історія")}</h2>
                  <ol class="years">{string.Concat(history)}</ol>
                </div>
                <div>
                  <h2>{T("How it is made", "Як це роблять")}</h2>
                  <p>{H(data.Technique.In(language))}{Cite("technique")}</p>
                  {(school.Located ? $"<div class=\"locator\">{Ukraine.Locator(language, Oblast(data))}</div>" : "")}
                </div>
              </section>
              <section class="colours">
                <div class="swatches">{string.Concat(school.Palette.Distinct().Select(c => $"<i style=\"background:{c}\"></i>"))}</div>
                <div class="wrap"><h2>{T("Traditional colours", "Традиційні барви")}</h2><p>{H(data.Colors.In(language))}{Cite("colors")}</p></div>
              </section>
              <section class="motifs wrap">
                <h2>{T("What is in the pattern", "Що у візерунку")}</h2>
                <div>{string.Concat(motifs)}</div>
              </section>
              <section class="try">
                <h2>{T("Make your own from this ornament", "Збери свій візерунок із цього орнаменту")}</h2>
                <a class="solid" href="../../#school={school.Key}">{T("Open the constructor", "Відкрити конструктор")} →</a>
              </section>
              <section class="proof wrap">
                <div><h2>{T("Sources", "Джерела")}</h2>
                <p>{T("The sources describe the craft, its motifs and colours. The drawing is ours: we compose it from those motifs.",
                    "Джерела описують ремесло, його мотиви й барви. Малюнок наш: ми складаємо його з цих мотивів.")}</p>
                <p><a href="{folder}cover.svg" download>{T("Download the picture", "Завантажити малюнок")}</a> <a href="{folder}cover.txt" download>{T("Text about it", "Текст про нього")}</a></p></div>
                <ol class="sources">{string.Concat(links)}</ol>
                {(objects.Length == 0 ? "" : $"<h3>{T("Museum objects", "Музейні речі")}</h3><ul class=\"sources\">{string.Concat(objects)}</ul>")}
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

    private string PageKind(Uri uri) => uri.Host switch
    {
        "uk.wikipedia.org" or "en.wikipedia.org" or "www.encyclopediaofukraine.com" or "esu.com.ua" => T("Encyclopedia", "Енциклопедія"),
        "mcip.gov.ua" or "ich.unesco.org" => T("Heritage register", "Реєстр спадщини"),
        "kyiv.ua.museum-digital.org" or "museum.kh.ua" or "opishne-museum.gov.ua" or "honchar.org.ua" or "lemkovillage.org.ua" or "choim.org" => T("Museum", "Музей"),
        "mincult.gov.ua" or "mininfra.gov.ua" or "culture.te.gov.ua" or "www.kmu.gov.ua" => T("Official publication", "Офіційна публікація"),
        _ when uri.AbsolutePath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) => T("Publication (PDF)", "Публікація (PDF)"),
        _ => T("Article", "Стаття"),
    };

    private string SourceName(Uri uri) => uri.Host switch
    {
        "uk.wikipedia.org" => T("Ukrainian Wikipedia", "Українська Вікіпедія"),
        "en.wikipedia.org" => T("English Wikipedia", "Англійська Вікіпедія"),
        "ich.unesco.org" => T("UNESCO", "ЮНЕСКО"),
        "www.encyclopediaofukraine.com" => T("Encyclopedia of Ukraine", "Енциклопедія України"),
        "mcip.gov.ua" => T("National inventory", "Національний перелік"),
        "www.ukrinform.ua" => T("Ukrinform", "Укрінформ"),
        "www.radiosvoboda.org" => T("Radio Liberty", "Радіо Свобода"),
        "www.inst-ukr.lviv.ua" => T("Y. Yakovyshyna, 2012", "Я. Яковишина, 2012"),
        "crees.ku.edu" => T("University of Kansas", "Канзаський університет"),
        "nz.lviv.ua" => T("Ethnology Notebooks", "Народознавчі зошити"),
        "isp.pano.pl.ua" => T("T. Shnurenko, 2018", "Т. Шнуренко, 2018"),
        "pednauki.pnpu.edu.ua" => T("Pedagogical Sciences", "Педагогічні науки"),
        "er.knutd.edu.ua" => T("KNUTD, 2018", "КНУТД, 2018"),
        "dspace.vspu.edu.ua" => T("VSPU repository", "Репозитарій ВДПУ"),
        "eprints.oa.edu.ua" => T("N. Bendiuk", "Н. Бендюк"),
        "api.sopw.openform.pl" => "Studia Ucrainica Varsoviensia",
        "www.ukrainer.net" => "Ukraïner",
        "www.ornek-crimea.com" => T("What is Ornek?", "Що таке орнек?"),
        "kyiv.ua.museum-digital.org" => T("Kosmach shirt", "Космацька сорочка"),
        "epub.chnpu.edu.ua" => T("Chernihiv embroidery, 2021", "Вишивка Чернігівщини, 2021"),
        "svr.pnu.edu.ua" => T("Dissertation", "Дисертація"),
        _ => uri.Host.Replace("www.", "", StringComparison.Ordinal),
    };
}
