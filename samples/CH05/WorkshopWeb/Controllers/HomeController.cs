using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 2.4: a kezdőlap; több adat kell a nézetnek, ezért saját nézetmodellt kap.
public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        IQueryable<Workshop> upcoming = context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now)
            .OrderBy(w => w.StartsAt);
        HomeViewModel model = new()
        {
            NextWorkshop = await upcoming.FirstOrDefaultAsync(),
            WorkshopCount = await upcoming.CountAsync(),
            CheapestPrice = await upcoming.MinAsync(w => (int?)w.Price),
            ForBeginners = await upcoming
                .Where(w => w.IsForBeginners)
                .Take(3)
                .ToListAsync()
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
