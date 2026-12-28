using ManagedCode.Vizerunok;

namespace Prerender;

internal sealed partial class Edition
{
    private const string Repo = "https://github.com/managedcode/Vizerunok";
    private const string Library = "https://www.nuget.org/packages/ManagedCode.Vizerunok";
    private const string Tool = "https://www.nuget.org/packages/Vizerunok";
    private string Sources => $"{Repo}/blob/main/docs/Schools{T("", ".uk")}.md";
    private string Brand => T("Vizerunok", "Візерунок");

    private string Count
    {
        get
        {
            var n = schools.Count;
            var word = (n % 100, n % 10) switch
            {
                ( >= 11 and <= 14, _) => "орнаментів",
                (_, 1) => "орнамент",
                (_, >= 2 and <= 4) => "орнаменти",
                _ => "орнаментів",
            };
            return T($"{n} ornaments", $"{n} {word}");
        }
    }

    private string[] HomeLines => language == PatternLanguage.English
        ? ["Ornaments", "of Ukraine"]
        : ["Орнаменти", "України"];
    private string[] HubLines => language == PatternLanguage.English
        ? ["Ukrainian", "folk patterns", "by region"]
        : ["Українські", "орнаменти", "за регіонами"];
    private string HubTitle => string.Join(' ', HubLines);
    private string HubLead => T("Explore the places, crafts and motifs behind each ornament. Open a pattern to see its colours, history and sources.",
        "Знайди орнамент на карті або за регіоном. Відкрий його, щоб роздивитися мотиви й барви, прочитати історію та переглянути джерела.");
    private string HomeTitle => T("Atlas of Ukrainian Ornaments and Pattern Constructor | Vizerunok", "Атлас українських орнаментів і конструктор | Візерунок");
    private string Description => T("Browse Ukrainian ornaments by region, read their stories and make a pattern from a name. Save the drawing and its story.",
        "Досліджуй українські орнаменти за регіонами, читай їхні історії та створи візерунок з імені. Збережи малюнок разом із поясненням.");
    private string Keywords => T(
        "Ukrainian pattern generator, Ukrainian embroidery pattern, vyshyvanka pattern, Ukrainian folk art, name pattern, Petrykivka painting, pysanka pattern, Ukrainian ornament SVG",
        "український візерунок, український орнамент, генератор орнаменту, генератор візерунка, вишиванка, ім’я у вишивці, орнамент за іменем, петриківський розпис, писанка, вишивка, орнамент svg");

    internal const string Star = """
        <svg viewBox="-12 -12 24 24" aria-hidden="true"><path d="M0 0V4.3L-4.3 10.2V4.3ZM0 0V-4.3L-4.3-10.2V-4.3ZM0 0V4.3L4.3 10.2V4.3ZM0 0V-4.3L4.3-10.2V-4.3ZM0 0L-4.3 4.3H-10.2L-4.3 0ZM0 0L-4.3-4.3H-10.2L-4.3 0ZM0 0L4.3 4.3H10.2L4.3 0ZM0 0L4.3-4.3H10.2L4.3 0Z"/><path fill="white" d="M0-1.9L1.9 0L0 1.9L-1.9 0Z"/></svg>
        """;

    internal static string Icon => Star.Replace("aria-hidden=\"true\"", "xmlns=\"http://www.w3.org/2000/svg\" fill=\"#d8102a\"", StringComparison.Ordinal);

    // Seven by seven stitches: a note while it is quiet, an ornament that moves while it plays.
    private static readonly string Note = "<svg viewBox=\"0 0 56 56\" aria-hidden=\"true\">" + string.Concat(
        "..#####..#...#..#...#..#...#.##..#####.###.#...#.".Select((stitch, i) =>
            $"<rect x=\"{i % 7 * 8 + 1}\" y=\"{i / 7 * 8 + 1}\" width=\"6\" height=\"6\"{(stitch == '#' ? "" : " class=\"bare\"")}/>")) + "</svg>";

    /// <summary>The music of a pattern follows the land that the pattern comes from.</summary>
    private static string Land(string region) => region switch
    {
        "Hutsulshchyna" or "Boikivshchyna" or "Lemkivshchyna" or "Zakarpattia" or "Northern Bessarabia" or "Bukovyna" or "Pokuttia" => "carpathians",
        "Volyn" or "Polissia" or "Sivershchyna" => "north",
        "Podillia" or "Halychyna" => "podillia",
        "Crimea" => "crimea",
        "Budjak" or "Lower Dnipro region" or "Northern Black Sea region" or "Pryazovia" or "Zaporizhzhia" or "Donbas" => "steppe",
        _ => "dnipro",
    };

    private string Header(string path)
    {
        var home = HomePath(path);
        var other = home + T("uk/", "../") + path;
        return $"""
            <header>
              <a class="brand" href="{home}">{Star}{Brand}</a>
              <nav>
                <a href="{home}#map">{T("Map", "Мапа")}</a>
                <a href="{home}schools/">{T("Ornaments", "Орнаменти")}</a>
                <a class="construct" href="{home}#editor">{T("Constructor", "Конструктор")}</a>
                <a id="language" hreflang="{T("uk", "en")}" href="{other}">{T("УКР", "ENG")}</a>
              </nav>
            </header>
            """;
    }

    private static string HomePath(string path) => path.Length == 0 ? "./" : string.Concat(Enumerable.Repeat("../", path.Count(c => c == '/')));

    private void Page(string path, string title, string description, string keywords, string content, Tradition? school = null)
    {
        var home = HomePath(path);
        var assets = home + T("", "../");
        var canonical = BaseUrl + path;
        var (social, alt) = Preview(path, school);
        var schema = school is not null ? ArticleData(school, social)
            : path.Length == 0 ? Application(social) : Collection(social);
        var type = school is null ? "website" : "article";
        var locale = T("en_US", "uk_UA");
        Write(path + "index.html", $"""
            <!doctype html>
            <html lang="{Lang}">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <meta name="referrer" content="no-referrer">
              <title>{H(title)}</title>
              <meta name="description" content="{H(description)}">
              <meta name="keywords" content="{H(keywords)}">
              <link rel="canonical" href="{canonical}">
              <link rel="alternate" hreflang="en" href="{url}{path}">
              <link rel="alternate" hreflang="uk" href="{url}uk/{path}">
              <link rel="alternate" hreflang="x-default" href="{url}{path}">
              <link rel="alternate" type="text/plain" href="{home}llms.txt" title="{Brand}">
              <link rel="alternate" type="text/plain" href="{home}llms-full.txt" title="{HubTitle}">
              <meta property="og:url" content="{canonical}">
              <meta property="og:locale" content="{locale}">
              <meta property="og:site_name" content="{Brand}">
              <meta property="og:type" content="{type}">
              <meta property="og:title" content="{H(title)}">
              <meta property="og:description" content="{H(description)}">
              <meta property="og:image" content="{H(social)}">
              <meta property="og:image:alt" content="{H(alt)}">
              <meta property="og:image:type" content="image/png">
              <meta property="og:image:width" content="{ShareCard.Width}">
              <meta property="og:image:height" content="{ShareCard.Height}">
              <meta name="twitter:card" content="summary_large_image">
              <meta name="twitter:title" content="{H(title)}">
              <meta name="twitter:description" content="{H(description)}">
              <meta name="twitter:image" content="{H(social)}">
              <meta name="twitter:image:alt" content="{H(alt)}">
              <link rel="icon" type="image/svg+xml" href="{assets}favicon.svg">
              <link rel="apple-touch-icon" sizes="180x180" href="{assets}apple-touch-icon.png">
              <link rel="preload" as="font" type="font/woff2" crossorigin href="{assets}fonts/FixelDisplay-Black.woff2">
              <link rel="stylesheet" href="{assets}site.css">
              <script type="application/ld+json">{schema}</script>
              <script type="module" src="{assets}site.js"></script>
            </head>
            <body>
              {Header(path)}
              <main{(school is null ? "" : $" data-school=\"{school.Key}\" data-land=\"{school.Land}\"")}>{content}</main>
              <button id="music" type="button" aria-pressed="false" title="{T("Play or stop the tune of this pattern", "Увімкнути або вимкнути мелодію візерунка")}">{Note}<span>{T("Music", "Музика")}</span></button>
              <footer>
                <a class="wordmark" href="{home}">{Brand}</a>
                <a href="https://managed-code.com">© 2026 Managed Code</a>
                <a href="{Sources}">{T("Sources", "Джерела")}</a>
                <a href="{Sources}#interpretation">{T("Tradition and interpretation", "Традиція й авторська інтерпретація")}</a>
                <a href="{Repo}">{T("For developers: GitHub", "Розробникам: GitHub")}</a>
              </footer>
            </body>
            </html>
            """);
    }

    private string Application(string image) => $$"""
        {"@context":"https://schema.org","@type":"WebApplication","name":{{Json(Brand)}},"url":{{Json(BaseUrl)}},
        "image":{{Json(image)}},"applicationCategory":"DesignApplication","operatingSystem":"Any",
        "inLanguage":{{Json(Lang)}},"author":{"@type":"Organization","name":"Managed Code","url":"https://managed-code.com"},
        "offers":{"@type":"Offer","price":"0","priceCurrency":"USD"} }
        """;

    private string Collection(string image) => $$"""
        {"@context":"https://schema.org","@type":"CollectionPage","name":{{Json(HubTitle)}},
        "url":{{Json(BaseUrl + "schools/")}},"inLanguage":{{Json(Lang)}},"image":{{Json(image)}}}
        """;

    private string ArticleData(Tradition school, string image)
    {
        var title = school.Data.Title.In(language);
        var page = BaseUrl + "schools/" + school.Key + "/";
        var crumbs = new[] { (Brand, BaseUrl), (HubTitle, BaseUrl + "schools/"), (title, page) };
        var items = crumbs.Select((entry, i) => new Dictionary<string, object>
        {
            ["@type"] = "ListItem",
            ["position"] = i + 1,
            ["name"] = entry.Item1,
            ["item"] = entry.Item2,
        });
        return $$"""
            {"@context":"https://schema.org","@graph":[
              {"@type":"Article","headline":{{Json(title)}},"url":{{Json(page)}},"inLanguage":{{Json(Lang)}},
               "image":{{Json(image)}},"description":{{Json(Summary(school, two: true))}},"citation":{{Json(school.Sources)}} },
              {"@type":"BreadcrumbList","itemListElement":{{Json(items)}} }
            ]}
            """;
    }
}
