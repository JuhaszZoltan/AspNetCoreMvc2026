using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Queries;

// 30.4: az irányítópult számai.
public class DashboardQueries(ApplicationDbContext context)
{
    private record MonthSum(int Year, int Month, int Sum);

    // Minden hónap benne van, az is, amelyikben nem volt bevétel.
    public async Task<List<IncomeMonth>> GetIncomeAsync(DateOnly first, int months)
    {
        DateTime from = first.ToDateTime(TimeOnly.MinValue);
        DateTime to = from.AddMonths(months);
        List<MonthSum> workshops = await context.Bookings
            .Where(b => b.Workshop.StartsAt >= from && b.Workshop.StartsAt < to)
            .GroupBy(b => new { b.Workshop.StartsAt.Year, b.Workshop.StartsAt.Month })
            .Select(g => new MonthSum(g.Key.Year, g.Key.Month,
                g.Sum(b => b.Seats * b.Workshop.Price)))
            .ToListAsync();
        List<MonthSum> shop = await context.OrderItems
            .Where(i => i.Order.PaidAt >= from && i.Order.PaidAt < to)
            .GroupBy(i => new { i.Order.PaidAt!.Value.Year, i.Order.PaidAt!.Value.Month })
            .Select(g => new MonthSum(g.Key.Year, g.Key.Month,
                g.Sum(i => i.Quantity * i.UnitPrice)))
            .ToListAsync();

        return Enumerable.Range(0, months)
            .Select(i => first.AddMonths(i))
            .Select(month => new IncomeMonth(month, Find(workshops, month), Find(shop, month)))
            .ToList();
    }

    public async Task<int> CountWaitingPurchasesAsync()
    {
        return await context.Purchases.CountAsync(p => p.Status == PurchaseStatus.Submitted);
    }

    public async Task<int> CountUnpaidOrdersAsync()
    {
        return await context.Orders.CountAsync(o => o.PaidAt == null && o.CancelledAt == null);
    }

    private static int Find(List<MonthSum> sums, DateOnly month)
    {
        return sums.Find(s => s.Year == month.Year && s.Month == month.Month)?.Sum ?? 0;
    }
}
