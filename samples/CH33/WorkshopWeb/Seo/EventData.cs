using WorkshopWeb.Localization;
using WorkshopWeb.Models;

namespace WorkshopWeb.Seo;

// 31.2: strukturált adat a keresőnek.
// A foglalkozás a schema.org szavaival: ebből tud a kereső dátumot és árat mutatni.
public static class EventData
{
    public static Dictionary<string, object> Create(
        Workshop workshop, int freeSeats, string url, string place)
    {
        return new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Event",
            ["name"] = Languages.Choose(workshop.Title, workshop.EnglishTitle),
            ["description"] = Languages.Choose(
                workshop.Description, workshop.EnglishDescription),
            ["startDate"] = Format(workshop.StartsAt),
            ["endDate"] = Format(workshop.StartsAt.AddHours((double)workshop.DurationHours)),
            ["location"] = new Dictionary<string, object>
            {
                ["@type"] = "Place",
                ["name"] = "Korong Kézművesház",
                ["address"] = place
            },
            ["offers"] = new Dictionary<string, object>
            {
                ["@type"] = "Offer",
                ["price"] = workshop.Price,
                ["priceCurrency"] = "HUF",
                ["availability"] = "https://schema.org/" + (freeSeats > 0 ? "InStock" : "SoldOut"),
                ["url"] = url
            }
        };
    }

    // Az időeltolódással együtt: 2027-01-05T17:00:00+01:00
    private static string Format(DateTime time)
    {
        DateTimeOffset local = new(time, TimeZoneInfo.Local.GetUtcOffset(time));
        return local.ToString("yyyy-MM-ddTHH:mm:sszzz");
    }
}
