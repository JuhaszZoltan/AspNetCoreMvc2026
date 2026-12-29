using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Chat;
using WorkshopWeb.Data;
using WorkshopWeb.Forum;

namespace WorkshopWeb.Tests;

// 33.6: egy pár, egy beszélgetés; idegen, letiltás, újraküldés, olvasottság.
public class ChatServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly FakeChatUpdates updates = new();

    [Fact]
    public async Task Start_BothAtOnce_IsOneConversation()
    {
        (string anna, int annasPost) = await AddMemberWithPostAsync();
        (string bela, int belasPost) = await AddMemberWithPostAsync();

        int?[] ids = await Task.WhenAll(
            StartAsync(anna, belasPost), StartAsync(bela, annasPost),
            StartAsync(anna, belasPost), StartAsync(bela, annasPost));

        Assert.NotNull(ids[0]);
        Assert.Single(ids.Distinct());
    }

    [Fact]
    public async Task Start_OwnPost_OrWithoutNickname_IsRefused()
    {
        (string anna, int annasPost) = await AddMemberWithPostAsync();

        Assert.Null(await StartAsync(anna, annasPost));
        Assert.Null(await StartAsync(await database.AddUserAsync(), annasPost));
        Assert.Null(await StartAsync(anna, 999_999));
    }

    [Fact]
    public async Task Send_ArrivesForBoth_UnreadOnlyForPartner()
    {
        (int id, string anna, string bela) = await AddConversationAsync();

        SendResult result = await SendAsync(id, anna, "Szia!");

        Assert.True(result.Message!.IsMine);
        Assert.Equal(["üzenet: Szia!"], updates.Calls);
        await using ApplicationDbContext context = database.CreateContext();
        ChatQueries queries = new(context);
        Assert.False((await queries.GetPageAsync(id, bela, null))!.Messages.Single().IsMine);
        Assert.Equal(0, await queries.CountUnreadAsync(anna));
        Assert.Equal(1, await queries.CountUnreadAsync(bela));
        Assert.True((await queries.GetListAsync(bela)).Single().IsUnread);
    }

    [Fact]
    public async Task Outsider_SeesAndSendsNothing()
    {
        (int id, string anna, _) = await AddConversationAsync();
        int messageId = (await SendAsync(id, anna, "Titok")).Message!.Id;
        updates.Calls.Clear();
        string outsider = await database.AddUserAsync();
        await using ApplicationDbContext context = database.CreateContext();
        ChatQueries queries = new(context);
        ChatService service = CreateService(context);

        SendResult result = await SendAsync(id, outsider, "Helló!");
        await service.MarkReadAsync(id, outsider, messageId);

        Assert.Equal(new SendResult(null), result);
        Assert.Null(await queries.GetPageAsync(id, outsider, null));
        Assert.Empty(await queries.GetAfterAsync(id, outsider, 0));
        Assert.Null(await service.FindTypingTargetAsync(id, outsider));
        Assert.False(await service.SetBlockedAsync(id, outsider, true));
        Assert.Empty(updates.Calls);
    }

    [Fact]
    public async Task Send_SameClientIdManyTimes_StoresOne()
    {
        (int id, string anna, string bela) = await AddConversationAsync();
        Guid clientId = Guid.NewGuid();

        SendResult[] results = await Task.WhenAll(
            Enumerable.Range(0, 20).Select(_ => SendAsync(id, anna, "Szia!", clientId)));

        Assert.Single(results.Select(r => r.Message!.Id).Distinct());
        await using ApplicationDbContext context = database.CreateContext();
        Assert.Single(await new ChatQueries(context).GetAfterAsync(id, bela, 0));
    }

    [Fact]
    public async Task Send_SameClientIdElsewhere_IsAnotherMessage()
    {
        (int id, string anna, _) = await AddConversationAsync();
        (string cili, int cilisPost) = await AddMemberWithPostAsync();
        int other = (await StartAsync(anna, cilisPost))!.Value;
        Guid clientId = Guid.NewGuid();

        await SendAsync(id, anna, "Csak Bélának.", clientId);
        await SendAsync(other, anna, "Szia, Cili!", clientId);

        await using ApplicationDbContext context = database.CreateContext();
        MessageRow message = Assert.Single(
            await new ChatQueries(context).GetAfterAsync(other, cili, 0));
        Assert.Equal("Szia, Cili!", message.Text);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Send_Blocked_IsRefusedInBothDirections(bool annaBlocks)
    {
        (int id, string anna, string bela) = await AddConversationAsync();
        await using ApplicationDbContext context = database.CreateContext();
        ChatService service = CreateService(context);
        await service.SetBlockedAsync(id, annaBlocks ? anna : bela, true);

        Assert.NotNull((await SendAsync(id, anna, "Szia!")).Error);
        Assert.NotNull((await SendAsync(id, bela, "Szia!")).Error);
        Assert.Null(await service.FindTypingTargetAsync(id, anna));

        await service.SetBlockedAsync(id, annaBlocks ? anna : bela, false);
        Assert.NotNull((await SendAsync(id, anna, "Szia!")).Message);
    }

    [Fact]
    public async Task MarkRead_OnlyForward_OnlyToExistingMessage()
    {
        (int id, string anna, string bela) = await AddConversationAsync();
        int first = (await SendAsync(id, anna, "Egy")).Message!.Id;
        int second = (await SendAsync(id, anna, "Kettő")).Message!.Id;
        updates.Calls.Clear();
        await using ApplicationDbContext context = database.CreateContext();
        ChatService service = CreateService(context);

        await service.MarkReadAsync(id, bela, int.MaxValue);
        await service.MarkReadAsync(id, bela, second);
        await service.MarkReadAsync(id, bela, first);

        Assert.Equal([$"olvasta: {second}"], updates.Calls);
        ChatQueries queries = new(context);
        Assert.Equal(0, await queries.CountUnreadAsync(bela));
        Assert.Equal(second, (await queries.GetPageAsync(id, anna, null))!.PartnerReadId);
    }

    [Fact]
    public async Task GetPage_ShowsLatest_ThenOlder()
    {
        (int id, string anna, string bela) = await AddConversationAsync();
        for (int i = 1; i <= ChatQueries.PageSize + 3; i++)
        {
            await SendAsync(id, anna, $"{i}.");
        }
        await using ApplicationDbContext context = database.CreateContext();
        ChatQueries queries = new(context);

        ConversationPage latest = (await queries.GetPageAsync(id, bela, null))!;
        ConversationPage older = (await queries.GetPageAsync(id, bela, latest.Messages[0].Id))!;

        Assert.True(latest.HasOlder);
        Assert.Equal("53.", latest.Messages[^1].Text);
        Assert.False(older.HasOlder);
        Assert.Equal(["1.", "2.", "3."], older.Messages.Select(m => m.Text));
    }

    private ChatService CreateService(ApplicationDbContext context)
    {
        return new ChatService(context, updates, TimeProvider.System);
    }

    private async Task<int?> StartAsync(string userId, int postId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await CreateService(context).StartAsync(userId, postId);
    }

    private async Task<SendResult> SendAsync(
        int conversationId, string userId, string text, Guid? clientId = null)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await CreateService(context).SendAsync(conversationId, userId,
            new MessageForm { Text = text, ClientId = clientId ?? Guid.NewGuid() });
    }

    private async Task<(int Id, string Anna, string Bela)> AddConversationAsync()
    {
        (string anna, _) = await AddMemberWithPostAsync();
        (string bela, int belasPost) = await AddMemberWithPostAsync();
        return ((await StartAsync(anna, belasPost))!.Value, anna, bela);
    }

    private async Task<(string UserId, int PostId)> AddMemberWithPostAsync()
    {
        string userId = await database.AddUserAsync();
        await using ApplicationDbContext context = database.CreateContext();
        ForumService forum = new(context, TimeProvider.System);
        await forum.SetNicknameAsync(userId, userId[..30]);
        PostResult result = await forum.CreateTopicAsync(
            userId, new TopicForm { BoardId = 1, Title = "Próbatéma", Text = "Szia!" });
        return (userId, result.PostId!.Value);
    }
}
