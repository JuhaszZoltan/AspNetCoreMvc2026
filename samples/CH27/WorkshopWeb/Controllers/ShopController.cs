using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Shop;

namespace WorkshopWeb.Controllers;

// 25.1: a bolt oldala.
public class ShopController(ProductService productService) : Controller
{
    // GET: /shop
    public async Task<IActionResult> Index()
    {
        return View(await productService.GetAllAsync());
    }
}
