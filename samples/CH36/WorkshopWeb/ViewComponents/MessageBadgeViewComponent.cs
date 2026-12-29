using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Chat;

namespace WorkshopWeb.ViewComponents;

// 33.4: hány beszélgetésben van olvasatlan. Csak belépett felhasználónál hívjuk.
public class MessageBadgeViewComponent(ChatQueries queries) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        string userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(await queries.CountUnreadAsync(userId));
    }
}
