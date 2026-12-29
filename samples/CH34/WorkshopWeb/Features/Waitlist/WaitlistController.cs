using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WorkshopWeb.Features.Waitlist;

// 34.3: a várólista címe.
[Authorize]
[Route("waitlist")]
public class WaitlistController(JoinWaitlistHandler join) : Controller
{
    // POST: /waitlist/5 (az id a foglalkozásé)
    [HttpPost("{id:int}")]
    public async Task<IActionResult> Join(int id)
    {
        string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (await join.HandleAsync(new JoinWaitlist(id, userId)))
        {
            TempData["Message"] = "Szólunk, ha felszabadul egy hely.";
        }
        else
        {
            TempData["Error"] = "Ide most nem lehet várólistára kerülni.";
        }
        return RedirectToAction("Details", "Workshops", new { id });
    }
}
