using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 13.1–13.3: kategóriák karbantartása. Törléskor a foglalkozások másik kategóriába kerülhetnek.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class CategoriesController(CategoryService categoryService) : Controller
{
    // GET: /admin/categories
    public async Task<IActionResult> Index()
    {
        return View(await categoryService.GetAllAsync());
    }

    // GET: /admin/categories/create
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    // POST: /admin/categories/create
    [HttpPost]
    public async Task<IActionResult> Create(CategoryFormViewModel form)
    {
        AddErrors(await categoryService.CheckAsync(form));
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        await categoryService.CreateAsync(form);
        TempData["Message"] = $"Új kategória: {form.Name}.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /admin/categories/edit/3
    public async Task<IActionResult> Edit(int id)
    {
        Category? category = await categoryService.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }
        return View(new CategoryFormViewModel { Name = category.Name });
    }

    // POST: /admin/categories/edit/3
    [HttpPost]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel form)
    {
        Category? category = await categoryService.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }
        AddErrors(await categoryService.CheckAsync(form, id));
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        await categoryService.UpdateAsync(category, form);
        TempData["Message"] = "A módosítást elmentettük.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /admin/categories/delete/3
    public async Task<IActionResult> Delete(int id)
    {
        Category? category = await categoryService.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }
        return View(await categoryService.GetDeleteModelAsync(category));
    }

    // POST: /admin/categories/delete/3
    [HttpPost]
    public async Task<IActionResult> Delete(int id, int? targetId)
    {
        Category? category = await categoryService.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }
        string? error = await categoryService.DeleteAsync(category, targetId);
        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Delete), new { id });
        }
        TempData["Message"] = $"Törölve: {category.Name}.";
        return RedirectToAction(nameof(Index));
    }

    private void AddErrors(List<FormError> errors)
    {
        foreach (FormError error in errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
