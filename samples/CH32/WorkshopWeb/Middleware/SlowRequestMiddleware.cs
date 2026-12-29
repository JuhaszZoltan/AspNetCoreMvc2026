using System.Diagnostics;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using WorkshopWeb.Options;

namespace WorkshopWeb.Middleware;

// 15.1: méri a kérés idejét, és a lassúkat naplózza. A next előtt és után is fut.
public class SlowRequestMiddleware(
    RequestDelegate next,
    IOptionsMonitor<SiteOptions> options,
    ILogger<SlowRequestMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        long start = Stopwatch.GetTimestamp();
        try
        {
            await next(context);
        }
        finally
        {
            double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            // Az élő kapcsolat percekig nyitva van, attól még nem lassú.
            bool isLive = context.GetEndpoint()?.Metadata.GetMetadata<HubMetadata>() is not null;
            if (elapsed > options.CurrentValue.SlowRequestMs && !isLive)
            {
                logger.LogWarning("Lassú kérés: {Method} {Path}, {Elapsed:F0} ms",
                    context.Request.Method, context.Request.Path, elapsed);
            }
        }
    }
}
