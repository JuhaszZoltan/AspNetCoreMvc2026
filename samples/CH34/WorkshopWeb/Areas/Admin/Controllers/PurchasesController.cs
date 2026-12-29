using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Purchasing;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 29.1–29.2: anyagrendelés fejjel és tételekkel; a 30. fejezettől jóváhagyási lépésekkel.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class PurchasesController(
    PurchaseService purchaseService,
    ApprovalService approvalService,
    UserManager<AppUser> userManager) : Controller
{
    // GET: /admin/purchases
    public async Task<IActionResult> Index()
    {
        return View(await purchaseService.GetAllAsync());
    }

    // GET: /admin/purchases/details/3
    public async Task<IActionResult> Details(int id)
    {
        Purchase? purchase = await purchaseService.FindAsync(id);
        return purchase is null
            ? NotFound()
            : View(new PurchaseDetailsViewModel(purchase,
                await approvalService.CanApproveAsync(User, purchase)));
    }

    // POST: /admin/purchases/step/3
    [HttpPost]
    public async Task<IActionResult> Step(int id, PurchaseStep step)
    {
        Purchase? purchase = await purchaseService.FindAsync(id);
        if (purchase is null)
        {
            return NotFound();
        }
        if (step.Kind is PurchaseAction.Approve or PurchaseAction.Reject
            && !await approvalService.CanApproveAsync(User, purchase))
        {
            return Forbid();
        }
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        StepResult result = await approvalService.StepAsync(
            purchase, step, userManager.GetUserId(User)!);
        if (result == StepResult.Done)
        {
            TempData["Message"] = "Rendben, a rendelés állapota megváltozott.";
        }
        else
        {
            TempData["Error"] = result == StepResult.ReasonMissing
                ? "Az elutasítást meg kell indokolni."
                : "Közben valaki más is módosította ezt a rendelést. Nézd át újra!";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /admin/purchases/create
    public async Task<IActionResult> Create()
    {
        return await ShowFormAsync(new PurchaseFormViewModel
        {
            NeededBy = DateOnly.FromDateTime(DateTime.Today.AddDays(14)),
            Items = [new PurchaseRowViewModel()]
        });
    }

    // POST: /admin/purchases/create
    [HttpPost]
    public async Task<IActionResult> Create(PurchaseFormViewModel form)
    {
        AddErrors(await purchaseService.CheckAsync(form));
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        Purchase purchase = await purchaseService.CreateAsync(
            form, userManager.GetUserId(User)!);
        TempData["Message"] = "A rendelést elmentettük.";
        return RedirectToAction(nameof(Details), new { id = purchase.Id });
    }

    // GET: /admin/purchases/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Purchase? purchase = await purchaseService.FindAsync(id);
        if (purchase is null)
        {
            return NotFound();
        }
        return PurchaseFlow.CanEdit(purchase.Status)
            ? await ShowFormAsync(PurchaseFormViewModel.From(purchase))
            : RedirectToLocked(id);
    }

    // POST: /admin/purchases/edit/3
    [HttpPost]
    public async Task<IActionResult> Edit(int id, PurchaseFormViewModel form)
    {
        Purchase? purchase = await purchaseService.FindAsync(id);
        if (purchase is null)
        {
            return NotFound();
        }
        if (!PurchaseFlow.CanEdit(purchase.Status))
        {
            return RedirectToLocked(id);
        }
        AddErrors(await purchaseService.CheckAsync(form));
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        if (!await purchaseService.UpdateAsync(purchase, form))
        {
            ModelState.AddModelError("",
                "Közben valaki más is módosította ezt a rendelést. "
                + "Nyisd meg újra a szerkesztést, és nézd meg az új adatokat.");
            return await ShowFormAsync(form);
        }
        TempData["Message"] = "A módosítást elmentettük.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /admin/purchases/materials?supplierId=2: a legördülőkbe, JSON-ban
    public async Task<IActionResult> Materials(int supplierId)
    {
        return Json(await purchaseService.GetMaterialsAsync(supplierId));
    }

    private RedirectToActionResult RedirectToLocked(int id)
    {
        TempData["Error"] = "Ezt a rendelést már beküldték, nem módosítható.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IActionResult> ShowFormAsync(PurchaseFormViewModel form)
    {
        form.Suppliers = await purchaseService.GetSupplierItemsAsync();
        form.Materials = await purchaseService.GetMaterialsAsync(form.SupplierId);
        return View(form);
    }

    private void AddErrors(List<FormError> errors)
    {
        foreach (FormError error in errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
