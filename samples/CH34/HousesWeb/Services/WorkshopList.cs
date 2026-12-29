using HousesWeb.Data;
using HousesWeb.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

namespace HousesWeb.Services;

// 33.5: gyorsítótár több házhoz.
public record WorkshopItem(int Id, string Code, string Title, DateTime StartsAt);

public class WorkshopList(HousesDbContext context, HybridCache cache, CurrentTenant tenant)
{
    public async Task<List<WorkshopItem>> GetAsync(CancellationToken cancellationToken)
    {
        // A gyorsítótár közös: a ház azonosítója nélkül az első kérdező listáját kapná mindenki.
        return await cache.GetOrCreateAsync(CacheKey(tenant.Id), async token =>
            await context.Workshops
                .Where(w => w.StartsAt > DateTime.Now)
                .OrderBy(w => w.StartsAt)
                .Select(w => new WorkshopItem(w.Id, w.Code, w.Title, w.StartsAt))
                .ToListAsync(token), cancellationToken: cancellationToken);
    }

    public ValueTask ClearAsync()
    {
        return cache.RemoveAsync(CacheKey(tenant.Id));
    }

    private static string CacheKey(int tenantId)
    {
        return $"workshops:{tenantId}";
    }
}
