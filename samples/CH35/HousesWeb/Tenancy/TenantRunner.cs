using HousesWeb.Data;
using HousesWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Tenancy;

// 35.5: háttérmunka házanként.
// A háttérmunkának nincs címe: házanként külön kört fut.
public class TenantRunner(IServiceScopeFactory scopes, ILogger<TenantRunner> logger)
{
    public async Task ForEachAsync(Func<IServiceProvider, Task> work)
    {
        List<Tenant> tenants;
        await using (AsyncServiceScope scope = scopes.CreateAsyncScope())
        {
            tenants = await scope.ServiceProvider.GetRequiredService<HousesDbContext>()
                .Tenants.AsNoTracking().ToListAsync();
        }
        foreach (Tenant tenant in tenants)
        {
            await using AsyncServiceScope scope = scopes.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<CurrentTenant>().Set(tenant);
            try
            {
                await work(scope.ServiceProvider);
            }
            catch (Exception exception)
            {
                // Az egyik ház hibája miatt a többi ne maradjon ki.
                logger.LogError(exception, "Sikertelen kör: {Tenant}", tenant.Name);
            }
        }
    }
}
