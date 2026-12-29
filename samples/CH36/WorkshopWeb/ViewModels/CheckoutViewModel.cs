using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 25.5: a megrendelés űrlapja.
public class CheckoutViewModel : IValidatableObject
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter.")]
    [Display(Name = "Név")]
    public string? Name { get; set; }

    [StringLength(200, MinimumLength = 10,
        ErrorMessage = "A cím 10 és 200 karakter közötti legyen.")]
    [Display(Name = "Szállítási cím")]
    public string? Address { get; set; }

    // null: házhoz szállítás.
    public int? PickupPointId { get; set; }

    // Amit a vevő látott, amikor a gombot megnyomta. Nem ebből számolunk!
    public int ExpectedTotal { get; set; }

    // Nem az űrlapból jön, mi töltjük fel.
    public List<CartLine> Lines { get; set; } = [];
    public List<PickupPoint> PickupPoints { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (PickupPointId is null && string.IsNullOrWhiteSpace(Address))
        {
            yield return new ValidationResult(
                "Házhoz szállításhoz a cím megadása kötelező.", [nameof(Address)]);
        }
    }
}
