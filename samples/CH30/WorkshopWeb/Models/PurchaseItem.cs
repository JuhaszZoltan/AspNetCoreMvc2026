namespace WorkshopWeb.Models;

// 29.1: a rendelés tétele.
// Anyagrendelés: egy tétel.
public class PurchaseItem
{
    public int Id { get; set; }

    public int PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;

    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
}
