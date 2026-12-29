using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WorkshopWeb.ViewModels;

// 13.3: a törlés előtt kiderül, hány foglalkozást kell áttenni, és hová lehet.
public class CategoryDeleteViewModel
{
    public string Name { get; set; } = "";
    public List<string> WorkshopTitles { get; set; } = [];

    [Display(Name = "Hová kerüljenek a foglalkozásai?")]
    public int? TargetId { get; set; }
    public List<SelectListItem> Targets { get; set; } = [];
}
