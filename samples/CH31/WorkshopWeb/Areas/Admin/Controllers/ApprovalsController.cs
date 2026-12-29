using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Purchasing;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 30.1–30.2: a jóváhagyásra várók; többet is ki lehet jelölni egyszerre.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ApprovalsController(
    PurchaseService purchaseService,
    ApprovalService approvalService,
    UserManager<AppUser> userManager) : Controller
{
    // GET: /admin/approvals
    public async Task<IActionResult> Index()
    {
        List<WaitingPurchase> model = [];
        foreach (Purchase purchase in await approvalService.GetWaitingAsync())
        {
            model.Add(new WaitingPurchase(purchase,
                await approvalService.CanApproveAsync(User, purchase)));
        }
        return View(model);
    }

    // POST: /admin/approvals/approve
    [HttpPost]
    public async Task<IActionResult> Approve(
        List<int> selected, Dictionary<int, byte[]> versions)
    {
        int approved = 0;
        List<string> skipped = [];
        foreach (int id in selected.Distinct())
        {
            string? problem = await ApproveOneAsync(id, versions.GetValueOrDefault(id, []));
            if (problem is null)
            {
                approved++;
            }
            else
            {
                skipped.Add($"{id}. ({problem})");
            }
        }

        TempData["Message"] = $"Jóváhagyva: {approved} rendelés.";
        if (skipped.Count > 0)
        {
            TempData["Error"] = $"Kimaradt: {string.Join(", ", skipped)}";
        }
        return RedirectToAction(nameof(Index));
    }

    // null, ha sikerült; különben az oka. Minden rendelés külön mentés.
    private async Task<string?> ApproveOneAsync(int id, byte[] version)
    {
        Purchase? purchase = await purchaseService.FindAsync(id);
        if (purchase is null
            || !await approvalService.CanApproveAsync(User, purchase))
        {
            return "nem hagyhatod jóvá";
        }
        StepResult result = await approvalService.StepAsync(purchase,
            new PurchaseStep { Kind = PurchaseAction.Approve, Version = version },
            userManager.GetUserId(User)!);
        return result == StepResult.Done ? null : "közben megváltozott";
    }
}
