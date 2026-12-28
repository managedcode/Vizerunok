using System.Xml.Linq;
using Atlas;
using ManagedCode.Vizerunok;

// Writes what the pages are built from: pictures with their explanations, and one JSON file per language.
var (root, data) = (args[0], args[1]);
var url = new Uri(args[2]).AbsoluteUri.TrimEnd('/') + "/";
foreach (var folder in new[] { "schools", "kinds", "patterns", "pictures", "names", "create", "about", "sources", "terms", "uk" }.Select(name => Path.Combine(root, name)).Where(Directory.Exists))
    Directory.Delete(folder, true);

var editions = new[]
{
    new Edition(root, data, url, PatternLanguage.English),
    new Edition(root, data, url, PatternLanguage.Ukrainian),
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

File.WriteAllText(Path.Combine(root, "favicon.svg"), Edition.Icon);
File.WriteAllText(Path.Combine(root, "sitemap.xml"), $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n{urls}\n");
File.WriteAllText(Path.Combine(root, "robots.txt"), $"User-agent: *\nAllow: /\nSitemap: {url}sitemap.xml\n");

XElement Alternate(string lang, string href) => new(xhtml + "link",
    new XAttribute("rel", "alternate"), new XAttribute("hreflang", lang), new XAttribute("href", href));
