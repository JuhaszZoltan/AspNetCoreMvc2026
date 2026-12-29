using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 30.1: a folyamat naplója.
// Egy lépés a rendelés életében: ki, mikor, mit, miért. Soha nem íródik át.
public class PurchaseEvent
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;

    public PurchaseAction Action { get; set; }
    public DateTime CreatedAt { get; set; }

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    [MaxLength(500)]
    public string? Reason { get; set; }
}
