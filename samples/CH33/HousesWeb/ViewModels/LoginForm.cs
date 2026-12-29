using System.ComponentModel.DataAnnotations;

namespace HousesWeb.ViewModels;

// 33.5: a belépés űrlapja.
public class LoginForm
{
    [Display(Name = "E-mail-cím")]
    [Required(ErrorMessage = "Add meg az e-mail-címed.")]
    public string? Email { get; set; }

    [Display(Name = "Jelszó")]
    [Required(ErrorMessage = "Add meg a jelszavad.")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }
}
