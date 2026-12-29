using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace HousesWeb.Tenancy;

// 35.5: a süti és a ház összekötése.
// A belépési sütiben benne van, melyik házé. Másik háznál nem érvényes.
public static class TenantClaims
{
    public const string TenantId = "tenant";

    public static Claim Create(CurrentTenant tenant)
    {
        return new Claim(TenantId, tenant.Id.ToString(CultureInfo.InvariantCulture));
    }

    public static Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        CurrentTenant tenant =
            context.HttpContext.RequestServices.GetRequiredService<CurrentTenant>();
        string? owner = context.Principal?.FindFirstValue(TenantId);
        if (owner != tenant.Id.ToString(CultureInfo.InvariantCulture))
        {
            context.RejectPrincipal();
        }
        return Task.CompletedTask;
    }
}
