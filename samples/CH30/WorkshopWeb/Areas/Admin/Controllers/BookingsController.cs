using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Files;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 17.2, 17.5 és 18.3: jelentkezések lapozva, bevételi kimutatás, letöltés Excelhez.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class BookingsController(BookingQueries bookingQueries) : Controller
{
    // GET: /admin/bookings?before=2026-12-20T10:00:00&beforeId=123
    public async Task<IActionResult> Index(DateTime? before, int? beforeId)
    {
        return View(await bookingQueries.GetPageAsync(before, beforeId));
    }

    // GET: /admin/bookings/income?year=2026
    public async Task<IActionResult> Income(int? year)
    {
        int selected = Math.Clamp(year ?? DateTime.Today.Year, 2000, 2100);
        ViewData["Year"] = selected;
        return View(await bookingQueries.GetIncomeAsync(selected));
    }

    // GET: /admin/bookings/export?year=2026
    public async Task Export(int year, CancellationToken cancellationToken)
    {
        year = Math.Clamp(year, 2000, 2100);
        Response.ContentType = "text/csv; charset=utf-8";
        Response.Headers.ContentDisposition =
            $"attachment; filename=\"bookings-{year}.csv\"";

        // Az elején álló jelből (BOM) tudja az Excel, hogy UTF-8.
        await using StreamWriter writer = new(Response.Body,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        await writer.WriteLineAsync(Csv.CreateLine("Mikor", "Ki", "Mire", "Fő"));
        await foreach (BookingRow row in bookingQueries.StreamYear(year)
            .WithCancellation(cancellationToken))
        {
            await writer.WriteLineAsync(Csv.CreateLine(
                $"{row.CreatedAt:yyyy-MM-dd HH:mm}", row.UserName,
                row.WorkshopTitle, row.Seats));
        }
    }
}
