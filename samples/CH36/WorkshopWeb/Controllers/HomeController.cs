using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using WorkshopWeb.Options;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// A kezdőlap és a szöveges oldalak. Az adatokat a service adja (8.1), a controller csak
// továbbítja.
public class HomeController(
    WorkshopService workshopService,
    SpamGuard spamGuard,
    ContactService contactService,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await workshopService.GetHomeAsync());
    }

    // GET: /home/contact
    public IActionResult Contact()
    {
        return ShowContact(new ContactForm());
    }

    // POST: /home/contact
    [HttpPost]
    [EnableRateLimiting(RateLimits.Contact)]
    public async Task<IActionResult> Contact(ContactForm form)
    {
        if (!spamGuard.IsHumanPace(form.Stamp))
        {
            ModelState.AddModelError("", localizer["Nem sikerült elküldeni. Próbáld újra!"]);
        }
        if (!ModelState.IsValid)
        {
            return ShowContact(form);
        }
        await contactService.SendAsync(form);
        TempData["Message"] = localizer["Köszönjük, két munkanapon belül válaszolunk."].Value;
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    private ViewResult ShowContact(ContactForm form)
    {
        // Hiba után a régi pecsét kerülne vissza: a ModelState értéke az erősebb.
        ModelState.Remove(nameof(form.Stamp));
        form.Stamp = spamGuard.CreateStamp();
        return View(nameof(Contact), form);
    }
}
