using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Services;

// 8.1: a foglalkozások szabályai és műveletei. Nem tud HTTP-ről: bárhonnan hívható és
// tesztelhető.
public class WorkshopService(
    ApplicationDbContext context, ILogger<WorkshopService> logger)
{
    private const int PageSize = 5;

    // A lista egy sora: csak a szükséges oszlopok, a szabad helyekkel együtt.
    private static readonly Expression<Func<Workshop, WorkshopListItem>> ToListItem =
        w => new WorkshopListItem
        {
            Id = w.Id,
            Title = w.Title,
            CategoryName = w.Category.Name,
            StartsAt = w.StartsAt,
            DurationHours = w.DurationHours,
            Price = w.Price,
            IsForBeginners = w.IsForBeginners,
            FreeSeats = w.Capacity - w.Bookings.Sum(b => b.Seats)
        };

    // ----- Lekérdezések -----

    public async Task<WorkshopListViewModel> GetListAsync(WorkshopFilter filter)
    {
        IQueryable<Workshop> query = context.Workshops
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
                .Select(ToListItem)
                .ToListAsync(),
            TotalCount = totalCount,
            PageCount = pageCount,
            Categories = await GetCategoryItemsAsync()
        };
    }

    public async Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay)
    {
        return await context.Workshops
            .Where(w => w.StartsAt >= firstDay
                && w.StartsAt < firstDay.AddMonths(1))
            .OrderBy(w => w.StartsAt)
            .Select(ToListItem)
            .ToListAsync();
    }

    public async Task<HomeViewModel> GetHomeAsync()
    {
        IQueryable<Workshop> upcoming = context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now)
            .OrderBy(w => w.StartsAt);
        return new HomeViewModel
        {
            NextWorkshop = await upcoming.FirstOrDefaultAsync(),
            WorkshopCount = await upcoming.CountAsync(),
            CheapestPrice = await upcoming.MinAsync(w => (int?)w.Price),
            ForBeginners = await upcoming
                .Where(w => w.IsForBeginners)
                .Take(3)
                .ToListAsync()
        };
    }

    // null, ha nincs ilyen foglalkozás.
    public async Task<Workshop?> FindAsync(int id)
    {
        return await context.Workshops
            .Include(w => w.Category)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Workshop?> FindNextAsync()
    {
        return await context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now)
            .OrderBy(w => w.StartsAt)
            .FirstOrDefaultAsync();
    }

    public async Task<List<string>> SuggestAsync(string term)
    {
        return await context.Workshops
            .Where(w => w.StartsAt >= DateTime.Now && w.Title.Contains(term))
            .Select(w => w.Title)
            .Distinct()
            .OrderBy(title => title)
            .Take(5)
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetCategoryItemsAsync()
    {
        return await context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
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
            && !await context.Categories.AnyAsync(c => c.Id == form.CategoryId))
        {
            errors.Add(new FormError(nameof(form.CategoryId),
                "Nincs ilyen kategória."));
        }
        if (await context.Workshops.AnyAsync(w => w.Title == form.Title
            && w.StartsAt == form.StartsAt && w.Id != ownId))
        {
            errors.Add(new FormError("",
                "Ugyanezzel a címmel és kezdéssel már van foglalkozás."));
        }
        int bookedSeats = await context.Bookings
            .Where(b => b.WorkshopId == ownId)
            .SumAsync(b => b.Seats);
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
        context.Workshops.Add(workshop);
        await context.SaveChangesAsync();
        // 8.3: a {Id} neve is a naplóba kerül, ezért lehet később mezőnként keresni.
        logger.LogInformation("Új foglalkozás: {Id}, {Title}",
            workshop.Id, workshop.Title);
        return workshop;
    }

    // false, ha az űrlap megnyitása óta valaki más már módosította.
    public async Task<bool> UpdateAsync(Workshop workshop, WorkshopFormViewModel form)
    {
        CopyForm(form, workshop);
        // 8.4: az űrlappal visszajött verzióhoz hasonlít az UPDATE; ha közben más mentett,
        // nulla sort módosít.
        context.Entry(workshop).Property(w => w.Version).OriginalValue = form.Version;
        // C.1: SQL Serveren ezt az adatbázis végzi el.
        workshop.Version = form.Version + 1;
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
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
        if (await context.Bookings.AnyAsync(b => b.WorkshopId == workshop.Id))
        {
            return false;
        }
        context.Workshops.Remove(workshop);
        await context.SaveChangesAsync();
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
