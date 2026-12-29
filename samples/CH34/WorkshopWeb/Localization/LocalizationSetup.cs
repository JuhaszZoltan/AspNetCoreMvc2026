using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace WorkshopWeb.Localization;

// 31.4: a nyelvválasztás szabálya.
public static class LocalizationSetup
{
    public static IServiceCollection AddTwoLanguages(this IServiceCollection services)
    {
        services.AddLocalization(options => options.ResourcesPath = "Resources");
        services.Configure<RequestLocalizationOptions>(options =>
        {
            string[] cultures = [Languages.HungarianCulture, Languages.EnglishCulture];
            options.SetDefaultCulture(cultures[0]);
            options.AddSupportedCultures(cultures);
            options.AddSupportedUICultures(cultures);
            // Csak a cím dönt: se süti, se a böngésző nyelve.
            options.RequestCultureProviders =
            [
                new CustomRequestCultureProvider(context =>
                    Task.FromResult<ProviderCultureResult?>(new(
                        context.Request.PathBase == Languages.EnglishPrefix
                            ? Languages.EnglishCulture
                            : Languages.HungarianCulture)))
            ];
        });

        // Enélkül az /en alatt kapott süti csak az /en alatt élne.
        services.ConfigureApplicationCookie(options => options.Cookie.Path = "/");
        services.AddAntiforgery(options => options.Cookie.Path = "/");
        services.Configure<CookieTempDataProviderOptions>(options => options.Cookie.Path = "/");
        return services;
    }
}
