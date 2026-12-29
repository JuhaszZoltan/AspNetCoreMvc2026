using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Files;
using WorkshopWeb.Models;
using WorkshopWeb.Purchasing;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 30.3: feltöltés, előnézet, átvétel.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ImportsController(
    PriceImportService importService,
    PurchaseService purchaseService,
    UserManager<AppUser> userManager) : Controller
{
    private const int MaxBytes = 2 * 1024 * 1024;

    // GET: /admin/imports/create
    public async Task<IActionResult> Create()
    {
        return await ShowFormAsync(new PriceImportForm());
    }

    // POST: /admin/imports/create
    [HttpPost]
    [RequestSizeLimit(MaxBytes + 1024 * 1024)]
    public async Task<IActionResult> Create(PriceImportForm form)
    {
        if (form.File?.Length > MaxBytes)
        {
            ModelState.AddModelError(nameof(form.File), "Legfeljebb 2 MB lehet.");
        }
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }

        using MemoryStream stream = new();
        await form.File!.CopyToAsync(stream);
        try
        {
            PriceImport import = await importService.CreateAsync(form.SupplierId!.Value,
                form.File.FileName, stream.ToArray(), userManager.GetUserId(User)!);
            return RedirectToAction(nameof(Details), new { id = import.Id });
        }
        catch (ImportFormatException exception)
        {
            ModelState.AddModelError(nameof(form.File), exception.Message);
            return await ShowFormAsync(form);
        }
    }

    // GET: /admin/imports/details/3: az előnézet
    public async Task<IActionResult> Details(int id)
    {
        PriceImport? import = await importService.FindAsync(id);
        return import is null ? NotFound() : View(import);
    }

    // POST: /admin/imports/apply/3
    [HttpPost]
    public async Task<IActionResult> Apply(int id)
    {
        PriceImport? import = await importService.FindAsync(id);
        if (import is null)
        {
            return NotFound();
        }
        ImportResult result = await importService.ApplyAsync(import);
        if (result == ImportResult.Done)
        {
            TempData["Message"] = "Az új árlista él.";
        }
        else
        {
            TempData["Error"] = result switch
            {
                ImportResult.HasErrors => "Hibás sorral nem vehető át.",
                ImportResult.Changed => "Közben változott az árlista. Nézd át újra!",
                _ => "Ezt az árlistát már átvette valaki."
            };
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IActionResult> ShowFormAsync(PriceImportForm form)
    {
        form.Suppliers = await purchaseService.GetSupplierItemsAsync();
        return View(form);
    }
}
