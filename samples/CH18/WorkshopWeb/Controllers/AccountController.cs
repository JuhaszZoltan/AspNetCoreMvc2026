using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Middleware;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace WorkshopWeb.Controllers;

// 9.2: regisztráció, belépés, kilépés. A jelszót és a sütit az Identity kezeli.
[AllowDuringMaintenance]
public class AccountController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : Controller
{
    // GET: /account/register
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    // POST: /account/register
    [HttpPost]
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
    public async Task<IActionResult> Login(LoginViewModel form, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        SignInResult result = await signInManager.PasswordSignInAsync(
            form.Email!, form.Password!, form.RememberMe, lockoutOnFailure: true);
        if (result.IsLockedOut)
        {
            ModelState.AddModelError("",
                "Túl sok hibás próbálkozás. Várj öt percet, és próbáld újra.");
            return View(form);
        }
        if (!result.Succeeded)
        {
            // Nem mondjuk meg, melyik a rossz: a próbálgató ebből tudná, kinek van fiókja.
            ModelState.AddModelError("", "Hibás e-mail-cím vagy jelszó.");
            return View(form);
        }
        // Idegen címre nem irányítunk át: a returnUrl-t bárki átírhatja egy hivatkozásban.
        if (Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Index", "Home");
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
}
