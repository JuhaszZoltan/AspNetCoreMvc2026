using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 13.1: a kategória űrlapja.
public class CategoryFormViewModel
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "A név 2 és 50 karakter közötti legyen.")]
    [Display(Name = "Név")]
    public string? Name { get; set; }
}
