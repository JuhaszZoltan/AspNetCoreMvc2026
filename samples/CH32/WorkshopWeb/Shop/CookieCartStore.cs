using System.Text.Json;

namespace WorkshopWeb.Shop;

// 25.2: a látogató kosara sütiben.
public class CookieCartStore(IHttpContextAccessor accessor) : ICartStore
{
    public const string CookieName = "cart";

    // Egy süti legfeljebb 4 KB, ennyi termék biztosan elfér benne.
    private const int MaxProducts = 50;

    private static readonly TimeSpan lifetime = TimeSpan.FromHours(6);

    private HttpContext Http => accessor.HttpContext!;

    public Task<Dictionary<int, int>> GetAsync()
    {
        return Task.FromResult(Read());
    }

    public Task SetAsync(int productId, int quantity)
    {
        Dictionary<int, int> items = Read();
        if (quantity > 0)
        {
            items[productId] = quantity;
        }
        else
        {
            items.Remove(productId);
        }
        Http.Response.Cookies.Append(CookieName, JsonSerializer.Serialize(items),
            new CookieOptions
            {
                MaxAge = lifetime,
                HttpOnly = true,
                Secure = Http.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true
            });
        return Task.CompletedTask;
    }

    public void Clear()
    {
        Http.Response.Cookies.Delete(CookieName);
    }

    // A süti a látogató gépén van, bármit beleírhat: csak az értelmes rész marad.
    private Dictionary<int, int> Read()
    {
        string? text = Http.Request.Cookies[CookieName];
        if (text is null)
        {
            return [];
        }
        try
        {
            Dictionary<int, int>? items =
                JsonSerializer.Deserialize<Dictionary<int, int>>(text);
            return (items ?? [])
                .Where(item => item.Value is > 0 and <= CartService.MaxQuantity)
                .Take(MaxProducts)
                .ToDictionary();
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
