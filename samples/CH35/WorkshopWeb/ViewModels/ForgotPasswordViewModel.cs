using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 20.5: a levélkérés űrlapja.
public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Az e-mail-cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Ez nem e-mail-cím.")]
    [Display(Name = "E-mail-cím")]
    public string? Email { get; set; }
}
