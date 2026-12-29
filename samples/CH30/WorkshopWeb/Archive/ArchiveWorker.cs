using Microsoft.Extensions.Options;

namespace WorkshopWeb.Archive;

// 28.2: óránként megnézi, van-e mit archiválni.
public class ArchiveWorker(
    IServiceScopeFactory scopes, IOptions<ArchiveOptions> options,
    ILogger<ArchiveWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using AsyncServiceScope scope = scopes.CreateAsyncScope();
                ArchiveService archive =
                    scope.ServiceProvider.GetRequiredService<ArchiveService>();
                // A rendelések előbb: amíg megvannak, a termékük nem mehet.
                int orders = await archive.ArchiveOrdersAsync(
                    DateTime.Now.AddDays(-options.Value.ClosedOrderDays));
                int products = await archive.ArchiveProductsAsync(
                    DateTime.Now.AddDays(-options.Value.DeletedProductDays));
                logger.LogInformation("Archiválva: {Orders} rendelés, {Products} termék",
                    orders, products);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Az archiválás köre megszakadt");
            }
        }
    }
}
