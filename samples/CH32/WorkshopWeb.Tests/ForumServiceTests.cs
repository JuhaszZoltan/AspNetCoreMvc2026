using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Forum;
using WorkshopWeb.Models;

namespace WorkshopWeb.Tests;

// 32.6: számlálók, várakozás, szerkesztés, olvasottság.
public class ForumServiceTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private readonly FakeTime time = new();

    [Fact]
    public async Task Reply_IncreasesCounterAndTime()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        time.Advance(TimeSpan.FromHours(1));

        await ReplyAsync(topicId, await AddMemberAsync());

        ForumTopic topic = await GetTopicAsync(topicId);
        Assert.Equal(2, topic.PostCount);
        Assert.Equal(time.GetLocalNow().DateTime, topic.LastPostAt);
    }

    [Fact]
    public async Task Reply_TwelveMembersAtOnce_CounterIsExact()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        List<string> members = [];
        for (int i = 0; i < 12; i++)
        {
            members.Add(await AddMemberAsync());
        }

        PostResult[] results = await Task.WhenAll(
            members.Select(member => ReplyAsync(topicId, member)));

        Assert.All(results, result => Assert.NotNull(result.PostId));
        Assert.Equal(13, (await GetTopicAsync(topicId)).PostCount);
    }

    [Fact]
    public async Task Reply_DoubleClick_StoresOne()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        string member = await AddMemberAsync();

        PostResult[] results = await Task.WhenAll(
            ReplyAsync(topicId, member), ReplyAsync(topicId, member));

        // Mindkét kérés ugyanahhoz a hozzászóláshoz visz.
        Assert.NotNull(results[0].PostId);
        Assert.Equal(results[0], results[1]);
        Assert.Equal(2, (await GetTopicAsync(topicId)).PostCount);
    }

    [Fact]
    public async Task CreateTopic_DoubleClick_StoresOne()
    {
        string member = await AddMemberAsync();
        TopicForm form = new() { BoardId = 2, Title = "Dupla", Text = "Szia!" };

        PostResult[] results = await Task.WhenAll(
            CreateTopicAsync(member, form), CreateTopicAsync(member, form));

        Assert.NotNull(results[0].PostId);
        Assert.Equal(results[0], results[1]);
        await using ApplicationDbContext context = database.CreateContext();
        Assert.Equal(1, await context.ForumTopics.CountAsync(t => t.AuthorId == member));
    }

    [Fact]
    public async Task Reply_AfterPause_IsAccepted()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        string member = await AddMemberAsync();
        await ReplyAsync(topicId, member);

        Assert.Null((await ReplyAsync(topicId, member, "Még valami.")).PostId);
        time.Advance(ForumService.Pause);
        Assert.NotNull((await ReplyAsync(topicId, member, "Még valami.")).PostId);
    }

    [Fact]
    public async Task Reply_ClosedTopic_ChangesNothing()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        await using ApplicationDbContext context = database.CreateContext();
        await new ForumModeration(context, time).SetClosedAsync(topicId, true);

        PostResult result = await ReplyAsync(topicId, await AddMemberAsync());

        Assert.Equal("Ezt a témát közben lezárták.", result.Error);
        Assert.Equal(1, (await GetTopicAsync(topicId)).PostCount);
    }

    [Fact]
    public async Task FindEditable_OnlyAuthorAndOnlyInTime()
    {
        string author = await AddMemberAsync();
        int topicId = await AddTopicAsync(await AddMemberAsync());
        int postId = (await ReplyAsync(topicId, author)).PostId!.Value;
        await using ApplicationDbContext context = database.CreateContext();
        ForumService service = new(context, time);

        Assert.NotNull(await service.FindEditableAsync(postId, author));
        Assert.Null(await service.FindEditableAsync(postId, await AddMemberAsync()));
        time.Advance(ForumService.EditTime + TimeSpan.FromMinutes(5));
        Assert.NotNull(await service.FindEditableAsync(postId, author));
        time.Advance(TimeSpan.FromMinutes(5));
        Assert.Null(await service.FindEditableAsync(postId, author));
    }

    [Theory]
    [InlineData(true, false, true, "")]
    [InlineData(false, true, true, "Szia!")]
    [InlineData(false, false, false, "Szia!")]
    public async Task Remove_AuthorOrStaff(
        bool isAuthor, bool isStaff, bool isRemoved, string text)
    {
        string author = await AddMemberAsync();
        int topicId = await AddTopicAsync(await AddMemberAsync());
        int postId = (await ReplyAsync(topicId, author)).PostId!.Value;
        await using ApplicationDbContext context = database.CreateContext();

        bool result = await new ForumService(context, time).RemoveAsync(
            postId, isAuthor ? author : await AddMemberAsync(), isStaff);

        ForumPost post = await context.ForumPosts.SingleAsync(p => p.Id == postId);
        Assert.Equal(isRemoved, result);
        Assert.Equal(isRemoved, post.RemovedAt is not null);
        Assert.Equal(text, post.Text);
        // A sorszámok ne csússzanak el: a helye megmarad.
        Assert.Equal(2, (await GetTopicAsync(topicId)).PostCount);
    }

    [Fact]
    public async Task FindPlace_TwelfthPost_IsOnSecondPage()
    {
        int topicId = await AddTopicAsync(await AddMemberAsync());
        List<int> posts = [];
        for (int i = 0; i < 11; i++)
        {
            posts.Add((await ReplyAsync(topicId, await AddMemberAsync())).PostId!.Value);
        }
        await using ApplicationDbContext context = database.CreateContext();
        ForumQueries queries = new(context, time);

        Assert.Equal(1, (await queries.FindPlaceAsync(posts[8]))?.PageNumber);
        Assert.Equal(2, (await queries.FindPlaceAsync(posts[9]))?.PageNumber);
        Assert.Equal(2, (await queries.GetTopicAsync(topicId, 99, null))?.PageNumber);
    }

    [Fact]
    public async Task Unread_FollowsReader()
    {
        string reader = await AddMemberAsync();
        int topicId = await AddTopicAsync(await AddMemberAsync());
        await using ApplicationDbContext context = database.CreateContext();
        ForumService service = new(context, time);
        ForumQueries queries = new(context, time);
        int first = (await queries.FindFirstUnreadAsync(topicId, reader))!.Value;
        Assert.True(await IsUnreadAsync(topicId, reader));

        await service.MarkReadAsync(topicId, reader, first);
        Assert.False(await IsUnreadAsync(topicId, reader));

        int second = (await ReplyAsync(topicId, await AddMemberAsync())).PostId!.Value;
        Assert.True(await IsUnreadAsync(topicId, reader));
        Assert.Equal(second, await queries.FindFirstUnreadAsync(topicId, reader));

        await service.MarkReadAsync(topicId, reader, second);
        // Visszalapozott az elejére: attól még a végét is olvasta.
        await service.MarkReadAsync(topicId, reader, first);
        Assert.False(await IsUnreadAsync(topicId, reader));
        // Belépés nélkül nincs mihez képest újnak lennie.
        Assert.False(await IsUnreadAsync(topicId, null));
    }

    [Fact]
    public async Task MarkRead_TwoTabsAtOnce_KeepsLater()
    {
        string reader = await AddMemberAsync();
        int topicId = await AddTopicAsync(await AddMemberAsync());

        await Task.WhenAll(Enumerable.Range(1, 8).Select(async postId =>
        {
            await using ApplicationDbContext context = database.CreateContext();
            await new ForumService(context, time).MarkReadAsync(topicId, reader, postId);
        }));

        await using ApplicationDbContext check = database.CreateContext();
        Assert.Equal(8, (await check.ForumReads.SingleAsync(r => r.UserId == reader)).LastPostId);
    }

    [Fact]
    public async Task Report_Twice_IsOneRow_UntilClosed()
    {
        string member = await AddMemberAsync();
        int topicId = await AddTopicAsync(await AddMemberAsync());
        int postId = (await ReplyAsync(topicId, await AddMemberAsync())).PostId!.Value;
        await using ApplicationDbContext context = database.CreateContext();
        ForumModeration moderation = new(context, time);

        Assert.True(await moderation.ReportAsync(postId, member, "Reklám"));
        Assert.True(await moderation.ReportAsync(postId, member, "Reklám!!!"));
        Assert.True(await moderation.ReportAsync(postId, await AddMemberAsync(), "Sértő"));

        ReportRow row = Assert.Single(await moderation.GetOpenAsync(), r => r.PostId == postId);
        Assert.Equal(["Reklám", "Sértő"], row.Reasons);
        await moderation.CloseAsync(postId);
        Assert.DoesNotContain(await moderation.GetOpenAsync(), r => r.PostId == postId);
    }

    [Fact]
    public async Task SetNickname_Taken_IsRefused()
    {
        string first = await AddMemberAsync();
        string second = await AddMemberAsync();
        string nickname = $"Név {first[..8]}";

        Assert.True(await SetNicknameAsync(first, nickname));
        // A Hungarian_CI_AS a kis- és nagybetűt egyformának veszi.
        Assert.False(await SetNicknameAsync(second, nickname.ToUpperInvariant()));
    }

    private async Task<bool> SetNicknameAsync(string userId, string nickname)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await new ForumService(context, time).SetNicknameAsync(userId, nickname);
    }

    private async Task<string> AddMemberAsync()
    {
        string userId = await database.AddUserAsync();
        Assert.True(await SetNicknameAsync(userId, userId[..30]));
        return userId;
    }

    private async Task<int> AddTopicAsync(string userId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        PostResult result = await new ForumService(context, time).CreateTopicAsync(
            userId, new TopicForm { BoardId = 1, Title = "Próbatéma", Text = "Szia!" });
        return (await context.ForumPosts.SingleAsync(p => p.Id == result.PostId)).TopicId;
    }

    // Saját DbContext mindegyiknek: egyszerre több kérés is jöhet.
    private async Task<PostResult> ReplyAsync(int topicId, string userId, string text = "Szia!")
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await new ForumService(context, time).ReplyAsync(topicId, userId, text);
    }

    private async Task<PostResult> CreateTopicAsync(string userId, TopicForm form)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await new ForumService(context, time).CreateTopicAsync(userId, form);
    }

    private async Task<ForumTopic> GetTopicAsync(int topicId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        return await context.ForumTopics.SingleAsync(t => t.Id == topicId);
    }

    private async Task<bool> IsUnreadAsync(int topicId, string? userId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        BoardPage? board = await new ForumQueries(context, time).GetBoardAsync(1, 1, userId);
        return board!.Topics.Single(t => t.Id == topicId).IsUnread;
    }
}
