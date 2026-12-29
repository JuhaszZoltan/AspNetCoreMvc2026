using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Shop;

// 25.1: a termékek; a készlet mindig egyetlen UPDATE-tel változik.
public class ProductService(ApplicationDbContext context)
{
    public async Task<List<Product>> GetAllAsync()
    {
        return await context.Products.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> FindAsync(int id)
    {
        return await context.Products.FindAsync(id);
    }

    public async Task CreateAsync(ProductFormViewModel form)
    {
        Product product = new();
        CopyForm(form, product);
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, ProductFormViewModel form)
    {
        CopyForm(form, product);
        await context.SaveChangesAsync();
    }

    // Szállítmány jött, vagy selejt ment ki. false, ha mínuszba menne.
    public async Task<bool> ChangeStockAsync(int id, int change)
    {
        return await context.Products
            .Where(p => p.Id == id && p.Stock + change >= 0)
            .ExecuteUpdateAsync(set => set.SetProperty(
                p => p.Stock, p => p.Stock + change)) > 0;
    }

    private static void CopyForm(ProductFormViewModel form, Product product)
    {
        product.Name = form.Name!;
        product.Description = form.Description!;
        product.Price = form.Price!.Value;
    }
}
