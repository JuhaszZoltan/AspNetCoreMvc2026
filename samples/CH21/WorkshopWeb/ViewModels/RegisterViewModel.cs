using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 9.2: a regisztráció űrlapja; a Compare a két jelszó egyezését nézi.
public class RegisterViewModel
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter.")]
    [Display(Name = "Név")]
    public string? FullName { get; set; }

    [Required(ErrorMessage = "Az e-mail-cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Ez nem e-mail-cím.")]
    [Display(Name = "E-mail-cím")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    [DataType(DataType.Password)]
    [Display(Name = "Jelszó")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "A két jelszó nem egyezik.")]
    [Display(Name = "Jelszó még egyszer")]
    public string? PasswordAgain { get; set; }
}
