using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using WorkshopWeb.Data;
using WorkshopWeb.Services;

namespace WorkshopWeb.Shop;

// 25.3: a bolt szolgáltatásai; itt dől el, melyik kosártároló jár a látogatónak.
public static class ShopSetup
{
    public static IServiceCollection AddShop(this IServiceCollection services)
    {
        services.AddScoped<CookieCartStore>();
        // Aki belépett, annak az adatbázisban van a kosara, a többieké sütiben.
        services.AddScoped<ICartStore>(provider =>
            provider.GetRequiredService<ICurrentUser>().Id is string userId
                ? new DatabaseCartStore(
                    provider.GetRequiredService<ApplicationDbContext>(), userId)
                : provider.GetRequiredService<CookieCartStore>());
        services.AddScoped<CartService>();
        services.AddScoped<OrderService>();
        services.AddScoped<ProductService>();

        // Jelszó, kód, Google, regisztráció: minden belépés ezen megy át.
        // PostConfigure, mert az AddIdentity az egész Events-et lecseréli.
        services.PostConfigure<CookieAuthenticationOptions>(
            IdentityConstants.ApplicationScheme,
            options => options.Events.OnSignedIn = CartMerge.RunAsync);
        return services;
    }
}
