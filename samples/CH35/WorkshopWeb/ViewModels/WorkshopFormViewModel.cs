using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;
using WorkshopWeb.Validation;

namespace WorkshopWeb.ViewModels;

// 4.1 és 5.1: az űrlap mezői és szabályai. Minden mező nullázható, mert az űrlap üresen is
// elküldhető.
public class WorkshopFormViewModel : IValidatableObject
{
    private static readonly TimeOnly ClosingTime = new(21, 0);

    [Required(ErrorMessage = "A cím megadása kötelező.")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "A cím 3 és 100 karakter közötti legyen.")]
    [Display(Name = "Cím")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "A leírás megadása kötelező.")]
    [StringLength(1000,
        ErrorMessage = "A leírás legfeljebb 1000 karakter.")]
    [Display(Name = "Leírás")]
    public string? Description { get; set; }

    [StringLength(100, ErrorMessage = "A cím legfeljebb 100 karakter.")]
    [Display(Name = "Cím angolul")]
    public string? EnglishTitle { get; set; }

    [StringLength(1000, ErrorMessage = "A leírás legfeljebb 1000 karakter.")]
    [Display(Name = "Leírás angolul")]
    public string? EnglishDescription { get; set; }

    [Required(ErrorMessage = "Válassz kategóriát.")]
    [Display(Name = "Kategória")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "A kezdés megadása kötelező.")]
    [Display(Name = "Kezdés")]
    public DateTime? StartsAt { get; set; }

    [Required(ErrorMessage = "A hossz megadása kötelező.")]
    [Range(0.5, 12, ErrorMessage = "A hossz 0,5 és 12 óra között lehet.")]
    [HalfHours]
    [Display(Name = "Hossz (óra)")]
    public decimal? DurationHours { get; set; }

    [Required(ErrorMessage = "A férőhelyek száma kötelező.")]
    [Range(1, 50, ErrorMessage = "A férőhely 1 és 50 között lehet.")]
    [Display(Name = "Férőhely")]
    public int? Capacity { get; set; }

    [Required(ErrorMessage = "Az ár megadása kötelező.")]
    [Range(0, 100_000, ErrorMessage = "Az ár 0 és 100 000 Ft között lehet.")]
    [Display(Name = "Ár (Ft)")]
    public int? Price { get; set; }

    [Display(Name = "Kezdőknek is ajánljuk")]
    public bool IsForBeginners { get; set; }

    // Szerkesztéskor: a sor változata, amikor megnyitottuk az űrlapot.
    public byte[]? Version { get; set; }

    // A lenyíló lista elemei: nem az űrlapból jönnek, mi töltjük fel.
    public List<SelectListItem> Categories { get; set; } = [];

    // Egy meglévő foglalkozás adataival kitöltött űrlap.
    public static WorkshopFormViewModel From(Workshop workshop)
    {
        return new WorkshopFormViewModel
        {
            Title = workshop.Title,
            Description = workshop.Description,
            EnglishTitle = workshop.EnglishTitle,
            EnglishDescription = workshop.EnglishDescription,
            CategoryId = workshop.CategoryId,
            StartsAt = workshop.StartsAt,
            DurationHours = workshop.DurationHours,
            Capacity = workshop.Capacity,
            Price = workshop.Price,
            IsForBeginners = workshop.IsForBeginners,
            Version = workshop.Version
        };
    }

    // 5.3: két mezőt együtt vizsgál; csak akkor fut le, ha a mezőnkénti szabályok rendben
    // vannak.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        DateTime start = StartsAt!.Value;
        DateTime end = start.AddHours((double)DurationHours!.Value);
        if (end > start.Date.Add(ClosingTime.ToTimeSpan()))
        {
            yield return new ValidationResult(
                $"A ház 21:00-kor zár, ez a foglalkozás {end:HH:mm}-ig tartana.",
                [nameof(StartsAt), nameof(DurationHours)]);
        }
    }
}
