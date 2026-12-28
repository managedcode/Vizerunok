using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private static string Position(School school)
    {
        var (x, y) = Ukraine.Project(school.Longitude, school.Latitude);
        return $"left:{(x - 130) / 11:0.####}%;top:{(y - 60) / 7.6:0.####}%";
    }

    private string Oblast(School school) => Ukraine.At(language, school.Longitude, school.Latitude)?.Code ?? "";

    private string Map(string home)
    {
        var pins = new StringBuilder();
        var tiles = new StringBuilder();
        foreach (var school in schools.Where(s => s.Located))
        {
            var key = school.Key;
            var title = H(school.Data.Title.In(language));
            var target = $"href=\"{home}schools/{key}/\" data-school=\"{key}\" data-oblast=\"{Oblast(school.Data)}\" aria-label=\"{title}\"";
            pins.Append($"<a class=\"pin\" {target} style=\"{Position(school.Data)}\"></a>");
            tiles.Append($"<a class=\"map-tile\" {target}><img loading=\"lazy\" src=\"{home}schools/{key}.svg\" alt=\"\">{H(school.Label)}</a>");
        }
        return $"""
            <div id="map">
              <div>
                <div class="land">{Ukraine.Map(language, T("Map of Ukraine with its oblasts", "Мапа України з областями"))}{pins}</div>
                <p id="map-label">{T("Select a point or a tile to explore its ornament.", "Обери точку на карті або плитку, щоб роздивитися орнамент.")}</p>
              </div>
              <div class="map-key">{tiles}</div>
              <dialog id="near" aria-labelledby="near-title">
                <div class="dialog-head"><h2 id="near-title">{T("Ornaments nearby", "Орнаменти поруч")}</h2>
                  <form method="dialog"><button aria-label="{T("Close", "Закрити")}">×</button></form></div>
                <div class="near-list"></div>
              </dialog>
            </div>
            """;
    }

    private string Hub() => $"""<div class="wrap">{Header("schools/")}</div>{Atlas(true)}""";

    private string Atlas(bool hub)
    {
        var home = hub ? "../" : "";
        var tag = hub ? "h1" : "h2";
        var groups = schools.GroupBy(s => s.Region).Select(region => $"""
            <div class="region" style="--count:{region.Count()}">
              <h3>{H(region.Key)}</h3>
              <div class="cards">{string.Concat(region.Select(s => Card(s, home)))}</div>
            </div>
            """);
        return $"""
            <section id="schools" class="wrap">
              <div class="num"><b>{schools.Count}</b><div>
                <{tag}>{T("ornaments from across Ukraine", "орнаментів з усієї України")}</{tag}>
                <p>{HubLead}</p>
              </div></div>
              {Map(home)}
              <div class="regions">{string.Concat(groups)}</div>
            </section>
            """;
    }

    private string Card(Tradition school, string home) => $"""
        <a class="card" data-school="{school.Key}" href="{home}schools/{school.Key}/">
          <img loading="lazy" src="{home}schools/{school.Key}.svg" alt="" width="180" height="180">
          <strong>{H(school.Data.Title.In(language))}</strong>
          <div class="k">{H(school.Data.Place.In(language))}</div>
          <p>{H(Summary(school))}</p>
        </a>
        """;

    private static string Notes(int[] references) =>
        string.Concat(references.Select(n => $" <sup><a href=\"#ref-{n}\">[{n}]</a></sup>"));

    private string Article(Tradition school)
    {
        var data = school.Data;
        var title = H(data.Title.In(language));
        var index = schools.IndexOf(school);
        var previous = schools[(index + schools.Count - 1) % schools.Count];
        var next = schools[(index + 1) % schools.Count];
        var folder = $"../../pictures/{school.Key}/";
        var place = data.Place.In(language);
        var caption = string.Join(" · ", new[] { school.Craft, school.Region, place }.Distinct(StringComparer.Ordinal));
        var locator = school.Located
            ? $"<div class=\"land locator\" title=\"{H(school.Oblast)}\">{Ukraine.Locator(language, Oblast(data))}<i class=\"pin\" style=\"{Position(data)}\"></i></div>" : "";
        string Cite(string key) => Notes(school.References.GetValueOrDefault(key, []));
        string Sample(string file, string label) => $"""
            <figure class="{file}">
              <img src="{folder}{file}.svg" alt="{title} · {label}">
              <figcaption><span class="k">{label}</span><a href="{folder}{file}.svg" download>SVG</a><a href="{folder}{file}.txt" download>TXT</a></figcaption>
            </figure>
            """;
        var lead = Summary(school);
        var body = data.Story.In(language)[lead.Length..].Trim();
        var usage = string.IsNullOrWhiteSpace(school.Usage) ? "" :
            $"<h2>{T("Where it is used", "Де використовують")}</h2><p>{H(school.Usage)}{Cite("usage")}</p>";
        var motifs = school.Motifs.Select(m => $"""
            <div class="motif">
              {Sketch.Draw(m.Symbol)}
              <div><h3>{H(m.Name)}</h3><p>{H(m.Description)}{Notes(m.References)}</p></div>
            </div>
            """);
        var swatches = school.Palette.Distinct().Select(c => $"<span><i style=\"background:{c}\"></i>{c}</span>");
        var links = school.Sources.Select((uri, i) => $"""
            <li id="ref-{i + 1}"><a href="{H(uri.AbsoluteUri)}">{H(SourceName(uri))} · {SourceKind(uri)} ↗</a></li>
            """);
        var neighbours = schools.Where(s => s != school && s.Region == school.Region).ToArray();
        var related = neighbours.Length == 0 ? "" : $"""
            <h2>{H(school.Region)}</h2>
            <div class="cards">{string.Concat(neighbours.Select(s => Card(s, "../../")))}</div>
            """;
        return $"""
            <div class="wrap">
              {Header($"schools/{school.Key}/")}
              <article>
                <div class="title-block rule">
                  <div><h1>{title}</h1><p class="k">{H(caption)}{Cite("place")}</p></div>
                  {locator}
                </div>
                <div class="samples">
                  {Sample("tile", ShapeName("tile"))}
                  {Sample("strip", ShapeName("strip"))}
                  {Sample("repeat", T("Repeat", "Рапорт"))}
                </div>
                <div class="research">
                  <div class="history">
                    <div class="k">{T("History of the ornament", "Історія орнаменту")}</div>
                    <p class="lead">{H(lead)}{(body.Length == 0 ? Cite("story") : "")}</p>
                    {(body.Length == 0 ? "" : $"<p>{H(body)}{Cite("story")}</p>")}
                    <div class="fact"><h2 class="k">{T("Technique", "Техніка")}</h2><p>{H(data.Technique.In(language))}{Cite("technique")}</p></div>
                    {usage}
                  </div>
                  <div>
                    <h2>{T("Motifs", "Мотиви")}</h2>
                    <div class="motifs">{string.Concat(motifs)}</div>
                  </div>
                  <div class="fact">
                    <h2>{T("Traditional colours", "Традиційні барви")}</h2>
                    <p>{H(data.Colors.In(language))}{Cite("colors")}</p>
                    <div class="swatches">{string.Concat(swatches)}</div>
                  </div>
                  <div class="fact">
                    <h2>{T("Sources", "Джерела")}</h2>
                    <ol class="sources">{string.Concat(links)}</ol>
                  </div>
                </div>
                <div class="interpretation rule">
                  <div><h2>{T("Tradition and interpretation", "Традиція й інтерпретація")}</h2>
                    <p>{T("The sources describe the craft, motifs and customary colours. We drew the motif sketches and composed the tile, band and repeat. The exact shades are our digital choices.",
                    "Джерела описують ремесло, мотиви й традиційні барви. Ескізи мотивів, плитку, смугу й рапорт створили ми. Точні відтінки дібрали для екрана.")}</p>
                  </div>
                  <a class="button primary" href="../../#school={school.Key}">{T("Try it in the constructor", "Спробувати в конструкторі")} →</a>
                </div>
              </article>
              {related}
              <nav class="turn">
                <a rel="prev" href="../{previous.Key}/">← {H(previous.Data.Title.In(language))}</a>
                <a rel="next" href="../{next.Key}/">{H(next.Data.Title.In(language))} →</a>
              </nav>
            </div>
            """;
    }

    private string SourceKind(Uri uri) => uri.Host switch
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
