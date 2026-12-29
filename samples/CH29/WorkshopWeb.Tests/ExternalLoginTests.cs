using System.Net;
using System.Net.Http.Json;
using System.Web;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace WorkshopWeb.Tests;

// 19.4: külső belépés, hálózat nélkül.
// A Google helyett válaszol: kiadja a tokent és a felhasználó adatait.
public class FakeGoogle : HttpMessageHandler
{
    public string Email { get; set; } = "";
    public string UserId { get; set; } = "";

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        object answer = request.Method == HttpMethod.Post
            ? new { access_token = "teszt", token_type = "Bearer" }
            : new { sub = UserId, id = UserId, name = "Külső Klára", email = Email };
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(answer)
        });
    }
}

public class ExternalLoginFactory : WorkshopWebFactory
{
    public FakeGoogle Google { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Google:ClientId", "teszt");
        builder.UseSetting("Google:ClientSecret", "teszt");
        builder.ConfigureTestServices(services => services.Configure<GoogleOptions>(
            GoogleDefaults.AuthenticationScheme,
            options => options.BackchannelHttpHandler = Google));
    }
}

public class ExternalLoginTests(ExternalLoginFactory factory)
    : IClassFixture<ExternalLoginFactory>
{
    [Fact]
    public async Task Login_FirstTimeCreatesUser_SecondTimeFindsIt()
    {
        factory.Google.UserId = Guid.NewGuid().ToString();
        factory.Google.Email = $"{factory.Google.UserId}@example.com";

        for (int i = 0; i < 2; i++)
        {
            HttpClient client = CreateSecureClient();
            HttpResponseMessage response = await LoginWithGoogleAsync(client);
            Assert.Equal("/", response.Headers.Location?.OriginalString);
            HttpResponseMessage page = await client.GetAsync("/");
            Assert.Contains("Külső Klára", await WorkshopWebFactory.ReadTextAsync(page));
        }
    }

    [Fact]
    public async Task Login_EmailAlreadyRegistered_IsNotLinked()
    {
        factory.Google.UserId = Guid.NewGuid().ToString();
        factory.Google.Email = $"{factory.Google.UserId}@example.com";
        await factory.CreateVisitorClientAsync(factory.Google.Email);
        HttpClient client = CreateSecureClient();

        HttpResponseMessage response = await LoginWithGoogleAsync(client);

        Assert.Equal("/account/login", response.Headers.Location?.OriginalString);
        Assert.Equal(HttpStatusCode.Redirect,
            (await client.GetAsync("/bookings")).StatusCode);
    }

    [Fact]
    public async Task Login_TwoFactorEnabled_AsksForCode()
    {
        factory.Google.UserId = Guid.NewGuid().ToString();
        factory.Google.Email = $"{factory.Google.UserId}@example.com";
        HttpClient client = CreateSecureClient();
        await LoginWithGoogleAsync(client);
        await TwoFactorHelper.EnableAsync(client);

        HttpResponseMessage response =
            await LoginWithGoogleAsync(CreateSecureClient());

        Assert.Equal("/account/logincode", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Login_Cancelled_GoesBackToLogin()
    {
        HttpClient client = CreateSecureClient();
        string state = await StartAsync(client);

        HttpResponseMessage back = await client.GetAsync(
            $"/signin-google?error=access_denied&state={Uri.EscapeDataString(state)}");
        HttpResponseMessage response = await client.GetAsync(back.Headers.Location);

        Assert.Equal("/account/login", response.Headers.Location?.OriginalString);
    }

    // A folyamat sütije csak https-en megy.
    private HttpClient CreateSecureClient()
    {
        HttpClient client = factory.CreateAnonymousClient();
        client.BaseAddress = new Uri("https://localhost");
        return client;
    }

    // Gomb, majd a Google visszairányítása, végül a mi oldalunk.
    private static async Task<HttpResponseMessage> LoginWithGoogleAsync(HttpClient client)
    {
        string state = await StartAsync(client);
        HttpResponseMessage back = await client.GetAsync(
            $"/signin-google?code=teszt&state={Uri.EscapeDataString(state)}");
        return await client.GetAsync(back.Headers.Location);
    }

    private static async Task<string> StartAsync(HttpClient client)
    {
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(client,
            "/account/login", "/account/externallogin",
            new() { ["provider"] = GoogleDefaults.AuthenticationScheme });
        Uri google = response.Headers.Location!;
        Assert.Equal("accounts.google.com", google.Host);
        return HttpUtility.ParseQueryString(google.Query)["state"]!;
    }
}
