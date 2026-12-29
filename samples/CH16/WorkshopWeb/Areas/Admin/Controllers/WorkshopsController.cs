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
}
