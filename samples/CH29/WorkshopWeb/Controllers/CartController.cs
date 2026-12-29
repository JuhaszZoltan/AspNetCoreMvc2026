using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Shop;

namespace WorkshopWeb.Controllers;

// 25.2: a kosár oldala. Belépés nem kell hozzá.
public class CartController(CartService cartService) : Controller
{
    // GET: /cart
    public async Task<IActionResult> Index()
    {
        return View(await cartService.GetLinesAsync());
    }

    // POST: /cart/add/3
    [HttpPost]
    public async Task<IActionResult> Add(
        int id, [Range(1, CartService.MaxQuantity)] int quantity = 1)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        string? name = await cartService.AddAsync(id, quantity);
        if (name is null)
        {
            return NotFound();
        }
        TempData["Message"] = $"A kosárba került: {name}.";
        return RedirectToAction("Index", "Shop");
    }

    // POST: /cart/set/3 (a nulla darab kiveszi)
    [HttpPost]
    public async Task<IActionResult> Set(int id, int quantity)
    {
        await cartService.SetAsync(id, quantity);
        return RedirectToAction(nameof(Index));
    }
}
