using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 29.3: a bolt oldala, címke szerint szűrve.
public class ShopViewModel
{
    public List<Product> Products { get; set; } = [];
    public List<Tag> Tags { get; set; } = [];

    // A kiválasztott címke; null, ha minden termék látszik.
    public int? TagId { get; set; }
}
