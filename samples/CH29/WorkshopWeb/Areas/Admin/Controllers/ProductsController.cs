using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Queries;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 25.1: termékek és készlet a munkatársaknak; a 28. fejezettől lomtár és előzmények is.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ProductsController(
    ProductService productService, HistoryQueries historyQueries) : Controller
{
    // GET: /admin/products
    public async Task<IActionResult> Index()
    {
        return View(await productService.GetAllAsync());
    }

    // GET: /admin/products/create
    public async Task<IActionResult> Create()
    {
        return await ShowFormAsync(new ProductFormViewModel());
    }

    // POST: /admin/products/create
    [HttpPost]
    public async Task<IActionResult> Create(ProductFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        await productService.CreateAsync(form);
        TempData["Message"] = $"Új termék: {form.Name}. A készlete még nulla.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /admin/products/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Product? product = await productService.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        return await ShowFormAsync(new ProductFormViewModel
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            TagIds = product.Tags.Select(t => t.Id).ToList()
        });
    }

    // POST: /admin/products/edit/3
    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel form)
    {
        Product? product = await productService.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        if (!ModelState.IsValid)
        {
            return await ShowFormAsync(form);
        }
        await productService.UpdateAsync(product, form);
        TempData["Message"] = "A módosítást elmentettük.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /admin/products/changestock/3 (change: +20 vagy -1)
    [HttpPost]
    public async Task<IActionResult> ChangeStock(int id, int change)
    {
        if (await productService.ChangeStockAsync(id, change))
        {
            TempData["Message"] = "A készlet módosult.";
        }
        else
        {
            TempData["Error"] = "Ennyi nincs belőle.";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /admin/products/delete/3
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        if (await productService.DeleteAsync(id))
        {
            TempData["Message"] = "A termék a Töröltek közé került.";
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: /admin/products/deleted
    public async Task<IActionResult> Deleted()
    {
        return View(await productService.GetDeletedAsync());
    }

    // POST: /admin/products/restore/3
    [HttpPost]
    public async Task<IActionResult> Restore(int id)
    {
        if (await productService.RestoreAsync(id))
        {
            TempData["Message"] = "A termék újra kapható.";
        }
        else
        {
            TempData["Error"] = "Nincs ilyen törölt termék. Nézd meg az archívumot is.";
        }
        return RedirectToAction(nameof(Deleted));
    }

    // GET: /admin/products/history/3
    public async Task<IActionResult> History(int id)
    {
        List<ProductVersion> versions = await productService.GetVersionsAsync(id);
        return versions.Count == 0 ? NotFound() : View(new ProductHistoryViewModel
        {
            Id = id,
            Versions = versions,
            Changes = await historyQueries.GetAsync(nameof(Product), id)
        });
    }

    // POST: /admin/products/revert/3
    [HttpPost]
    public async Task<IActionResult> Revert(int id, DateTime time)
    {
        if (await productService.RevertAsync(id, time))
        {
            TempData["Message"] = "A termék adatai újra a régiek. A készlet nem változott.";
        }
        else
        {
            TempData["Error"] = "Törölt terméket előbb vissza kell állítani.";
        }
        return RedirectToAction(nameof(History), new { id });
    }

    private async Task<IActionResult> ShowFormAsync(ProductFormViewModel form)
    {
        form.Tags = await productService.GetTagsAsync();
        return View(form);
    }
}
