using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace WorkshopWeb.Tests;

// 21.4: üres gyorsítótár azoknak a teszteknek, amelyek maguk építik fel a service-t.
public static class TestCache
{
    public static HybridCache Create()
    {
        ServiceCollection services = new();
        services.AddHybridCache();
        return services.BuildServiceProvider().GetRequiredService<HybridCache>();
    }
}
