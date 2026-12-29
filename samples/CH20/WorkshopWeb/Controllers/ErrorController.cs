using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Middleware;
using WorkshopWeb.Models;

namespace WorkshopWeb.Controllers;

// 15.5: a hibaoldalak saját controllere.
// Szándékosan nem kér semmit, ami elromolhat: se szolgáltatást, se adatbázist.
[IgnoreAntiforgeryToken]
[AllowDuringMaintenance]
public class ErrorController(ILogger<ErrorController> logger) : Controller
{
    // Az üres hibaválaszok (404, 400 …) oldala.
    [Route("error/status/{code:int}")]
    public IActionResult Status(int code)
    {
        return View(code);
    }

    // A kezeletlen kivételek oldala.
    [Route("error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index()
    {
        string requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        string? path = HttpContext.Features.Get<IExceptionHandlerPathFeature>()?.Path;
        logger.LogError("Hibaoldal: {Path}, azonosító: {RequestId}", path, requestId);
        return View("Error", new ErrorViewModel { RequestId = requestId });
    }
}
