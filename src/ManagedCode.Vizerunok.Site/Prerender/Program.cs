using System.Xml.Linq;
using ManagedCode.Vizerunok;
using Prerender;

var root = args[0];
var url = new Uri(args[1]).AbsoluteUri.TrimEnd('/') + "/";
var editions = new[]
{
    new Edition(root, url, PatternLanguage.English),
    new Edition(root, url, PatternLanguage.Ukrainian),
};

XNamespace sitemap = "http://www.sitemaps.org/schemas/sitemap/0.9";
XNamespace xhtml = "http://www.w3.org/1999/xhtml";
var urls = new XElement(sitemap + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", xhtml));
foreach (var edition in editions)
{
    edition.Publish();
    foreach (var path in edition.Paths)
    {
        urls.Add(new XElement(sitemap + "url", new XElement(sitemap + "loc", edition.BaseUrl + path),
            editions.Select(other => Alternate(other.Lang, other.BaseUrl + path)), Alternate("x-default", url + path)));
    }
}

var icon = Edition.Star.Replace("aria-hidden=\"true\"", "xmlns=\"http://www.w3.org/2000/svg\" fill=\"#d8102a\"", StringComparison.Ordinal);
File.WriteAllText(Path.Combine(root, "favicon.svg"), icon);
urls.Save(Path.Combine(root, "sitemap.xml"));
File.WriteAllText(Path.Combine(root, "robots.txt"), $"User-agent: *\nAllow: /\nSitemap: {url}sitemap.xml\n");

XElement Alternate(string lang, string href) => new(xhtml + "link",
    new XAttribute("rel", "alternate"), new XAttribute("hreflang", lang), new XAttribute("href", href));
