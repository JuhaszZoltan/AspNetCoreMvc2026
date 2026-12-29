using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Repositories;

// 13.2: a foglalkozások összes lekérdezése egy helyen; korábban a WorkshopService-ben voltak.
public class WorkshopRepository(ApplicationDbContext context)
    : Repository<Workshop>(context), IWorkshopRepository
{
    // A lista egy sora: csak a szükséges oszlopok, a szabad helyekkel együtt.
    private static readonly Expression<Func<Workshop, WorkshopListItem>> ToListItem =
        w => new WorkshopListItem
        {
            Id = w.Id,
            Title = w.Title,
            EnglishTitle = w.EnglishTitle,
            CategoryName = w.Category.Name,
            EnglishCategoryName = w.Category.EnglishName,
            StartsAt = w.StartsAt,
            DurationHours = w.DurationHours,
            Price = w.Price,
            IsForBeginners = w.IsForBeginners,
            FreeSeats = w.Capacity - w.Bookings.Sum(b => b.Seats)
        };

    // Még nem kezdődtek el. Az IQueryable itt marad, az osztályon belül.
    private IQueryable<Workshop> Upcoming =>
        Context.Workshops.Where(w => w.StartsAt >= DateTime.Now);

    private IQueryable<Workshop> Deleted => Context.Workshops
        .IgnoreQueryFilters([QueryFilters.SoftDelete])
        .Where(w => w.DeletedAt != null);

    public async Task<WorkshopPage> SearchAsync(WorkshopFilter filter, int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Workshop> query = ApplyFilter(Upcoming, filter);
        int totalCount = await query.CountAsync(cancellationToken);
        int pageCount = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        // 6.3: a kézzel beírt ezredik oldal is a létező utolsót adja.
        int pageNumber = Math.Clamp(filter.PageNumber, 1, pageCount);

        List<WorkshopListItem> items = await ApplySort(query, filter.Sort)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ToListItem)
            .ToListAsync(cancellationToken);
        return new WorkshopPage(items, totalCount, pageNumber, pageCount);
    }

    public async Task<List<WorkshopListItem>> GetMonthAsync(DateTime firstDay)
    {
        return await Context.Workshops
            .Where(w => w.StartsAt >= firstDay
                && w.StartsAt < firstDay.AddMonths(1))
            .OrderBy(w => w.StartsAt)
            .Select(ToListItem)
            .ToListAsync();
    }

    public async Task<List<WorkshopListItem>> GetUpcomingAsync()
    {
        return await Upcoming
            .OrderBy(w => w.StartsAt)
            .Select(ToListItem)
            .ToListAsync();
    }

    public async Task<List<Workshop>> GetForBeginnersAsync(int count)
    {
        return await Upcoming
            .Where(w => w.IsForBeginners)
            .OrderBy(w => w.StartsAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<string>> GetTitlesAsync(string term, int count,
        CancellationToken cancellationToken = default)
    {
        return await Upcoming
            .Where(w => w.Title.Contains(term))
            .Select(w => w.Title)
            .Distinct()
            .OrderBy(title => title)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<Workshop?> FindWithCategoryAsync(int id)
    {
        return await Context.Workshops
            .Include(w => w.Category)
            .Include(w => w.Instructor)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<Workshop?> FindNextAsync()
    {
        return await Upcoming
            .OrderBy(w => w.StartsAt)
            .FirstOrDefaultAsync();
    }

    public async Task<int> CountUpcomingAsync()
    {
        return await Upcoming.CountAsync();
    }

    public async Task<int?> GetCheapestPriceAsync()
    {
        return await Upcoming.MinAsync(w => (int?)w.Price);
    }

    public async Task<int> CountBookedSeatsAsync(int id)
    {
        return await Context.Bookings
            .Where(b => b.WorkshopId == id)
            .SumAsync(b => b.Seats);
    }

    public async Task<List<Workshop>> GetDeletedAsync()
    {
        return await Deleted.OrderByDescending(w => w.DeletedAt).ToListAsync();
    }

    public async Task<Workshop?> FindDeletedAsync(int id)
    {
        return await Deleted.FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task LockAsync(int id)
    {
        await Context.Database.ExecuteSqlAsync(
            $"SELECT Id FROM Workshops WITH (UPDLOCK) WHERE Id = {id}");
    }

    public void ExpectVersion(Workshop workshop, byte[] version)
    {
        Context.Entry(workshop).Property(w => w.Version).OriginalValue = version;
    }

    private static IQueryable<Workshop> ApplyFilter(
        IQueryable<Workshop> query, WorkshopFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string search = filter.Search.Trim();
            query = query.Where(w => w.Title.Contains(search)
                || w.Description.Contains(search)
                || w.EnglishTitle!.Contains(search));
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
        return query;
    }

    private static IQueryable<Workshop> ApplySort(
        IQueryable<Workshop> query, string? sort)
    {
        // 6.2: a rendezés neve felsorolt érték, a kérés szövege nem kerül az SQL-be. A ThenBy
        // az egyformákat is sorba teszi, különben a lapozás ismételne.
        return sort switch
        {
            "title" => query.OrderBy(w => w.Title).ThenBy(w => w.Id),
            "price" => query.OrderBy(w => w.Price).ThenBy(w => w.Id),
            "price-desc" => query.OrderByDescending(w => w.Price).ThenBy(w => w.Id),
            _ => query.OrderBy(w => w.StartsAt).ThenBy(w => w.Id)
        };
    }
}
