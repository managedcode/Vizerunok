using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private string Map(bool hub)
    {
        var html = new StringBuilder($"""
            <div id="map">
              <svg viewBox="0 0 1296 850" aria-hidden="true">
                <defs><path id="diamond" d="M0-4.5L4.5 0 0 4.5-4.5 0Z"/></defs>
                <g class="ukraine">{Ukraine.Stitches()}<g class="places">{Layout.Places()}</g></g>
              </svg>
            """);
        foreach (var school in schools)
        {
            var key = school.Key;
            var style = Layout.For(key) is { } tile
                ? $"style=\"--x:{tile.X};--y:{tile.Y}\"" + (tile.Above ? " class=\"above\"" : "")
                : "class=\"unplaced\"";
            var label = H(school.Label);
            var title = H(school.Data.Title.In(language));
            var note = key == "sorokoklyn" ? $"<small>{T("almost all of Ukraine", "майже вся Україна")}</small>" : "";
            var content = $"<img loading=\"lazy\" src=\"{(hub ? "" : "schools/")}{key}.svg\" alt=\"\"><span>{label}</span>{note}";
            html.Append(hub
                ? $"<a href=\"{key}/\" data-school=\"{key}\" {style} title=\"{title}\">{content}</a>"
                : $"<button value=\"{key}\" {style} title=\"{title}\">{content}</button>");
        }
        return html.Append("</div>").ToString();
    }

    private string Hub() => $"""
        <div class="wrap">
          {Header("schools/")}
          <h1>{HubTitle}</h1>
          <p class="lead">{HubLead}</p>
          {Map(hub: true)}
          <div class="cards">{string.Concat(schools.Select(s => Card(s, "../", true)))}</div>
        </div>
        """;

    private string Card(Tradition school, string home, bool full) => $"""
        <a href="{home}schools/{school.Key}/">
          <img loading="lazy" src="{home}schools/{school.Key}.svg" alt="">
          <h{(full ? 2 : 3)}>{H(school.Data.Title.In(language))}</h{(full ? 2 : 3)}>
          <p>{H(school.Data.Place.In(language))}</p>
          {(full ? $"<p>{H(Summary(school))}</p>" : "")}
        </a>
        """;

    private string Article(Tradition school)
    {
        var title = H(school.Data.Title.In(language));
        var nearby = schools.Where(s => s != school).OrderBy(s => Distance(school.Data, s.Data)).Take(4);
        var folder = $"../../pictures/{school.Key}/";
        var gallery = new[] { "tile", "card", "badge", "strip" }.Select(shape => $"""
            <figure class="{shape}">
              <img loading="lazy" src="{folder}{shape}.svg" alt="{title} · {ShapeName(shape)}">
              <figcaption>{ShapeName(shape)} <a href="{folder}{shape}.svg" download>SVG</a> <a href="{folder}{shape}.txt">TXT</a></figcaption>
            </figure>
            """);
        return $"""
            <article class="split school">
              <div class="side">
                {Header($"schools/{school.Key}/")}
                <nav class="crumb"><a href="../../">{Brand}</a> / <a href="../">{HubTitle}</a></nav>
                <h1>{title}</h1>
                {Facts(school)}
                <a class="primary" href="../../#school={school.Key}">{T("Try it with your name", "Спробувати зі своїм ім’ям")}</a>
              </div>
              <figure class="picture">
                <img src="{folder}cover.svg" alt="{title}">
                <figcaption>{ShapeName("cover")} <a href="{folder}cover.svg" download>SVG</a> <a href="{folder}cover.txt">TXT</a></figcaption>
              </figure>
            </article>
            <section class="wrap">
              <h2>{T("Other formats", "Інші формати")}</h2>
              <div class="gallery">{string.Concat(gallery)}</div>
            </section>
            <section class="wrap">
              <h2>{T("Nearby schools", "Сусідні школи")}</h2>
              <div class="cards">{string.Concat(nearby.Select(s => Card(s, "../../", false)))}</div>
            </section>
            """;
    }

    // The haversine is monotonic in the great-circle distance.
    private static double Distance(School a, School b)
    {
        const double rad = Math.PI / 180;
        return Math.Pow(Math.Sin((a.Latitude - b.Latitude) * rad / 2), 2)
            + Math.Cos(a.Latitude * rad) * Math.Cos(b.Latitude * rad)
            * Math.Pow(Math.Sin((a.Longitude - b.Longitude) * rad / 2), 2);
    }

    private string Facts(Tradition? school = null)
    {
        var data = school?.Data;
        var chips = school is null ? "" : string.Concat(school.Palette.Select(c => $"<span><i style=\"background:{c}\"></i>{c}</span>"));
        var links = data is null ? "" : string.Concat(data.Sources.Select((uri, i) => $"<a href=\"{H(uri.AbsoluteUri)}\">{i + 1}. {SourceName(uri)}</a>"));
        return $"""
            <p class="place">{H(data?.Place.In(language) ?? "")}</p><p class="history">{H(data?.Story.In(language) ?? "")}</p>
            <dl><dt>{T("Technique", "Техніка")}</dt><dd class="technique">{H(data?.Technique.In(language) ?? "")}</dd>
            <dt>{T("Motifs of this school", "Мотиви цієї школи")}</dt><dd class="motifs">{(school is null ? "" : H(Motifs(school)))}</dd>
            <dt>{T("Traditional colors", "Традиційні кольори")}</dt><dd class="colors">{H(data?.Colors.In(language) ?? "")}</dd>
            {(school is null ? $"<dt>{T("Your palette", "Твоя палітра")}</dt>" : "")}<dd class="swatches">{chips}</dd>
            <dt>{T("Sources", "Джерела")}</dt><dd class="sources">{links}</dd></dl>
            """;
    }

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
