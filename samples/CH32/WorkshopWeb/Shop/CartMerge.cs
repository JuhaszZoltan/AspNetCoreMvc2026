using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using WorkshopWeb.Data;

namespace WorkshopWeb.Shop;

// 25.4: két kosárból egy.
public static class CartMerge
{
    // Belépés után: a sütiben gyűjtött kosár átkerül a vevő saját kosarába.
    public static async Task RunAsync(CookieSignedInContext signIn)
    {
        IServiceProvider services = signIn.HttpContext.RequestServices;
        CookieCartStore guestCart = services.GetRequiredService<CookieCartStore>();
        Dictionary<int, int> items = await guestCart.GetAsync();
        if (items.Count == 0)
        {
            return;
        }
        string userId = signIn.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;
        try
        {
            // Saját context: ha itt hiba van, ne ragadjon át a belépésre.
            await using AsyncServiceScope scope = services.CreateAsyncScope();
            ApplicationDbContext context =
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await new DatabaseCartStore(context, userId).MergeAsync(items);
            guestCart.Clear();
        }
        catch (Exception exception)
        {
            // A süti megmarad, a következő belépés újra megpróbálja.
            services.GetRequiredService<ILogger<CookieCartStore>>()
                .LogError(exception, "A kosár összevonása nem sikerült");
        }
    }
}
