using System.Net;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 29.4: végigmegy a lépéseken, félbehagyja, két lapon szerkeszti.
public class GroupRequestTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private const string Plan = "/grouprequests/plan";
    private const string Contact = "/grouprequests/contact";
    private const string Summary = "/grouprequests/summary";

    [Fact]
    public async Task AllSteps_ThenSubmit_SendsRequestAndMail()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);

        Assert.Equal(Contact, await PostAsync(client, Plan, CreatePlan()));
        Assert.Equal(Summary, await PostAsync(client, Contact, CreateContact()));
        Assert.Equal("/grouprequests", await SubmitAsync(client));

        GroupRequest request = await LoadAsync(email);
        Assert.NotNull(request.SubmittedAt);
        await using ApplicationDbContext context = factory.Database.CreateContext();
        Assert.True(await context.OutboxMessages.AnyAsync(m => m.Recipient == email));
    }

    [Fact]
    public async Task Summary_BeforeTheSteps_GoesToTheFirstUnfinished()
    {
        HttpClient client = await factory.CreateVisitorClientAsync();

        Assert.Equal(Plan, await GetRedirectAsync(client, Summary));
        await PostAsync(client, Plan, CreatePlan());
        Assert.Equal(Contact, await GetRedirectAsync(client, Summary));
    }

    [Fact]
    public async Task Later_AcceptsEmptyFields_ButNotWrongOnes()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);

        Assert.Equal("/grouprequests", await PostAsync(client, Plan,
            new() { ["Headcount"] = "20", ["CategoryId"] = "", ["later"] = "true" }));
        Assert.Null(await PostAsync(client, Plan,
            new() { ["Headcount"] = "500", ["later"] = "true" }));

        Assert.Equal(20, (await LoadAsync(email)).Headcount);
    }

    [Fact]
    public async Task Submit_DateTooCloseByNow_GoesBackToTheFirstStep()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);
        await PostAsync(client, Plan, CreatePlan());
        await PostAsync(client, Contact, CreateContact());
        string version = await ReadVersionAsync(client);
        // Egy hónapig állt a piszkozat.
        await using ApplicationDbContext context = factory.Database.CreateContext();
        await context.GroupRequests.Where(r => r.User.Email == email)
            .ExecuteUpdateAsync(set => set.SetProperty(
                r => r.Date, DateOnly.FromDateTime(DateTime.Today)));

        string? target = await PostAsync(client, Summary, new() { ["version"] = version });

        Assert.Equal(Plan, target);
        Assert.Null((await LoadAsync(email)).SubmittedAt);
    }

    [Fact]
    public async Task Submit_ChangedInAnotherTab_ShowsItAgain()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);
        await PostAsync(client, Plan, CreatePlan());
        await PostAsync(client, Contact, CreateContact());
        string version = await ReadVersionAsync(client);
        await PostAsync(client, Plan, CreatePlan(headcount: 40));

        string? target = await PostAsync(client, Summary, new() { ["version"] = version });

        Assert.Equal(Summary, target);
        Assert.Null((await LoadAsync(email)).SubmittedAt);
    }

    [Fact]
    public async Task Save_TwiceAtOnce_KeepsOneDraft()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);

        string?[] targets = await Task.WhenAll(
            PostAsync(client, Plan, CreatePlan()), PostAsync(client, Plan, CreatePlan()));

        Assert.All(targets, target => Assert.Equal(Contact, target));
        Assert.NotNull(await LoadAsync(email));
    }

    // ----- Segédmetódusok -----

    private static Dictionary<string, string> CreatePlan(int headcount = 20)
    {
        return new Dictionary<string, string>
        {
            ["CategoryId"] = "1",
            ["Headcount"] = $"{headcount}",
            ["Date"] = $"{DateTime.Today.AddDays(30):yyyy-MM-dd}"
        };
    }

    private static Dictionary<string, string> CreateContact()
    {
        return new Dictionary<string, string>
        {
            ["Organization"] = "Próba Általános Iskola",
            ["Phone"] = "+36 32 123 456"
        };
    }

    private static async Task<string?> SubmitAsync(HttpClient client)
    {
        return await PostAsync(client, Summary,
            new() { ["version"] = await ReadVersionAsync(client) });
    }

    private static async Task<string> ReadVersionAsync(HttpClient client)
    {
        string html = await client.GetStringAsync(Summary);
        return WebUtility.HtmlDecode(
            Regex.Match(html, "name=\"Version\" value=\"([^\"]+)\"").Groups[1].Value);
    }

    // Hová irányít? null, ha az oldal hibával újra megjelent.
    private static async Task<string?> PostAsync(
        HttpClient client, string url, Dictionary<string, string> fields)
    {
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/account/register", url, fields);
        Assert.True((int)response.StatusCode < 400, $"{response.StatusCode}");
        return response.Headers.Location?.ToString().ToLowerInvariant();
    }

    private static async Task<string?> GetRedirectAsync(HttpClient client, string url)
    {
        HttpResponseMessage response = await client.GetAsync(url);
        return response.Headers.Location?.ToString().ToLowerInvariant();
    }

    // Egyetlen kérése lehet, különben a Single hibát dob.
    private async Task<GroupRequest> LoadAsync(string email)
    {
        await using ApplicationDbContext context = factory.Database.CreateContext();
        return await context.GroupRequests.SingleAsync(r => r.User.Email == email);
    }
}
