using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.SignalR.Client;
using WorkshopWeb.Chat;

namespace WorkshopWeb.Tests;

// 33.6: két vendég, a fórumtól az élő üzenetig.
public class ChatPageTests(WorkshopWebFactory factory) : IClassFixture<WorkshopWebFactory>
{
    private static readonly TimeSpan patience = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task Start_FromForumPost_ThenFormWorksWithoutScript()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            anna.Client, url, url.Replace("messages/", "messages/send/"), new()
            {
                ["Text"] = "Szia <b>Béla</b>!",
                ["ClientId"] = Guid.NewGuid().ToString()
            });

        Assert.Equal(url, response.Headers.Location?.ToString());
        Assert.Contains("Szia &lt;b&gt;B", await bela.Client.GetStringAsync(url));
        Assert.Contains(bela.Nickname, await WorkshopWebFactory.ReadTextAsync(
            await anna.Client.GetAsync("/messages")));
    }

    [Fact]
    public async Task Outsider_GetsNotFound_AnonymousIsRefused()
    {
        (_, _, string url) = await AddConversationAsync();
        Member outsider = await CreateMemberAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await outsider.Client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await SendAsync(outsider, url, "Helló!")).StatusCode);
        // Az oldal a belépéshez visz, az API nem: annak a szkriptje nem tudna mit kezdeni vele.
        HttpClient guest = factory.CreateAnonymousClient();
        Assert.Equal(HttpStatusCode.Redirect, (await guest.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync($"/api{url}")).StatusCode);
    }

    [Fact]
    public async Task Send_ArrivesOnBothConnections()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();
        await using HubConnection annas = await ConnectAsync(anna);
        await using HubConnection belas = await ConnectAsync(bela);
        Task<MessageRow> atAnna = WaitForMessage(annas);
        Task<MessageRow> atBela = WaitForMessage(belas);

        HttpResponseMessage response = await SendAsync(anna, url, "Szia!");

        MessageRow sent = (await response.Content.ReadFromJsonAsync<MessageRow>())!;
        Assert.Equal(sent, await atAnna.WaitAsync(patience));
        Assert.Equal(sent with { IsMine = false }, await atBela.WaitAsync(patience));
    }

    [Fact]
    public async Task Read_TellsPartner()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();
        await using HubConnection annas = await ConnectAsync(anna);
        TaskCompletionSource<int> read = new();
        annas.On<int, int>("PartnerRead", (_, messageId) => read.TrySetResult(messageId));
        MessageRow sent = (await (await SendAsync(anna, url, "Szia!"))
            .Content.ReadFromJsonAsync<MessageRow>())!;
        Assert.Equal(1, await bela.Client.GetFromJsonAsync<int>("/api/messages/unread"));

        await bela.Client.GetAsync(url);

        Assert.Equal(sent.Id, await read.Task.WaitAsync(patience));
        Assert.Equal(0, await bela.Client.GetFromJsonAsync<int>("/api/messages/unread"));
    }

    [Fact]
    public async Task Typing_ReachesOnlyPartner()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();
        Member outsider = await CreateMemberAsync();
        int id = int.Parse(url.Split('/')[^1]);
        await using HubConnection annas = await ConnectAsync(anna);
        await using HubConnection belas = await ConnectAsync(bela);
        await using HubConnection outsiders = await ConnectAsync(outsider);
        int calls = 0;
        TaskCompletionSource typing = new();
        belas.On<int>("PartnerTyping", _ =>
        {
            calls++;
            typing.TrySetResult();
        });

        // Az idegen hiába tudja a beszélgetés számát.
        await outsiders.InvokeAsync("Typing", id);
        Assert.Equal(0, calls);
        // Kétszer egymás után: a második még a két másodpercen belül van.
        await annas.InvokeAsync("Typing", id);
        await annas.InvokeAsync("Typing", id);

        await typing.Task.WaitAsync(patience);
        await SendAsync(anna, url, "Szia!");
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Hub_Anonymous_IsRefused()
    {
        await using HubConnection connection = factory.CreateHubConnection("/hubs/chat");

        HttpRequestException exception =
            await Assert.ThrowsAsync<HttpRequestException>(() => connection.StartAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
    }

    [Fact]
    public async Task Send_LimitIsPerUser()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();
        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await SendAsync(anna, url, "Szia!")).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests,
            (await SendAsync(anna, url, "Szia!")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SendAsync(bela, url, "Szia!")).StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Send_EmptyText_IsBadRequest(string? text)
    {
        (Member anna, _, string url) = await AddConversationAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await SendAsync(anna, url, text)).StatusCode);
    }

    [Fact]
    public async Task Send_WithoutClientId_IsBadRequest()
    {
        (Member anna, _, string url) = await AddConversationAsync();

        HttpResponseMessage response = await PostJsonAsync(anna, url, new { text = "Szia!" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Send_BlockedWithoutScript_KeepsText()
    {
        (Member anna, Member bela, string url) = await AddConversationAsync();
        string number = url.Split('/')[^1];
        await WorkshopWebFactory.PostFormAsync(
            bela.Client, url, $"/messages/block/{number}?value=true", []);

        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            anna.Client, url, $"/messages/send/{number}", new()
            {
                ["Text"] = "Ezt hosszan írtam.",
                ["ClientId"] = Guid.NewGuid().ToString()
            });

        string html = await WorkshopWebFactory.ReadTextAsync(response);
        Assert.Contains("most nem lehet írni", html);
        Assert.Contains("Ezt hosszan írtam.</textarea>", html);
    }

    private record Member(HttpClient Client, string Email, string Nickname);

    private async Task<Member> CreateMemberAsync()
    {
        string nickname = $"Vendég {Guid.NewGuid():N}"[..20];
        string email = $"{Guid.NewGuid():N}@example.com";
        HttpClient client = await factory.CreateVisitorClientAsync(email);
        await WorkshopWebFactory.PostFormAsync(client, "/forum/nickname", "/forum/nickname",
            new() { ["Nickname"] = nickname });
        return new Member(client, email, nickname);
    }

    // Béla ír a fórumba, Anna onnan indítja a beszélgetést.
    private async Task<(Member Anna, Member Bela, string Url)> AddConversationAsync()
    {
        Member anna = await CreateMemberAsync();
        Member bela = await CreateMemberAsync();
        HttpResponseMessage response = await WorkshopWebFactory.PostFormAsync(
            bela.Client, "/forum/create", "/forum/create", new()
            {
                ["BoardId"] = "2",
                ["Title"] = "Próbatéma",
                ["Text"] = "Szia!"
            });
        response = await bela.Client.GetAsync(response.Headers.Location);
        string topicUrl = response.Headers.Location!.ToString().Split('#')[0];
        string startUrl = Regex.Match(await anna.Client.GetStringAsync(topicUrl),
            "action=\"(/messages/start[^\"]+)\"").Groups[1].Value;
        response = await WorkshopWebFactory.PostFormAsync(anna.Client, topicUrl, startUrl, []);
        return (anna, bela, response.Headers.Location!.ToString());
    }

    private static Task<HttpResponseMessage> SendAsync(Member member, string url, string? text)
    {
        return PostJsonAsync(member, url, new { text, clientId = Guid.NewGuid() });
    }

    private static async Task<HttpResponseMessage> PostJsonAsync(
        Member member, string url, object message)
    {
        HttpRequestMessage request = new(HttpMethod.Post, $"/api{url}")
        {
            Content = JsonContent.Create(message)
        };
        request.Headers.Add("RequestVerificationToken", WorkshopWebFactory.FindToken(
            await member.Client.GetStringAsync("/messages")));
        return await member.Client.SendAsync(request);
    }

    private async Task<HubConnection> ConnectAsync(Member member)
    {
        HubConnection connection = factory.CreateHubConnection(
            "/hubs/chat", await factory.GetCookieAsync(member.Email));
        await connection.StartAsync();
        return connection;
    }

    private static Task<MessageRow> WaitForMessage(HubConnection connection)
    {
        TaskCompletionSource<MessageRow> received = new();
        connection.On<int, MessageRow>("MessageArrived",
            (_, message) => received.TrySetResult(message));
        return received.Task;
    }
}
