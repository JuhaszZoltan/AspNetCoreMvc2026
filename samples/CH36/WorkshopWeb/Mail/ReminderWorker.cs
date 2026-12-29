namespace WorkshopWeb.Mail;

// 20.4: negyedóránként elindítja az emlékeztetőket; hogy ki kap levelet, azt a service dönti
// el.
public class ReminderWorker(
    IServiceScopeFactory scopes, ILogger<ReminderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMinutes(15));
        do
        {
            try
            {
                await using AsyncServiceScope scope = scopes.CreateAsyncScope();
                int count = await scope.ServiceProvider
                    .GetRequiredService<ReminderService>().QueueAsync(stoppingToken);
                logger.LogInformation("Új emlékeztető: {Count}", count);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Az emlékeztetők köre megszakadt");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
