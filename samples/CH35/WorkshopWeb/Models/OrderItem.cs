using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 25.5: a rendelés egy tétele.
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Másolat: a rendelés akkor se változzon, ha a termék igen.
    [MaxLength(100)]
    public string ProductName { get; set; } = "";
    public int UnitPrice { get; set; }

    public int Quantity { get; set; }
}
