using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 14.3: a karbantartó oldal; a listát és a mentést a 14.1 API-ja végzi.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class WorkshopsController(WorkshopService workshopService) : Controller
{
    // GET: /admin/workshops: csak a keret, az adatokat a böngésző kéri le
    public async Task<IActionResult> Index()
    {
        return View(new WorkshopFormViewModel
        {
            Categories = await workshopService.GetCategoryItemsAsync()
        });
    }

    // GET: /admin/workshops/deleted
    public async Task<IActionResult> Deleted()
    {
        return View(await workshopService.GetDeletedAsync());
    }

    // POST: /admin/workshops/restore/3
    [HttpPost]
    public async Task<IActionResult> Restore(int id)
    {
        bool restored = await workshopService.RestoreAsync(id);
        if (restored)
        {
            TempData["Message"] = "A foglalkozás újra a listán van.";
        }
        else
        {
            TempData["Error"] = "Nem állítható vissza: nincs ilyen, vagy közben "
                + "ugyanezzel a címmel és kezdéssel készült egy másik.";
        }
        return RedirectToAction(nameof(Deleted));
    }
}
