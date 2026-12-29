using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 25.1: a termék űrlapja.
public class ProductFormViewModel
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "A név 3 és 100 karakter közötti legyen.")]
    [Display(Name = "Név")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "A leírás megadása kötelező.")]
    [StringLength(500, ErrorMessage = "A leírás legfeljebb 500 karakter.")]
    [Display(Name = "Leírás")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Az ár megadása kötelező.")]
    [Range(1, 1_000_000, ErrorMessage = "Az ár 1 és 1 000 000 Ft között lehet.")]
    [Display(Name = "Ár (Ft)")]
    public int? Price { get; set; }

    // A bejelölt címkék azonosítója. Ha egyik sincs bejelölve, üres marad.
    public List<int> TagIds { get; set; } = [];

    // Az összes címke: nem az űrlapból jön, mi töltjük fel.
    public List<Tag> Tags { get; set; } = [];
}
