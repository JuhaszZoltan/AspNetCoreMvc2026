using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using WorkshopWeb.Data;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.ViewComponents;

// 6.4: minden oldalon megjelenik, mégsem kell róla tudnia egyetlen controllernek sem.
public class CategoryMenuViewComponent(
    ApplicationDbContext context, HybridCache cache) : ViewComponent
{
    // Foglalkozás magától is a múltba kerül, ezért a lejárat is kell.
    private static readonly HybridCacheEntryOptions forMinute =
        new() { Expiration = TimeSpan.FromMinutes(1) };

    public async Task<IViewComponentResult> InvokeAsync()
    {
        List<CategoryListItem> categories = await cache.GetOrCreateAsync(
            "category-menu", async _ => await LoadAsync(), forMinute,
            tags: [CacheTags.Workshops]);
        return View(categories);
    }

    private async Task<List<CategoryListItem>> LoadAsync()
    {
        return await context.Categories
            .Select(c => new CategoryListItem
            {
                Id = c.Id,
                Name = c.Name,
                EnglishName = c.EnglishName,
                WorkshopCount = c.Workshops
                    .Count(w => w.StartsAt >= DateTime.Now)
            })
            .Where(c => c.WorkshopCount > 0)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
