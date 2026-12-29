using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using WorkshopWeb.Mail;

namespace WorkshopWeb.Tests;

// 20.5: a jelszócsere teljes útja, a levélben kapott hivatkozással.
public class PasswordTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Forgot_LinkFromMail_ChangesPasswordOnce()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        await factory.CreateVisitorClientAsync(email);
        HttpClient client = factory.CreateAnonymousClient();
        // Öt rossz jelszó: kizárás. A csere ezt is feloldja.
        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.OK, await LoginAsync(client, email));
        }

        await RequestMailAsync(client, email);
        string link = Regex.Match(await ReceiveMailAsync(email),
            @"https://localhost:7170(\S+)").Groups[1].Value;

        Assert.Equal(HttpStatusCode.Redirect, await ResetAsync(client, link));
        // A jelszó megváltozott, ezzel a hivatkozás is elhasználódott.
        Assert.Equal(HttpStatusCode.OK, await ResetAsync(client, link));
        Assert.Equal(HttpStatusCode.Redirect, await LoginAsync(client, email));
    }

    [Fact]
    public async Task Forgot_UnknownEmail_LooksTheSame()
    {
        HttpClient client = factory.CreateAnonymousClient();

        HttpResponseMessage response =
            await RequestMailAsync(client, "nincs@example.com");

        Assert.Equal("/password/sent", response.Headers.Location?.OriginalString);
        Assert.Equal("", await ReceiveMailAsync("nincs@example.com"));
    }

    // A támadó hamis Host fejléccel kéri a levelet az áldozat címére.
    [Fact]
    public async Task Forgot_ForgedHost_IsNotInTheMail()
    {
        string email = $"{Guid.NewGuid():N}@example.com";
        await factory.CreateVisitorClientAsync(email);
        HttpClient client = factory.CreateAnonymousClient();
        client.DefaultRequestHeaders.Host = "gonosz.example";

        await RequestMailAsync(client, email);

        Assert.DoesNotContain("gonosz", await ReceiveMailAsync(email));
    }

    private static Task<HttpResponseMessage> RequestMailAsync(
        HttpClient client, string email)
    {
        return WorkshopWebFactory.PostFormAsync(client, "/password/forgot",
            "/password/forgot", new() { ["Email"] = email });
    }

    // Kiküldi, ami vár, és visszaadja a címzett utolsó levelét.
    private async Task<string> ReceiveMailAsync(string email)
    {
        using IServiceScope scope = factory.Services.CreateScope();
        OutboxSender sender = scope.ServiceProvider.GetRequiredService<OutboxSender>();
        while (await sender.SendNextAsync())
        {
        }
        return factory.Mail.Sent.LastOrDefault(m => m.Recipient == email)?.Body ?? "";
    }

    private static async Task<HttpStatusCode> ResetAsync(HttpClient client, string link)
    {
        string html = await client.GetStringAsync(link);
        string Read(string name) => WebUtility.HtmlDecode(Regex.Match(html,
            $"name=\"{name}\" value=\"([^\"]*)\"").Groups[1].Value);
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(client,
            link, "/password/reset", new()
            {
                ["Email"] = Read("Email"),
                ["Token"] = Read("Token"),
                ["Password"] = "ujjelszo2026",
                ["PasswordAgain"] = "ujjelszo2026"
            });
        return response.StatusCode;
    }

    private static async Task<HttpStatusCode> LoginAsync(HttpClient client, string email)
    {
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(client,
            "/account/login", "/account/login", new()
            {
                ["Email"] = email,
                ["Password"] = "ujjelszo2026"
            });
        return response.StatusCode;
    }
}
