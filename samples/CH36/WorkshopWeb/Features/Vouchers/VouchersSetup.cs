using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Models;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace WorkshopWeb.Features.Vouchers;

// 36.3: a továbbítás a régi rendszernek.
// Átállás a régi utalványkezelőről. Ha az utolsó oldal is átjött,
// a MapLegacyVouchers és a Yarp csomag törölhető.
public static class VouchersSetup
{
    // Fájlnevek: betű, szám, pont, kötőjel, perjel. Kódolt perjel nem.
    private const string Files = @"{**rest:regex(^[\w./-]+$)}";

    public static void AddVouchers(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpForwarder();
        builder.Services.AddDbContext<LegacyContext>(options => options.UseSqlServer(
            builder.Configuration.GetConnectionString("Legacy")));
    }

    public static void MapLegacyVouchers(this WebApplication app)
    {
        if (app.Configuration["Legacy:Url"] is not string legacyUrl)
        {
            return;
        }
        // Amit a régiből bárki elérhet: a kezdőlapja, a stíluslapjai és a szkriptjei.
        string[] publicPages =
            ["/utalvany", $"/content/{Files}", $"/bundles/{Files}", $"/scripts/{Files}"];
        foreach (string page in publicPages)
        {
            app.MapForwarder(page, legacyUrl, AdaptLegacyPages);
        }
        // Minden más, amit még nem vettünk át, csak munkatársnak.
        app.MapForwarder("/utalvany/{**rest}", legacyUrl, AdaptLegacyPages)
            .RequireAuthorization(policy => policy.RequireRole(RoleNames.Staff));
    }

    private static void AdaptLegacyPages(TransformBuilderContext context)
    {
        // A belépési sütink nem tartozik a régi szerverre.
        context.AddRequestHeaderRemove("Cookie");
        // A régi oldalak tele vannak onclick-kel és style-lal:
        // rájuk lazább szabály vonatkozik (19.5).
        context.AddResponseHeader("Content-Security-Policy",
            "default-src 'self'; script-src 'self' 'unsafe-inline'; "
            + "style-src 'self' 'unsafe-inline'; frame-ancestors 'none'; "
            + "base-uri 'self'; form-action 'self'", append: false);
    }
}
