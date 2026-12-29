using System.Net;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Shop;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Tests;

// 29.3: címkék cseréje és szűrés.
public class TagTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Update_ReplacesTags()
    {
        int id = await factory.Database.AddProductAsync(stock: 1, price: 1000);

        await UpdateAsync(id, 1, 2, 3);
        await UpdateAsync(id, 2, 4);
        Assert.Equal([2, 4], await GetTagIdsAsync(id));

        await UpdateAsync(id);
        Assert.Empty(await GetTagIdsAsync(id));
    }

    [Fact]
    public async Task EditPage_ChecksCurrentTags_AndSurvivesAnError()
    {
        int id = await factory.Database.AddProductAsync(stock: 1, price: 1000);
        await UpdateAsync(id, 3);
        HttpClient staff = await factory.CreateStaffClientAsync();
        string url = $"/admin/products/edit/{id}";

        string page = await staff.GetStringAsync(url);
        string afterError = await (await WorkshopWebFactory.PostFormAsync(staff, url, url,
            new() { ["Name"] = "", ["TagIds"] = "4" })).Content.ReadAsStringAsync();

        Assert.Matches("value=\"3\" id=\"tag-3\"\\s+checked", page);
        Assert.DoesNotMatch("value=\"4\" id=\"tag-4\"\\s+checked", page);
        Assert.Matches("value=\"4\" id=\"tag-4\"\\s+checked", afterError);
    }

    [Fact]
    public async Task Shop_FiltersByTag()
    {
        int tagged = await factory.Database.AddProductAsync(stock: 1, price: 1000);
        int untagged = await factory.Database.AddProductAsync(stock: 1, price: 1000);
        await UpdateAsync(tagged, 2);

        string html = WebUtility.HtmlDecode(
            await factory.CreateAnonymousClient().GetStringAsync("/shop?tagId=2"));

        Assert.Contains($"Próbatermék {tagged}<", html);
        Assert.DoesNotContain($"Próbatermék {untagged}<", html);
    }

    private async Task UpdateAsync(int id, params int[] tagIds)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        ProductService service = new(context);
        Product product = (await service.FindAsync(id))!;
        await service.UpdateAsync(product, new ProductFormViewModel
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            TagIds = [.. tagIds]
        });
    }

    private async Task<List<int>> GetTagIdsAsync(int productId)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.Tags
            .Where(t => t.Products.Any(p => p.Id == productId))
            .Select(t => t.Id)
            .Order()
            .ToListAsync();
    }
}
