using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Controllers;

// A kezdőlap és a szöveges oldalak. Az adatokat a service adja (8.1), a controller csak
// továbbítja.
public class HomeController(
    WorkshopService workshopService, ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await workshopService.GetHomeAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // Az üres hibaválaszok (404, 400 …) oldala.
    [Route("home/status/{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int code)
    {
        return View(code);
    }

    // A kezeletlen kivételek oldala.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        string requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        string? path = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
        logger.LogError("Hibaoldal: {Path}, azonosító: {RequestId}", path, requestId);
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
