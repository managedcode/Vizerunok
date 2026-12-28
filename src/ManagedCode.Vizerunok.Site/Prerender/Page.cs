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
                ( >= 11 and <= 14, _) => "шкіл",
                (_, 1) => "школа",
                (_, >= 2 and <= 4) => "школи",
                _ => "шкіл",
            };
            return T($"{n} schools", $"{n} {word}");
        }
    }

    private string HubTitle => T("Ukrainian folk patterns by region", "Українські орнаменти за регіонами");
    private string HubLead => T("Choose a tile to explore the story, motifs, colors and techniques of each school.",
        "Вибери плитку, щоб дізнатися про історію, мотиви, барви й техніки кожної школи.");
    private string HomeTitle => T("Ukrainian Pattern Generator from Your Name | Vizerunok", "Генератор українського візерунка за іменем | Візерунок");
    private string Description => T(
        $"Type a name and get your own Ukrainian folk pattern: embroidery, painting, pysanka or pottery from one of {schools.Count} regional schools. Download SVG or PNG for free.",
        $"Введи ім’я і отримай свій український орнамент: вишивка, розпис, писанка чи кераміка однієї з {schools.Count} народних шкіл. Завантаж SVG або PNG безкоштовно.");
    private string Keywords => T(
        "Ukrainian pattern generator, Ukrainian embroidery pattern, vyshyvanka pattern, Ukrainian folk art, name pattern, Petrykivka painting, pysanka pattern, Ukrainian ornament SVG",
        "український візерунок, український орнамент, генератор орнаменту, генератор візерунка, вишиванка, ім’я у вишивці, орнамент за іменем, петриківський розпис, писанка, вишивка, орнамент svg");

    internal const string Star = """
        <svg viewBox="-12 -12 24 24" aria-hidden="true"><path d="M0 0V4.3L-4.3 10.2V4.3ZM0 0V-4.3L-4.3-10.2V-4.3ZM0 0V4.3L4.3 10.2V4.3ZM0 0V-4.3L4.3-10.2V-4.3ZM0 0L-4.3 4.3H-10.2L-4.3 0ZM0 0L-4.3-4.3H-10.2L-4.3 0ZM0 0L4.3 4.3H10.2L4.3 0ZM0 0L4.3-4.3H10.2L4.3 0Z"/><path fill="white" d="M0-1.9L1.9 0L0 1.9L-1.9 0Z"/></svg>
        """;

    private string Header(string path)
    {
        var home = HomePath(path);
        var other = home + T("uk/", "../") + path;
        return $"""
            <header>
              <a class="brand" href="{home}">{Star}{Brand}</a>
              <nav>
                <a href="{(path.Length == 0 ? "#schools" : home + "schools/")}">{Count}</a>
                <a class="dev" href="{home}#project">{T("Developers", "Розробникам")}</a>
                <a id="language" hreflang="{T("uk", "en")}" href="{other}">{T("Українською", "English")}</a>
              </nav>
            </header>
            """;
    }

    private static string HomePath(string path) => path.Length == 0 ? "./" : string.Concat(Enumerable.Repeat("../", path.Count(c => c == '/')));

    private void Page(string path, string title, string description, string keywords, string content, string? schema = null)
    {
        var home = HomePath(path);
        var assets = home + T("", "../");
        var canonical = BaseUrl + path;
        var social = BaseUrl + "social.png";
        var type = path.Length > "schools/".Length ? "article" : "website";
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
              <meta property="og:image" content="{social}">
              <meta property="og:image:alt" content="{HomeTitle}">
              <meta property="og:image:width" content="1200">
              <meta property="og:image:height" content="630">
              <meta name="twitter:card" content="summary_large_image">
              <meta name="twitter:title" content="{H(title)}">
              <meta name="twitter:description" content="{H(description)}">
              <meta name="twitter:image" content="{social}">
              <meta name="twitter:image:alt" content="{HomeTitle}">
              <link rel="icon" type="image/svg+xml" href="{assets}favicon.svg">
              <link rel="apple-touch-icon" sizes="180x180" href="{assets}apple-touch-icon.png">
              <link rel="preload" as="font" type="font/woff2" crossorigin href="{assets}fonts/onest-{T("latin", "cyrillic")}.woff2">
              <link rel="stylesheet" href="{assets}site.css">
              {(schema is null ? "" : $"<script type=\"application/ld+json\">{schema}</script>")}
              <script type="module" src="{assets}site.js"></script>
            </head>
            <body>
              <main>{content}</main>
              <footer>
                <a href="https://managed-code.com">© 2026 Managed Code</a>
                <a href="{Repo}">GitHub</a>
                <a href="{Repo}/blob/main/LICENSE">MIT</a>
                <a href="{Sources}">{T("Sources", "Джерела")}</a>
                <a href="{Sources}#interpretation">{T("Tradition and interpretation", "Традиція й авторська інтерпретація")}</a>
              </footer>
            </body>
            </html>
            """);
    }

    private string Application() => $$"""
        {"@context":"https://schema.org","@type":"WebApplication","name":{{Json(Brand)}},"url":{{Json(BaseUrl)}},
        "image":{{Json(BaseUrl + "social.png")}},"applicationCategory":"DesignApplication","operatingSystem":"Any",
        "inLanguage":{{Json(Lang)}},"author":{"@type":"Organization","name":"Managed Code","url":"https://managed-code.com"},
        "offers":{"@type":"Offer","price":"0","priceCurrency":"USD"} }
        """;

    private string ArticleData(Tradition school)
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
               "description":{{Json(Summary(school, two: true))}},"citation":{{Json(school.Data.Sources)}} },
              {"@type":"BreadcrumbList","itemListElement":{{Json(items)}} }
            ]}
            """;
    }
}
