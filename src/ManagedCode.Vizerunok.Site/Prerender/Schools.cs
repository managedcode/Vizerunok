using System.Text;
using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private Layout? atlas;

    private string Map(bool hub)
    {
        var local = schools.Where(s => s.Key != "sorokoklyn").Select(s => s.Data).ToArray();
        var layout = atlas ??= new Layout(local);
        var html = new StringBuilder($"""
            <div id="map">
              <svg class="map-defs" width="0" height="0" aria-hidden="true">
                <defs><g id="land">{Ukraine.Stitches()}</g></defs>
              </svg>
              <svg class="atlas" viewBox="0 0 {Layout.Width} {layout.Height}" aria-hidden="true">
                {Land(Layout.Width, layout.Height, 770)}
            """);
        foreach (var (key, placement) in layout.Atlas)
            html.Append($"<polyline id=\"to-{key}\" points=\"{placement.Line}\"/>");
        html.Append("</svg>");

        // Narrow screens keep the same map, with more room around dense clusters.
        var positions = local.ToDictionary(s => s.Key, _ => new StringBuilder(), StringComparer.Ordinal);
        foreach (var (size, width, height) in new[] { ("xs", 288, 368), ("sm", 350, 322), ("md", 480, 368), ("lg", 680, 500) })
        {
            var landWidth = width - 18;
            var anchors = local.Select(s => Layout.Project(s, width, height, landWidth)).ToArray();
            var pins = Layout.Spread(anchors, width, height);
            html.Append($"<svg class=\"{size}\" viewBox=\"0 0 {width} {height}\" aria-hidden=\"true\">{Land(width, height, landWidth)}");
            for (var i = 0; i < pins.Length; i++)
            {
                var pin = pins[i];
                positions[local[i].Key].Append($"--{size}-x:{100 * pin.X / width:0.###}%;--{size}-y:{100 * pin.Y / width:0.###};");
                if (pin.Distance(anchors[i]) > 6)
                    html.Append($"<line x1=\"{pin.X:0.##}\" y1=\"{pin.Y:0.##}\" x2=\"{anchors[i].X:0.##}\" y2=\"{anchors[i].Y:0.##}\"/>");
            }
            html.Append("</svg>");
        }

        // Keep pins together in the tab order instead of jumping to the grid
        // and back across the page for every school.
        var tiles = new StringBuilder();
        var prefix = hub ? "" : "schools/";
        foreach (var school in schools.OrderBy(s => !layout.Atlas.ContainsKey(s.Key)))
        {
            var key = school.Key;
            var title = H(school.Data.Title.In(language));
            var label = H(school.Label);
            var target = $"href=\"{prefix}{key}/\" data-school=\"{key}\" aria-label=\"{title}\"";
            var style = "";
            var note = "";
            if (layout.Atlas.TryGetValue(key, out var item))
            {
                style = $"style=\"--x:{item.Tile.X:0.###};--y:{item.Tile.Y:0.###};--tile-width:{layout.TileWidth(item.Tile):0.##}\"";
                html.Append($"""
                    <a class="pin" {target} style="--x:{item.Pin.X:0.###};--y:{item.Pin.Y:0.###};{positions[key]}--color:{school.PinColor}">
                      <span>{label} →</span>
                    </a>
                    """);
            }
            else
            {
                note = $"<small>{T("almost all of Ukraine", "майже вся Україна")}</small>";
            }
            tiles.Append($"""
                <a class="map-tile" {target} {style} title="{title}">
                  <img loading="lazy" src="{prefix}{key}.svg" alt=""><span>{label}</span>{note}
                </a>
                """);
        }

        var hint = hub
            ? T("Tap to find a school. Tap again to open it.", "Торкнися школи на карті, а потім ще раз, щоб відкрити її.")
            : T("Tap to find a school. Tap again to choose it.", "Торкнися школи на карті, а потім ще раз, щоб вибрати її.");
        return html.Append(tiles).Append($"<p class=\"map-hint\">{hint}</p></div>").ToString();

        static string Land(int width, int height, int landWidth) =>
            $"<use href=\"#land\" mask=\"url(#{(width < 680 ? "small-stitches" : "stitches")})\" transform=\"translate({width / 2d} {height / 2d}) scale({landWidth / 1000d}) translate(-680 -438)\"/>";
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
