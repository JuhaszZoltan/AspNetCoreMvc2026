using System.Net;
using WorkshopWeb.Shop;

namespace WorkshopWeb.Tests;

// 25.6: kosár belépés előtt és után, elrontott süti.
public class CartTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Guest_AddsProduct_SeesItInCart()
    {
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        HttpClient client = factory.CreateAnonymousClient();

        await AddAsync(client, productId, quantity: 2);

        string html = await ReadCartAsync(client);
        Assert.Contains($"Próbatermék {productId}", html);
        Assert.Contains("3 000 Ft", html);
    }

    [Fact]
    public async Task Guest_LogsIn_KeepsCart()
    {
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        string email = $"{Guid.NewGuid():N}@example.com";
        await factory.CreateVisitorClientAsync(email);
        HttpClient client = factory.CreateAnonymousClient();
        await AddAsync(client, productId, quantity: 2);

        await LogInAsync(client, email);

        Assert.Contains($"Próbatermék {productId}", await ReadCartAsync(client));
        // Másik gépről belépve is ott van: már az adatbázisból jön.
        HttpClient otherDevice = factory.CreateAnonymousClient();
        await LogInAsync(otherDevice, email);
        Assert.Contains($"Próbatermék {productId}", await ReadCartAsync(otherDevice));
    }

    [Fact]
    public async Task Merge_ProductInBothCarts_KeepsLargerQuantity()
    {
        int productId = await factory.Database.AddProductAsync(stock: 9, price: 1000);
        string email = $"{Guid.NewGuid():N}@example.com";
        await AddAsync(await factory.CreateVisitorClientAsync(email),
            productId, quantity: 5);
        HttpClient client = factory.CreateAnonymousClient();
        await AddAsync(client, productId, quantity: 2);

        await LogInAsync(client, email);

        Assert.Contains("5 000 Ft", await ReadCartAsync(client));
    }

    [Theory]
    [InlineData("ez nem json")]
    [InlineData("{\"999999\":1}")]
    [InlineData("{\"1\":-5,\"2\":100000}")]
    public async Task TamperedCookie_IsIgnored(string cookie)
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        await factory.CreateVisitorClientAsync(email);
        HttpClient client = factory.CreateAnonymousClient();
        client.DefaultRequestHeaders.Add("Cookie",
            $"{CookieCartStore.CookieName}={Uri.EscapeDataString(cookie)}");

        Assert.Contains("A kosarad üres", await ReadCartAsync(client));

        // A belépést sem akaszthatja meg.
        HttpResponseMessage response = await LogInAsync(client, email);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Fact]
    public async Task Checkout_Guest_GoesThroughLogin()
    {
        int productId = await factory.Database.AddProductAsync(stock: 5, price: 1500);
        string email = $"{Guid.NewGuid():N}@example.com";
        await factory.CreateVisitorClientAsync(email);
        HttpClient client = factory.CreateAnonymousClient();
        await AddAsync(client, productId, quantity: 1);

        HttpResponseMessage toLogin = await client.GetAsync("/orders/create");
        string loginUrl = toLogin.Headers.Location!.PathAndQuery;
        Assert.StartsWith("/account/login", loginUrl);
        HttpResponseMessage back = await LogInAsync(client, email, loginUrl);
        Assert.Equal("/orders/create", back.Headers.Location!.ToString());

        HttpResponseMessage ordered = await WorkshopWebFactory.PostFormAsync(
            client, "/orders/create", "/orders/create", new()
            {
                ["Name"] = "Teszt Elek",
                ["Address"] = "3100 Salgótarján, Próba utca 1.",
                ["ExpectedTotal"] = "1500"
            });
        string url = ordered.Headers.Location!.ToString();
        Assert.Contains("megkaptuk a rendelésedet",
            await WorkshopWebFactory.ReadTextAsync(await client.GetAsync(url)));

        // Másnak ez a rendelés nem létezik.
        HttpClient stranger = await factory.CreateVisitorClientAsync();
        Assert.Equal(HttpStatusCode.NotFound,
            (await stranger.GetAsync(url)).StatusCode);
    }

    private static Task<HttpResponseMessage> AddAsync(
        HttpClient client, int productId, int quantity)
    {
        return WorkshopWebFactory.PostFormAsync(client, "/account/register",
            $"/cart/add/{productId}", new() { ["quantity"] = quantity.ToString() });
    }

    private static Task<HttpResponseMessage> LogInAsync(
        HttpClient client, string email, string url = "/account/login")
    {
        return WorkshopWebFactory.PostFormAsync(client, url, url, new()
        {
            ["Email"] = email,
            ["Password"] = WorkshopWebFactory.Password
        });
    }

    private static async Task<string> ReadCartAsync(HttpClient client)
    {
        string html = await WorkshopWebFactory.ReadTextAsync(
            await client.GetAsync("/cart"));
        // Az ezres tagolás nem törhető szóköz.
        return html.Replace('\u00A0', ' ');
    }
}
