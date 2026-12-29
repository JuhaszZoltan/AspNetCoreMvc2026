using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 9.2: a belépés űrlapja.
public class LoginViewModel
{
    [Required(ErrorMessage = "Add meg az e-mail-címedet.")]
    [Display(Name = "E-mail-cím")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Add meg a jelszavadat.")]
    [DataType(DataType.Password)]
    [Display(Name = "Jelszó")]
    public string? Password { get; set; }

    [Display(Name = "Maradjak belépve")]
    public bool RememberMe { get; set; }
}
