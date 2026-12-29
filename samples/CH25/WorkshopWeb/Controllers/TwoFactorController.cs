using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 19.3: a kétlépcsős belépés be- és kikapcsolása, QR-kóddal és tartalék kódokkal.
[Authorize]
public class TwoFactorController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : Controller
{
    // GET: /twofactor
    public async Task<IActionResult> Index()
    {
        AppUser user = (await userManager.GetUserAsync(User))!;
        return View(await CreateModelAsync(user));
    }

    // POST: /twofactor/enable
    [HttpPost]
    public async Task<IActionResult> Enable(TwoFactorViewModel form)
    {
        AppUser user = (await userManager.GetUserAsync(User))!;
        bool isValid = form.Code is not null
            && await userManager.VerifyTwoFactorTokenAsync(user,
                TokenOptions.DefaultAuthenticatorProvider, Clean(form.Code));
        if (!isValid)
        {
            ModelState.AddModelError(nameof(form.Code),
                "Nem jó kód. Pontosan jár a telefonod órája?");
            return View("Index", await CreateModelAsync(user));
        }
        await userManager.SetTwoFactorEnabledAsync(user, true);
        await signInManager.RefreshSignInAsync(user);
        IEnumerable<string>? codes =
            await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        return View("RecoveryCodes", codes!.ToList());
    }

    // POST: /twofactor/disable
    [HttpPost]
    public async Task<IActionResult> Disable()
    {
        AppUser user = (await userManager.GetUserAsync(User))!;
        await userManager.SetTwoFactorEnabledAsync(user, false);
        await userManager.ResetAuthenticatorKeyAsync(user);
        await signInManager.RefreshSignInAsync(user);
        TempData["Message"] = "A kétlépcsős belépés kikapcsolva.";
        return RedirectToAction(nameof(Index));
    }

    // Az alkalmazások hármasával tagolva mutatják a kódot.
    public static string Clean(string code)
    {
        return code.Replace(" ", "");
    }

    private async Task<TwoFactorViewModel> CreateModelAsync(AppUser user)
    {
        if (user.TwoFactorEnabled)
        {
            return new TwoFactorViewModel { IsEnabled = true };
        }
        string? key = await userManager.GetAuthenticatorKeyAsync(user);
        if (key is null)
        {
            await userManager.ResetAuthenticatorKeyAsync(user);
            // Az új kulcs érvényteleníti a kiadott sütiket: a mostanit megújítjuk.
            await signInManager.RefreshSignInAsync(user);
            key = await userManager.GetAuthenticatorKeyAsync(user);
        }
        return new TwoFactorViewModel { Key = key!, QrCode = CreateQrCode(user, key!) };
    }

    private static string CreateQrCode(AppUser user, string key)
    {
        string email = Uri.EscapeDataString(user.Email!);
        string address = $"otpauth://totp/Korong:{email}?secret={key}&issuer=Korong";
        using QRCodeGenerator generator = new();
        using QRCodeData data =
            generator.CreateQrCode(address, QRCodeGenerator.ECCLevel.Q);
        byte[] image = new PngByteQRCode(data).GetGraphic(5);
        return $"data:image/png;base64,{Convert.ToBase64String(image)}";
    }
}
