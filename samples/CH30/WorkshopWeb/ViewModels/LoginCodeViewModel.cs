using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 19.3: a belépés második lépése.
public class LoginCodeViewModel
{
    [Required(ErrorMessage = "Írd be a kódot.")]
    [Display(Name = "Kód")]
    public string? Code { get; set; }

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}
