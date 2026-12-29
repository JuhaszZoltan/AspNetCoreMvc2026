using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 25.1: a bolt oldala.
public class ShopController(ProductService productService) : Controller
{
    // GET: /shop?tagId=2
    public async Task<IActionResult> Index(int? tagId)
    {
        return View(new ShopViewModel
        {
            Products = await productService.GetAllAsync(tagId),
            Tags = await productService.GetTagsAsync(),
            TagId = tagId
        });
    }
}
