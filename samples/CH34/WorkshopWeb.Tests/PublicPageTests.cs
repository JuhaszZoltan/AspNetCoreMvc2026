using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using WorkshopWeb.Data;
using WorkshopWeb.Models;
using WorkshopWeb.Seo;

namespace WorkshopWeb.Tests;

// 31.: beszédes cím, keresőadatok, angol oldalak.
public class PublicPageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Theory]
    [InlineData("Gyertyaöntés kezdőknek!", "gyertyaontes-kezdoknek")]
    [InlineData("  Fűzfa – 2. rész (haladó) ", "fuzfa-2-resz-halado")]
    [InlineData("ŐSZI Üvegfestés", "oszi-uvegfestes")]
    [InlineData("???", "-")]
    public void Slug_KeepsOnlyLettersAndDigits(string title, string expected)
    {
        Assert.Equal(expected, Slug.Create(title));
    }

    [Fact]
    public async Task Details_WrongSlug_MovesToTheRightOne()
    {
        int id = await AddWorkshopAsync("Szövés és fonás", null);
        HttpClient client = factory.CreateAnonymousClient();

        HttpResponseMessage wrong = await client.GetAsync($"/workshops/{id}/regi-cim");
        HttpResponseMessage right = await client.GetAsync($"/workshops/{id}/szoves-es-fonas");
        HttpResponseMessage old = await client.GetAsync($"/workshops/details/{id}");

        Assert.Equal(HttpStatusCode.MovedPermanently, wrong.StatusCode);
        Assert.Equal($"/workshops/{id}/szoves-es-fonas", wrong.Headers.Location!.ToString());
        Assert.Equal(HttpStatusCode.OK, right.StatusCode);
        // A régi cím is él, de a kereső az újat jegyzi meg.
        Assert.Contains($"rel=\"canonical\" href=\"https://localhost:7170/workshops/{id}/szoves-es-fonas\"",
            await old.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Details_DescribesTheEvent()
    {
        int id = await AddWorkshopAsync("Kosár </script> & más", null);
        HttpClient client = factory.CreateAnonymousClient();

        string html = await client.GetStringAsync($"/workshops/details/{id}");

        string json = Regex.Match(html,
            @"<script type=""application/ld[^""]+"">(.*?)</script>", RegexOptions.Singleline).Groups[1].Value;
        using JsonDocument data = JsonDocument.Parse(json);
        Assert.Equal("Kosár </script> & más", data.RootElement.GetProperty("name").GetString());
        Assert.Matches(@"^\d{4}-\d\d-\d\dT17:00:00[+-]\d\d:\d\d$",
            data.RootElement.GetProperty("startDate").GetString());
    }

    [Fact]
    public async Task EnglishPage_TranslatesTextsDatesAndLinks()
    {
        int id = await AddWorkshopAsync("Üvegfúvás", "Glass blowing");
        HttpClient client = factory.CreateAnonymousClient();

        string html = await client.GetStringAsync($"/en/workshops/{id}/glass-blowing");

        Assert.Contains("<html lang=\"en\">", html);
        Assert.Contains("<h1>Glass blowing</h1>", html);
        Assert.Contains("15/01/2035 17:00", html);
        Assert.Contains("href=\"/en/workshops\"", html);
        Assert.Contains($"hreflang=\"hu\" href=\"https://localhost:7170/workshops/{id}/uvegfuvas\"", html);
        Assert.DoesNotContain("Kategória", WebUtility.HtmlDecode(html));
    }

    [Fact]
    public async Task EnglishPage_WithoutTranslation_FallsBackToHungarian()
    {
        int id = await AddWorkshopAsync("Csak magyarul", null);

        string html = await factory.CreateAnonymousClient()
            .GetStringAsync($"/en/workshops/{id}/csak-magyarul");

        Assert.Contains("<h1>Csak magyarul</h1>", html);
    }

    [Fact]
    public async Task EnglishLogin_IsValidOnHungarianPagesToo()
    {
        HttpClient client = factory.CreateAnonymousClient();
        await WorkshopWebFactory.PostFormAsync(client, "/en/account/login", "/en/account/login", new()
        {
            ["Email"] = WorkshopWebFactory.StaffEmail,
            ["Password"] = WorkshopWebFactory.Password
        });

        HttpResponseMessage response = await client.GetAsync("/admin/purchases");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Search_IsNotIndexed_ListIs()
    {
        HttpClient client = factory.CreateAnonymousClient();

        Assert.Contains("content=\"noindex\"", await client.GetStringAsync("/workshops?search=abc"));
        Assert.DoesNotContain("noindex", await client.GetStringAsync("/workshops?pageNumber=2"));
    }

    [Fact]
    public async Task Sitemap_ListsBothLanguages()
    {
        int id = await AddWorkshopAsync("Rézkarc", "Etching");

        string xml = await factory.CreateAnonymousClient().GetStringAsync("/sitemap.xml");

        Assert.Contains($"<loc>https://localhost:7170/workshops/{id}/rezkarc</loc>", xml);
        Assert.Contains($"<loc>https://localhost:7170/en/workshops/{id}/etching</loc>", xml);
    }

    [Theory]
    [InlineData("Staging", "Disallow: /\n")]
    [InlineData("Production", "Disallow: /admin\n")]
    public async Task Robots_OnlyProductionIsOpen(string environment, string expected)
    {
        HttpClient client = factory
            .WithWebHostBuilder(builder => builder.UseEnvironment(environment))
            .CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        string text = await client.GetStringAsync("/robots.txt");

        Assert.Contains(expected, text.ReplaceLineEndings("\n") + "\n");
    }

    private async Task<int> AddWorkshopAsync(string title, string? englishTitle)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Workshop workshop = new()
        {
            Title = title, EnglishTitle = englishTitle, Description = "Próba.",
            StartsAt = new DateTime(2035, 1, 15, 17, 0, 0), DurationHours = 2,
            Capacity = 8, Price = 5000, CategoryId = 1
        };
        context.Workshops.Add(workshop);
        await context.SaveChangesAsync();
        return workshop.Id;
    }
}
