using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Queries;

// 17.2 és 17.5: a nagy táblán futó lekérdezések.
// Csak olvas: kimutatások és listák a munkatársaknak.
public class BookingQueries(ApplicationDbContext context)
{
    private const int PageSize = 50;

    // null, ha nincs ilyen foglalkozás.
    public async Task<int?> CountFreeSeatsAsync(int workshopId)
    {
        return await context.Workshops
            .Where(w => w.Id == workshopId)
            .Select(w => (int?)(w.Capacity - w.Bookings.Sum(b => b.Seats)))
            .FirstOrDefaultAsync();
    }

    // null, ha közben lemondta.
    public async Task<BookingNotice?> FindNoticeAsync(int workshopId, string userId)
    {
        return await context.Bookings
            .Where(b => b.WorkshopId == workshopId && b.UserId == userId)
            .Select(b => new BookingNotice(
                b.WorkshopId, b.Workshop.Title, b.User.FullName, b.Seats))
            .FirstOrDefaultAsync();
    }

    // A legújabbtól visszafelé, az előző lap utolsó sorától folytatva.
    public async Task<BookingPage> GetPageAsync(DateTime? before, int? beforeId)
    {
        IQueryable<Booking> query = context.Bookings;
        if (before is not null && beforeId is not null)
        {
            query = query.Where(b => b.CreatedAt <= before
                && (b.CreatedAt < before || b.Id < beforeId));
        }
        List<BookingRow> rows = await query
            .OrderByDescending(b => b.CreatedAt)
            .ThenByDescending(b => b.Id)
            .Take(PageSize + 1)
            .Select(b => new BookingRow(b.Id, b.CreatedAt, b.Seats,
                b.WorkshopId, b.Workshop.Title, b.User.FullName))
            .ToListAsync();

        // Eggyel többet kértünk: ha megjött, van következő lap.
        bool hasNext = rows.Count > PageSize;
        List<BookingRow> items = rows.Take(PageSize).ToList();
        return new BookingPage(items, hasNext ? items[^1] : null);
    }

    // Nem lista: a sorok egyenként jönnek, ahogy a hívó kéri őket.
    public IAsyncEnumerable<BookingRow> StreamYear(int year)
    {
        DateTime from = new(year, 1, 1);
        DateTime to = from.AddYears(1);
        return context.Bookings
            .Where(b => b.CreatedAt >= from && b.CreatedAt < to)
            .OrderBy(b => b.CreatedAt)
            .Select(b => new BookingRow(b.Id, b.CreatedAt, b.Seats,
                b.WorkshopId, b.Workshop.Title, b.User.FullName))
            .AsAsyncEnumerable();
    }

    public async Task<List<MonthlyIncome>> GetIncomeAsync(int year)
    {
        DateTime from = new(year, 1, 1);
        DateTime to = from.AddYears(1);
        return await context.Database.SqlQuery<MonthlyIncome>($"""
            WITH Months AS (
                SELECT MONTH(w.StartsAt) AS Month,
                    COUNT(*) AS Bookings,
                    SUM(b.Seats) AS Seats,
                    SUM(b.Seats * w.Price) AS Income
                FROM Bookings AS b
                JOIN Workshops AS w ON w.Id = b.WorkshopId
                WHERE w.StartsAt >= {from} AND w.StartsAt < {to}
                GROUP BY MONTH(w.StartsAt)
            )
            SELECT Month, Bookings, Seats, Income,
                SUM(Income) OVER (ORDER BY Month) AS Total,
                Income - LAG(Income) OVER (ORDER BY Month) AS Change
            FROM Months
            ORDER BY Month
            """).ToListAsync();
    }
}
