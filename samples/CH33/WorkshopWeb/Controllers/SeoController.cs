using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WorkshopWeb.Localization;
using WorkshopWeb.Options;
using WorkshopWeb.Seo;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 31.2: robots.txt és sitemap.xml, az adatbázisból.
public class SeoController(
    WorkshopService workshopService, IOptions<SiteOptions> options,
    IWebHostEnvironment environment) : Controller
{
    private string BaseUrl => options.Value.BaseUrl.TrimEnd('/');

    // GET: /robots.txt
    [Route("robots.txt")]
    public IActionResult Robots()
    {
        // A próbaszerver soha ne kerüljön a találatok közé.
        string text = environment.IsProduction()
            ? $"""
                User-agent: *
                Disallow: /admin
                Disallow: /en/admin

                Sitemap: {BaseUrl}/sitemap.xml
                """
            : """
                User-agent: *
                Disallow: /
                """;
        return Content(text, "text/plain");
    }

    // GET: /sitemap.xml
    [Route("sitemap.xml")]
    public async Task<IActionResult> Sitemap()
    {
        List<string> urls = [BaseUrl + "/", BaseUrl + Languages.EnglishPrefix];
        foreach (string path in new[] { "/workshops", "/shop", "/home/contact" })
        {
            urls.Add(BaseUrl + path);
            urls.Add(BaseUrl + Languages.EnglishPrefix + path);
        }
        foreach (WorkshopListItem workshop in await workshopService.GetUpcomingAsync())
        {
            urls.Add(BaseUrl + Slug.WorkshopPath(workshop.Id, workshop.Title));
            urls.Add(BaseUrl + Languages.EnglishPrefix + Slug.WorkshopPath(
                workshop.Id, workshop.EnglishTitle ?? workshop.Title));
        }

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XElement root = new(ns + "urlset", urls.Select(url =>
            new XElement(ns + "url", new XElement(ns + "loc", url))));
        return Content(new XDeclaration("1.0", "utf-8", null) + root.ToString(), "application/xml");
    }
}
