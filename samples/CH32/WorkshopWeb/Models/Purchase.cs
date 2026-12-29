using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 29.1: a rendelés feje.
// Anyagrendelés: a fej.
public class Purchase
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public string CreatedById { get; set; } = "";
    public AppUser CreatedBy { get; set; } = null!;

    public PurchaseStatus Status { get; set; }

    // Aki beküldte, nem hagyhatja jóvá.
    public string? SubmittedById { get; set; }
    public AppUser? SubmittedBy { get; set; }

    public DateOnly NeededBy { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    // Akkor is új értéket kap, ha csak egy tétel változott.
    public DateTime ModifiedAt { get; set; }

    [Timestamp]
    public byte[] Version { get; set; } = [];

    public List<PurchaseItem> Items { get; set; } = [];
    public List<PurchaseEvent> Events { get; set; } = [];

    public int Total => Items.Sum(i => i.Quantity * i.UnitPrice);
}
