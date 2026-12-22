using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using SuperWindowsServer.Services;

namespace SuperWindowsServer.Controllers;

public class SeoController : Controller
{
    private readonly IContentService _content;

    public SeoController(IContentService content)
    {
        _content = content;
    }

    [HttpGet("/sitemap.xml")]
    [Produces("application/xml")]
    public IActionResult Sitemap()
    {
        var site = _content.GetSiteSettings();
        var metas = _content.GetAllPageMeta().Values
            .Where(m => m.CanonicalPath != "/cloud-servers" && m.CanonicalPath != "/windows-vps");
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        var urlset = new XElement(ns + "urlset",
            metas.Select(m => new XElement(ns + "url",
                new XElement(ns + "loc", site.BaseUrl.TrimEnd('/') + m.CanonicalPath),
                new XElement(ns + "changefreq", "weekly"),
                new XElement(ns + "priority", m.CanonicalPath == "/" ? "1.0" : "0.8")
            ))
        );

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), urlset);
        return Content(doc.ToString(), "application/xml", Encoding.UTF8);
    }

    [HttpGet("/robots.txt")]
    [Produces("text/plain")]
    public IActionResult Robots()
    {
        var site = _content.GetSiteSettings();
        var sb = new StringBuilder();
        sb.AppendLine("User-agent: *");
        sb.AppendLine("Allow: /");
        sb.AppendLine("Disallow: /api/");
        sb.AppendLine("Disallow: /enquiry/");
        sb.AppendLine($"Sitemap: {site.BaseUrl.TrimEnd('/')}/sitemap.xml");
        return Content(sb.ToString(), "text/plain", Encoding.UTF8);
    }
}
