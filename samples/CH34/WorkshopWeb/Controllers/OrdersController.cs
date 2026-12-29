using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using WorkshopWeb.Documents;
using WorkshopWeb.Models;
using WorkshopWeb.Payments;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 25.5: a megrendelés és a saját rendelések.
[Authorize]
public class OrdersController(
    OrderService orderService,
    CartService cartService,
    PaymentService paymentService,
    UserManager<AppUser> userManager) : Controller
{
    private string UserId => userManager.GetUserId(User)!;

    // GET: /orders
    public async Task<IActionResult> Index()
    {
        return View(await orderService.GetByUserAsync(UserId));
    }

    // GET: /orders/details/5
    public async Task<IActionResult> Details(int id)
    {
        Order? order = await orderService.FindAsync(id, UserId);
        return order is null ? NotFound() : View(order);
    }

    // GET: /orders/pdf/5
    public async Task<IActionResult> Pdf(int id)
    {
        Order? order = await orderService.FindAsync(id, UserId);
        return order is null ? NotFound() : File(
            new OrderDocument(order).GeneratePdf(),
            "application/pdf", $"korong-rendeles-{id}.pdf");
    }

    // GET: /orders/create: aki nincs belépve, előbb a belépéshez kerül
    public async Task<IActionResult> Create()
    {
        AppUser? user = await userManager.GetUserAsync(User);
        return await ShowFormAsync(new CheckoutViewModel { Name = user?.FullName });
    }

    // POST: /orders/create
    [HttpPost]
    public async Task<IActionResult> Create(CheckoutViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        try
        {
            int id = await orderService.PlaceAsync(UserId, form);
            TempData["Message"] = "Köszönjük, megkaptuk a rendelésedet!";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (OrderRejectedException exception)
        {
            ModelState.AddModelError("", exception.Message);
            return await ShowFormAsync(form);
        }
    }

    // POST: /orders/cancel/5
    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        if (await orderService.FindAsync(id, UserId) is null)
        {
            return NotFound();
        }
        try
        {
            if (await paymentService.CancelOrderAsync(id))
            {
                TempData["Message"] = "A rendelésedet lemondtad.";
            }
            else
            {
                TempData["Error"] = "Ez a rendelés már nem mondható le.";
            }
        }
        catch (Exception exception) when (PaymentService.IsOffline(exception))
        {
            TempData["Error"] = "Most nem tudjuk megnézni, fizettél-e már. "
                + "Próbáld meg pár perc múlva.";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<IActionResult> ShowFormAsync(CheckoutViewModel form)
    {
        form.Lines = await cartService.GetLinesAsync();
        if (form.Lines.Count == 0)
        {
            return RedirectToAction("Index", "Cart");
        }
        form.ExpectedTotal = form.Lines.Sum(line => line.Total);
        form.PickupPoints = await orderService.GetPickupPointsAsync();
        // Enélkül a rejtett mezőbe az elküldött, régi összeg kerülne vissza.
        ModelState.Remove(nameof(form.ExpectedTotal));
        return View(form);
    }
}
