using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 27.5: saját és idegen rendelés PDF-je, tizedespontos koordináták.
public class DocumentTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Pdf_OwnOrder_IsDownloaded()
    {
        (HttpClient client, string orderId) = await OrderAsync(pickupPointId: null);

        HttpResponseMessage response = await client.GetAsync($"/orders/pdf/{orderId}");

        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal($"korong-rendeles-{orderId}.pdf",
            response.Content.Headers.ContentDisposition?.FileName);
        byte[] content = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(content, 0, 5));
    }

    // A betűkészletben nincs meg minden jel, amit egy vevő beírhat.
    [Fact]
    public async Task Pdf_EmojiInName_StillWorks()
    {
        (HttpClient client, string orderId) =
            await OrderAsync(pickupPointId: null, name: "Fonalas Kati 🧶");

        HttpResponseMessage response = await client.GetAsync($"/orders/pdf/{orderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Pdf_SomeoneElsesOrder_NotFound()
    {
        (_, string orderId) = await OrderAsync(pickupPointId: null);
        HttpClient other = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await other.GetAsync($"/orders/pdf/{orderId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Order_PickupPointMovesLater_KeepsOriginalAddress()
    {
        PickupPoint point = await AddPointAsync();
        (HttpClient client, string orderId) = await OrderAsync(point.Id);
        await using (ApplicationDbContext context = factory.Database.CreateContext())
        {
            await context.PickupPoints.Where(p => p.Id == point.Id).ExecuteUpdateAsync(
                set => set.SetProperty(p => p.Address, "9999 Máshol"));
        }

        string text = await WorkshopWebFactory.ReadTextAsync(
            await client.GetAsync($"/orders/details/{orderId}"));

        Assert.Contains("Átvevőpont: Próbapont, 3100 Salgótarján, Próba tér 1.", text);
    }

    // A magyar területi beállítás tizedesvesszőt írna, azt a JavaScript nem érti.
    [Fact]
    public async Task Checkout_WritesCoordinatesWithDot()
    {
        PickupPoint point = await AddPointAsync();
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient client = await factory.CreateVisitorClientAsync();
        await WorkshopWebFactory.PostFormAsync(client, "/account/register",
            $"/cart/add/{productId}", new() { ["quantity"] = "1" });

        string html = await client.GetStringAsync("/orders/create");

        Assert.Contains($"id=\"point-{point.Id}\"", html);
        Assert.Contains("data-lat=\"48.25\"", html);
    }

    private async Task<PickupPoint> AddPointAsync()
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        PickupPoint point = new()
        {
            Name = "Próbapont", Address = "3100 Salgótarján, Próba tér 1.",
            Latitude = 48.25, Longitude = 19.75
        };
        context.PickupPoints.Add(point);
        await context.SaveChangesAsync();
        return point;
    }

    private async Task<(HttpClient, string)> OrderAsync(
        int? pickupPointId, string name = "Teszt Elek")
    {
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient client = await factory.CreateVisitorClientAsync();
        await WorkshopWebFactory.PostFormAsync(client, "/account/register",
            $"/cart/add/{productId}", new() { ["quantity"] = "1" });
        HttpResponseMessage ordered = await WorkshopWebFactory.PostFormAsync(
            client, "/orders/create", "/orders/create", new()
            {
                ["Name"] = name,
                ["PickupPointId"] = pickupPointId?.ToString() ?? "",
                ["Address"] = pickupPointId is null ? "3100 Salgótarján, Próba utca 1." : "",
                ["ExpectedTotal"] = "1500"
            });
        return (client, ordered.Headers.Location!.ToString().Split('/')[^1]);
    }
}
