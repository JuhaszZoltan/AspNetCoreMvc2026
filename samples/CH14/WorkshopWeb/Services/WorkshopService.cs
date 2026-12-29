using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Services;

// 8.1: a foglalkozások szabályai és műveletei. Nem tud HTTP-ről: bárhonnan hívható és
// tesztelhető.
public class WorkshopService(
    IWorkshopRepository workshops,
    IRepository<Category> categories,
    IRepository<Booking> bookings,
    IUnitOfWork unitOfWork,
    ILogger<WorkshopService> logger)
{
    private const int PageSize = 5;

    // ----- Lekérdezések -----

    public async Task<WorkshopListViewModel> GetListAsync(WorkshopFilter filter)
    {
        WorkshopPage page = await SearchAsync(filter);
        filter.PageNumber = page.PageNumber;
        return new WorkshopListViewModel
        {
            Filter = filter,
            Workshops = page.Items,
            TotalCount = page.TotalCount,
            PageCount = page.PageCount,
            Categories = await GetCategoryItemsAsync()
        };
    }

    public async Task<WorkshopPage> SearchAsync(WorkshopFilter filter)
    {
        return await workshops.SearchAsync(filter, PageSize);
    }

    public async Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay)
    {
        return await workshops.GetMonthAsync(firstDay);
    }

    public async Task<HomeViewModel> GetHomeAsync()
    {
        return new HomeViewModel
        {
            NextWorkshop = await workshops.FindNextAsync(),
            WorkshopCount = await workshops.CountUpcomingAsync(),
            CheapestPrice = await workshops.GetCheapestPriceAsync(),
            ForBeginners = await workshops.GetForBeginnersAsync(3)
        };
    }

    // null, ha nincs ilyen foglalkozás.
    public async Task<Workshop?> FindAsync(int id)
    {
        return await workshops.FindWithCategoryAsync(id);
    }

    public async Task<Workshop?> FindNextAsync()
    {
        return await workshops.FindNextAsync();
    }

    public async Task<List<string>> SuggestAsync(string term)
    {
        return await workshops.GetTitlesAsync(term, 5);
    }

    public async Task<List<SelectListItem>> GetCategoryItemsAsync()
    {
        List<Category> all = await categories.GetAllAsync();
        return all
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToList();
    }

    // ----- Módosítások -----

    // Azok a szabályok, amelyekhez az adatbázis vagy az idő is kell.
    public async Task<List<FormError>> CheckAsync(
        WorkshopFormViewModel form, int? ownId = null)
    {
        List<FormError> errors = [];
        if (ownId is null && form.StartsAt < DateTime.Now)
        {
            errors.Add(new FormError(nameof(form.StartsAt),
                "Új foglalkozás nem kezdődhet a múltban."));
        }
        if (form.CategoryId is not null
            && !await categories.AnyAsync(c => c.Id == form.CategoryId))
        {
            errors.Add(new FormError(nameof(form.CategoryId),
                "Nincs ilyen kategória."));
        }
        if (await workshops.AnyAsync(w => w.Title == form.Title
            && w.StartsAt == form.StartsAt && w.Id != ownId))
        {
            errors.Add(new FormError("",
                "Ugyanezzel a címmel és kezdéssel már van foglalkozás."));
        }
        int bookedSeats = ownId is null
            ? 0
            : await workshops.CountBookedSeatsAsync(ownId.Value);
        if (form.Capacity < bookedSeats)
        {
            errors.Add(new FormError(nameof(form.Capacity),
                $"Már {bookedSeats} helyre jelentkeztek, ennél kevesebb nem lehet."));
        }
        return errors;
    }

    public async Task<Workshop> CreateAsync(WorkshopFormViewModel form)
    {
        Workshop workshop = new();
        CopyForm(form, workshop);
        workshops.Add(workshop);
        await unitOfWork.SaveAsync();
        // 8.3: a {Id} neve is a naplóba kerül, ezért lehet később mezőnként keresni.
        logger.LogInformation("Új foglalkozás: {Id}, {Title}",
            workshop.Id, workshop.Title);
        return workshop;
    }

    // false, ha az űrlap megnyitása óta valaki más már módosította.
    public async Task<bool> UpdateAsync(Workshop workshop, WorkshopFormViewModel form)
    {
        CopyForm(form, workshop);
        workshops.ExpectVersion(workshop, form.Version ?? []);
        try
        {
            await unitOfWork.SaveAsync();
        }
        catch (SaveConflictException)
        {
            logger.LogInformation("Ütköző módosítás: {Id}", workshop.Id);
            return false;
        }
        logger.LogInformation("Módosított foglalkozás: {Id}", workshop.Id);
        return true;
    }

    // false, ha már van rá jelentkező.
    public async Task<bool> DeleteAsync(Workshop workshop)
    {
        if (await bookings.AnyAsync(b => b.WorkshopId == workshop.Id))
        {
            return false;
        }
        workshops.Remove(workshop);
        await unitOfWork.SaveAsync();
        logger.LogWarning("Törölt foglalkozás: {Id}, {Title}",
            workshop.Id, workshop.Title);
        return true;
    }

    // 8.1: csak ez a nyolc mező írható űrlapból, bármit is küldenek mellé.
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
