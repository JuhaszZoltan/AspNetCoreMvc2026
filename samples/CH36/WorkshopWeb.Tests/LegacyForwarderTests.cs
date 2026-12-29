using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace WorkshopWeb.Tests;

// 36.3: mi jut el a régi rendszerhez, és mi nem.
public class LegacyForwarderTests(WorkshopWebFactory factory)
    : IClassFixture<WorkshopWebFactory>, IAsyncLifetime
{
    private WebApplication legacy = null!;
    private HttpClient client = null!;

    // A „régi rendszer”: egy mondattal felel mindenre, és elárulja, kapott-e sütit.
    public async Task InitializeAsync()
    {
        WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        legacy = builder.Build();
        legacy.MapFallback("{**path}", (HttpContext context) =>
            $"régi: {context.Request.Path}, süti: {context.Request.Headers.Cookie.Count}");
        await legacy.StartAsync();
        client = factory
            .WithWebHostBuilder(web => web.UseSetting("Legacy:Url", legacy.Urls.First()))
            .CreateClient(new() { AllowAutoRedirect = false });
    }

    public async Task DisposeAsync()
    {
        await legacy.DisposeAsync();
    }

    [Theory]
    [InlineData("/Utalvany")]
    [InlineData("/Content/site.css")]
    [InlineData("/bundles/jquery-3.7.1/min")]
    public async Task PublicOldPage_IsForwarded_WithoutOurCookies(string path)
    {
        HttpRequestMessage request = new(HttpMethod.Get, path);
        request.Headers.Add("Cookie", ".AspNetCore.Identity.Application=titok");

        HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal($"régi: {path}, süti: 0", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task TakenOverPage_IsOurs()
    {
        Assert.Contains("Add meg a kódot!",
            WebUtility.HtmlDecode(await client.GetStringAsync("/Utalvany/Ellenorzes")));
    }

    // A kódolt perjelet a régi szerver perjelnek veheti, és akkor ez már a lista címe.
    [Theory]
    [InlineData("/content/..%5CUtalvany/Lista")]
    [InlineData("/content/..%2FUtalvany/Lista")]
    public async Task PublicFolder_DoesNotLeadToOtherPages(string path)
    {
        HttpResponseMessage response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // A régi útvonal végén elhagyható {id} áll, ezért egy oldalnak sok címe van.
    [Theory]
    [InlineData("/Utalvany/Lista")]
    [InlineData("/Utalvany/Lista/5")]
    [InlineData("/Utalvany/Ellenorzes/5")]
    [InlineData("/Utalvany/Egyeb")]
    public async Task OtherOldPage_Anonymous_IsSentToLogin(string path)
    {
        HttpResponseMessage response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
