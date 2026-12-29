using Microsoft.Extensions.Options;

namespace WorkshopWeb.Payments;

// 26.5: percenként megnézi, kinek a rendelése járt le fizetés nélkül.
public class UnpaidOrderWorker(
    IServiceScopeFactory scopes, IOptions<PaymentOptions> options,
    ILogger<UnpaidOrderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMinutes(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using AsyncServiceScope scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<PaymentService>()
                    .CancelUnpaidAsync(DateTime.Now.AddMinutes(-options.Value.PatienceMinutes));
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "A kifizetetlen rendelések köre megszakadt");
            }
        }
    }
}
