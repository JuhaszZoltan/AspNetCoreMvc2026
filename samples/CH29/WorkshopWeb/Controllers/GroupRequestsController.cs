using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using WorkshopWeb.Models;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 29.4: háromlépéses űrlap. Minden lépés ment, ezért bármikor félbehagyható.
[Authorize]
public class GroupRequestsController(
    GroupRequestService requests,
    WorkshopService workshopService,
    UserManager<AppUser> userManager) : Controller
{
    private string UserId => userManager.GetUserId(User)!;

    // GET: /grouprequests
    public async Task<IActionResult> Index()
    {
        return View(await requests.GetByUserAsync(UserId));
    }

    // ----- 1. lépés -----

    // GET: /grouprequests/plan
    public async Task<IActionResult> Plan()
    {
        return await ShowPlanAsync(
            GroupPlanStep.From(await requests.FindDraftAsync(UserId)));
    }

    // POST: /grouprequests/plan
    [HttpPost]
    public async Task<IActionResult> Plan(GroupPlanStep step, bool later)
    {
        if (!CanSave(later))
        {
            return await ShowPlanAsync(step);
        }
        await requests.SaveAsync(UserId, step.CopyTo);
        return later ? ContinueLater() : RedirectToAction(nameof(Contact));
    }

    // ----- 2. lépés -----

    // GET: /grouprequests/contact
    public async Task<IActionResult> Contact()
    {
        GroupRequest? draft = await requests.FindDraftAsync(UserId);
        return FindUnfinished(draft, nameof(Contact))
            ?? View(GroupContactStep.From(draft));
    }

    // POST: /grouprequests/contact
    [HttpPost]
    public async Task<IActionResult> Contact(GroupContactStep step, bool later)
    {
        if (!CanSave(later))
        {
            return View(step);
        }
        await requests.SaveAsync(UserId, step.CopyTo);
        return later ? ContinueLater() : RedirectToAction(nameof(Summary));
    }

    // ----- 3. lépés -----

    // GET: /grouprequests/summary
    public async Task<IActionResult> Summary()
    {
        GroupRequest? draft = await requests.FindDraftAsync(UserId);
        return FindUnfinished(draft, nameof(Summary)) ?? View(draft);
    }

    // POST: /grouprequests/summary
    [HttpPost]
    [ActionName(nameof(Summary))]
    public async Task<IActionResult> Submit(byte[] version)
    {
        GroupRequest? draft = await requests.FindDraftAsync(UserId);
        if (draft is null)
        {
            // Kétszer küldte el: az első már sikerült.
            return RedirectToAction(nameof(Index));
        }
        if (FindUnfinished(draft, nameof(Summary)) is IActionResult redirect)
        {
            return redirect;
        }
        if (!await requests.SubmitAsync(draft, version))
        {
            TempData["Error"] = "Közben egy másik lapon módosítottad. Nézd át újra.";
            return RedirectToAction(nameof(Summary));
        }
        TempData["Message"] = "Elküldtük a kérést. Két munkanapon belül hívunk.";
        return RedirectToAction(nameof(Index));
    }

    // ----- Segédmetódusok -----

    // Az első lépés, amely még nincs kész; null, ha a kért oldal megnyitható.
    private IActionResult? FindUnfinished(GroupRequest? draft, string page)
    {
        string? unfinished = !TryValidateModel(GroupPlanStep.From(draft)) ? nameof(Plan)
            : page == nameof(Summary) && !TryValidateModel(GroupContactStep.From(draft))
                ? nameof(Contact)
            : null;
        // A kipróbált lépés hibái ne kerüljenek a megnyíló oldalra.
        ModelState.Clear();
        if (unfinished is null)
        {
            return null;
        }
        TempData["Error"] = "Előbb ezt a lépést fejezd be.";
        return RedirectToAction(unfinished);
    }

    // Félbehagyáskor az üresen hagyott mező nem baj, a rosszul kitöltött igen.
    private bool CanSave(bool later)
    {
        return ModelState.IsValid || later && ModelState.Values.All(entry =>
            entry.ValidationState != ModelValidationState.Invalid
            || string.IsNullOrEmpty(entry.AttemptedValue));
    }

    private RedirectToActionResult ContinueLater()
    {
        TempData["Message"] = "Elmentettük, innen bármikor folytathatod.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowPlanAsync(GroupPlanStep step)
    {
        step.Categories = await workshopService.GetCategoryItemsAsync();
        return View(step);
    }
}
