using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 29.1: egy tétel sora az űrlapon.
public class PurchaseRowViewModel
{
    // Nulla, ha a sor még nincs az adatbázisban.
    public int Id { get; set; }

    [Required(ErrorMessage = "Válassz anyagot.")]
    public int? MaterialId { get; set; }

    [Required(ErrorMessage = "Add meg a mennyiséget.")]
    [Range(1, 1000, ErrorMessage = "A mennyiség 1 és 1000 között lehet.")]
    public int? Quantity { get; set; }
}
