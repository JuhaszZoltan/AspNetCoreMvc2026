using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 20.5: az új jelszó űrlapja.
public class ResetPasswordViewModel
{
    // A levélben lévő hivatkozásból.
    public string? Email { get; set; }
    public string? Token { get; set; }

    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    [DataType(DataType.Password)]
    [Display(Name = "Új jelszó")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "A két jelszó nem egyezik.")]
    [Display(Name = "Új jelszó még egyszer")]
    public string? PasswordAgain { get; set; }
}
