using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 30.4: az irányítópult.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class HomeController(DashboardQueries queries, TimeProvider time) : Controller
{
    // GET: /admin?months=12
    public async Task<IActionResult> Index(int months)
    {
        if (!DashboardViewModel.Periods.Contains(months))
        {
            months = DashboardViewModel.Periods[0];
        }
        // A mostani, még le nem zárt hónap az utolsó.
        DateTime today = time.GetLocalNow().DateTime;
        DateOnly first = new DateOnly(today.Year, today.Month, 1).AddMonths(1 - months);

        // Egymás után, nem egyszerre: egy context egyszerre egy lekérdezést tud.
        return View(new DashboardViewModel
        {
            Months = months,
            Income = await queries.GetIncomeAsync(first, months),
            WaitingPurchases = await queries.CountWaitingPurchasesAsync(),
            UnpaidOrders = await queries.CountUnpaidOrdersAsync()
        });
    }
}
