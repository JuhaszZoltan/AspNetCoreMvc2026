using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 25.5: a megrendelés és a saját rendelések.
[Authorize]
public class OrdersController(
    OrderService orderService,
    CartService cartService,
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

    private async Task<IActionResult> ShowFormAsync(CheckoutViewModel form)
    {
        form.Lines = await cartService.GetLinesAsync();
        if (form.Lines.Count == 0)
        {
            return RedirectToAction("Index", "Cart");
        }
        form.ExpectedTotal = form.Lines.Sum(line => line.Total);
        // Enélkül a rejtett mezőbe az elküldött, régi összeg kerülne vissza.
        ModelState.Remove(nameof(form.ExpectedTotal));
        return View(form);
    }
}
