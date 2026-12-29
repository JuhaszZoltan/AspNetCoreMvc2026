using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Forum;
using WorkshopWeb.Models;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 32.5: a bejelentett hozzászólások sora.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ForumReportsController(
    ForumModeration moderation, ForumService forumService,
    UserManager<AppUser> userManager) : Controller
{
    // GET: /admin/forumreports
    public async Task<IActionResult> Index()
    {
        return View(await moderation.GetOpenAsync());
    }

    // POST: /admin/forumreports/keep/57 (az id a hozzászólásé)
    [HttpPost]
    public async Task<IActionResult> Keep(int id)
    {
        await moderation.CloseAsync(id);
        TempData["Message"] = "A hozzászólás marad.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /admin/forumreports/remove/57
    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        await forumService.RemoveAsync(id, userManager.GetUserId(User)!, isStaff: true);
        await moderation.CloseAsync(id);
        TempData["Message"] = "A hozzászólást töröltük.";
        return RedirectToAction(nameof(Index));
    }
}
