using Microsoft.AspNetCore.Mvc.Rendering;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Services;

// 13.1–13.3: a kategóriák szabályai; csak felületeket kap, ezért adatbázis nélkül is
// tesztelhető.
public class CategoryService(
    IRepository<Category> categories,
    IRepository<Workshop> workshops,
    IUnitOfWork unitOfWork)
{
    public async Task<List<Category>> GetAllAsync()
    {
        List<Category> all = await categories.GetAllAsync();
        return all.OrderBy(c => c.Name).ToList();
    }

    public async Task<Category?> FindAsync(int id)
    {
        return await categories.FindAsync(id);
    }

    public async Task<List<FormError>> CheckAsync(
        CategoryFormViewModel form, int? ownId = null)
    {
        List<FormError> errors = [];
        if (await categories.AnyAsync(c => c.Name == form.Name && c.Id != ownId))
        {
            errors.Add(new FormError(nameof(form.Name),
                "Ilyen nevű kategória már van."));
        }
        return errors;
    }

    public async Task CreateAsync(CategoryFormViewModel form)
    {
        categories.Add(new Category { Name = form.Name! });
        await unitOfWork.SaveAsync();
    }

    public async Task UpdateAsync(Category category, CategoryFormViewModel form)
    {
        category.Name = form.Name!;
        await unitOfWork.SaveAsync();
    }

    public async Task<CategoryDeleteViewModel> GetDeleteModelAsync(Category category)
    {
        List<Workshop> affected = await workshops.GetWhereAsync(
            w => w.CategoryId == category.Id, includeDeleted: true);
        List<Category> others = await categories.GetWhereAsync(c => c.Id != category.Id);
        return new CategoryDeleteViewModel
        {
            Name = category.Name,
            WorkshopTitles = affected.Select(w => w.Title).ToList(),
            Targets = others
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList()
        };
    }

    // A foglalkozásai a másik kategóriába kerülnek. null, ha sikerült,
    // különben a hiba szövege.
    public async Task<string?> DeleteAsync(Category category, int? targetId)
    {
        List<Workshop> affected = await workshops.GetWhereAsync(
            w => w.CategoryId == category.Id, includeDeleted: true);
        if (affected.Count > 0)
        {
            if (targetId is null || targetId == category.Id
                || await categories.FindAsync(targetId.Value) is null)
            {
                return "Válaszd ki, hová kerüljenek a foglalkozások.";
            }
            affected.ForEach(w => w.CategoryId = targetId.Value);
        }
        categories.Remove(category);
        try
        {
            await unitOfWork.SaveAsync();
        }
        catch (SaveConflictException)
        {
            return "Közben valaki más is dolgozott ezekkel. Próbáld újra.";
        }
        return null;
    }
}
