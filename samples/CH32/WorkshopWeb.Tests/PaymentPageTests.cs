using System.Net;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 26.8: a fizetés az oldalakon át.
public class PaymentPageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Pay_WithoutReturning_StillBecomesPaid()
    {
        (HttpClient client, string orderUrl) = await OrderAsync();
        string providerId = await StartPaymentAsync(client, orderUrl);
        factory.Payments.Finish(providerId, PaymentState.Succeeded, amount: 1500);

        // A szolgáltató szervere szól: süti és antiforgery token nélkül.
        HttpResponseMessage response = await factory.CreateAnonymousClient().PostAsync(
            "/payments/callback",
            new FormUrlEncodedContent([new("paymentId", providerId)]));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Fizetve", await ReadAsync(client, orderUrl));
    }

    [Fact]
    public async Task Callback_ClaimedSuccess_IsNotBelieved()
    {
        (HttpClient client, string orderUrl) = await OrderAsync();
        string providerId = await StartPaymentAsync(client, orderUrl);

        await factory.CreateAnonymousClient().PostAsync("/payments/callback",
            new FormUrlEncodedContent(
                [new("paymentId", providerId), new("state", "Succeeded")]));

        Assert.Contains("Fizetésre vár", await ReadAsync(client, orderUrl));
    }

    [Fact]
    public async Task Callback_WithoutId_IsBadRequest()
    {
        HttpResponseMessage response = await factory.CreateAnonymousClient()
            .PostAsync("/payments/callback", new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Security_AllowsRedirectToPaymentPage()
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync("/");

        string policy = response.Headers.GetValues("Content-Security-Policy").Single();
        Assert.Contains("form-action 'self' https://accounts.google.com "
            + "http://localhost:5300;", policy + ";");
    }

    private async Task<(HttpClient, string)> OrderAsync()
    {
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient client = await factory.CreateVisitorClientAsync();
        await WorkshopWebFactory.PostFormAsync(client, "/account/register",
            $"/cart/add/{productId}", new() { ["quantity"] = "1" });
        HttpResponseMessage ordered = await WorkshopWebFactory.PostFormAsync(
            client, "/orders/create", "/orders/create", new()
            {
                ["Name"] = "Teszt Elek",
                ["Address"] = "3100 Salgótarján, Próba utca 1.",
                ["ExpectedTotal"] = "1500"
            });
        return (client, ordered.Headers.Location!.ToString());
    }

    private static async Task<string> StartPaymentAsync(HttpClient client, string orderUrl)
    {
        string orderId = orderUrl.Split('/')[^1];
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, orderUrl, $"/payments/start/{orderId}", []);
        return response.Headers.Location!.Segments[^1];
    }

    private static async Task<string> ReadAsync(HttpClient client, string url)
    {
        return await WorkshopWebFactory.ReadTextAsync(await client.GetAsync(url));
    }
}
