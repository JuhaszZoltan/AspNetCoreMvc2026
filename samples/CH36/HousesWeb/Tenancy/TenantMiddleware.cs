using HousesWeb.Data;
using HousesWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Tenancy;

// 35.3: a ház kiválasztása.
// A cím dönt: korong.example.com → Korong. Ismeretlen címnél nincs mit mutatni.
public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, CurrentTenant current,
        HousesDbContext database)
    {
        string host = context.Request.Host.Host;
        Tenant? tenant = await database.Tenants.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Host == host, context.RequestAborted);
        if (tenant is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        current.Set(tenant);
        await next(context);
    }
}
