using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 28.7: a törölt termék a kosárban, a rendelésben és az előzmények között.
public class ProductPageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Delete_ProductInCart_RestCanStillBeOrdered()
    {
        int kept = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        int deleted = await factory.Database.AddProductAsync(stock: 5, price: 900);
        HttpClient visitor = await factory.CreateVisitorClientAsync();
        foreach (int id in new[] { kept, deleted })
        {
            await WorkshopWebFactory.PostFormAsync(visitor, "/account/register",
                $"/cart/add/{id}", new() { ["quantity"] = "1" });
        }
        HttpClient staff = await factory.CreateStaffClientAsync();
        await PostAsync(staff, $"/admin/products/delete/{deleted}");

        HttpResponseMessage ordered = await WorkshopWebFactory.PostFormAsync(
            visitor, "/orders/create", "/orders/create", new()
            {
                ["Name"] = "Teszt Elek",
                ["Address"] = "3100 Salgótarján, Próba utca 1.",
                ["ExpectedTotal"] = "1500"
            });

        Assert.StartsWith("/orders/details/",
            ordered.Headers.Location?.ToString().ToLowerInvariant());
    }

    [Fact]
    public async Task CancelOrder_ProductDeletedSince_StockStillComesBack()
    {
        int id = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient visitor = await factory.CreateVisitorClientAsync();
        await WorkshopWebFactory.PostFormAsync(visitor, "/account/register",
            $"/cart/add/{id}", new() { ["quantity"] = "2" });
        HttpResponseMessage ordered = await WorkshopWebFactory.PostFormAsync(
            visitor, "/orders/create", "/orders/create", new()
            {
                ["Name"] = "Teszt Elek",
                ["Address"] = "3100 Salgótarján, Próba utca 1.",
                ["ExpectedTotal"] = "3000"
            });
        string orderUrl = ordered.Headers.Location!.ToString();
        HttpClient staff = await factory.CreateStaffClientAsync();
        await PostAsync(staff, $"/admin/products/delete/{id}");

        await WorkshopWebFactory.PostFormAsync(visitor, orderUrl,
            $"/orders/cancel/{orderUrl.Split('/')[^1]}", []);

        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.Equal(5, await context.Products.IgnoreQueryFilters()
            .Where(p => p.Id == id).Select(p => p.Stock).SingleAsync());
    }

    [Fact]
    public async Task Revert_BringsBackPrice_ButNotStock()
    {
        int id = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient staff = await factory.CreateStaffClientAsync();
        await WorkshopWebFactory.PostFormAsync(staff, $"/admin/products/edit/{id}",
            $"/admin/products/edit/{id}", new()
            {
                ["Name"] = "Elrontott név", ["Description"] = "Elrontott", ["Price"] = "15"
            });
        await PostAsync(staff, $"/admin/products/changestock/{id}",
            new() { ["change"] = "-2" });
        string history = await staff.GetStringAsync($"/admin/products/history/{id}");
        // A lista a legfrissebbel kezdődik, a módosítás előtti állapot az utolsó előtti.
        string time = Regex.Matches(history, "name=\"time\" value=\"([^\"]+)\"")
            .Select(m => m.Groups[1].Value).ElementAt(1);

        await PostAsync(staff, $"/admin/products/revert/{id}", new() { ["time"] = time });

        await using ApplicationDbContext context = factory.Database.CreateContext();
        Product product = await context.Products.SingleAsync(p => p.Id == id);
        Assert.Equal(($"Próbatermék {id}", 1500, 3),
            (product.Name, product.Price, product.Stock));
        Assert.Contains("Elrontott név", WebUtility.HtmlDecode(history));
    }

    private static async Task PostAsync(HttpClient staff, string url,
        Dictionary<string, string>? fields = null)
    {
        await WorkshopWebFactory.PostFormAsync(
            staff, "/admin/products/create", url, fields ?? []);
    }
}
