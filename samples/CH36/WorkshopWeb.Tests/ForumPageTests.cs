using System.Net;
using System.Text.RegularExpressions;

namespace WorkshopWeb.Tests;

// 32.6: a fórum oldalai úgy, ahogy a látogató használja.
public class ForumPageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    [Fact]
    public async Task Guest_CanReadButNotWrite()
    {
        string topicUrl = await AddTopicAsync(await CreateMemberAsync("Olvasható Anna"), "Szia!");
        HttpClient guest = factory.CreateAnonymousClient();

        string html = await ReadAsync(guest, topicUrl);

        Assert.Contains("Olvasható Anna", html);
        Assert.DoesNotContain("Teszt Elek", html);
        Assert.DoesNotContain("<textarea", html);
        Assert.Equal(HttpStatusCode.Redirect, (await guest.GetAsync("/forum/create")).StatusCode);
    }

    [Fact]
    public async Task Create_WithoutNickname_AsksForOneFirst()
    {
        HttpClient client = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await client.GetAsync("/forum/create?boardId=2");

        string nicknameUrl = response.Headers.Location!.ToString();
        Assert.StartsWith("/forum/nickname?returnUrl=", nicknameUrl);
        response = await WorkshopWebFactory.PostFormAsync(client, nicknameUrl, "/forum/nickname", new()
        {
            ["Nickname"] = "Új Béla",
            ["ReturnUrl"] = "/forum/create?boardId=2"
        });
        Assert.Equal("/forum/create?boardId=2", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Nickname_ForeignReturnUrl_IsIgnored()
    {
        HttpClient client = await factory.CreateVisitorClientAsync();

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/forum/nickname", "/forum/nickname", new()
            {
                ["Nickname"] = "Gyanútlan",
                ["ReturnUrl"] = "https://gonosz.example/"
            });

        Assert.Equal("/forum", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Reply_TooFast_KeepsText()
    {
        HttpClient client = await CreateMemberAsync("Gyors Gergő");
        string topicUrl = await AddTopicAsync(client, "Szia!");

        HttpResponseMessage response = await ReplyAsync(client, topicUrl, "Ez még kimaradt.");

        string html = await WorkshopWebFactory.ReadTextAsync(response);
        Assert.Contains("legalább 20 másodperc", html);
        Assert.Contains("Ez még kimaradt.</textarea>", html);
    }

    [Fact]
    public async Task Reply_LeadsToOwnPost()
    {
        string topicUrl = await AddTopicAsync(await CreateMemberAsync("Kérdező Kata"), "Szia!");
        HttpClient client = await CreateMemberAsync("Válaszoló Vera");

        HttpResponseMessage response = await ReplyAsync(client, topicUrl, "Szia, *én* tudom!");

        string postUrl = response.Headers.Location!.ToString();
        response = await client.GetAsync(postUrl);
        string location = response.Headers.Location!.ToString();
        Assert.EndsWith($"#post-{postUrl.Split('/')[^1]}", location);
        Assert.Contains("Szia, <em>én</em> tudom!", await ReadAsync(client, location));
    }

    [Fact]
    public async Task Topic_WrongSlug_RedirectsAndKeepsPage()
    {
        string topicUrl = await AddTopicAsync(await CreateMemberAsync("Címes Cili"), "Szia!");
        string id = Regex.Match(topicUrl, "/topic/([0-9]+)/").Groups[1].Value;

        HttpResponseMessage response = await factory.CreateAnonymousClient()
            .GetAsync($"/forum/topic/{id}/regi-cim?page=2");

        Assert.Equal(HttpStatusCode.MovedPermanently, response.StatusCode);
        Assert.Equal($"/forum/topic/{id}/probatema?page=2", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task Quote_FillsForm()
    {
        string topicUrl = await AddTopicAsync(await CreateMemberAsync("Idézett Ida"), "Első\nmásodik");
        HttpClient client = await CreateMemberAsync("Idéző Imre");
        string postId = Regex.Match(await ReadAsync(client, topicUrl), "id=\"post-([0-9]+)\"").Groups[1].Value;

        string html = await ReadAsync(client, $"{topicUrl}?quote={postId}");

        Assert.Contains("> **Idézett Ida** írta:\n>\n> Első\n> második", html.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Moderation_OnlyForStaff()
    {
        HttpClient author = await CreateMemberAsync("Szerző Szilárd");
        string topicUrl = await AddTopicAsync(author, "Olcsó cipő: https://reklam.example");
        string html = await ReadAsync(author, topicUrl);
        string topicId = Regex.Match(topicUrl, "/topic/([0-9]+)/").Groups[1].Value;
        string postId = Regex.Match(html, "id=\"post-([0-9]+)\"").Groups[1].Value;
        Assert.DoesNotContain("Lezárom", html);
        HttpClient member = await CreateMemberAsync("Jelző Jolán");

        // Más hozzászólását nem törölheti, a témát nem zárhatja le.
        Assert.Equal(HttpStatusCode.NotFound,
            (await PostAsync(member, topicUrl, $"/forum/remove/{postId}")).StatusCode);
        Assert.Contains("/account/denied", (await PostAsync(member, topicUrl,
            $"/forum/close/{topicId}?value=true")).Headers.Location!.ToString());
        await WorkshopWebFactory.PostFormAsync(member, $"/forum/report/{postId}",
            $"/forum/report/{postId}", new() { ["reason"] = "Reklám" });

        HttpClient staff = await factory.CreateStaffClientAsync();
        Assert.Contains("Reklám", await ReadAsync(staff, "/admin/forumreports"));
        await PostAsync(staff, "/admin/forumreports", $"/admin/forumreports/remove/{postId}");
        await PostAsync(staff, topicUrl, $"/forum/close/{topicId}?value=true");

        html = await ReadAsync(member, topicUrl);
        Assert.Contains("Ezt a hozzászólást törölték.", html);
        Assert.Contains("Ez a téma le van zárva.", html);
        Assert.DoesNotContain("reklam.example", html);
        Assert.DoesNotContain("Olcsó cipő", await ReadAsync(staff, "/admin/forumreports"));
    }

    [Fact]
    public async Task List_ShowsNewUntilRead()
    {
        string topicUrl = await AddTopicAsync(await CreateMemberAsync("Friss Fanni"), "Szia!");
        string id = Regex.Match(topicUrl, "/topic/([0-9]+)/").Groups[1].Value;
        HttpClient reader = await factory.CreateVisitorClientAsync();

        Assert.Contains($"/forum/unread/{id}", await ReadAsync(reader, "/forum"));
        await reader.GetAsync(topicUrl);
        Assert.DoesNotContain($"/forum/unread/{id}", await ReadAsync(reader, "/forum"));
    }

    private async Task<HttpClient> CreateMemberAsync(string nickname)
    {
        HttpClient client = await factory.CreateVisitorClientAsync();
        await WorkshopWebFactory.PostFormAsync(client, "/forum/nickname", "/forum/nickname",
            new() { ["Nickname"] = nickname });
        return client;
    }

    // Az új téma címét adja vissza, a # utáni rész nélkül.
    private static async Task<string> AddTopicAsync(HttpClient client, string text)
    {
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            client, "/forum/create", "/forum/create", new()
            {
                ["BoardId"] = "2",
                ["Title"] = "Próbatéma",
                ["Text"] = text
            });
        response = await client.GetAsync(response.Headers.Location);
        return response.Headers.Location!.ToString().Split('?', '#')[0];
    }

    private static async Task<HttpResponseMessage> ReplyAsync(
        HttpClient client, string topicUrl, string text)
    {
        string id = Regex.Match(topicUrl, "/topic/([0-9]+)/").Groups[1].Value;
        return await WorkshopWebFactory.PostFormAsync(
            client, topicUrl, $"/forum/reply/{id}", new() { ["Reply.Text"] = text });
    }

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client, string pageUrl, string postUrl)
    {
        return await WorkshopWebFactory.PostFormAsync(client, pageUrl, postUrl, []);
    }

    private static async Task<string> ReadAsync(HttpClient client, string url)
    {
        return await WorkshopWebFactory.ReadTextAsync(await client.GetAsync(url));
    }
}
