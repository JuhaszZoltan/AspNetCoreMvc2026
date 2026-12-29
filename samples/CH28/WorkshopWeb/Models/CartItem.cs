using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 25.3: a kosár az adatbázisban.
// A bejelentkezett vevő kosarának egy sora. A látogatóé sütiben van.
[Index(nameof(UserId), nameof(ProductId), IsUnique = true)]
public class CartItem
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }
}
