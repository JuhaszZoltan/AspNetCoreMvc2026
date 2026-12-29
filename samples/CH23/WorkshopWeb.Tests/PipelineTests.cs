using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WorkshopWeb.Repositories;

namespace WorkshopWeb.Tests;

// 15.: karbantartás, hibás beállítás, hibaoldalak.
public class MaintenanceFactory : WorkshopWebFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("Site:MaintenanceMode", "true");
    }
}

public class MaintenanceTests(MaintenanceFactory factory) : IClassFixture<MaintenanceFactory>
{
    [Theory]
    [InlineData("/")]
    [InlineData("/workshops")]
    [InlineData("/bookings")]
    public async Task Page_Visitor_IsClosed(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Contains("Néhány perc múlva",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    [Theory]
    [InlineData("/account/login")]
    [InlineData("/css/site.css")]
    public async Task LoginAndCss_StayOpen(string url)
    {
        HttpResponseMessage response =
            await factory.CreateAnonymousClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Page_Staff_IsOpen()
    {
        HttpClient client = await factory.CreateStaffClientAsync();

        HttpResponseMessage response = await client.GetAsync("/workshops");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

public class StartupTests
{
    [Fact]
    public void WrongPageSize_StopsAtStartup()
    {
        using WorkshopWebFactory factory = new();

        Assert.Throws<OptionsValidationException>(() => factory
            .WithWebHostBuilder(builder => builder.UseSetting("Site:PageSize", "0"))
            .CreateClient());
    }

    // Éles környezet, szándékosan hibázó repository: a válasz alakja a címtől függ.
    [Theory]
    [InlineData("/api/workshops", "application/problem+json")]
    [InlineData("/API/Workshops", "application/problem+json")]
    [InlineData("/workshops", "text/html")]
    public async Task UnhandledException_FitsTheCaller(string url, string mediaType)
    {
        using WorkshopWebFactory factory = new();
        HttpClient client = factory.WithWebHostBuilder(builder => builder
            .UseEnvironment("Production")
            .ConfigureTestServices(services => services.AddScoped<IWorkshopRepository>(
                _ => throw new InvalidOperationException("belső részlet"))))
            .CreateClient();

        HttpResponseMessage response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("belső részlet", await response.Content.ReadAsStringAsync());
    }
}
