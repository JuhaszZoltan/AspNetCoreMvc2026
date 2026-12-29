using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.ViewModels;

// 25.5: a megrendelés űrlapja.
public class CheckoutViewModel
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter.")]
    [Display(Name = "Név")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(200, MinimumLength = 10,
        ErrorMessage = "A cím 10 és 200 karakter közötti legyen.")]
    [Display(Name = "Szállítási cím")]
    public string? Address { get; set; }

    // Amit a vevő látott, amikor a gombot megnyomta. Nem ebből számolunk!
    public int ExpectedTotal { get; set; }

    // Nem az űrlapból jön, mi töltjük fel.
    public List<CartLine> Lines { get; set; } = [];
}
