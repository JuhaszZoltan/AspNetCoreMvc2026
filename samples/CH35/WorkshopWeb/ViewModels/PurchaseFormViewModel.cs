using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 29.1: fej és tételek egy modellben.
public class PurchaseFormViewModel
{
    [Required(ErrorMessage = "Válassz beszállítót.")]
    [Display(Name = "Beszállító")]
    public int? SupplierId { get; set; }

    [Required(ErrorMessage = "Add meg, mikorra kell.")]
    [Display(Name = "Mikorra kell?")]
    public DateOnly? NeededBy { get; set; }

    [StringLength(500, ErrorMessage = "A megjegyzés legfeljebb 500 karakter.")]
    [Display(Name = "Megjegyzés")]
    public string? Note { get; set; }

    [MinLength(1, ErrorMessage = "Legalább egy tétel kell.")]
    public List<PurchaseRowViewModel> Items { get; set; } = [];

    public byte[]? Version { get; set; }

    // A lenyíló listák elemei: nem az űrlapból jönnek, mi töltjük fel.
    public List<SelectListItem> Suppliers { get; set; } = [];
    public List<MaterialItem> Materials { get; set; } = [];

    public static PurchaseFormViewModel From(Purchase purchase)
    {
        return new PurchaseFormViewModel
        {
            SupplierId = purchase.SupplierId,
            NeededBy = purchase.NeededBy,
            Note = purchase.Note,
            Version = purchase.Version,
            Items = purchase.Items.Select(i => new PurchaseRowViewModel
            {
                Id = i.Id,
                MaterialId = i.MaterialId,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}
