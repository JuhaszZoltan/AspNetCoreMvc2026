using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers;

// 3.5: minden kategória egy lekérdezéssel, a darabszámokkal együtt.
public class CategoriesController(ApplicationDbContext context) : Controller
{
    // GET: /categories
    public async Task<IActionResult> Index()
    {
        List<CategoryListItem> categories = await context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListItem
            {
                Id = c.Id,
                Name = c.Name,
                WorkshopCount = c.Workshops
                    .Count(w => w.StartsAt >= DateTime.Now),
                CheapestPrice = c.Workshops
                    .Where(w => w.StartsAt >= DateTime.Now)
                    // Az int? nélkül az üres kategóriánál kivétel lenne, így null.
                    .Min(w => (int?)w.Price)
            })
            .ToListAsync();
        return View(categories);
    }
}
