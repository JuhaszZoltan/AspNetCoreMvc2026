using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Controllers;

// 3.3: ugyanazok az oldalak, de már adatbázisból. A contextet a konstruktor paramétere hozza.
public class WorkshopsController(ApplicationDbContext context) : Controller
{
    // GET: /workshops?maxPrice=7000&beginners=true
    public async Task<IActionResult> Index(int? maxPrice, bool beginners = false)
    {
        // 3.3: ez még csak a lekérdezés leírása; az SQL a ToListAsync-nál fut le.
        IQueryable<Workshop> query = context.Workshops
            .Include(w => w.Category)
            .Where(w => w.StartsAt >= DateTime.Now);
        if (maxPrice is not null)
        {
            query = query.Where(w => w.Price <= maxPrice);
        }
        if (beginners)
        {
            query = query.Where(w => w.IsForBeginners);
        }
        List<Workshop> workshops = await query
            .OrderBy(w => w.StartsAt)
            .ToListAsync();
        ViewData["Heading"] = "Foglalkozások";
        return View(workshops);
    }

    // GET: /workshops/next
    public async Task<IActionResult> Next()
    {
        Workshop? workshop = await context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now)
            .OrderBy(w => w.StartsAt)
            .FirstOrDefaultAsync();
        if (workshop is null)
        {
            return RedirectToAction(nameof(Index));
        }
        // 2.1: átirányítás a másik actionre; a nameof elírása fordítási hiba, a szövegé csak
        // futáskor derülne ki.
        return RedirectToAction(nameof(Details), new { id = workshop.Id });
    }

    // GET: /workshops/details/3
    public async Task<IActionResult> Details(int id)
    {
        Workshop? workshop = await context.Workshops
            .Include(w => w.Category)
            .FirstOrDefaultAsync(w => w.Id == id);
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
    public async Task<IActionResult> Calendar(int year, int month)
    {
        DateTime firstDay = new(year, month, 1);
        List<Workshop> workshops = await context.Workshops
            .Include(w => w.Category)
            .Where(w => w.StartsAt >= firstDay
                && w.StartsAt < firstDay.AddMonths(1))
            .OrderBy(w => w.StartsAt)
            .ToListAsync();
        ViewData["Heading"] = $"Foglalkozások: {firstDay:yyyy. MMMM}";
        // 2.3: ugyanaz a lista kell, ezért a nézet neve ki van írva.
        return View("Index", workshops);
    }
}
