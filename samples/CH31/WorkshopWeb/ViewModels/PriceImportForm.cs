using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WorkshopWeb.ViewModels;

// 30.3: a feltöltés űrlapja.
public class PriceImportForm
{
    [Display(Name = "Beszállító")]
    [Required(ErrorMessage = "Válassz beszállítót.")]
    public int? SupplierId { get; set; }

    [Display(Name = "Árlista (CSV vagy XLSX, legfeljebb 2 MB)")]
    [Required(ErrorMessage = "Válassz fájlt.")]
    public IFormFile? File { get; set; }

    [ValidateNever]
    public List<SelectListItem> Suppliers { get; set; } = [];
}
