using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Controllers;

// 10.3–10.4: jelentkezés, lista, lemondás. Az [Authorize] az egész controllerre vonatkozik.
[Authorize]
public class BookingsController(
    BookingService bookingService, UserManager<AppUser> userManager) : Controller
{
    // A felhasználó a sütiből derül ki, soha nem az űrlapból.
    private string UserId => userManager.GetUserId(User)!;

    // GET: /bookings
    public async Task<IActionResult> Index()
    {
        return View(await bookingService.GetByUserAsync(UserId));
    }

    // GET: /bookings/create/5: ide kerül, aki az űrlap elküldésekor lépett be
    public IActionResult Create(int id)
    {
        return RedirectToAction("Details", "Workshops", new { id });
    }

    // POST: /bookings/create/5 (az id a foglalkozásé)
    [HttpPost]
    public async Task<IActionResult> Create(int id, [Range(1, 4)] int seats)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Egyszerre 1–4 helyre jelentkezhetsz.";
            return RedirectToAction("Details", "Workshops", new { id });
        }
        BookingResult result = await bookingService.BookAsync(id, UserId, seats);
        if (result == BookingResult.NotFound)
        {
            return NotFound();
        }
        if (result == BookingResult.Success)
        {
            TempData["Message"] = "Sikerült, várunk!";
        }
        else
        {
            TempData["Error"] = result switch
            {
                BookingResult.AlreadyStarted => "Ez a foglalkozás már elkezdődött.",
                BookingResult.AlreadyBooked => "Erre a foglalkozásra már jelentkeztél.",
                BookingResult.NotEnoughSeats => "Nincs ennyi szabad hely.",
                _ => "A jelentkezés nem sikerült."
            };
        }
        return RedirectToAction("Details", "Workshops", new { id });
    }

    // POST: /bookings/cancel/12 (az id a jelentkezésé)
    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        if (await bookingService.CancelAsync(id, UserId))
        {
            TempData["Message"] = "A jelentkezésedet töröltük.";
        }
        else
        {
            TempData["Error"] = "Ez a jelentkezés már nem mondható le.";
        }
        return RedirectToAction(nameof(Index));
    }
}
