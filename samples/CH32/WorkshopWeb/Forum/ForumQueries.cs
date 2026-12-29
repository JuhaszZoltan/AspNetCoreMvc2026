using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Forum;

// 32.2: a fórum oldalainak lekérdezései.
public class ForumQueries(ApplicationDbContext context, TimeProvider time)
{
    public const int PageSize = 10;

    // Ami ennél régebben mozdult, az senkinek nem új.
    private static readonly TimeSpan unreadTime = TimeSpan.FromDays(30);

    private DateTime Now => time.GetLocalNow().DateTime;

    public async Task<List<BoardRow>> GetBoardsAsync()
    {
        return await context.ForumBoards
            .OrderBy(b => b.Id)
            .Select(b => new BoardRow(b.Id, b.Name, b.Description, b.Topics.Count))
            .ToListAsync();
    }

    public async Task<List<TopicRow>> GetLatestAsync(string? userId)
    {
        return await SelectRows(
            context.ForumTopics.OrderByDescending(t => t.LastPostAt).Take(PageSize), userId)
            .ToListAsync();
    }

    public async Task<BoardPage?> GetBoardAsync(int id, int pageNumber, string? userId)
    {
        BoardPage? page = await context.ForumBoards
            .Where(b => b.Id == id)
            .Select(b => new BoardPage
            {
                Id = b.Id,
                Name = b.Name,
                Description = b.Description,
                PageCount = (b.Topics.Count + PageSize - 1) / PageSize
            })
            .FirstOrDefaultAsync();
        if (page is null)
        {
            return null;
        }
        page.PageNumber = Math.Clamp(pageNumber, 1, Math.Max(1, page.PageCount));
        page.Topics = await SelectRows(context.ForumTopics
                .Where(t => t.BoardId == id)
                .OrderByDescending(t => t.IsPinned)
                .ThenByDescending(t => t.LastPostAt)
                .Skip((page.PageNumber - 1) * PageSize)
                .Take(PageSize), userId)
            .ToListAsync();
        return page;
    }

    public async Task<TopicPage?> GetTopicAsync(int id, int pageNumber, string? userId)
    {
        TopicPage? page = await context.ForumTopics
            .Where(t => t.Id == id)
            .Select(t => new TopicPage
            {
                Id = t.Id,
                Title = t.Title,
                BoardId = t.BoardId,
                BoardName = t.Board.Name,
                IsPinned = t.IsPinned,
                IsClosed = t.IsClosed,
                PageCount = (t.PostCount + PageSize - 1) / PageSize
            })
            .FirstOrDefaultAsync();
        if (page is null)
        {
            return null;
        }
        page.PageNumber = Math.Clamp(pageNumber, 1, page.PageCount);
        DateTime editableSince = Now - ForumService.EditTime;
        page.Posts = await context.ForumPosts
            .Where(p => p.TopicId == id)
            .OrderBy(p => p.Id)
            .Skip((page.PageNumber - 1) * PageSize)
            .Take(PageSize)
            .Select(p => new PostRow
            {
                Id = p.Id,
                AuthorName = p.Author.Nickname!,
                IsByStaff = context.UserRoles.Any(
                    r => r.UserId == p.AuthorId && r.RoleId == RoleNames.StaffId),
                IsOwn = p.AuthorId == userId,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                Text = p.RemovedAt == null ? p.Text : null,
                CanEdit = p.AuthorId == userId && p.CreatedAt > editableSince
                    && !p.Topic.IsClosed
            })
            .ToListAsync();
        page.Nickname = await context.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Nickname)
            .FirstOrDefaultAsync();
        return page;
    }

    // Hányadik oldalon van? A törölt hozzászólás is számít, mert a helye megmarad.
    public async Task<PostPlace?> FindPlaceAsync(int postId)
    {
        return await context.ForumPosts
            .Where(p => p.Id == postId)
            .Select(p => new PostPlace(p.TopicId, p.Topic.Title,
                p.Topic.Posts.Count(other => other.Id < postId) / PageSize + 1))
            .FirstOrDefaultAsync();
    }

    // Az első hozzászólás, amelyet az olvasó még nem látott; ha nincs új, az utolsó.
    public async Task<int?> FindFirstUnreadAsync(int topicId, string userId)
    {
        int lastRead = await context.ForumReads
            .Where(r => r.TopicId == topicId && r.UserId == userId)
            .Select(r => r.LastPostId)
            .FirstOrDefaultAsync();
        IQueryable<ForumPost> posts = context.ForumPosts.Where(p => p.TopicId == topicId);
        return await posts.Where(p => p.Id > lastRead).MinAsync(p => (int?)p.Id)
            ?? await posts.MaxAsync(p => (int?)p.Id);
    }

    public async Task<string?> GetQuoteAsync(int postId, int topicId)
    {
        var post = await context.ForumPosts
            .Where(p => p.Id == postId && p.TopicId == topicId && p.RemovedAt == null)
            .Select(p => new { p.Author.Nickname, p.Text })
            .FirstOrDefaultAsync();
        return post is null ? null : ForumText.Quote(post.Nickname!, post.Text);
    }

    private IQueryable<TopicRow> SelectRows(IQueryable<ForumTopic> topics, string? userId)
    {
        DateTime unreadSince = Now - unreadTime;
        return topics.Select(t => new TopicRow
        {
            Id = t.Id,
            Title = t.Title,
            AuthorName = t.Author.Nickname!,
            IsPinned = t.IsPinned,
            IsClosed = t.IsClosed,
            ReplyCount = t.PostCount - 1,
            LastPostAt = t.LastPostAt,
            IsUnread = userId != null && t.LastPostAt > unreadSince
                && !context.ForumReads.Any(r => r.UserId == userId && r.TopicId == t.Id
                    && r.LastPostId >= t.Posts.Max(p => p.Id))
        });
    }
}
