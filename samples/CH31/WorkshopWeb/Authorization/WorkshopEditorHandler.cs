using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using WorkshopWeb.Models;

namespace WorkshopWeb.Authorization;

// 19.1: a szabály maga. Ha egyik ág sem teljesül, nem tesz semmit, és a válasz nem.
public class WorkshopEditorHandler
    : AuthorizationHandler<WorkshopEditorRequirement, Workshop>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        WorkshopEditorRequirement requirement, Workshop workshop)
    {
        string? userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool isOwn = userId is not null && workshop.InstructorId == userId;
        if (isOwn || context.User.IsInRole(RoleNames.Staff))
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}
