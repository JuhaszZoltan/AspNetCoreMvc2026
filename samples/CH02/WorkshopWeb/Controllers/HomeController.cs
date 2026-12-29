using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 2.4: a kezdőlap; több adat kell a nézetnek, ezért saját nézetmodellt kap.
public class HomeController : Controller
{
    public IActionResult Index()
    {
        List<Workshop> workshops = SampleData.Workshops
            .OrderBy(w => w.StartsAt)
            .ToList();
        HomeViewModel model = new()
        {
            NextWorkshop = workshops.FirstOrDefault(),
            WorkshopCount = workshops.Count,
            CheapestPrice = workshops.Min(w => w.Price),
            ForBeginners = workshops
                .Where(w => w.IsForBeginners)
                .Take(3)
                .ToList()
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
