using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.ViewComponents;

// 6.4: minden oldalon megjelenik, mégsem kell róla tudnia egyetlen controllernek sem.
public class CategoryMenuViewComponent(ApplicationDbContext context) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        List<CategoryListItem> categories = await context.Categories
            .Select(c => new CategoryListItem
            {
                Id = c.Id,
                Name = c.Name,
                WorkshopCount = c.Workshops
                    .Count(w => w.StartsAt >= DateTime.Now)
            })
            .Where(c => c.WorkshopCount > 0)
            .OrderBy(c => c.Name)
            .ToListAsync();
        return View(categories);
    }
}
