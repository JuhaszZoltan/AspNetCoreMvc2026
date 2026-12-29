using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 19.1: a foglalkozás oktatójának kijelölése.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class InstructorsController(
    WorkshopService workshopService, UserManager<AppUser> userManager) : Controller
{
    // GET: /admin/instructors/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        return workshop is null ? NotFound() : View(workshop);
    }

    // POST: /admin/instructors/edit/3. Üres címmel leveszi az oktatót.
    [HttpPost]
    public async Task<IActionResult> Edit(int id, string? email)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        AppUser? instructor =
            email is null ? null : await userManager.FindByEmailAsync(email);
        if (email is not null && instructor is null)
        {
            ModelState.AddModelError("email", "Nincs ilyen felhasználó.");
            return View(workshop);
        }
        await workshopService.SetInstructorAsync(workshop, instructor?.Id);
        TempData["Message"] = $"Az oktató: {instructor?.FullName ?? "még nincs"}.";
        return RedirectToAction("Details", "Workshops", new { area = "", id });
    }
}
