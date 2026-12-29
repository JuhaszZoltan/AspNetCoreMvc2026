using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Authorization;
using WorkshopWeb.External;
using WorkshopWeb.Localization;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;
using WorkshopWeb.Seo;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 8.1: a controller fordít: kérésből hívás lesz, az eredményből nézet, átirányítás vagy
// státuszkód. A szabályok a service-ben vannak.
public class WorkshopsController(
    WorkshopService workshopService,
    BookingService bookingService,
    HistoryQueries historyQueries,
    IAuthorizationService authorization,
    ExchangeRates exchangeRates,
    UserManager<AppUser> userManager) : Controller
{
    // GET: /workshops?search=fest&categoryId=1&sort=price&pageNumber=2
    public async Task<IActionResult> Index(
        WorkshopFilter filter, CancellationToken cancellationToken)
    {
        return View(await workshopService.GetListAsync(filter, cancellationToken));
    }

    // GET: /workshops/results?search=fest: csak a találatok, layout nélkül
    public async Task<IActionResult> Results(
        WorkshopFilter filter, CancellationToken cancellationToken)
    {
        // 7.2: csak a találatok HTML-je, a közös keret nélkül.
        return PartialView("_WorkshopList",
            await workshopService.GetListAsync(filter, cancellationToken));
    }

    // GET: /workshops/suggest?term=kor
    public async Task<IActionResult> Suggest(
        string? term, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return Json(new List<string>());
        }
        return Json(await workshopService.SuggestAsync(term, cancellationToken));
    }

    // GET: /workshops/next
    public async Task<IActionResult> Next()
    {
        Workshop? workshop = await workshopService.FindNextAsync();
        if (workshop is null)
        {
            return RedirectToAction(nameof(Index));
        }
        // 2.1: átirányítás a másik actionre; a nameof elírása fordítási hiba, a szövegé csak
        // futáskor derülne ki.
        return RedirectToAction(nameof(Details), new { id = workshop.Id });
    }

    // GET: /workshops/3/szoves-kereten, és a régi cím: /workshops/details/3
    [Route("workshops/{id:int}/{slug}")]
    [Route("workshops/details/{id:int}", Order = 1)]
    public async Task<IActionResult> Details(int id, string? slug)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            // 1.4: nincs ilyen azonosító, ez 404, nem üres oldal.
            return NotFound();
        }
        string title = Languages.Choose(workshop.Title, workshop.EnglishTitle);
        if (slug is not null && slug != Slug.Create(title))
        {
            // A böngésző ne jegyezze meg örökre: a címet vissza is írhatják.
            Response.Headers.CacheControl = "no-cache";
            return RedirectToActionPermanent(nameof(Details),
                new { id, slug = Slug.Create(title) });
        }
        ExchangeRate? euro = await exchangeRates.GetEuroAsync();
        WorkshopDetailsViewModel model = new()
        {
            Workshop = workshop,
            FreeSeats = workshop.Capacity - await bookingService.CountSeatsAsync(id),
            EuroPrice = workshop.Price / euro?.Rate,
            CanEdit = await CanEditAsync(workshop)
        };
        // 10.3: belépés nélkül nincs azonosító, saját jelentkezés sem lehet.
        if (userManager.GetUserId(User) is string userId)
        {
            model.OwnBooking = await bookingService.FindAsync(id, userId);
        }
        if (User.IsInRole(RoleNames.Staff))
        {
            model.Bookings = await bookingService.GetByWorkshopAsync(id);
            model.History = await historyQueries.GetAsync(nameof(Workshop), id);
        }
        return View(model);
    }

    // GET: /workshops/calendar/2027/1
    // 2.3: a megszorítások (int, range) miatt a 13. hónap el sem jut ide.
    [Route("workshops/calendar/{year:int:range(2000,2100)}/{month:int:range(1,12)}")]
    public async Task<IActionResult> Calendar(int year, int month)
    {
        DateTime firstDay = new(year, month, 1);
        ViewData["Heading"] = $"Foglalkozások: {firstDay:yyyy. MMMM}";
        return View(await workshopService.GetMonthAsync(firstDay));
    }

    // GET: /workshops/create
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create()
    {
        WorkshopFormViewModel form = new()
        {
            StartsAt = DateTime.Today.AddDays(7).AddHours(17)
        };
        return await ShowFormAsync(form);
    }

    // POST: /workshops/create
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Create(WorkshopFormViewModel form)
    {
        AddErrors(await workshopService.CheckAsync(form));
        // 4.2 és 5.1: hibás űrlapnál ugyanaz az oldal jön vissza, a beírt adatokkal.
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        Workshop workshop = await workshopService.CreateAsync(form);
        // 4.2: mentés után átirányítás, így a frissítés nem küldi el újra az űrlapot. A
        // TempData ezt az egy átirányítást túléli.
        TempData["Message"] = "A foglalkozás felkerült a listára.";
        return RedirectToAction(nameof(Details), new { id = workshop.Id });
    }

    // GET: /workshops/edit/3
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (!await CanEditAsync(workshop))
        {
            return Forbid();
        }
        return await ShowFormAsync(WorkshopFormViewModel.From(workshop));
    }

    // POST: /workshops/edit/3
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Edit(int id, WorkshopFormViewModel form)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (!await CanEditAsync(workshop))
        {
            return Forbid();
        }
        AddErrors(await workshopService.CheckAsync(form, id));
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        if (!await workshopService.UpdateAsync(workshop, form))
        {
            // 8.4: üres kulcs: a hiba az egész űrlapé, az összesítőben jelenik meg.
            ModelState.AddModelError("",
                "Közben valaki más is módosította ezt a foglalkozást. "
                + "Nyisd meg újra a szerkesztést, és nézd meg az új adatokat.");
            return await ShowFormAsync(form);
        }
        TempData["Message"] = "A módosítást elmentettük.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST: /workshops/repeat/3
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Repeat(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        Workshop? copy = await workshopService.RepeatAsync(workshop);
        if (copy is null)
        {
            TempData["Error"] = "Egy héttel későbbre már fel van véve.";
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["Message"] = $"Felvettük ekkorra is: {copy.StartsAt:MMMM d. HH:mm}.";
        return RedirectToAction(nameof(Details), new { id = copy.Id });
    }

    // GET: /workshops/delete/3
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        return View(workshop);
    }

    // POST: /workshops/delete/3
    [HttpPost]
    // 4.4: két azonos aláírású metódus nem lehet, a címük viszont ugyanaz.
    [ActionName("Delete")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (!await workshopService.DeleteAsync(workshop))
        {
            TempData["Error"] = "Nem törölhető: már van rá jelentkező.";
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["Message"] = $"Törölve: {workshop.Title}.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE: /workshops/remove/3 (a listából, JavaScripttel)
    [HttpDelete]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Remove(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (!await workshopService.DeleteAsync(workshop))
        {
            // 7.1: a szkript a 409 szövegét írja ki.
            return Conflict("Nem törölhető: már van rá jelentkező.");
        }
        // 7.1: a szkriptnek elég a státuszkód.
        return NoContent();
    }

    // Itt már kell a foglalkozás is, ezért nem elég az attribútum.
    private async Task<bool> CanEditAsync(Workshop workshop)
    {
        AuthorizationResult result = await authorization.AuthorizeAsync(
            User, workshop, Policies.EditWorkshop);
        return result.Succeeded;
    }

    private async Task<IActionResult> ShowFormAsync(WorkshopFormViewModel form)
    {
        form.Categories = await workshopService.GetCategoryItemsAsync();
        return View(form);
    }

    private void AddErrors(List<FormError> errors)
    {
        // 8.1: a service hibái így kerülnek a mezők mellé.
        foreach (FormError error in errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
