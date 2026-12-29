using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 9.4: munkatársi jog adása és elvétele. Az [Area] nélkül az /admin cím nem találná meg.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class UsersController(UserManager<AppUser> userManager) : Controller
{
    // GET: /admin/users
    public async Task<IActionResult> Index()
    {
        IList<AppUser> staff = await userManager.GetUsersInRoleAsync(RoleNames.Staff);
        List<AppUser> users = await userManager.Users
            .OrderBy(u => u.FullName)
            .ToListAsync();
        List<UserListItem> model = users.Select(u => new UserListItem
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email ?? "",
            IsStaff = staff.Any(s => s.Id == u.Id),
            ApprovalLimit = u.ApprovalLimit
        }).ToList();
        return View(model);
    }

    // POST: /admin/users/setstaff/…?isStaff=true
    [HttpPost]
    public async Task<IActionResult> SetStaff(string id, bool isStaff)
    {
        AppUser? user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }
        // Különben az utolsó munkatárs kizárhatná saját magát.
        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Message"] = "A saját jogosultságodat nem módosíthatod.";
            return RedirectToAction(nameof(Index));
        }
        if (isStaff)
        {
            await userManager.AddToRoleAsync(user, RoleNames.Staff);
        }
        else
        {
            await userManager.RemoveFromRoleAsync(user, RoleNames.Staff);
        }
        TempData["Message"] = $"{user.FullName} jogosultsága módosult.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /admin/users/setapprovallimit/…
    [HttpPost]
    public async Task<IActionResult> SetApprovalLimit(
        string id, [Range(1, 100_000_000)] int? limit)
    {
        AppUser? user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }
        if (user.Id == userManager.GetUserId(User) || !ModelState.IsValid)
        {
            TempData["Error"] = "Ezt a keretet nem lehet beállítani.";
            return RedirectToAction(nameof(Index));
        }
        user.ApprovalLimit = limit;
        await userManager.UpdateAsync(user);
        TempData["Message"] = $"{user.FullName} jóváhagyási kerete módosult.";
        return RedirectToAction(nameof(Index));
    }
}
