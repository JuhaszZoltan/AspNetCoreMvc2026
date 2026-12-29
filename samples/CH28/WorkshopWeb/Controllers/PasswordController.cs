using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using WorkshopWeb.Mail;
using WorkshopWeb.Middleware;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
using WorkshopWeb.Repositories;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 20.5: elfelejtett jelszó: levél, egyszer használható hivatkozás, új jelszó.
[AllowDuringMaintenance]
public class PasswordController(
    UserManager<AppUser> userManager,
    Outbox outbox,
    IUnitOfWork unitOfWork,
    IOptionsSnapshot<SiteOptions> options) : Controller
{
    // GET: /password/forgot
    public IActionResult Forgot()
    {
        return View(new ForgotPasswordViewModel());
    }

    // POST: /password/forgot
    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Forgot(ForgotPasswordViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        AppUser? user = await userManager.FindByEmailAsync(form.Email!);
        if (user is not null)
        {
            string token = await userManager.GeneratePasswordResetTokenAsync(user);
            string? path = Url.Action(nameof(Reset), new { email = user.Email, token });
            outbox.Add(user.Email!, "Új jelszó a Korongban",
                $"""
                Kedves {user.FullName}!

                Itt adhatsz meg új jelszót, egy órán belül:
                {options.Value.BaseUrl}{path}

                Ha nem te kérted, nincs teendőd, a jelszavad nem változott.
                """);
            await unitOfWork.SaveAsync();
        }
        // Ugyanaz a válasz, akár van ilyen fiók, akár nincs.
        return RedirectToAction(nameof(Sent));
    }

    // GET: /password/sent
    public IActionResult Sent()
    {
        return View();
    }

    // GET: /password/reset?email=…&token=…
    public IActionResult Reset(string? email, string? token)
    {
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    // POST: /password/reset
    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Reset(ResetPasswordViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        AppUser? user = await userManager.FindByEmailAsync(form.Email ?? "");
        IdentityResult result = user is null
            ? IdentityResult.Failed(userManager.ErrorDescriber.InvalidToken())
            : await userManager.ResetPasswordAsync(
                user, form.Token ?? "", form.Password!);
        if (!result.Succeeded)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(form);
        }
        // Akit a rossz jelszó miatt kizártunk, az most már beléphet.
        await userManager.SetLockoutEndDateAsync(user!, null);
        TempData["Message"] = "Az új jelszavad él, lépj be vele.";
        return RedirectToAction("Login", "Account");
    }
}
