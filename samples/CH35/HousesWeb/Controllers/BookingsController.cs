using HousesWeb.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Controllers;

// 35.4: a lekérdezésben szó sincs házakról, a szűrő mégis csak a sajátot adja.
[Authorize]
public class BookingsController(HousesDbContext context) : Controller
{
    // GET: /bookings
    public async Task<IActionResult> Index()
    {
        return View(await context.Bookings
            .Include(b => b.Workshop)
            .OrderBy(b => b.Workshop.StartsAt)
            .ToListAsync());
    }
}
