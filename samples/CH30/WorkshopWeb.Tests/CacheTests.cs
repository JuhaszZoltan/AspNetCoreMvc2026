using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;

namespace WorkshopWeb.Tests;

// 21.4: a módosítás után a menü azonnal friss.
public class CacheTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Menu_AfterStaffChange_IsFresh()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);
        HttpClient client = await factory.CreateStaffClientAsync();
        string page = $"/workshops/details/{id}";

        await WorkshopWebFactory.PostFormAsync(
            client, page, $"/workshops/repeat/{id}", []);
        Assert.Equal(await CountAsync(), await ReadMenuAsync(client));

        await WorkshopWebFactory.PostFormAsync(
            client, page, $"/workshops/delete/{id}", []);
        Assert.Equal(await CountAsync(), await ReadMenuAsync(client));
    }

    [Fact]
    public async Task Details_ShowsEuroPrice()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);

        HttpResponseMessage response = await factory.CreateAnonymousClient()
            .GetAsync($"/workshops/details/{id}");

        Assert.Contains("(kb. 4 €)", await WorkshopWebFactory.ReadTextAsync(response));
    }

    private async Task<int> CountAsync()
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.Workshops.CountAsync(
            w => w.CategoryId == 1 && w.StartsAt >= DateTime.Now);
    }

    private static async Task<int> ReadMenuAsync(HttpClient client)
    {
        string text = await WorkshopWebFactory.ReadTextAsync(await client.GetAsync("/"));
        return int.Parse(Regex.Match(text, @"Kerámia \((\d+)\)").Groups[1].Value);
    }
}
