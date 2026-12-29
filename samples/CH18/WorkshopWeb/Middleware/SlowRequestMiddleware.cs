using System.Diagnostics;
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
            if (elapsed > options.CurrentValue.SlowRequestMs)
            {
                logger.LogWarning("Lassú kérés: {Method} {Path}, {Elapsed:F0} ms",
                    context.Request.Method, context.Request.Path, elapsed);
            }
        }
    }
}
