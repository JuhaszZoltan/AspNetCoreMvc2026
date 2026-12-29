using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WorkshopWeb.ViewModels;

// 4.1 és 5.1: az űrlap mezői és szabályai. Minden mező nullázható, mert az űrlap üresen is
// elküldhető.
public class WorkshopFormViewModel
{
    [Required]
    [Display(Name = "Cím")]
    public string? Title { get; set; }

    [Required]
    [Display(Name = "Leírás")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Kategória")]
    public int? CategoryId { get; set; }

    [Required]
    [Display(Name = "Kezdés")]
    public DateTime? StartsAt { get; set; }

    [Required]
    [Display(Name = "Hossz (óra)")]
    public decimal? DurationHours { get; set; }

    [Required]
    [Display(Name = "Férőhely")]
    public int? Capacity { get; set; }

    [Required]
    [Display(Name = "Ár (Ft)")]
    public int? Price { get; set; }

    [Display(Name = "Kezdőknek is ajánljuk")]
    public bool IsForBeginners { get; set; }

    // A lenyíló lista elemei: nem az űrlapból jönnek, mi töltjük fel.
    public List<SelectListItem> Categories { get; set; } = [];
}
