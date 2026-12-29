using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;
using WorkshopWeb.Validation;

namespace WorkshopWeb.ViewModels;

// 29.4: minden lépésnek saját modellje és saját szabályai vannak.
// 1. lépés: mit és mikor?
public class GroupPlanStep
{
    [Required(ErrorMessage = "Válassz, mit szeretnétek.")]
    [Display(Name = "Mit szeretnétek kipróbálni?")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "Add meg, hányan jönnétek.")]
    [Range(6, 40, ErrorMessage = "Csoportot 6 és 40 fő között fogadunk.")]
    [Display(Name = "Hányan jönnétek?")]
    public int? Headcount { get; set; }

    [Required(ErrorMessage = "Adj meg egy napot.")]
    [DaysAhead(14, ErrorMessage = "Legalább két héttel előre kérd.")]
    [Display(Name = "Melyik nap lenne jó?")]
    public DateOnly? Date { get; set; }

    // A lenyíló lista elemei: nem az űrlapból jönnek, mi töltjük fel.
    public List<SelectListItem> Categories { get; set; } = [];

    public static GroupPlanStep From(GroupRequest? request)
    {
        return new GroupPlanStep
        {
            CategoryId = request?.CategoryId,
            Headcount = request?.Headcount,
            Date = request?.Date
        };
    }

    public void CopyTo(GroupRequest request)
    {
        request.CategoryId = CategoryId;
        request.Headcount = Headcount;
        request.Date = Date;
    }
}
