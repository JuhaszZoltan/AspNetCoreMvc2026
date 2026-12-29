using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;
using WorkshopWeb.Models;
using WorkshopWeb.Options;

namespace WorkshopWeb.Middleware;

// 15.3: karbantartáskor 503-at ad, a munkatársat átengedi. A beállítás újraindítás nélkül is
// átírható.
public class MaintenanceMiddleware(
    RequestDelegate next, IOptionsMonitor<SiteOptions> options)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (options.CurrentValue.MaintenanceMode
            && !context.User.IsInRole(RoleNames.Staff)
            && IsClosed(context.GetEndpoint()))
        {
            // Nincs next: a kérés innen visszafordul.
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            context.Response.Headers.RetryAfter = "600";
            return;
        }
        await next(context);
    }

    // Csak a controllerek zárnak be, a css és a kép nem.
    private static bool IsClosed(Endpoint? endpoint)
    {
        return endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>() is not null
            && endpoint.Metadata.GetMetadata<AllowDuringMaintenanceAttribute>() is null;
    }
}
