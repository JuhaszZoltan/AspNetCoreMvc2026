using Microsoft.AspNetCore.Diagnostics;

namespace WorkshopWeb.Handlers;

// 15.5: az /api alatti hibából problem+json lesz, nem HTML-oldal.
public class ApiExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context,
        Exception exception, CancellationToken cancellationToken)
    {
        // A Request.Path itt már a hibaoldal címe, az eredetit ez őrzi.
        PathString path = context.Features.Get<IExceptionHandlerPathFeature>()?.Path;
        if (!path.StartsWithSegments("/api"))
        {
            // Nem az enyém: marad a 8.2 hibaoldala.
            return false;
        }
        // Amit egy handler elintéz, azt a keretrendszer már nem naplózza.
        logger.LogError(exception, "Hiba az API-ban: {Method} {Path}",
            context.Request.Method, path);
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Váratlan hiba történt a szerveren."
            }
        });
    }
}
