using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace WorkshopWeb.Tests;

// 19.: saját foglalkozás, sebességkorlát, kétlépcsős belépés, fejlécek.
public class SecurityTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Edit_Instructor_OnlyOwnWorkshop()
    {
        int own = await factory.Database.AddWorkshopAsync(capacity: 5);
        int other = await factory.Database.AddWorkshopAsync(capacity: 5);
        string email = NewEmail();
        HttpClient instructor = await factory.CreateVisitorClientAsync(email);
        HttpClient staff = await factory.CreateStaffClientAsync();
        await SetInstructorAsync(staff, own, email);

        Assert.Equal(HttpStatusCode.OK, await GetStatusAsync(instructor, own));
        AssertDenied(await instructor.GetAsync($"/workshops/edit/{other}"));
        Assert.Equal(HttpStatusCode.OK, await GetStatusAsync(staff, other));
    }

    // Az űrlap el sem jut hozzá, a kérést mégis elküldheti.
    [Fact]
    public async Task Edit_PostToOtherWorkshop_IsDenied()
    {
        int own = await factory.Database.AddWorkshopAsync(capacity: 5);
        int other = await factory.Database.AddWorkshopAsync(capacity: 5);
        string email = NewEmail();
        HttpClient instructor = await factory.CreateVisitorClientAsync(email);
        await SetInstructorAsync(await factory.CreateStaffClientAsync(), own, email);

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            instructor, $"/workshops/edit/{own}", $"/workshops/edit/{other}",
            new() { ["Title"] = "Átírva" });

        AssertDenied(response);
    }

    [Fact]
    public async Task SetInstructor_UnknownEmail_ShowsError()
    {
        int id = await factory.Database.AddWorkshopAsync(capacity: 5);

        HttpResponseMessage response = await SetInstructorAsync(
            await factory.CreateStaffClientAsync(), id, "nincs@example.com");

        Assert.Contains("Nincs ilyen felhasználó",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    [Fact]
    public async Task Login_TooManyRequests_Returns429()
    {
        using HttpClient client = factory.WithWebHostBuilder(builder =>
            builder.UseSetting("Site:LoginsPerMinute", "2")).CreateClient();
        HttpStatusCode[] statuses = new HttpStatusCode[3];
        for (int i = 0; i < statuses.Length; i++)
        {
            using HttpResponseMessage response = await LoginAsync(client, NewEmail());
            statuses[i] = response.StatusCode;
        }

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK,
            HttpStatusCode.TooManyRequests], statuses);
    }

    [Fact]
    public async Task TwoFactor_LoginNeedsCode_RecoveryCodeWorksOnce()
    {
        string email = NewEmail();
        HttpClient client = await factory.CreateVisitorClientAsync(email);
        string recoveryCode = await TwoFactorHelper.EnableAsync(client);

        HttpClient first = factory.CreateAnonymousClient();
        HttpResponseMessage response = await LoginAsync(first, email);
        Assert.StartsWith("/account/logincode",
            response.Headers.Location?.OriginalString);
        // A jelszó önmagában még nem belépés.
        Assert.Equal(HttpStatusCode.Redirect,
            (await first.GetAsync("/bookings")).StatusCode);

        // Négy rossz kód után a jó tartalék kód még elfogadható.
        for (int i = 0; i < 4; i++)
        {
            Assert.Equal(HttpStatusCode.OK,
                (await SendCodeAsync(first, "000000")).StatusCode);
        }
        Assert.Equal(HttpStatusCode.Redirect,
            (await SendCodeAsync(first, recoveryCode)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await first.GetAsync("/bookings")).StatusCode);

        HttpClient second = factory.CreateAnonymousClient();
        await LoginAsync(second, email);
        Assert.Equal(HttpStatusCode.OK,
            (await SendCodeAsync(second, recoveryCode)).StatusCode);
    }

    // Rövidre vett újraellenőrzéssel: a süti túléli-e a kulcs elkészítését?
    [Fact]
    public async Task TwoFactor_OpeningThePage_KeepsUserLoggedIn()
    {
        using WebApplicationFactory<Program> strict = factory.WithWebHostBuilder(
            builder => builder.ConfigureTestServices(
                services => services.Configure<SecurityStampValidatorOptions>(
                    options => options.ValidationInterval = TimeSpan.Zero)));
        HttpClient client = strict.CreateClient(new() { AllowAutoRedirect = false });
        await WorkshopWebFactory.PostFormAsync(client,
            "/account/register", "/account/register", new()
            {
                ["FullName"] = "Teszt Elek",
                ["Email"] = NewEmail(),
                ["Password"] = WorkshopWebFactory.Password,
                ["PasswordAgain"] = WorkshopWebFactory.Password
            });

        await client.GetAsync("/twofactor");

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/bookings")).StatusCode);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/css/site.css")]
    [InlineData("/nincs-ilyen")]
    public async Task EveryResponse_HasSecurityHeaders(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        string policy = response.Headers.GetValues("Content-Security-Policy").Single();
        Assert.Contains("default-src 'self'", policy);
        Assert.DoesNotContain("unsafe-inline", policy);
        Assert.Equal("nosniff",
            response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    private static string NewEmail()
    {
        return $"{Guid.NewGuid():N}@example.com";
    }

    private static async Task<HttpStatusCode> GetStatusAsync(HttpClient client, int id)
    {
        return (await client.GetAsync($"/workshops/edit/{id}")).StatusCode;
    }

    private static void AssertDenied(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/account/denied", response.Headers.Location?.OriginalString);
    }

    private static Task<HttpResponseMessage> SetInstructorAsync(
        HttpClient staff, int id, string email)
    {
        string url = $"/admin/instructors/edit/{id}";
        return WorkshopWebFactory.PostFormAsync(staff, url, url,
            new() { ["email"] = email });
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email)
    {
        return WorkshopWebFactory.PostFormAsync(client,
            "/account/login", "/account/login", new()
            {
                ["Email"] = email,
                ["Password"] = WorkshopWebFactory.Password
            });
    }

    private static Task<HttpResponseMessage> SendCodeAsync(HttpClient client, string code)
    {
        return WorkshopWebFactory.PostFormAsync(client,
            "/account/logincode", "/account/logincode", new() { ["Code"] = code });
    }
}
