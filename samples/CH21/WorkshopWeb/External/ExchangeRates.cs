using Microsoft.Extensions.Caching.Hybrid;

namespace WorkshopWeb.External;

// 21.3: a siker egy óráig, a kudarc egy percig marad a gyorsítótárban.
public class ExchangeRates(
    ExchangeRateClient client, HybridCache cache, ILogger<ExchangeRates> logger)
{
    private const string CacheKey = "euro";

    private static readonly HybridCacheEntryOptions forSuccess =
        new() { Expiration = TimeSpan.FromHours(1) };

    private static readonly HybridCacheEntryOptions forFailure =
        new() { Expiration = TimeSpan.FromMinutes(1) };

    // null, ha most nem érhető el: az oldal euróár nélkül is teljes.
    public async Task<ExchangeRate?> GetEuroAsync()
    {
        try
        {
            return await cache.GetOrCreateAsync<ExchangeRate?>(CacheKey,
                async token => await client.GetEuroAsync(token), forSuccess);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Nincs euróárfolyam, egy percig nem kérdezzük");
            await cache.SetAsync<ExchangeRate?>(CacheKey, null, forFailure);
            return null;
        }
    }
}
