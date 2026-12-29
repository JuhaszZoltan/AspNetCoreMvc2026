using Microsoft.AspNetCore.Diagnostics;

namespace WorkshopWeb.Handlers;

// 15.6: a megszakított kérés kezelése.
// A látogató elnavigált, a lekérdezés ezért szakadt meg. Ez nem hiba.
public class CancelledRequestHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext context,
        Exception exception, CancellationToken cancellationToken)
    {
        if (!context.RequestAborted.IsCancellationRequested)
        {
            return ValueTask.FromResult(false);
        }
        context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        return ValueTask.FromResult(true);
    }
}
