using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 31.3: a kapcsolati űrlap; a hibaüzenetei a 31.4 szerint fordítódnak.
public class ContactForm
{
    [Display(Name = "Név")]
    [Required(ErrorMessage = "Add meg a neved.")]
    [StringLength(100, ErrorMessage = "Legfeljebb 100 karakter.")]
    public string? Name { get; set; }

    [Display(Name = "E-mail-cím")]
    [Required(ErrorMessage = "Add meg az e-mail-címed, hogy válaszolhassunk.")]
    [EmailAddress(ErrorMessage = "Ez nem e-mail-cím.")]
    [StringLength(256, ErrorMessage = "Legfeljebb 256 karakter.")]
    public string? Email { get; set; }

    [Display(Name = "Üzenet")]
    [Required(ErrorMessage = "Írd le, miben segíthetünk.")]
    [StringLength(4000, ErrorMessage = "Legfeljebb 4000 karakter.")]
    public string? Message { get; set; }

    // Csapda: ember nem látja, a mindent kitöltő program igen.
    public string? Website { get; set; }

    // Mikor nyílt meg az oldal? A SpamGuard pecsétje.
    public string? Stamp { get; set; }
}
