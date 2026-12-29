using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Controllers;

// 2.1–2.3: átirányítás, szűrés a query stringből, saját útvonal.
public class WorkshopsController : Controller
{
    // GET: /workshops?maxPrice=7000&beginners=true
    public IActionResult Index(int? maxPrice, bool beginners = false)
    {
        IEnumerable<Workshop> workshops = SampleData.Workshops;
        if (maxPrice is not null)
        {
            workshops = workshops.Where(w => w.Price <= maxPrice);
        }
        if (beginners)
        {
            workshops = workshops.Where(w => w.IsForBeginners);
        }
        ViewData["Heading"] = "Foglalkozások";
        return View(workshops.OrderBy(w => w.StartsAt).ToList());
    }

    // GET: /workshops/next
    public IActionResult Next()
    {
        Workshop workshop = SampleData.Workshops
            .OrderBy(w => w.StartsAt)
            .First();
        // 2.1: átirányítás a másik actionre; a nameof elírása fordítási hiba, a szövegé csak
        // futáskor derülne ki.
        return RedirectToAction(nameof(Details), new { id = workshop.Id });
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

    // GET: /workshops/calendar/2027/1
    // 2.3: a megszorítások (int, range) miatt a 13. hónap el sem jut ide.
    [Route("workshops/calendar/{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public IActionResult Calendar(int year, int month)
    {
        List<Workshop> workshops = SampleData.Workshops
            .Where(w => w.StartsAt.Year == year && w.StartsAt.Month == month)
            .OrderBy(w => w.StartsAt)
            .ToList();
        DateTime firstDay = new(year, month, 1);
        ViewData["Heading"] = $"Foglalkozások: {firstDay:yyyy. MMMM}";
        // 2.3: ugyanaz a lista kell, ezért a nézet neve ki van írva.
        return View("Index", workshops);
    }
}
