using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Payments;

namespace WorkshopWeb.Controllers;

// 26.3–26.4: elküldi a vevőt fizetni, és fogadja, amikor visszatér.
[Authorize]
public class PaymentsController(
    PaymentService paymentService,
    UserManager<AppUser> userManager,
    ILogger<PaymentsController> logger) : Controller
{
    private string UserId => userManager.GetUserId(User)!;

    // POST: /payments/start/5 (az id a rendelésé)
    [HttpPost]
    public async Task<IActionResult> Start(int id)
    {
        try
        {
            string? pageUrl = await paymentService.StartAsync(id, UserId);
            if (pageUrl is not null)
            {
                return Redirect(pageUrl);
            }
            TempData["Error"] = "Ezt a rendelést most nem lehet kifizetni.";
        }
        catch (Exception exception) when (PaymentService.IsOffline(exception))
        {
            logger.LogError(exception, "A fizetés nem indult el: rendelés {Id}", id);
            TempData["Error"] = "A fizetés most nem indítható. A rendelésed megvan, "
                + "próbáld meg pár perc múlva.";
        }
        return RedirectToAction("Details", "Orders", new { id });
    }

    // GET: /payments/return/7 (az id a fizetésé): ide küldi vissza a szolgáltató
    public async Task<IActionResult> Return(int id)
    {
        Payment? payment = await paymentService.FindAsync(id, UserId);
        if (payment?.ProviderId is null)
        {
            return NotFound();
        }
        try
        {
            // Nem a címnek hiszünk, hanem annak, amit a szolgáltató válaszol.
            await paymentService.CheckAsync(payment.ProviderId);
            payment = (await paymentService.FindAsync(id, UserId))!;
        }
        catch (Exception exception) when (PaymentService.IsOffline(exception))
        {
            logger.LogWarning(exception, "A fizetés most nem ellenőrizhető: {Id}", id);
        }
        bool isPaid = payment.Order.PaidAt is not null;
        TempData[isPaid ? "Message" : "Error"] = payment.State switch
        {
            PaymentState.Succeeded when isPaid => "Köszönjük, a fizetés megérkezett!",
            PaymentState.Succeeded => "A pénz megérkezett, de a rendelésre nem "
                + "könyvelhető. Felvesszük veled a kapcsolatot.",
            PaymentState.Failed => "A fizetés nem sikerült. Megpróbálhatod újra.",
            _ => "A fizetés még folyamatban van. Ha megérkezik, levelet küldünk."
        };
        return RedirectToAction("Details", "Orders", new { id = payment.OrderId });
    }

    // POST: /payments/callback: a szolgáltató szervere hívja, süti nélkül
    [HttpPost]
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Callback(string? paymentId)
    {
        if (paymentId is null)
        {
            return BadRequest();
        }
        await paymentService.CheckAsync(paymentId);
        return Ok();
    }
}
