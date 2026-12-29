using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Controllers;

// 1.2–1.4: a foglalkozások oldalai, egyelőre a memóriában tárolt listából.
public class WorkshopsController : Controller
{
    // GET: /workshops
    public IActionResult Index()
    {
        List<Workshop> workshops = SampleData.Workshops
            .OrderBy(w => w.StartsAt)
            .ToList();
        return View(workshops);
    }

    // GET: /workshops/next
    public IActionResult Next()
    {
        Workshop workshop = SampleData.Workshops
            .OrderBy(w => w.StartsAt)
            .First();
        return View(workshop);
    }

    // GET: /workshops/details/3
    public IActionResult Details(int id)
    {
        Workshop? workshop = SampleData.Workshops
            .FirstOrDefault(w => w.Id == id);
        if (workshop is null)
        {
            // 1.4: nincs ilyen azonosító, ez 404, nem üres oldal.
            return NotFound();
        }
        return View(workshop);
    }
}
