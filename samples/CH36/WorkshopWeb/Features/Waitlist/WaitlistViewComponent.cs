using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;

namespace WorkshopWeb.Features.Waitlist;

// 34.3: a gomb az adatlapon; az oldal ennyit tud a várólistáról.
public record WaitlistViewModel(int WorkshopId, bool IsWaiting);

public class WaitlistViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int workshopId)
    {
        string? userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        bool isWaiting = await context.Set<WaitlistEntry>().AnyAsync(e =>
            e.WorkshopId == workshopId && e.UserId == userId && e.NotifiedAt == null);
        return View("~/Features/Waitlist/Waitlist.cshtml",
            new WaitlistViewModel(workshopId, isWaiting));
    }
}
