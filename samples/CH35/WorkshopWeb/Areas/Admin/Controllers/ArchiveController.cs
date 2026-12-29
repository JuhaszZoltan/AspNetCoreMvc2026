using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Archive;
using WorkshopWeb.Models;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 28.2–28.3: keresés az archívumban, visszatöltés.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ArchiveController(ArchiveService archive) : Controller
{
    // GET: /admin/archive?text=fonal
    public async Task<IActionResult> Index(string? text)
    {
        ViewData["Text"] = text;
        return View(await archive.SearchAsync(text));
    }

    // POST: /admin/archive/run: ne kelljen harminc napot várni a kipróbálással
    [HttpPost]
    public async Task<IActionResult> Run()
    {
        int count = await archive.ArchiveProductsAsync(DateTime.Now);
        TempData["Message"] = $"Archivált termék: {count}.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /admin/archive/restore/5
    [HttpPost]
    public async Task<IActionResult> Restore(int id)
    {
        try
        {
            TempData["Message"] = $"Visszaállítva: {await archive.RestoreAsync(id)}.";
        }
        catch (RestoreRejectedException exception)
        {
            TempData["Error"] = exception.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
