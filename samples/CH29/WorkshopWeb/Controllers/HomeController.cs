using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Services;

namespace WorkshopWeb.Controllers;

// A kezdőlap és a szöveges oldalak. Az adatokat a service adja (8.1), a controller csak
// továbbítja.
public class HomeController(WorkshopService workshopService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await workshopService.GetHomeAsync());
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}
