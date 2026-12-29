using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 4–7.: teljes CRUD keresővel. Hosszú lett, és szabályok is vannak benne: ezt a 8.1 szedi szét.
public class WorkshopsController(ApplicationDbContext context) : Controller
{
    private const int PageSize = 5;

    // GET: /workshops?search=fest&categoryId=1&sort=price&pageNumber=2
    public async Task<IActionResult> Index(WorkshopFilter filter)
    {
        return View(await LoadListAsync(filter));
    }

    // GET: /workshops/results?search=fest: csak a találatok, layout nélkül
    public async Task<IActionResult> Results(WorkshopFilter filter)
    {
        // 7.2: csak a találatok HTML-je, a közös keret nélkül.
        return PartialView("_WorkshopList", await LoadListAsync(filter));
    }

    // GET: /workshops/suggest?term=kor
    public async Task<IActionResult> Suggest(string? term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return Json(new List<string>());
        }
        List<string> titles = await context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now && w.Title.Contains(term))
            .Select(w => w.Title)
            .Distinct()
            .OrderBy(title => title)
            .Take(5)
            .ToListAsync();
        return Json(titles);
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
        return View(workshops);
    }

    // GET: /workshops/create
    public async Task<IActionResult> Create()
    {
        WorkshopFormViewModel form = new()
        {
            StartsAt = DateTime.Today.AddDays(7).AddHours(17),
            Categories = await LoadCategoriesAsync()
        };
        return View(form);
    }

    // POST: /workshops/create
    [HttpPost]
    public async Task<IActionResult> Create(WorkshopFormViewModel form)
    {
        if (form.StartsAt < DateTime.Now)
        {
            ModelState.AddModelError(nameof(form.StartsAt),
                "Új foglalkozás nem kezdődhet a múltban.");
        }
        await CheckAgainstDatabaseAsync(form);
        // 4.2 és 5.1: hibás űrlapnál ugyanaz az oldal jön vissza, a beírt adatokkal.
        if (!ModelState.IsValid)
        {
            form.Categories = await LoadCategoriesAsync();
            return View(form);
        }
        Workshop workshop = new();
        CopyForm(form, workshop);
        context.Workshops.Add(workshop);
        await context.SaveChangesAsync();
        // 4.2: mentés után átirányítás, így a frissítés nem küldi el újra az űrlapot. A
        // TempData ezt az egy átirányítást túléli.
        TempData["Message"] = "A foglalkozás felkerült a listára.";
        return RedirectToAction(nameof(Details), new { id = workshop.Id });
    }

    // GET: /workshops/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Workshop? workshop = await context.Workshops.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        WorkshopFormViewModel form = new()
        {
            Title = workshop.Title,
            Description = workshop.Description,
            CategoryId = workshop.CategoryId,
            StartsAt = workshop.StartsAt,
            DurationHours = workshop.DurationHours,
            Capacity = workshop.Capacity,
            Price = workshop.Price,
            IsForBeginners = workshop.IsForBeginners,
            Categories = await LoadCategoriesAsync()
        };
        return View(form);
    }

    // POST: /workshops/edit/3
    [HttpPost]
    public async Task<IActionResult> Edit(int id, WorkshopFormViewModel form)
    {
        Workshop? workshop = await context.Workshops.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        await CheckAgainstDatabaseAsync(form, id);
        if (!ModelState.IsValid)
        {
            form.Categories = await LoadCategoriesAsync();
            return View(form);
        }
        CopyForm(form, workshop);
        await context.SaveChangesAsync();
        TempData["Message"] = "A módosítást elmentettük.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /workshops/delete/3
    public async Task<IActionResult> Delete(int id)
    {
        Workshop? workshop = await context.Workshops.FindAsync(id);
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
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Workshop? workshop = await context.Workshops.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        context.Workshops.Remove(workshop);
        await context.SaveChangesAsync();
        TempData["Message"] = $"Törölve: {workshop.Title}.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE: /workshops/remove/3 (a listából, JavaScripttel)
    [HttpDelete]
    public async Task<IActionResult> Remove(int id)
    {
        Workshop? workshop = await context.Workshops.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        context.Workshops.Remove(workshop);
        await context.SaveChangesAsync();
        // 7.1: a szkriptnek elég a státuszkód.
        return NoContent();
    }

    private async Task<WorkshopListViewModel> LoadListAsync(WorkshopFilter filter)
    {
        // 3.3: ez még csak a lekérdezés leírása; az SQL a ToListAsync-nál fut le.
        IQueryable<Workshop> query = context.Workshops
            .Include(w => w.Category)
            .Where(w => w.StartsAt >= DateTime.Now);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string search = filter.Search.Trim();
            query = query.Where(w => w.Title.Contains(search)
                || w.Description.Contains(search));
        }
        if (filter.CategoryId is not null)
        {
            query = query.Where(w => w.CategoryId == filter.CategoryId);
        }
        if (filter.MaxPrice is not null)
        {
            query = query.Where(w => w.Price <= filter.MaxPrice);
        }
        if (filter.Beginners)
        {
            query = query.Where(w => w.IsForBeginners);
        }

        int totalCount = await query.CountAsync();
        int pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        // 6.3: a kézzel beírt ezredik oldal is a létező utolsót adja.
        filter.PageNumber = Math.Clamp(filter.PageNumber, 1, pageCount);

        // 6.2: a rendezés neve felsorolt érték, a kérés szövege nem kerül az SQL-be. A ThenBy
        // az egyformákat is sorba teszi, különben a lapozás ismételne.
        query = filter.Sort switch
        {
            "title" => query.OrderBy(w => w.Title).ThenBy(w => w.Id),
            "price" => query.OrderBy(w => w.Price).ThenBy(w => w.Id),
            "price-desc" => query.OrderByDescending(w => w.Price).ThenBy(w => w.Id),
            _ => query.OrderBy(w => w.StartsAt).ThenBy(w => w.Id)
        };

        return new WorkshopListViewModel
        {
            Filter = filter,
            Workshops = await query
                .Skip((filter.PageNumber - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync(),
            TotalCount = totalCount,
            PageCount = pageCount,
            Categories = await LoadCategoriesAsync()
        };
    }

    private async Task<List<SelectListItem>> LoadCategoriesAsync()
    {
        return await context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
    }

    private async Task CheckAgainstDatabaseAsync(
        WorkshopFormViewModel form, int? ownId = null)
    {
        if (form.CategoryId is not null
            && !await context.Categories.AnyAsync(c => c.Id == form.CategoryId))
        {
            ModelState.AddModelError(nameof(form.CategoryId),
                "Nincs ilyen kategória.");
        }
        if (await context.Workshops.AnyAsync(w => w.Title == form.Title
            && w.StartsAt == form.StartsAt && w.Id != ownId))
        {
            // 8.4: üres kulcs: a hiba az egész űrlapé, az összesítőben jelenik meg.
            ModelState.AddModelError("",
                "Ugyanezzel a címmel és kezdéssel már van foglalkozás.");
        }
    }

    private static void CopyForm(WorkshopFormViewModel form, Workshop workshop)
    {
        workshop.Title = form.Title!;
        workshop.Description = form.Description!;
        workshop.CategoryId = form.CategoryId!.Value;
        workshop.StartsAt = form.StartsAt!.Value;
        workshop.DurationHours = form.DurationHours!.Value;
        workshop.Capacity = form.Capacity!.Value;
        workshop.Price = form.Price!.Value;
        workshop.IsForBeginners = form.IsForBeginners;
    }
}
