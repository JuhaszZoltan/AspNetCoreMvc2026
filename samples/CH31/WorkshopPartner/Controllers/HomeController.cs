using Microsoft.AspNetCore.Mvc;
using WorkshopPartner.Models;
using WorkshopPartner.Services;

namespace WorkshopPartner.Controllers;

// 14.6: egy másik cég oldala, amely a Korong API-jából kapja az adatokat.
public class HomeController(KorongClient korongClient) : Controller
{
    // GET: /?search=fest
    public async Task<IActionResult> Index(string? search)
    {
        WorkshopPage? page = await korongClient.SearchAsync(search);
        ViewData["Search"] = search;
        return View(page);
    }
}
