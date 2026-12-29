using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 6.1 és 6.3: a lista egy oldala, a szűréssel és a lapozó adataival együtt.
public class WorkshopListViewModel
{
    public required WorkshopFilter Filter { get; set; }
    public List<Workshop> Workshops { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageCount { get; set; }
    public List<SelectListItem> Categories { get; set; } = [];
}
