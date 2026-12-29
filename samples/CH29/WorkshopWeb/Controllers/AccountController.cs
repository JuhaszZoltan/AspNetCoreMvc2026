using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkshopWeb.Middleware;
using WorkshopWeb.Models;
using WorkshopWeb.Options;
using WorkshopWeb.ViewModels;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace WorkshopWeb.Controllers;

// 9.2: regisztráció, belépés, kilépés. A jelszót és a sütit az Identity kezeli.
[AllowDuringMaintenance]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : Controller
{
    private const string LockedOutMessage =
        "Túl sok hibás próbálkozás. Várj öt percet, és próbáld újra.";

    // GET: /account/register
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    // POST: /account/register
    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Register(RegisterViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        AppUser user = new()
        {
            UserName = form.Email,
            Email = form.Email,
            FullName = form.FullName!
        };
        IdentityResult result = await userManager.CreateAsync(user, form.Password!);
        if (!result.Succeeded)
        {
            foreach (IdentityError error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(form);
        }
        await signInManager.SignInAsync(user, isPersistent: false);
        TempData["Message"] = $"Üdv nálunk, {user.FullName}!";
        return RedirectToAction("Index", "Home");
    }

    // GET: /account/login?returnUrl=/workshops/create
    public IActionResult Login(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    // POST: /account/login
    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Login(LoginViewModel form, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        SignInResult result = await signInManager.PasswordSignInAsync(
            form.Email!, form.Password!, form.RememberMe, lockoutOnFailure: true);
        if (result.RequiresTwoFactor)
        {
            return RedirectToAction(nameof(LoginCode),
                new { returnUrl, form.RememberMe });
        }
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("", LockedOutMessage);
            return View(form);
        }
        if (!result.Succeeded)
        {
            // Nem mondjuk meg, melyik a rossz: a próbálgató ebből tudná, kinek van fiókja.
            ModelState.AddModelError("", "Hibás e-mail-cím vagy jelszó.");
            return View(form);
        }
        return RedirectBack(returnUrl);
    }

    // GET: /account/logincode: a jelszó már jó volt, jöhet a kód
    public async Task<IActionResult> LoginCode(string? returnUrl, bool rememberMe)
    {
        if (await signInManager.GetTwoFactorAuthenticationUserAsync() is null)
        {
            return RedirectToAction(nameof(Login));
        }
        return View(new LoginCodeViewModel
        {
            ReturnUrl = returnUrl,
            RememberMe = rememberMe
        });
    }

    // POST: /account/logincode
    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> LoginCode(LoginCodeViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        // Az alkalmazás kódja hat számjegy, a tartalék kódban kötőjel van.
        string code = TwoFactorController.Clean(form.Code!);
        SignInResult result = code.Contains('-')
            ? await signInManager.TwoFactorRecoveryCodeSignInAsync(code)
            : await signInManager.TwoFactorAuthenticatorSignInAsync(
                code, form.RememberMe, rememberClient: false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("",
                result.IsLockedOut ? LockedOutMessage : "Nem jó kód.");
            return View(form);
        }
        return RedirectBack(form.ReturnUrl);
    }

    // POST: /account/externallogin: irány a szolgáltató oldala
    [HttpPost]
    public IActionResult ExternalLogin(string provider, string? returnUrl)
    {
        string? callback = Url.Action(nameof(ExternalCallback), new { returnUrl });
        AuthenticationProperties properties = signInManager
            .ConfigureExternalAuthenticationProperties(provider, callback);
        return Challenge(properties, provider);
    }

    // GET: /account/externalcallback: onnan ide érkezik vissza
    public async Task<IActionResult> ExternalCallback(string? returnUrl)
    {
        ExternalLoginInfo? info = await signInManager.GetExternalLoginInfoAsync();
        string? email = info?.Principal.FindFirstValue(ClaimTypes.Email);
        if (info is null || email is null)
        {
            TempData["Error"] = "A külső belépés nem sikerült.";
            return RedirectToAction(nameof(Login));
        }
        SignInResult result = await signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey, isPersistent: false);
        if (result.Succeeded)
        {
            return RedirectBack(returnUrl);
        }
        if (result.RequiresTwoFactor)
        {
            return RedirectToAction(nameof(LoginCode), new { returnUrl });
        }

        // Első alkalom: új fiók, jelszó nélkül.
        AppUser user = new()
        {
            UserName = email,
            Email = email,
            FullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? email
        };
        IdentityResult created = await userManager.CreateAsync(user);
        if (!created.Succeeded)
        {
            // Az azonos e-mail-cím még nem bizonyíték: előbb lépjen be jelszóval.
            TempData["Error"] = "Ezzel az e-mail-címmel már van fiók. "
                + "Lépj be a jelszavaddal.";
            return RedirectToAction(nameof(Login));
        }
        await userManager.AddLoginAsync(user, info);
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectBack(returnUrl);
    }

    // POST: /account/logout
    [HttpPost]
    // POST, mert a GET-es kilépést egy idegen oldalról is ki lehetne váltani.
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // GET: /account/denied
    public IActionResult Denied()
    {
        return View();
    }

    // Csak saját címre: különben egy hamis oldalra is lehetne küldeni.
    private IActionResult RedirectBack(string? returnUrl)
    {
        return Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }
}
