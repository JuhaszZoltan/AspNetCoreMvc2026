namespace WorkshopWeb.Mail;

// 20.3: a háttérmunkás ciklusa.
public class OutboxWorker(
    IServiceScopeFactory scopes, ILogger<OutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromSeconds(10));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                while (await SendNextAsync(stoppingToken))
                {
                }
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                // Például nem elérhető az adatbázis. Tíz másodperc múlva újra.
                logger.LogError(exception, "A levélküldő kör megszakadt");
            }
        }
    }

    // Levelenként új hatókör: új context, tiszta változáskövetés.
    private async Task<bool> SendNextAsync(CancellationToken stoppingToken)
    {
        await using AsyncServiceScope scope = scopes.CreateAsyncScope();
        OutboxSender sender = scope.ServiceProvider.GetRequiredService<OutboxSender>();
        return await sender.SendNextAsync(stoppingToken);
    }
}
