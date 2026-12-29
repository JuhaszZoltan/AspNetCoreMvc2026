using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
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
    ILiveUpdates live,
    IOptionsSnapshot<SiteOptions> options,
    ILogger<WorkshopService> logger)
{
    // ----- Lekérdezések -----

    public async Task<WorkshopListViewModel> GetListAsync(
        WorkshopFilter filter, CancellationToken cancellationToken = default)
    {
        WorkshopPage page = await SearchAsync(filter, cancellationToken);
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

    public async Task<WorkshopPage> SearchAsync(
        WorkshopFilter filter, CancellationToken cancellationToken = default)
    {
        return await workshops.SearchAsync(
            filter, options.Value.PageSize, cancellationToken);
    }

    public async Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay)
    {
        return await workshops.GetMonthAsync(firstDay);
    }

    public async Task<List<WorkshopListItem>> GetUpcomingAsync()
    {
        return await workshops.GetUpcomingAsync();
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

    public async Task<List<string>> SuggestAsync(
        string term, CancellationToken cancellationToken = default)
    {
        return await workshops.GetTitlesAsync(term, 5, cancellationToken);
    }

    public async Task<List<Workshop>> GetDeletedAsync()
    {
        return await workshops.GetDeletedAsync();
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

    // Ugyanez hetekkel később, az első jövőbeli alkalommal.
    // null, ha akkor már van ilyen.
    public async Task<Workshop?> RepeatAsync(Workshop workshop)
    {
        WorkshopFormViewModel form = WorkshopFormViewModel.From(workshop);
        do
        {
            form.StartsAt = form.StartsAt!.Value.AddDays(7);
        } while (form.StartsAt < DateTime.Now);

        List<FormError> errors = await CheckAsync(form);
        return errors.Count == 0 ? await CreateAsync(form) : null;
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
        // A férőhely is változhatott.
        await live.SeatsChangedAsync(workshop.Id);
        return true;
    }

    public async Task SetInstructorAsync(Workshop workshop, string? userId)
    {
        workshop.InstructorId = userId;
        await unitOfWork.SaveAsync();
    }

    // false, ha már van rá jelentkező.
    public async Task<bool> DeleteAsync(Workshop workshop)
    {
        bool deleted = await unitOfWork.InTransactionAsync(async () =>
        {
            // A jelentkezés is ezt a sort zárolja: egyszerre csak az egyik fut.
            await workshops.LockAsync(workshop.Id);
            // Újrakezdéskor a kapott példány már elavult lehet.
            Workshop? current = await workshops.FindAsync(workshop.Id);
            if (current is null
                || await bookings.AnyAsync(b => b.WorkshopId == workshop.Id))
            {
                return false;
            }
            workshops.Remove(current);
            await unitOfWork.SaveAsync();
            return true;
        });
        if (deleted)
        {
            logger.LogWarning("Törölt foglalkozás: {Id}, {Title}",
                workshop.Id, workshop.Title);
        }
        return deleted;
    }

    // false, ha nincs ilyen, vagy a helyére már felvettek egy ugyanilyet.
    public async Task<bool> RestoreAsync(int id)
    {
        Workshop? workshop = await workshops.FindDeletedAsync(id);
        if (workshop is null || await workshops.AnyAsync(w =>
            w.Title == workshop.Title && w.StartsAt == workshop.StartsAt))
        {
            return false;
        }
        workshop.DeletedAt = null;
        await unitOfWork.SaveAsync();
        logger.LogInformation("Visszaállított foglalkozás: {Id}", id);
        return true;
    }

    // 8.1: csak ez a nyolc mező írható űrlapból, bármit is küldenek mellé.
    private static void CopyForm(WorkshopFormViewModel form, Workshop workshop)
    {
        workshop.Title = form.Title!;
        workshop.Description = form.Description!;
        workshop.EnglishTitle = form.EnglishTitle;
        workshop.EnglishDescription = form.EnglishDescription;
        workshop.CategoryId = form.CategoryId!.Value;
        workshop.StartsAt = form.StartsAt!.Value;
        workshop.DurationHours = form.DurationHours!.Value;
        workshop.Capacity = form.Capacity!.Value;
        workshop.Price = form.Price!.Value;
        workshop.IsForBeginners = form.IsForBeginners;
    }
}
