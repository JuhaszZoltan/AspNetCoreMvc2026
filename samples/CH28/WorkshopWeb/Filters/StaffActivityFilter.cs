using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Filters;
using WorkshopWeb.Models;

namespace WorkshopWeb.Filters;

// 15.4: action filter: az action előtt és után is dolga van.
// Nyoma marad annak, melyik munkatárs mit módosított.
public class StaffActivityFilter(ILogger<StaffActivityFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Itt még nem futott le az action.
        ActionExecutedContext executed = await next();
        // Itt már igen.
        ClaimsPrincipal user = context.HttpContext.User;
        if (HttpMethods.IsGet(context.HttpContext.Request.Method)
            || !user.IsInRole(RoleNames.Staff))
        {
            return;
        }
        string outcome = executed.Exception is not null ? "kivétel"
            : context.ModelState.IsValid ? "rendben" : "hibás űrlap";
        logger.LogInformation("Munkatárs {UserId}: {Action}, azonosító: {Id}, {Outcome}",
            user.FindFirstValue(ClaimTypes.NameIdentifier),
            context.ActionDescriptor.DisplayName,
            context.RouteData.Values["id"] ?? "–", outcome);
    }
}
