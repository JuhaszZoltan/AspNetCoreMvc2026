using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 25.1: termékek és készlet a munkatársaknak; a 28. fejezettől lomtár és előzmények is.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class ProductsController(ProductService productService) : Controller
{
    // GET: /admin/products
    public async Task<IActionResult> Index()
    {
        return View(await productService.GetAllAsync());
    }

    // GET: /admin/products/create
    public IActionResult Create()
    {
        return View(new ProductFormViewModel());
    }

    // POST: /admin/products/create
    [HttpPost]
    public async Task<IActionResult> Create(ProductFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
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
        return View(new ProductFormViewModel
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price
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
            return View(form);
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
}
