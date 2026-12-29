using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 25.5: a rendelés. Az állapota kiszámolt érték: nem lehet, hogy mást mond, mint a dátumok.
public class Order
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(200)]
    public string Address { get; set; } = "";

    public DateTime? PaidAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public List<OrderItem> Items { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];

    public int Total => Items.Sum(i => i.Quantity * i.UnitPrice);

    public bool IsOpen => PaidAt is null && CancelledAt is null;

    public string Status => PaidAt is not null ? "Fizetve"
        : CancelledAt is not null ? "Lemondva"
        : "Fizetésre vár";
}
