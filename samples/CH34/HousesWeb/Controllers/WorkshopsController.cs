using HousesWeb.Data;
using HousesWeb.Models;
using HousesWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Controllers;

// 33.4: a ház foglalkozásai és a jelentkezés.
public class WorkshopsController(HousesDbContext context, WorkshopList list) : Controller
{
    // GET: /
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await list.GetAsync(cancellationToken));
    }

    // GET: /workshops/details/3
    public async Task<IActionResult> Details(int id)
    {
        // Másik ház foglalkozása is null: a szűrő a FindAsync-re is érvényes.
        Workshop? workshop = await context.Workshops.FindAsync(id);
        return workshop is null ? NotFound() : View(workshop);
    }

    // POST: /workshops/book/3
    [HttpPost]
    public async Task<IActionResult> Book(int id, string email)
    {
        if (!await context.Workshops.AnyAsync(w => w.Id == id))
        {
            return NotFound();
        }
        context.Add(new Booking { WorkshopId = id, Email = email });
        await context.SaveChangesAsync();
        TempData["Message"] = "Köszönjük a jelentkezést!";
        return RedirectToAction(nameof(Details), new { id });
    }
}
