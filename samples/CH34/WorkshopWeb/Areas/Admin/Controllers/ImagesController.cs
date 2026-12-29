using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 18.1: a foglalkozás képe: feltöltés, csere, törlés.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ImagesController(
    WorkshopService workshopService, WorkshopImageService imageService) : Controller
{
    private const long MaxBytes = 10 * 1024 * 1024;

    // GET: /admin/images/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        return workshop is null ? NotFound() : View(workshop);
    }

    // POST: /admin/images/edit/3
    [HttpPost]
    [RequestSizeLimit(MaxBytes + 1024 * 1024)]
    public async Task<IActionResult> Edit(int id, IFormFile? file)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError("file", "Válassz egy képet.");
            return View(workshop);
        }
        if (file.Length > MaxBytes)
        {
            ModelState.AddModelError("file", "A kép legfeljebb 10 MB lehet.");
            return View(workshop);
        }
        await using Stream stream = file.OpenReadStream();
        if (!await imageService.SetAsync(workshop, stream))
        {
            ModelState.AddModelError("file",
                "Ez nem kép, vagy sérült. JPEG, PNG vagy WebP fájlt adj meg.");
            return View(workshop);
        }
        TempData["Message"] = "A képet elmentettük.";
        return RedirectToAction("Details", "Workshops", new { area = "", id });
    }

    // POST: /admin/images/delete/3
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        await imageService.RemoveAsync(workshop);
        TempData["Message"] = "A képet töröltük.";
        return RedirectToAction("Details", "Workshops", new { area = "", id });
    }
}
