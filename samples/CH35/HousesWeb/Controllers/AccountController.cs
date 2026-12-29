using System.Security.Claims;
using HousesWeb.Data;
using HousesWeb.Models;
using HousesWeb.Tenancy;
using HousesWeb.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HousesWeb.Controllers;

// 35.5: belépés egy adott házba.
// Csak a bemutatóhoz. Élesben az Identity végzi, a felhasználók táblája is ITenantOwned.
public class AccountController(HousesDbContext context, CurrentTenant tenant) : Controller
{
    // GET: /account/login
    public IActionResult Login()
    {
        return View(new LoginForm());
    }

    // POST: /account/login
    [HttpPost]
    public async Task<IActionResult> Login(LoginForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        StaffMember? member = await context.Staff
            .FirstOrDefaultAsync(s => s.Email == form.Email);
        if (member is null || new PasswordHasher<StaffMember>().VerifyHashedPassword(
            member, member.PasswordHash, form.Password!) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Hibás e-mail-cím vagy jelszó.");
            return View(form);
        }
        ClaimsIdentity identity = new(
            [new Claim(ClaimTypes.Name, member.Email), TenantClaims.Create(tenant)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Bookings");
    }
}
