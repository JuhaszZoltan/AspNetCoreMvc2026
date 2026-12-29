using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Shop;

namespace WorkshopWeb.ViewComponents;

// 25.2: a kosár darabszáma a fejlécben.
public class CartBadgeViewComponent(CartService cartService) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        return View(await cartService.CountAsync());
    }
}
