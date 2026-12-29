using Microsoft.Extensions.Options;
using WorkshopWeb.Localization;
using WorkshopWeb.Options;

namespace WorkshopWeb.Seo;

// 31.2: az oldal címe, leírása, képe.
// Amit a kereső és a közösségi oldal lát. A nézet tölti ki, a layout írja ki.
public class PageInfo
{
    private readonly string baseUrl;

    public PageInfo(IHttpContextAccessor accessor, IOptions<SiteOptions> options)
    {
        baseUrl = options.Value.BaseUrl.TrimEnd('/');
        // Alapból a mostani cím, a kérdőjel utáni rész nélkül.
        string path = accessor.HttpContext!.Request.Path.Value!.ToLowerInvariant();
        HungarianPath = path;
        EnglishPath = path;
    }

    public string? Description { get; set; }
    public string? ImagePath { get; set; }
    public bool NoIndex { get; set; }

    // Ugyanaz az oldal a két nyelven, az /en előtag nélkül.
    public string HungarianPath { get; set; }
    public string EnglishPath { get; set; }

    public string HungarianUrl => baseUrl + HungarianPath;
    public string EnglishUrl =>
        baseUrl + Languages.EnglishPrefix + EnglishPath.TrimEnd('/');
    public string Url => Languages.IsEnglish ? EnglishUrl : HungarianUrl;
    public string? ImageUrl => ImagePath is null ? null : baseUrl + ImagePath;
}
