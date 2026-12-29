using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 31.3: csapda, túl gyors kitöltés, túl sok üzenet.
public class ContactTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string Url = "/home/contact";
    private readonly TestClock clock = new();

    [Fact]
    public async Task Message_GoesToTheHouse_WithReplyTo()
    {
        HttpResponseMessage response = await SendAsync(CreateClient(), "kerdezo1@example.com");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        OutboxMessage message = Assert.Single(await FindAsync("kerdezo1@example.com"));
        Assert.Equal("korong@example.com", message.Recipient);
    }

    [Fact]
    public async Task Trap_LooksLikeSuccess_ButNothingIsSent()
    {
        HttpResponseMessage response = await SendAsync(
            CreateClient(), "robot@example.com", website: "https://spam.example");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Empty(await FindAsync("robot@example.com"));
    }

    [Fact]
    public async Task TooFast_KeepsTheTextAndCanBeSentAgain()
    {
        HttpClient client = CreateClient();
        HttpResponseMessage first = await SendAsync(client, "gyors@example.com", seconds: 1);
        string html = await WorkshopWebFactory.ReadTextAsync(first);
        Assert.Contains("Nem sikerült elküldeni.", html);
        Assert.Contains("gyors@example.com", html);

        // Ugyanarról az oldalról, a visszakapott pecséttel.
        clock.Now += TimeSpan.FromSeconds(10);
        HttpResponseMessage second = await PostAsync(client, html, "gyors@example.com", null);

        Assert.Equal(HttpStatusCode.Redirect, second.StatusCode);
        Assert.Single(await FindAsync("gyors@example.com"));
    }

    [Fact]
    public async Task OldPage_GetsAFreshStamp()
    {
        HttpClient client = CreateClient();
        HttpResponseMessage first = await SendAsync(
            client, "lassu@example.com", seconds: 24 * 60 * 60);
        string html = await WorkshopWebFactory.ReadTextAsync(first);

        clock.Now += TimeSpan.FromSeconds(10);
        await PostAsync(client, html, "lassu@example.com", null);

        Assert.Single(await FindAsync("lassu@example.com"));
    }

    [Fact]
    public async Task TooManyMessages_AreStopped()
    {
        HttpClient client = CreateClient(perHour: 2);

        List<HttpStatusCode> codes = [];
        for (int i = 0; i < 3; i++)
        {
            codes.Add((await SendAsync(client, "sok@example.com")).StatusCode);
        }

        Assert.Equal([HttpStatusCode.Redirect, HttpStatusCode.Redirect,
            HttpStatusCode.TooManyRequests], codes);
    }

    [Fact]
    public async Task EnglishForm_ShowsEnglishErrors()
    {
        HttpClient client = CreateClient();
        string html = await client.GetStringAsync("/en" + Url);
        clock.Now += TimeSpan.FromSeconds(10);

        HttpResponseMessage response = await PostAsync(client, html, "nem cím", null, "/en" + Url);

        Assert.Contains("This is not an email address.",
            await WorkshopWebFactory.ReadTextAsync(response));
    }

    // ----- Segédmetódusok -----

    private HttpClient CreateClient(int perHour = 100)
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Site:ContactsPerHour", $"{perHour}");
            builder.ConfigureTestServices(services =>
                services.AddSingleton<TimeProvider>(clock));
        }).CreateClient(new() { AllowAutoRedirect = false });
    }

    private async Task<HttpResponseMessage> SendAsync(HttpClient client,
        string email, string? website = null, int seconds = 10)
    {
        string html = await client.GetStringAsync(Url);
        clock.Now += TimeSpan.FromSeconds(seconds);
        return await PostAsync(client, html, email, website);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client,
        string html, string email, string? website, string url = Url)
    {
        string stamp = Regex.Match(html, @"name=""Stamp"" value=""([^""]+)""").Groups[1].Value;
        return await client.PostAsync(url, new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = WorkshopWebFactory.FindToken(html),
            ["Name"] = "Kérdező Kata",
            ["Email"] = email,
            ["Message"] = "Kutyával is mehetek?",
            ["Website"] = website ?? "",
            ["Stamp"] = stamp
        }));
    }

    private async Task<List<OutboxMessage>> FindAsync(string replyTo)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.OutboxMessages.Where(m => m.ReplyTo == replyTo).ToListAsync();
    }
}
